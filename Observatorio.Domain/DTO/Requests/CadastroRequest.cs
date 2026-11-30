namespace Observatorio.Domain.DTO.Requests;

public class CadastroRequest
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public string ConfirmarSenha { get; set; } = string.Empty;
    public string Perfil { get; set; } = "estudante";
    public string Municipio { get; set; } = string.Empty;
}
