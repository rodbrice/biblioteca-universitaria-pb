namespace BibliotecaUniversitaria.Dominio;

public abstract class Usuario
{
    private string _nome = "";

    protected Usuario(string identificador, string nome)
    {
        if (string.IsNullOrWhiteSpace(identificador))
        {
            throw new ArgumentException("O identificador é obrigatório.");
        }
        Identificador = identificador.Trim().ToUpperInvariant();
        Nome = nome;
    }

    // Matrícula no caso do membro, login no caso do bibliotecário.
    public string Identificador { get; }

    public string Nome
    {
        get => _nome;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("O nome é obrigatório.");
            }
            _nome = value.Trim();
        }
    }

    public abstract string Perfil { get; }

    // Cada perfil decide o que pode fazer. A Biblioteca só pergunta.
    public abstract bool PodeExecutar(Operacao operacao);

    public override string ToString() => $"{Nome} ({Perfil})";
}
