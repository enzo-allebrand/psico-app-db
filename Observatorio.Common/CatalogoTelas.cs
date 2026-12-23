namespace Observatorio.Common;

// Telas do Observatorio.Web e os perfis (usuario.perfil) que podem abri-las. Tela fora do catálogo de
// restritas é liberada para qualquer usuário autenticado. Mesmas regras das policies da API:
// Curadoria -> curador; Gestão/Auditoria -> gestor ou curador; Usuários -> admin.
public static class CatalogoTelas
{
    private static readonly Dictionary<string, string[]> TelasRestritas = new(StringComparer.OrdinalIgnoreCase)
    {
        ["/curadoria"] = ["curador"],
        ["/gestao"] = ["gestor", "curador"],
        ["/auditoria"] = ["gestor", "curador"],
        ["/usuarios"] = ["admin"]
    };

    // Telas abertas sem login (não passam pelo controle de acesso).
    public static readonly string[] TelasAnonimas = ["/login", "/cadastro", "/acessonegado", "/error"];

    public static bool PodeAcessar(string perfil, string? url)
    {
        var tela = Normalizar(url);
        if (tela is null)
        {
            return false;
        }

        return !TelasRestritas.TryGetValue(tela, out var perfis)
               || perfis.Contains(perfil, StringComparer.OrdinalIgnoreCase);
    }

    // Minúsculas, sem query/fragmento/barra final e só o primeiro segmento ("/PublicacaoDetalhe/3" -> "/publicacaodetalhe").
    // URL absoluta (outro host) não é tela do portal: null.
    public static string? Normalizar(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return null;
        }

        // Decodifica antes de comparar: "/%43uradoria" é servido como "/Curadoria".
        string valor;
        try
        {
            valor = Uri.UnescapeDataString(url.Trim());
        }
        catch (UriFormatException)
        {
            return null;
        }
        if (valor.Contains("://", StringComparison.Ordinal) || valor.StartsWith("//", StringComparison.Ordinal))
        {
            return null;
        }

        var corte = valor.IndexOfAny(['?', '#']);
        if (corte >= 0)
        {
            valor = valor[..corte];
        }

        var segmentos = valor.Split('/', StringSplitOptions.RemoveEmptyEntries);
        return segmentos.Length == 0 ? "/" : "/" + segmentos[0].ToLowerInvariant();
    }
}
