using BibliotecaUniversitaria.Dominio;

namespace BibliotecaUniversitaria.Excecoes;

// RN11 / RF20
public class AcessoNegadoException : Exception
{
    public AcessoNegadoException(Usuario usuario, Operacao operacao)
        : base($"{usuario.Perfil} não tem permissão para: {operacao}.")
    {
        Operacao = operacao;
    }

    public Operacao Operacao { get; }
}
