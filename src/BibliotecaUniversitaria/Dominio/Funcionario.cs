namespace BibliotecaUniversitaria.Dominio;

public class Funcionario : Membro
{
    public Funcionario(string matricula, string nome) : base(matricula, nome)
    {
    }

    public override TipoMembro Tipo => TipoMembro.Funcionario;

    public override string Perfil => "Funcionário";

    public override string FormatoMatricula => "F + 4 dígitos (ex.: F0042)";

    protected override bool MatriculaValida(string matricula) => PrefixoComDigitos(matricula, 'F', 4);
}
