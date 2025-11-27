using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Models;
using PlataformaEAD.Models.ViewModels;
using PlataformaEAD.Services;
using System.Security.Claims;

namespace PlataformaEAD.Controllers;

/// <summary>
/// Controller responsável por toda autenticação: Login, Registro, Logout, Perfil e Configurações.
/// </summary>
public class AccountController : Controller
{
    // _context: Acesso ao banco de dados através do Entity Framework
    private readonly ApplicationDbContext _context;
    private readonly INotificacaoService _notificacaoService;

    // Injeção de Dependência: O ASP.NET Core injeta automaticamente o ApplicationDbContext
    // quando o controller é criado
    public AccountController(ApplicationDbContext context, INotificacaoService notificacaoService)
    {
        _context = context;
        _notificacaoService = notificacaoService;
    }

    // Helper para obter o ID do usuário logado
    private int GetUsuarioId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        return claim != null ? int.Parse(claim.Value) : 0;
    }

    // ========== REGISTRO (CADASTRO) ==========
    
    /// <summary>
    /// GET: /Account/Registro
    /// Exibe o formulário de cadastro de novo usuário.
    /// </summary>
    [HttpGet]
    public IActionResult Registro()
    {
        return View();
    }

    /// <summary>
    /// POST: /Account/Registro
    /// Processa o cadastro de novo usuário.
    /// </summary>
    /// <param name="model">Dados preenchidos no formulário</param>
    [HttpPost]
    [ValidateAntiForgeryToken] // Protege contra ataques CSRF
    public async Task<IActionResult> Registro(RegistroViewModel model)
    {
        // ModelState.IsValid: Verifica se todas as validações passaram
        // Exemplo: campos obrigatórios, formato de email, senhas iguais, etc.
        if (ModelState.IsValid)
        {
            // 1. Verificar se já existe um usuário com este email
            // FirstOrDefaultAsync = busca o primeiro registro ou retorna null
            var usuarioExistente = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if (usuarioExistente != null)
            {
                // Se já existe, adiciona erro e retorna para a view
                ModelState.AddModelError("Email", "Este email já está cadastrado");
                return View(model);
            }

            // 2. Criar hash da senha usando BCrypt
            // BCrypt.Net.BCrypt.HashPassword() pega a senha em texto e gera um hash seguro
            // O hash é único e não pode ser revertido para a senha original
            // Exemplo: "123456" vira "$2a$11$N9qo8uL..."
            string senhaHash = BCrypt.Net.BCrypt.HashPassword(model.Senha);

            // 3. Criar novo objeto Usuario com os dados do formulário
            var novoUsuario = new Usuario
            {
                NomeCompleto = model.NomeCompleto,
                Email = model.Email,
                SenhaHash = senhaHash, // Armazena o hash, NUNCA a senha em texto
                DataCriacao = DateTime.UtcNow, // Data/hora atual em UTC
                Ativo = true // Usuário começa ativo
            };

            // 4. Adicionar à tabela Usuarios no banco
            _context.Usuarios.Add(novoUsuario);
            
            // 5. SaveChangesAsync(): Executa o INSERT no banco de dados
            // É assíncrono para não bloquear a aplicação
            await _context.SaveChangesAsync();

            // 6. Mensagem de sucesso via TempData
            // TempData persiste por apenas uma requisição (exibida após redirect)
            TempData["SuccessMessage"] = "Cadastro realizado com sucesso! Faça login.";
            
            // 7. Redireciona para a página de login
            return RedirectToAction(nameof(Login));
        }

        // Se ModelState não é válido, retorna à view com os erros
        return View(model);
    }

    // ========== LOGIN ==========
    
    /// <summary>
    /// GET: /Account/Login
    /// Exibe o formulário de login.
    /// </summary>
    /// <param name="returnUrl">URL para redirecionar após login bem-sucedido</param>
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        // Armazena returnUrl em ViewData para usar após o POST
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    /// <summary>
    /// POST: /Account/Login
    /// Processa a tentativa de login do usuário.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (ModelState.IsValid)
        {
            // 1. Buscar usuário pelo email no banco de dados
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            // 2. Verificar se o usuário existe
            if (usuario == null)
            {
                ModelState.AddModelError(string.Empty, "Email ou senha inválidos");
                return View(model);
            }

            // 3. Verificar se o usuário está ativo
            if (!usuario.Ativo)
            {
                ModelState.AddModelError(string.Empty, "Sua conta está inativa. Entre em contato com o suporte.");
                return View(model);
            }

            // 4. Verificar se a senha está correta usando BCrypt
            // BCrypt.Net.BCrypt.Verify() compara a senha digitada com o hash armazenado
            // Retorna true se a senha está correta, false caso contrário
            bool senhaCorreta = BCrypt.Net.BCrypt.Verify(model.Senha, usuario.SenhaHash);

            if (!senhaCorreta)
            {
                ModelState.AddModelError(string.Empty, "Email ou senha inválidos");
                return View(model);
            }

            // 5. Login bem-sucedido! Criar Claims do usuário
            // Claims são "afirmações" sobre o usuário (ID, nome, email, etc.)
            // Elas são armazenadas no cookie de autenticação
            var claims = new List<Claim>
            {
                // ClaimTypes.NameIdentifier: ID do usuário (usado internamente)
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                
                // ClaimTypes.Name: Nome para exibir na UI
                new Claim(ClaimTypes.Name, usuario.NomeCompleto),
                
                // ClaimTypes.Email: Email do usuário
                new Claim(ClaimTypes.Email, usuario.Email)
            };

            // 6. Criar identidade (ClaimsIdentity) com as claims
            // CookieAuthenticationDefaults.AuthenticationScheme: Define que usaremos cookies
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // 7. Configurar propriedades do cookie de autenticação
            var authProperties = new AuthenticationProperties
            {
                // IsPersistent: Se true, cookie persiste mesmo fechando o navegador
                // Se false, cookie expira ao fechar o navegador
                IsPersistent = model.LembrarMe,
                
                // ExpiresUtc: Quando o cookie expira (se IsPersistent = true)
                ExpiresUtc = model.LembrarMe 
                    ? DateTimeOffset.UtcNow.AddDays(30) // 30 dias
                    : DateTimeOffset.UtcNow.AddHours(2)  // 2 horas
            };

            // 8. SignInAsync: Cria o cookie de autenticação e autentica o usuário
            // Após isso, User.Identity.IsAuthenticated = true
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // 9. Redirecionar para a URL de retorno ou para a Home
            // Url.IsLocalUrl: Previne redirecionamento para sites externos (segurança)
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            // Redireciona para a dashboard
            return RedirectToAction("Index", "Home");
        }

        return View(model);
    }

    // ========== LOGOUT ==========
    
    /// <summary>
    /// POST: /Account/Logout
    /// Desloga o usuário do sistema.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        // SignOutAsync: Remove o cookie de autenticação
        // Após isso, User.Identity.IsAuthenticated = false
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        
        return RedirectToAction("Login", "Account");
    }

    // ========== ACCESS DENIED ==========
    
    /// <summary>
    /// GET: /Account/AccessDenied
    /// Página exibida quando usuário tenta acessar recurso sem permissão.
    /// </summary>
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    // ========== PERFIL DO USUÁRIO ==========

    /// <summary>
    /// GET: /Account/Perfil
    /// Exibe e permite editar o perfil do usuário logado.
    /// </summary>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Perfil()
    {
        var usuarioId = GetUsuarioId();
        var usuario = await _context.Usuarios.FindAsync(usuarioId);

        if (usuario == null)
        {
            return NotFound();
        }

        var model = new PerfilViewModel
        {
            Id = usuario.Id,
            NomeCompleto = usuario.NomeCompleto,
            Email = usuario.Email,
            DataCriacao = usuario.DataCriacao,
            Ativo = usuario.Ativo
        };

        return View(model);
    }

    /// <summary>
    /// POST: /Account/Perfil
    /// Processa a atualização do perfil do usuário.
    /// </summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Perfil(PerfilViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usuarioId = GetUsuarioId();
        var usuario = await _context.Usuarios.FindAsync(usuarioId);

        if (usuario == null)
        {
            return NotFound();
        }

        // Verificar se o email já está em uso por outro usuário
        var emailEmUso = await _context.Usuarios
            .AnyAsync(u => u.Email == model.Email && u.Id != usuarioId);

        if (emailEmUso)
        {
            ModelState.AddModelError("Email", "Este email já está em uso por outro usuário.");
            return View(model);
        }

        usuario.NomeCompleto = model.NomeCompleto;
        usuario.Email = model.Email;

        await _context.SaveChangesAsync();

        // Atualizar as claims do usuário
        await AtualizarClaimsUsuario(usuario);

        TempData["SuccessMessage"] = "Perfil atualizado com sucesso!";
        return RedirectToAction(nameof(Perfil));
    }

    /// <summary>
    /// Atualiza as claims do usuário após alteração de perfil.
    /// </summary>
    private async Task AtualizarClaimsUsuario(Usuario usuario)
    {
        // Fazer logout e login novamente para atualizar as claims
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.NomeCompleto),
            new Claim(ClaimTypes.Email, usuario.Email)
        };

        var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30) });
    }

    // ========== ALTERAÇÃO DE SENHA ==========

    /// <summary>
    /// GET: /Account/AlterarSenha
    /// Exibe formulário para alterar a senha.
    /// </summary>
    [Authorize]
    [HttpGet]
    public IActionResult AlterarSenha()
    {
        return View();
    }

    /// <summary>
    /// POST: /Account/AlterarSenha
    /// Processa a alteração de senha.
    /// </summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarSenha(AlterarSenhaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usuarioId = GetUsuarioId();
        var usuario = await _context.Usuarios.FindAsync(usuarioId);

        if (usuario == null)
        {
            return NotFound();
        }

        // Verificar se a senha atual está correta
        if (!BCrypt.Net.BCrypt.Verify(model.SenhaAtual, usuario.SenhaHash))
        {
            ModelState.AddModelError("SenhaAtual", "A senha atual está incorreta.");
            return View(model);
        }

        // Atualizar para a nova senha
        usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(model.NovaSenha);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Senha alterada com sucesso!";
        return RedirectToAction(nameof(Perfil));
    }

    // ========== CONFIGURAÇÕES DO USUÁRIO ==========

    /// <summary>
    /// GET: /Account/Configuracoes
    /// Exibe as configurações/preferências do usuário.
    /// </summary>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Configuracoes()
    {
        var usuarioId = GetUsuarioId();
        var preferencias = await _context.PreferenciasUsuarios
            .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

        var model = new PreferenciasViewModel();

        if (preferencias != null)
        {
            model.NotificacoesEmail = preferencias.NotificacoesEmail;
            model.NotificacoesMatriculas = preferencias.NotificacoesMatriculas;
            model.NotificacoesConclusoes = preferencias.NotificacoesConclusoes;
            model.RelatoriosSemanais = preferencias.RelatoriosSemanais;
            model.Tema = preferencias.Tema;
            model.Idioma = preferencias.Idioma;
            model.ItensPorPagina = preferencias.ItensPorPagina;
        }

        return View(model);
    }

    /// <summary>
    /// POST: /Account/Configuracoes
    /// Salva as configurações/preferências do usuário.
    /// </summary>
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Configuracoes(PreferenciasViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usuarioId = GetUsuarioId();
        var preferencias = await _context.PreferenciasUsuarios
            .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

        if (preferencias == null)
        {
            // Criar novas preferências
            preferencias = new PreferenciaUsuario
            {
                UsuarioId = usuarioId,
                DataCriacao = DateTime.UtcNow
            };
            _context.PreferenciasUsuarios.Add(preferencias);
        }

        preferencias.NotificacoesEmail = model.NotificacoesEmail;
        preferencias.NotificacoesMatriculas = model.NotificacoesMatriculas;
        preferencias.NotificacoesConclusoes = model.NotificacoesConclusoes;
        preferencias.RelatoriosSemanais = model.RelatoriosSemanais;
        preferencias.Tema = model.Tema;
        preferencias.Idioma = model.Idioma;
        preferencias.ItensPorPagina = model.ItensPorPagina;
        preferencias.UltimaAtualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Configurações salvas com sucesso!";
        return RedirectToAction(nameof(Configuracoes));
    }

    // ========== NOTIFICAÇÕES ==========

    /// <summary>
    /// GET: /Account/Notificacoes
    /// Exibe todas as notificações do usuário.
    /// </summary>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Notificacoes()
    {
        var usuarioId = GetUsuarioId();
        var notificacoes = await _notificacaoService.ObterNotificacoesDoUsuarioAsync(usuarioId);
        return View(notificacoes);
    }

    /// <summary>
    /// POST: /Account/MarcarNotificacaoLida
    /// Marca uma notificação como lida.
    /// </summary>
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> MarcarNotificacaoLida(int id)
    {
        await _notificacaoService.MarcarComoLidaAsync(id);
        return Json(new { success = true });
    }

    /// <summary>
    /// POST: /Account/MarcarTodasLidas
    /// Marca todas as notificações como lidas.
    /// </summary>
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> MarcarTodasLidas()
    {
        var usuarioId = GetUsuarioId();
        await _notificacaoService.MarcarTodasComoLidasAsync(usuarioId);
        TempData["SuccessMessage"] = "Todas as notificações foram marcadas como lidas.";
        return RedirectToAction(nameof(Notificacoes));
    }

    /// <summary>
    /// POST: /Account/ExcluirNotificacao
    /// Exclui uma notificação específica.
    /// </summary>
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> ExcluirNotificacao(int id)
    {
        await _notificacaoService.ExcluirAsync(id);
        return Json(new { success = true });
    }

    /// <summary>
    /// POST: /Account/LimparNotificacoes
    /// Exclui todas as notificações do usuário.
    /// </summary>
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> LimparNotificacoes()
    {
        var usuarioId = GetUsuarioId();
        await _notificacaoService.ExcluirTodasAsync(usuarioId);
        TempData["SuccessMessage"] = "Todas as notificações foram excluídas.";
        return RedirectToAction(nameof(Notificacoes));
    }

    /// <summary>
    /// GET: /Account/ContarNotificacoesNaoLidas
    /// Retorna o número de notificações não lidas (para badge).
    /// </summary>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> ContarNotificacoesNaoLidas()
    {
        var usuarioId = GetUsuarioId();
        var count = await _notificacaoService.ContarNaoLidasAsync(usuarioId);
        return Json(new { count });
    }
}
