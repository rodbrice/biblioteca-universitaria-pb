namespace BibliotecaUniversitaria.Dominio;

public class Emprestimo
{
    public Emprestimo(int id, Exemplar exemplar, Membro membro, DateOnly dataRetirada, DateOnly prazoDevolucao)
    {
        if (prazoDevolucao < dataRetirada)
        {
            throw new ArgumentException("O prazo não pode ser anterior à retirada.");
        }
        Id = id;
        Exemplar = exemplar;
        Membro = membro;
        DataRetirada = dataRetirada;
        PrazoDevolucao = prazoDevolucao;
    }

    public int Id { get; }
    public Exemplar Exemplar { get; }
    public Membro Membro { get; }
    public DateOnly DataRetirada { get; }
    public DateOnly PrazoDevolucao { get; }
    public DateOnly? DataDevolucao { get; private set; }
    public Multa? Multa { get; private set; }

    public bool EstaAtivo => DataDevolucao == null;

    // RN02: só os dias corridos depois do prazo. Devolver no último dia não gera atraso (S02).
    public int DiasAtraso(DateOnly data) => Math.Max(0, data.DayNumber - PrazoDevolucao.DayNumber);

    // RN08
    internal void Encerrar(DateOnly dataDevolucao)
    {
        if (!EstaAtivo)
        {
            throw new InvalidOperationException("O empréstimo já foi encerrado.");
        }
        if (dataDevolucao < DataRetirada)
        {
            throw new ArgumentException("A devolução não pode ser antes da retirada.");
        }
        DataDevolucao = dataDevolucao;
    }

    internal void VincularMulta(Multa multa) => Multa = multa;

    public override string ToString()
    {
        string situacao = EstaAtivo
            ? $"devolver até {PrazoDevolucao:dd/MM/yyyy}"
            : $"devolvido em {DataDevolucao:dd/MM/yyyy}";
        return $"#{Id} {Exemplar.Livro.Titulo} [{Exemplar.CodigoPatrimonio}] - {Membro.Nome} - " +
               $"retirado em {DataRetirada:dd/MM/yyyy}, {situacao}";
    }
}
