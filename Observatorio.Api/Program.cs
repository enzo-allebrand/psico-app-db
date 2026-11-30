namespace Observatorio.Api;

public class Program
{
    public static void Main(string[] args)
    {
        CreateHostBuilder(args).Build().Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.ConfigureKestrel(options =>
                {
                    // Não expor o header "Server: Kestrel" (reduz fingerprinting).
                    options.AddServerHeader = false;
                    // Upload de PDF do acervo (até 100 MB).
                    options.Limits.MaxRequestBodySize = Startup.TamanhoMaximoUploadBytes;
                });
                webBuilder.UseStartup<Startup>();
            });
}
