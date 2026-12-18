namespace BibliotecaUniversitaria.Regras;

// RNF10: prazo, limite e valor da multa ficam só aqui.
public class PoliticaBiblioteca
{
    public PoliticaBiblioteca(int prazoDias = 14, int limiteEmprestimos = 3, decimal multaPorDia = 2.00m)
    {
        if (prazoDias <= 0 || limiteEmprestimos <= 0 || multaPorDia <= 0)
        {
            throw new ArgumentException("Prazo, limite e multa devem ser positivos.");
        }
        PrazoDias = prazoDias;
        LimiteEmprestimos = limiteEmprestimos;
        MultaPorDia = multaPorDia;
    }

    public int PrazoDias { get; }          // RN01
    public int LimiteEmprestimos { get; }  // RN03
    public decimal MultaPorDia { get; }    // S01

    public DateOnly CalcularPrazo(DateOnly retirada) => retirada.AddDays(PrazoDias);

    // RN02
    public decimal CalcularMulta(int diasAtraso) => diasAtraso > 0 ? diasAtraso * MultaPorDia : 0m;
}
