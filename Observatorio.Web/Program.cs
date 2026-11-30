// Observatorio.Web: só entrega as páginas (Razor Pages vazias) e o JS. Dados, autenticação e autorização
// ficam no Observatorio.Api (URL em "ApiBaseUrl", repassada ao front em window.APP_CONFIG no _JavaScripts).
var builder = WebApplication.CreateBuilder(args);

var razorPages = builder.Services.AddRazorPages();
if (builder.Environment.IsDevelopment())
{
    razorPages.AddRazorRuntimeCompilation();
}

builder.Services.AddHealthChecks();

// Content-Security-Policy: só scripts deste site e o bundle do Bootstrap no jsDelivr (caminho exato: liberar o domínio
// inteiro permitiria carregar qualquer pacote npm). Nenhum script inline, nenhum eval. Reduz o impacto de um XSS: texto
// malicioso injetado não executa e não consegue enviar o token para outro domínio.
// connect-src: a própria origem + a API (ApiBaseUrl). object-src/frame-src com blob: para o PDF aberto pelo front.
var origemApi = OrigemDe(builder.Configuration["ApiBaseUrl"]);
const string bootstrapCdn = "https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/";
const string iconesCdn = "https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/";
var csp = string.Join("; ",
    "default-src 'self'",
    $"script-src 'self' {bootstrapCdn}js/bootstrap.bundle.min.js",
    $"style-src 'self' 'unsafe-inline' {bootstrapCdn}css/ {iconesCdn} https://fonts.googleapis.com",
    $"font-src 'self' {iconesCdn} https://fonts.gstatic.com",
    "img-src 'self' data: blob:",
    $"connect-src 'self'{(origemApi is null ? "" : " " + origemApi)}",
    "object-src 'self' blob:",
    "frame-src 'self' blob:",
    "base-uri 'self'",
    "form-action 'self'",
    "frame-ancestors 'none'");

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Cabeçalhos de segurança em todas as respostas.
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["X-Content-Type-Options"] = "nosniff";
    headers["X-Frame-Options"] = "DENY";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    headers["Content-Security-Policy"] = csp;
    await next();
});

app.UseStaticFiles();
app.UseRouting();

app.MapHealthChecks("/health");
app.MapRazorPages();

app.Run();

// Origem (esquema://host:porta) de uma URL absoluta; null para URL relativa ou vazia.
static string? OrigemDe(string? url)
    => Uri.TryCreate(url, UriKind.Absolute, out var uri) ? uri.GetLeftPart(UriPartial.Authority) : null;

