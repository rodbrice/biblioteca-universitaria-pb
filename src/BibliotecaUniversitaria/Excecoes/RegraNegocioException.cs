namespace BibliotecaUniversitaria.Excecoes;

// S10: a recusa carrega todos os motivos de uma vez.
public class RegraNegocioException : Exception
{
    public RegraNegocioException(IEnumerable<string> motivos)
        : this(motivos.ToList())
    {
    }

    public RegraNegocioException(string motivo)
        : this(new List<string> { motivo })
    {
    }

    private RegraNegocioException(List<string> motivos)
        : base(string.Join("; ", motivos))
    {
        Motivos = motivos;
    }

    public IReadOnlyList<string> Motivos { get; }
}
