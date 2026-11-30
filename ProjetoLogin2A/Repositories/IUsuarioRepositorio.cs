using ProjetoLogin2A.Models;

namespace ProjetoLogin2A.Repositories
{
    public interface IUsuarioRepositorio
    {
        Task<bool> Cadastrar(UsuarioModel usuario, string Senha);

        Task<UsuarioModel?> BuscarEmail(string email);
    }
}