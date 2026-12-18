namespace BibliotecaUniversitaria.Dominio;

public abstract class Membro : Usuario
{
    private readonly List<Emprestimo> _emprestimos = new();
    private readonly List<Multa> _multas = new();

    protected Membro(string matricula, string nome) : base(matricula, nome)
    {
        if (!MatriculaValida(Identificador))
        {
            throw new ArgumentException($"Matrícula inválida para {Tipo}: {FormatoMatricula}.");
        }
        Ativo = true;
    }

    public string Matricula => Identificador;

    // Só muda por Suspender e Reativar, chamados pela Biblioteca (UC09).
    public bool Ativo { get; private set; }

    public IReadOnlyList<Emprestimo> Emprestimos => _emprestimos;
    public IReadOnlyList<Multa> Multas => _multas;

    public abstract TipoMembro Tipo { get; }

    // Cada tipo tem o seu formato de matrícula.
    public abstract string FormatoMatricula { get; }
    protected abstract bool MatriculaValida(string matricula);

    // UC12 / RN12
    public bool CadastroValido => Ativo && MatriculaValida(Matricula);

    public int QuantidadeEmprestimosAtivos => _emprestimos.Count(e => e.EstaAtivo);

    public decimal TotalMultasPendentes => _multas.Where(m => !m.Paga).Sum(m => m.Valor);

    public override bool PodeExecutar(Operacao operacao) =>
        operacao is Operacao.ConsultarAcervo or Operacao.ConsultarSituacao or Operacao.Reservar;

    internal void Suspender() => Ativo = false;

    internal void Reativar() => Ativo = true;

    internal void AdicionarEmprestimo(Emprestimo emprestimo) => _emprestimos.Add(emprestimo);

    internal void AdicionarMulta(Multa multa) => _multas.Add(multa);

    // Usado pelos tipos concretos: prefixo + quantidade fixa de dígitos.
    protected static bool PrefixoComDigitos(string matricula, char prefixo, int digitos) =>
        matricula.Length == digitos + 1
        && matricula[0] == prefixo
        && matricula.Skip(1).All(char.IsAsciiDigit);
}
