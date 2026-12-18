using BibliotecaUniversitaria.Dominio;
using BibliotecaUniversitaria.Excecoes;
using BibliotecaUniversitaria.Servicos;

namespace BibliotecaUniversitaria.Interface;

// Só conversa com o usuário. As regras ficam na Biblioteca e no domínio.
public class MenuConsole
{
    private readonly Biblioteca _biblioteca;
    private Usuario? _usuario;

    public MenuConsole(Biblioteca biblioteca)
    {
        _biblioteca = biblioteca;
    }

    private static DateOnly Hoje => DateOnly.FromDateTime(DateTime.Today);

    private Usuario Usuario => _usuario ?? throw new InvalidOperationException("Nenhum usuário identificado.");

    public void Executar()
    {
        Console.WriteLine("Biblioteca Universitária");
        while (true)
        {
            Console.WriteLine();
            string identificador = Leitura.Texto("Matrícula ou login (Enter para sair): ");
            if (identificador.Length == 0)
            {
                Console.WriteLine("Programa encerrado.");
                return;
            }

            try
            {
                _usuario = _biblioteca.Autenticar(identificador);
            }
            catch (EntidadeNaoEncontradaException ex)
            {
                Console.WriteLine(ex.Message);
                continue;
            }

            Console.WriteLine($"Olá, {_usuario}.");
            if (_usuario is Bibliotecario)
            {
                MenuBibliotecario();
            }
            else
            {
                MenuMembro((Membro)_usuario);
            }
            _usuario = null;
        }
    }

