namespace BibliotecaUniversitaria.Excecoes;

public class EntidadeNaoEncontradaException : Exception
{
    public EntidadeNaoEncontradaException(string entidade, string chave)
        : base($"Não encontrado: {entidade} {chave}.")
    {
        Entidade = entidade;
        Chave = chave;
    }

    public string Entidade { get; }
    public string Chave { get; }
}
