namespace BibliotecaUniversitaria.Dominio;

public class Multa
{
    public Multa(int id, Emprestimo emprestimo, int diasAtraso, decimal valor)
    {
        if (diasAtraso <= 0 || valor <= 0)
        {
            throw new ArgumentException("Multa só existe com atraso e valor positivos.");
        }
        Id = id;
        Emprestimo = emprestimo;
        DiasAtraso = diasAtraso;
        Valor = valor;
    }

    public int Id { get; }
    public Emprestimo Emprestimo { get; }

    // RN09: o membro é sempre o do empréstimo.
    public Membro Membro => Emprestimo.Membro;

    public int DiasAtraso { get; }
    public decimal Valor { get; }
    public bool Paga { get; private set; }

    internal void Pagar()
    {
        if (Paga)
        {
            throw new InvalidOperationException($"A multa #{Id} já está paga.");
        }
        Paga = true;
    }

    public override string ToString() =>
        $"#{Id} {Membro.Nome} - {Emprestimo.Exemplar.Livro.Titulo} - {DiasAtraso} dia(s) - " +
        $"R$ {Valor:F2} - {(Paga ? "paga" : "pendente")}";
}