    // Ponto central de tratamento: nenhuma falha de operação derruba o programa.
    private static void Tentar(Action acao)
    {
        try
        {
            acao();
        }
        catch (RegraNegocioException ex)
        {
            Console.WriteLine("Operação recusada:");
            foreach (string motivo in ex.Motivos)
            {
                Console.WriteLine($"- {motivo}");
            }
        }
        catch (AcessoNegadoException ex)
        {
            Console.WriteLine($"Acesso negado. {ex.Message}");
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Dado inválido: {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Não foi possível concluir: {ex.Message}");
        }
    }

    // Membro

    private void MenuMembro(Membro membro)
    {
        int opcao;
        do
        {
            Console.WriteLine();
            Console.WriteLine("1 - Consultar acervo");
            Console.WriteLine("2 - Verificar disponibilidade");
            Console.WriteLine("3 - Reservar livro");
            Console.WriteLine("4 - Minha situação");
            Console.WriteLine("0 - Sair");
            opcao = Leitura.Inteiro("Opção: ", 0, 4);
            Console.WriteLine();

            switch (opcao)
            {
                case 1:
                    Tentar(ConsultarAcervo);
                    break;
                case 2:
                    Tentar(VerificarDisponibilidade);
                    break;
                case 3:
                    Tentar(() => Reservar(membro));
                    break;
                case 4:
                    Tentar(() => MostrarSituacao(membro));
                    break;
            }
        } while (opcao != 0);
    }

    private void ConsultarAcervo()
    {
        string termo = Leitura.Texto("Título, autor ou ISBN (Enter para todos): ");
        IReadOnlyList<Livro> livros = _biblioteca.ConsultarAcervo(Usuario, termo);
        if (livros.Count == 0)
        {
            Console.WriteLine("Nenhum livro encontrado.");
            return;
        }
        foreach (Livro livro in livros)
        {
            Console.WriteLine($"{livro} | disponíveis: {livro.QuantidadeDisponivel()} de {livro.Exemplares.Count}");
        }
    }

    private void VerificarDisponibilidade()
    {
        Livro livro = _biblioteca.BuscarLivro(Leitura.TextoObrigatorio("ISBN: "));
        Console.WriteLine(livro);
        Console.WriteLine($"Disponíveis: {livro.QuantidadeDisponivel()} de {livro.Exemplares.Count}");
        foreach (Exemplar exemplar in livro.Exemplares)
        {
            Console.WriteLine($"  {exemplar}");
        }
    }

    private void Reservar(Membro membro)
    {
        string isbn = Leitura.TextoObrigatorio("ISBN do livro: ");
        Reserva reserva = _biblioteca.Reservar(membro, isbn, Hoje);
        Console.WriteLine($"Reserva registrada: {reserva}");
        Console.WriteLine("Ela vale para o livro, não para um exemplar específico.");
    }

    private void MostrarSituacao(Membro membro)
    {
        Console.WriteLine($"{membro.Nome} - {membro.Perfil} - matrícula {membro.Matricula}");
        Console.WriteLine($"Cadastro: {(membro.CadastroValido ? "válido" : "inválido")}");
        Console.WriteLine($"Empréstimos ativos: {membro.QuantidadeEmprestimosAtivos} de {_biblioteca.Politica.LimiteEmprestimos}");
        foreach (Emprestimo emprestimo in membro.Emprestimos.Where(e => e.EstaAtivo))
        {
            int atraso = emprestimo.DiasAtraso(Hoje);
            string aviso = atraso > 0 ? $" (ATRASADO {atraso} dia(s))" : "";
            Console.WriteLine($"  {emprestimo}{aviso}");
        }
        Console.WriteLine($"Multas pendentes: R$ {membro.TotalMultasPendentes:F2}");
        foreach (Multa multa in membro.Multas)
        {
            Console.WriteLine($"  {multa}");
        }
        IReadOnlyList<Reserva> reservas = _biblioteca.ReservasDoMembro(Usuario, membro);
        Console.WriteLine($"Reservas: {reservas.Count}");
        foreach (Reserva reserva in reservas)
        {
            Console.WriteLine($"  {reserva}");
        }
    }

    // Bibliotecário

    private void MenuBibliotecario()
    {
        int opcao;
        do
        {
            Console.WriteLine();
            Console.WriteLine("1 - Consultar acervo");
            Console.WriteLine("2 - Realizar empréstimo");
            Console.WriteLine("3 - Realizar devolução");
            Console.WriteLine("4 - Empréstimos ativos");
            Console.WriteLine("5 - Livros e exemplares");
            Console.WriteLine("6 - Membros");
            Console.WriteLine("7 - Reservas");
            Console.WriteLine("8 - Multas");
            Console.WriteLine("0 - Sair");
            opcao = Leitura.Inteiro("Opção: ", 0, 8);
            Console.WriteLine();

            switch (opcao)
            {
                case 1:
                    Tentar(ConsultarAcervo);
                    break;
                case 2:
                    Tentar(RealizarEmprestimo);
                    break;
                case 3:
                    Tentar(RealizarDevolucao);
                    break;
                case 4:
                    Tentar(ListarEmprestimosAtivos);
                    break;
                case 5:
                    MenuAcervo();
                    break;
                case 6:
                    MenuMembros();
                    break;
                case 7:
                    MenuReservas();
                    break;
                case 8:
                    MenuMultas();
                    break;
            }
        } while (opcao != 0);
    }

    private void RealizarEmprestimo()
    {
        string matricula = Leitura.TextoObrigatorio("Matrícula do membro: ");
        string codigo = Leitura.TextoObrigatorio("Código de patrimônio: ");
        DateOnly retirada = Leitura.Data("Data da retirada", Hoje);

        Emprestimo emprestimo = _biblioteca.RealizarEmprestimo(Usuario, matricula, codigo, retirada);
        Console.WriteLine("Empréstimo registrado.");
        Console.WriteLine($"{emprestimo.Exemplar.Livro.Titulo} para {emprestimo.Membro.Nome}");
        Console.WriteLine($"Devolver até: {emprestimo.PrazoDevolucao:dd/MM/yyyy}");
    }

    private void RealizarDevolucao()
    {
        Exemplar exemplar = _biblioteca.BuscarExemplar(Leitura.TextoObrigatorio("Código de patrimônio: "));
        if (exemplar.EmprestimoAtivo == null)
        {
            Console.WriteLine($"O exemplar {exemplar.CodigoPatrimonio} não tem empréstimo ativo.");
            return;
        }
        Console.WriteLine($"Empréstimo: {exemplar.EmprestimoAtivo}");

        // UC05, A2: data anterior à retirada é recusada e pedida de novo.
        DateOnly retirada = exemplar.EmprestimoAtivo.DataRetirada;
        DateOnly data = Leitura.Data("Data da devolução", Hoje);
        while (data < retirada)
        {
            Console.WriteLine($"A devolução não pode ser antes da retirada ({retirada:dd/MM/yyyy}).");
            data = Leitura.Data("Data da devolução", Hoje);
        }
        Console.WriteLine("Estado de conservação na devolução:");
        EstadoConservacao estado = Leitura.Opcao<EstadoConservacao>("Estado: ");

        Emprestimo emprestimo = _biblioteca.RealizarDevolucao(Usuario, exemplar.CodigoPatrimonio, data, estado);
        Console.WriteLine();
        Console.WriteLine($"Devolução registrada em {emprestimo.DataDevolucao:dd/MM/yyyy} (prazo {emprestimo.PrazoDevolucao:dd/MM/yyyy}).");
        if (emprestimo.Multa != null)
        {
            Console.WriteLine($"Atraso de {emprestimo.Multa.DiasAtraso} dia(s). Multa de R$ {emprestimo.Multa.Valor:F2} para {emprestimo.Membro.Nome}.");
        }
        else
        {
            Console.WriteLine("Dentro do prazo. Sem multa.");
        }
        if (estado == EstadoConservacao.Danificado)
        {
            Console.WriteLine("O exemplar ficou indisponível até ser regularizado.");
        }

        Reserva? proxima = _biblioteca.ProximaReserva(exemplar.Livro);
        if (proxima != null)
        {
            Console.WriteLine($"Atenção: o livro tem reserva de {proxima.Membro.Nome} desde {proxima.Data:dd/MM/yyyy}.");
        }
    }

    private void ListarEmprestimosAtivos()
    {
        IReadOnlyList<Emprestimo> ativos = _biblioteca.ListarEmprestimos(Usuario, apenasAtivos: true);
        if (ativos.Count == 0)
        {
            Console.WriteLine("Nenhum empréstimo ativo.");
            return;
        }
        foreach (Emprestimo emprestimo in ativos)
        {
            int atraso = emprestimo.DiasAtraso(Hoje);
            Console.WriteLine(atraso > 0 ? $"{emprestimo} (ATRASADO {atraso} dia(s))" : emprestimo.ToString());
        }
    }

    private void MenuAcervo()
    {
        Console.WriteLine("1 - Cadastrar livro");
        Console.WriteLine("2 - Atualizar livro");
        Console.WriteLine("3 - Remover livro");
        Console.WriteLine("4 - Adicionar exemplar");
        Console.WriteLine("5 - Remover exemplar");
        Console.WriteLine("6 - Regularizar exemplar");
        Console.WriteLine("0 - Voltar");
        int opcao = Leitura.Inteiro("Opção: ", 0, 6);
        Console.WriteLine();

        switch (opcao)
        {
            case 1:
                Tentar(() =>
                {
                    string isbn = Livro.NormalizarIsbn(Leitura.TextoObrigatorio("ISBN: "));
                    string titulo = Leitura.TextoObrigatorio("Título: ");
                    string autor = Leitura.TextoObrigatorio("Autor: ");
                    Livro livro = _biblioteca.CadastrarLivro(Usuario, isbn, titulo, autor);
                    Console.WriteLine($"Livro cadastrado: {livro}");
                });
                break;
            case 2:
                Tentar(() =>
                {
                    Livro livro = _biblioteca.BuscarLivro(Leitura.TextoObrigatorio("ISBN: "));
                    Console.WriteLine($"Atual: {livro}");
                    string titulo = Leitura.Texto($"Título (Enter mantém \"{livro.Titulo}\"): ");
                    string autor = Leitura.Texto($"Autor (Enter mantém \"{livro.Autor}\"): ");
                    _biblioteca.AtualizarLivro(Usuario, livro.Isbn,
                        titulo.Length > 0 ? titulo : livro.Titulo,
                        autor.Length > 0 ? autor : livro.Autor);
                    Console.WriteLine($"Livro atualizado: {livro}");
                });
                break;
            case 3:
                Tentar(() =>
                {
                    Livro livro = _biblioteca.BuscarLivro(Leitura.TextoObrigatorio("ISBN: "));
                    if (Leitura.SimNao($"Remover \"{livro.Titulo}\" e seus {livro.Exemplares.Count} exemplar(es)? (s/n): "))
                    {
                        _biblioteca.RemoverLivro(Usuario, livro.Isbn);
                        Console.WriteLine("Livro removido.");
                    }
                });
                break;
            case 4:
                Tentar(() =>
                {
                    string isbn = Leitura.TextoObrigatorio("ISBN do livro: ");
                    string codigo = Leitura.TextoObrigatorio("Código de patrimônio: ");
                    EstadoConservacao estado = Leitura.Opcao<EstadoConservacao>("Estado: ");
                    Exemplar exemplar = _biblioteca.AdicionarExemplar(Usuario, isbn, codigo, estado);
                    Console.WriteLine($"Exemplar adicionado a \"{exemplar.Livro.Titulo}\": {exemplar}");
                });
                break;
            case 5:
                Tentar(() =>
                {
                    string codigo = Leitura.TextoObrigatorio("Código de patrimônio: ");
                    _biblioteca.RemoverExemplar(Usuario, codigo);
                    Console.WriteLine("Exemplar removido.");
                });
                break;
            case 6:
                Tentar(() =>
                {
                    Exemplar exemplar = _biblioteca.BuscarExemplar(Leitura.TextoObrigatorio("Código de patrimônio: "));
                    Console.WriteLine($"Atual: {exemplar}");
                    EstadoConservacao estado = Leitura.Opcao<EstadoConservacao>("Novo estado: ");
                    _biblioteca.RegularizarExemplar(Usuario, exemplar.CodigoPatrimonio, estado);
                    Console.WriteLine($"Exemplar atualizado: {exemplar}");
                });
                break;
        }
    }

    private void MenuMembros()
    {
        Console.WriteLine("1 - Listar membros");
        Console.WriteLine("2 - Cadastrar membro");
        Console.WriteLine("3 - Atualizar membro");
        Console.WriteLine("4 - Remover membro");
        Console.WriteLine("5 - Situação de um membro");
        Console.WriteLine("0 - Voltar");
        int opcao = Leitura.Inteiro("Opção: ", 0, 5);
        Console.WriteLine();

        switch (opcao)
        {
            case 1:
                Tentar(() =>
                {
                    foreach (Membro membro in _biblioteca.ListarMembros(Usuario))
                    {
                        string cadastro = membro.CadastroValido ? "válido" : "inválido";
                        Console.WriteLine($"{membro.Matricula,-10} {membro.Nome,-20} {membro.Perfil,-12} cadastro {cadastro}, " +
                                          $"{membro.QuantidadeEmprestimosAtivos} empréstimo(s) ativo(s)");
                    }
                });
                break;
            case 2:
                Tentar(() =>
                {
                    Console.WriteLine("Tipo de membro:");
                    TipoMembro tipo = Leitura.Opcao<TipoMembro>("Tipo: ");
                    string matricula = Leitura.TextoObrigatorio("Matrícula: ");
                    string nome = Leitura.TextoObrigatorio("Nome: ");
                    Membro membro = _biblioteca.CadastrarMembro(Usuario, tipo, matricula, nome);
                    Console.WriteLine($"Membro cadastrado: {membro} - {membro.Matricula}");
                });
                break;
            case 3:
                Tentar(() =>
                {
                    Membro membro = _biblioteca.BuscarMembro(Leitura.TextoObrigatorio("Matrícula: "));
                    string nome = Leitura.Texto($"Nome (Enter mantém \"{membro.Nome}\"): ");
                    bool ativo = Leitura.SimNao("Cadastro ativo? (s/n): ");
                    _biblioteca.AtualizarMembro(Usuario, membro.Matricula, nome.Length > 0 ? nome : membro.Nome, ativo);
                    Console.WriteLine($"Membro atualizado: {membro}, cadastro {(membro.CadastroValido ? "válido" : "inválido")}");
                });
                break;
            case 4:
                Tentar(() =>
                {
                    Membro membro = _biblioteca.BuscarMembro(Leitura.TextoObrigatorio("Matrícula: "));
                    if (Leitura.SimNao($"Remover {membro.Nome}? (s/n): "))
                    {
                        _biblioteca.RemoverMembro(Usuario, membro.Matricula);
                        Console.WriteLine("Membro removido.");
                    }
                });
                break;
            case 5:
                Tentar(() => MostrarSituacao(_biblioteca.BuscarMembro(Leitura.TextoObrigatorio("Matrícula: "))));
                break;
        }
    }

    private void MenuReservas()
    {
        Console.WriteLine("1 - Reservas ativas");
        Console.WriteLine("2 - Todas as reservas");
        Console.WriteLine("3 - Cancelar reserva");
        Console.WriteLine("0 - Voltar");
        int opcao = Leitura.Inteiro("Opção: ", 0, 3);
        Console.WriteLine();

        if (opcao is 1 or 2)
        {
            Tentar(() =>
            {
                IReadOnlyList<Reserva> reservas = _biblioteca.ListarReservas(Usuario, apenasAtivas: opcao == 1);
                if (reservas.Count == 0)
                {
                    Console.WriteLine("Nenhuma reserva.");
                }
                foreach (Reserva reserva in reservas)
                {
                    Console.WriteLine(reserva);
                }
            });
        }
        else if (opcao == 3)
        {
            Tentar(() =>
            {
                int id = Leitura.Inteiro("Número da reserva: ", 1, int.MaxValue);
                _biblioteca.CancelarReserva(Usuario, id);
                Console.WriteLine("Reserva cancelada.");
            });
        }
    }

    private void MenuMultas()
    {
        Console.WriteLine("1 - Multas pendentes");
        Console.WriteLine("2 - Todas as multas");
        Console.WriteLine("3 - Registrar pagamento");
        Console.WriteLine("0 - Voltar");
        int opcao = Leitura.Inteiro("Opção: ", 0, 3);
        Console.WriteLine();

        if (opcao is 1 or 2)
        {
            Tentar(() =>
            {
                IReadOnlyList<Multa> multas = _biblioteca.ListarMultas(Usuario, apenasPendentes: opcao == 1);
                if (multas.Count == 0)
                {
                    Console.WriteLine("Nenhuma multa.");
                }
                foreach (Multa multa in multas)
                {
                    Console.WriteLine(multa);
                }
                Console.WriteLine($"Total: R$ {multas.Sum(m => m.Valor):F2}");
            });
        }
        else if (opcao == 3)
        {
            Tentar(() =>
            {
                int id = Leitura.Inteiro("Número da multa: ", 1, int.MaxValue);
                _biblioteca.PagarMulta(Usuario, id);
                Console.WriteLine("Pagamento registrado.");
            });
        }
    }
}
