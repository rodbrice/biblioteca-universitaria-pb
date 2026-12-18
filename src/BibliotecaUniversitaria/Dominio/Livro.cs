namespace BibliotecaUniversitaria.Dominio;

public class Livro
{
    private readonly List<Exemplar> _exemplares = new();
    private string _titulo = "";
    private string _autor = "";

    public Livro(string isbn, string titulo, string autor)
    {
        Isbn = NormalizarIsbn(isbn);
        Titulo = titulo;
        Autor = autor;
    }

    public string Isbn { get; }

    public string Titulo
    {
        get => _titulo;
        set => _titulo = Obrigatorio(value, "O título");
    }

    public string Autor
    {
        get => _autor;
        set => _autor = Obrigatorio(value, "O autor");
    }

    public IReadOnlyList<Exemplar> Exemplares => _exemplares;

    // Composição: o exemplar nasce dentro do livro e não existe sem ele.
    public Exemplar AdicionarExemplar(string codigoPatrimonio, EstadoConservacao estado)
    {
        var exemplar = new Exemplar(codigoPatrimonio, estado, this);
        _exemplares.Add(exemplar);
        return exemplar;
    }

    internal void RemoverExemplar(Exemplar exemplar) => _exemplares.Remove(exemplar);

    public int QuantidadeDisponivel() => _exemplares.Count(e => e.PodeSerEmprestado());

    // RN06
    public bool TemExemplarEmprestado() => _exemplares.Any(e => e.EstaEmprestado);

    public bool Corresponde(string termo) =>
        Titulo.Contains(termo, StringComparison.CurrentCultureIgnoreCase)
        || Autor.Contains(termo, StringComparison.CurrentCultureIgnoreCase)
        || Isbn.Contains(termo.Replace("-", ""), StringComparison.OrdinalIgnoreCase);

    // ISBN-10 ou ISBN-13. Hífens e espaços são ignorados; o último dígito do ISBN-10 pode ser X.
    public static string NormalizarIsbn(string isbn)
    {
        string limpo = (isbn ?? "").Replace("-", "").Replace(" ", "").ToUpperInvariant();
        bool isbn13 = limpo.Length == 13 && limpo.All(char.IsAsciiDigit);
        bool isbn10 = limpo.Length == 10
                      && limpo[..9].All(char.IsAsciiDigit)
                      && (char.IsAsciiDigit(limpo[9]) || limpo[9] == 'X');
        if (!isbn13 && !isbn10)
        {
            throw new ArgumentException("ISBN inválido: use 10 ou 13 dígitos.");
        }
        return limpo;
    }

    private static string Obrigatorio(string valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new ArgumentException($"{campo} é obrigatório.");
        }
        return valor.Trim();
    }

    public override string ToString() => $"{Titulo} - {Autor} (ISBN {Isbn})";
}
