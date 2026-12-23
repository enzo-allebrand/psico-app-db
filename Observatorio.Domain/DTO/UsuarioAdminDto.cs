namespace Observatorio.Domain.DTO;

// Linha da tela Usuários (administrador): sem senha.
public class UsuarioAdminDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Municipio { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
}
