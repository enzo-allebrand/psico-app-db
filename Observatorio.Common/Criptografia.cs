using System.Security.Cryptography;
using System.Text;

namespace Observatorio.Common;

public static class Criptografia
{
    // Hash da coluna usuario.senha: MD5 em hexadecimal minúsculo, o mesmo formato da carga inicial
    // (02-carga-observatorio.sql). Mantido por compatibilidade com o schema/carga da Etapa 3.
    // Pendência de segurança: MD5 sem salt é fraco; trocar exige migrar as senhas da carga.
    public static string GerarMd5(string valor)
    {
        var bytes = MD5.HashData(Encoding.UTF8.GetBytes(valor));
        return Convert.ToHexStringLower(bytes);
    }

    // Comparação em tempo constante (não revela por tempo de resposta quantos caracteres conferem).
    public static bool ConferirMd5(string valorPlano, string? hashArmazenado)
    {
        if (string.IsNullOrEmpty(hashArmazenado))
        {
            return false;
        }

        var calculado = Encoding.ASCII.GetBytes(GerarMd5(valorPlano));
        var armazenado = Encoding.ASCII.GetBytes(hashArmazenado.Trim().ToLowerInvariant());
        return CryptographicOperations.FixedTimeEquals(calculado, armazenado);
    }
}
