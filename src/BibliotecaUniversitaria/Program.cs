// Projeto de Bloco (PB) - TP2
// Aluno: Brice Roduit
//
// Sistema de Gestão de Biblioteca Universitária: implementação orientada a
// objetos a partir do diagrama de classes (docs/brice_roduit_PB_TP2.md).

using System.Globalization;
using System.Text;
using BibliotecaUniversitaria.Interface;
using BibliotecaUniversitaria.Regras;
using BibliotecaUniversitaria.Servicos;

CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var biblioteca = new Biblioteca(new PoliticaBiblioteca());
DadosExemplo.Carregar(biblioteca, DateOnly.FromDateTime(DateTime.Today));

try
{
    new MenuConsole(biblioteca).Executar();
}
catch (EndOfStreamException)
{
    Console.WriteLine();
    Console.WriteLine("Entrada encerrada.");
}
