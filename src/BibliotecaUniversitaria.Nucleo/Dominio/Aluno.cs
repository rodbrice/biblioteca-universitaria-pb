namespace BibliotecaUniversitaria.Dominio;

public class Aluno : Membro
{
    public Aluno(string matricula, string nome) : base(matricula, nome)
    {
    }

    public override TipoMembro Tipo => TipoMembro.Aluno;

    public override string Perfil => "Aluno";

    public override string FormatoMatricula => "A + ano de ingresso + 4 dígitos (ex.: A20260001)";

    protected override bool MatriculaValida(string matricula)
    {
        if (!PrefixoComDigitos(matricula, 'A', 8))
        {
            return false;
        }
        int ano = int.Parse(matricula.Substring(1, 4));
        return ano >= 2000 && ano <= 2100;
    }
}
