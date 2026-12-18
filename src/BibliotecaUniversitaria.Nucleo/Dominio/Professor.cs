namespace BibliotecaUniversitaria.Dominio;

public class Professor : Membro
{
    public Professor(string matricula, string nome) : base(matricula, nome)
    {
    }

    public override TipoMembro Tipo => TipoMembro.Professor;

    public override string Perfil => "Professor";

    public override string FormatoMatricula => "P + 5 dígitos (ex.: P10234)";

    protected override bool MatriculaValida(string matricula) => PrefixoComDigitos(matricula, 'P', 5);
}
