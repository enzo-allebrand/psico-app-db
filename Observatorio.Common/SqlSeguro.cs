namespace Observatorio.Common;

// Regras de SQL seguro do projeto (Dapper com SQL escrito à mão). Toda query segue:
//  1. Valor vindo de fora (usuário, query string, corpo) entra SEMPRE como parâmetro Dapper (@Nome).
//     Nunca interpolar ($"...") nem concatenar (+) valor no texto do SQL. O teste
//     SqlInjectionGuardTests varre os repositórios e falha se encontrar SQL montado assim.
//  2. Identificador dinâmico (coluna de ORDER BY, nome de tabela) não pode ser parâmetro: só entra se
//     vier de uma lista fixa no código (Identificador).
//  3. Texto usado em LIKE/ILIKE passa por EscaparLike e o SQL declara ESCAPE '\' — assim % e _ digitados
//     pelo usuário são literais, não curingas.
//  4. LIMIT/quantidade vinda de fora passa por Limitar (evita consulta gigante).
public static class SqlSeguro
{
    public const char CaractereEscape = '\\';

    // Escapa os curingas do LIKE. Usar com: coluna ILIKE '%' || @Filtro || '%' ESCAPE '\'
    public static string? EscaparLike(string? texto)
    {
        if (string.IsNullOrEmpty(texto))
        {
            return texto;
        }

        return texto
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
    }

    public static int Limitar(int valor, int minimo, int maximo)
        => Math.Clamp(valor, minimo, maximo);

    // Valida identificador dinâmico contra a lista permitida (comparação exata, sem diferenciar
    // maiúsculas). Devolve o valor da lista (nunca o texto recebido) ou o padrão.
    public static string Identificador(string? valor, IReadOnlyCollection<string> permitidos, string padrao)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            return padrao;
        }

        return permitidos.FirstOrDefault(x => string.Equals(x, valor.Trim(), StringComparison.OrdinalIgnoreCase)) ?? padrao;
    }
}
