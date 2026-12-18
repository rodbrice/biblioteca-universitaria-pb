namespace BibliotecaUniversitaria.Dominio;

public abstract class Usuario
{
    protected Usuario(string identificador, string nome)
    {
        if (string.IsNullOrWhiteSpace(identificador))
        {
            throw new ArgumentException("O identificador é obrigatório.");
        }
        Identificador = identificador.Trim().ToUpperInvariant();
        Renomear(nome);
    }

    // Matrícula no caso do membro, login no caso do bibliotecário.
    public string Identificador { get; }

    public string Nome { get; private set; } = "";

    public abstract string Perfil { get; }

    // Cada perfil decide o que pode fazer. A Biblioteca só pergunta.
    public abstract bool PodeExecutar(Operacao operacao);

    internal void Renomear(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome é obrigatório.");
        }
        Nome = nome.Trim();
    }

    public override string ToString() => $"{Nome} ({Perfil})";
}
