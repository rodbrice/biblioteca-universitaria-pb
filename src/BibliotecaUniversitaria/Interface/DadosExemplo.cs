using BibliotecaUniversitaria.Dominio;
using BibliotecaUniversitaria.Servicos;

namespace BibliotecaUniversitaria.Interface;

// Ainda não há persistência (RNF04 fica para depois). Estes registros permitem
// testar todos os casos de uso logo ao abrir o programa.
public static class DadosExemplo
{
    public static void Carregar(Biblioteca biblioteca, DateOnly hoje)
    {
        var admin = new Bibliotecario("admin", "Carla Mendes");
        biblioteca.CadastrarBibliotecario(admin);

        biblioteca.CadastrarLivro(admin, "978-85-7608-267-5", "Código Limpo", "Robert C. Martin");
        biblioteca.AdicionarExemplar(admin, "9788576082675", "CL-001", EstadoConservacao.Bom);
        biblioteca.AdicionarExemplar(admin, "9788576082675", "CL-002", EstadoConservacao.Regular);

        biblioteca.CadastrarLivro(admin, "978-85-4302-497-4", "Engenharia de Software", "Ian Sommerville");
        biblioteca.AdicionarExemplar(admin, "9788543024974", "ES-001", EstadoConservacao.Bom);
        biblioteca.AdicionarExemplar(admin, "9788543024974", "ES-002", EstadoConservacao.Danificado);

        biblioteca.CadastrarLivro(admin, "978-85-7307-610-3", "Padrões de Projeto", "Erich Gamma e outros");
        biblioteca.AdicionarExemplar(admin, "9788573076103", "PP-001", EstadoConservacao.Bom);

        biblioteca.CadastrarLivro(admin, "978-85-7522-718-3", "Introdução à Programação com Python",
            "Nilo Ney Coutinho Menezes");

        biblioteca.CadastrarMembro(admin, TipoMembro.Aluno, "A20260001", "Ana Souza");
        biblioteca.CadastrarMembro(admin, TipoMembro.Aluno, "A20250417", "Bruno Lima");
        biblioteca.CadastrarMembro(admin, TipoMembro.Professor, "P10234", "Marcos Oliveira");
        biblioteca.CadastrarMembro(admin, TipoMembro.Funcionario, "F0042", "Júlia Santos");
        biblioteca.AtualizarMembro(admin, "F0042", "Júlia Santos", ativo: false);

        // Bruno fica no limite de 3, com um empréstimo já atrasado.
        biblioteca.RealizarEmprestimo(admin, "A20250417", "PP-001", hoje.AddDays(-20));
        biblioteca.RealizarEmprestimo(admin, "A20250417", "CL-001", hoje.AddDays(-5));
        biblioteca.RealizarEmprestimo(admin, "A20250417", "ES-001", hoje.AddDays(-2));
    }
}
