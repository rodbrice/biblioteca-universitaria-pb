namespace BibliotecaUniversitaria.Dominio;

// RN07: a reserva aponta para o livro, nunca para um exemplar.
public class Reserva
{
    public Reserva(int id, Livro livro, Membro membro, DateOnly data)
    {
        Id = id;
        Livro = livro;
        Membro = membro;
        Data = data;
        Situacao = SituacaoReserva.Ativa;
    }

    public int Id { get; }
    public Livro Livro { get; }
    public Membro Membro { get; }
    public DateOnly Data { get; }
    public SituacaoReserva Situacao { get; private set; }

    public bool EstaAtiva => Situacao == SituacaoReserva.Ativa;

    internal void Cancelar()
    {
        if (!EstaAtiva)
        {
            throw new InvalidOperationException($"A reserva #{Id} não está ativa.");
        }
        Situacao = SituacaoReserva.Cancelada;
    }

    // Quando o próprio membro pega um exemplar do livro reservado.
    internal void MarcarAtendida() => Situacao = SituacaoReserva.Atendida;

    public override string ToString() =>
        $"#{Id} {Livro.Titulo} - {Membro.Nome} ({Membro.Matricula}) - {Data:dd/MM/yyyy} - {Situacao}";
}
