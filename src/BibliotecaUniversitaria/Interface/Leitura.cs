using System.Globalization;

namespace BibliotecaUniversitaria.Interface;

// Funções de leitura do TP1: repetem a pergunta até a resposta ser válida (RNF07).
public static class Leitura
{
    public static string Texto(string mensagem)
    {
        Console.Write(mensagem);
        string? linha = Console.ReadLine();
        if (linha == null)
        {
            // Ctrl+Z ou fim do arquivo: o Program encerra sem erro.
            throw new EndOfStreamException();
        }
        return linha.Trim();
    }

    public static string TextoObrigatorio(string mensagem)
    {
        while (true)
        {
            string texto = Texto(mensagem);
            if (texto.Length > 0)
            {
                return texto;
            }
            Console.WriteLine("Campo obrigatório.");
        }
    }

    public static int Inteiro(string mensagem, int minimo, int maximo)
    {
        while (true)
        {
            if (int.TryParse(Texto(mensagem), out int valor) && valor >= minimo && valor <= maximo)
            {
                return valor;
            }
            Console.WriteLine($"Digite um número inteiro de {minimo} a {maximo}.");
        }
    }

    public static bool SimNao(string mensagem)
    {
        while (true)
        {
            string resposta = Texto(mensagem).ToLower();
            if (resposta == "s")
            {
                return true;
            }
            if (resposta == "n")
            {
                return false;
            }
            Console.WriteLine("Responda com s ou n.");
        }
    }

    // Enter vazio devolve a data padrão (normalmente hoje).
    public static DateOnly Data(string mensagem, DateOnly padrao)
    {
        while (true)
        {
            string texto = Texto($"{mensagem} (dd/mm/aaaa, Enter = {padrao:dd/MM/yyyy}): ");
            if (texto.Length == 0)
            {
                return padrao;
            }
            bool valida = DateOnly.TryParseExact(texto, "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly data);
            if (valida && data.Year >= 2000 && data.Year <= 2100)
            {
                return data;
            }
            Console.WriteLine("Data inválida. Use dd/mm/aaaa, com ano de 2000 a 2100.");
        }
    }

    // Mostra os valores do enum numerados a partir de 1.
    public static T Opcao<T>(string mensagem) where T : struct, Enum
    {
        T[] valores = Enum.GetValues<T>();
        for (int i = 0; i < valores.Length; i++)
        {
            Console.WriteLine($"  {i + 1} - {valores[i]}");
        }
        return valores[Inteiro(mensagem, 1, valores.Length) - 1];
    }
}
