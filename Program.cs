using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using PlataformaEAD.Data;
using PlataformaEAD.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configurar DbContext com PostgreSQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== REGISTRAR SERVIÇOS DA APLICAÇÃO =====
builder.Services.AddScoped<ILogService, LogService>();
builder.Services.AddScoped<ICertificadoService, CertificadoService>();
builder.Services.AddScoped<IRelatorioService, RelatorioService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<INotificacaoService, NotificacaoService>();

// ===== CONFIGURAR AUTENTICAÇÃO POR COOKIES =====
// AddAuthentication: Registra o serviço de autenticação
// CookieAuthenticationDefaults.AuthenticationScheme: Define cookies como método padrão
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // LoginPath: Para onde redirecionar quando usuário não está autenticado
        options.LoginPath = "/Account/Login";
        
        // LogoutPath: URL do logout
        options.LogoutPath = "/Account/Logout";
        
        // AccessDeniedPath: Para onde redirecionar quando usuário não tem permissão
        options.AccessDeniedPath = "/Account/AccessDenied";
        
        // ExpireTimeSpan: Tempo de vida do cookie (padrão: 14 dias)
        options.ExpireTimeSpan = TimeSpan.FromDays(30);
        
        // SlidingExpiration: Se true, renova o cookie automaticamente
        // quando o usuário está ativo (antes de expirar)
        options.SlidingExpiration = true;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// ===== MIDDLEWARE DE AUTENTICAÇÃO E AUTORIZAÇÃO =====
// A ORDEM é importante! Authentication ANTES de Authorization
// UseAuthentication: Lê o cookie e popula User.Identity
app.UseAuthentication();

// UseAuthorization: Verifica se o usuário tem permissão para acessar o recurso
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
