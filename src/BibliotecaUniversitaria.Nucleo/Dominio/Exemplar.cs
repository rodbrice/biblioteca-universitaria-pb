namespace BibliotecaUniversitaria.Dominio;

public class Exemplar
{
    // Só o Livro cria exemplares (composição).
    internal Exemplar(string codigoPatrimonio, EstadoConservacao estado, Livro livro)
    {
        if (string.IsNullOrWhiteSpace(codigoPatrimonio))
        {
            throw new ArgumentException("O código de patrimônio é obrigatório.");
        }
        CodigoPatrimonio = codigoPatrimonio.Trim().ToUpperInvariant();
        Estado = estado;
        Livro = livro;
    }

    public string CodigoPatrimonio { get; }
    public EstadoConservacao Estado { get; private set; }
    public Livro Livro { get; }

    // RN05: no máximo um empréstimo ativo por exemplar.
    public Emprestimo? EmprestimoAtivo { get; private set; }

    public bool EstaEmprestado => EmprestimoAtivo != null;

    // RN04 e RN10
    public bool PodeSerEmprestado() => !EstaEmprestado && Estado != EstadoConservacao.Danificado;

    internal void RegistrarEmprestimo(Emprestimo emprestimo)
    {
        if (EstaEmprestado)
        {
            throw new InvalidOperationException($"O exemplar {CodigoPatrimonio} já está emprestado.");
        }
        EmprestimoAtivo = emprestimo;
    }

    internal void RegistrarDevolucao(EstadoConservacao estadoNaDevolucao)
    {
        EmprestimoAtivo = null;
        Estado = estadoNaDevolucao;
    }

    // UC08: o bibliotecário altera o estado e, com isso, regulariza o exemplar.
    internal void Regularizar(EstadoConservacao novoEstado)
    {
        if (EstaEmprestado)
        {
            throw new InvalidOperationException("O exemplar está emprestado; o estado é registrado na devolução.");
        }
        Estado = novoEstado;
    }

    public string Situacao =>
        EstaEmprestado ? "emprestado"
        : Estado == EstadoConservacao.Danificado ? "danificado"
        : "disponível";

    public override string ToString() => $"{CodigoPatrimonio} [{Estado}, {Situacao}]";
}
