using BibliotecaUniversitaria.Dominio;
using BibliotecaUniversitaria.Excecoes;
using BibliotecaUniversitaria.Regras;

namespace BibliotecaUniversitaria.Servicos;

// Guarda os registros e executa os casos de uso. Toda operação começa
// conferindo a permissão de quem pede (RN11) por meio de Usuario.PodeExecutar.
public class Biblioteca
{
    private readonly Dictionary<string, Livro> _livros = new();          // chave: ISBN
    private readonly Dictionary<string, Exemplar> _exemplares = new();   // chave: código de patrimônio
    private readonly Dictionary<string, Usuario> _usuarios = new();      // chave: matrícula ou login
    private readonly List<Emprestimo> _emprestimos = new();
    private readonly List<Reserva> _reservas = new();
    private readonly List<Multa> _multas = new();

    private int _proximoEmprestimo = 1;
    private int _proximaReserva = 1;
    private int _proximaMulta = 1;

    public Biblioteca(PoliticaBiblioteca politica)
    {
        Politica = politica;
    }

    public PoliticaBiblioteca Politica { get; }

    // Acesso

    public void CadastrarBibliotecario(Bibliotecario bibliotecario)
    {
        if (_usuarios.ContainsKey(bibliotecario.Identificador))
        {
            throw new RegraNegocioException($"Já existe um usuário {bibliotecario.Identificador}.");
        }
        _usuarios.Add(bibliotecario.Identificador, bibliotecario);
    }

    public Usuario Autenticar(string identificador)
    {
        string chave = identificador.Trim().ToUpperInvariant();
        if (!_usuarios.TryGetValue(chave, out Usuario? usuario))
        {
            throw new EntidadeNaoEncontradaException("Usuário", chave);
        }
        return usuario;
    }

    private static void Exigir(Usuario usuario, Operacao operacao)
    {
        if (!usuario.PodeExecutar(operacao))
        {
            throw new AcessoNegadoException(usuario, operacao);
        }
    }

    // Buscas

    public Livro BuscarLivro(string isbn)
    {
        string chave = Livro.NormalizarIsbn(isbn);
        if (!_livros.TryGetValue(chave, out Livro? livro))
        {
            throw new EntidadeNaoEncontradaException("Livro", chave);
        }
        return livro;
    }

    public Exemplar BuscarExemplar(string codigoPatrimonio)
    {
        string chave = codigoPatrimonio.Trim().ToUpperInvariant();
        if (!_exemplares.TryGetValue(chave, out Exemplar? exemplar))
        {
            throw new EntidadeNaoEncontradaException("Exemplar", chave);
        }
        return exemplar;
    }

    public Membro BuscarMembro(string matricula)
    {
        string chave = matricula.Trim().ToUpperInvariant();
        if (!_usuarios.TryGetValue(chave, out Usuario? usuario) || usuario is not Membro membro)
        {
            throw new EntidadeNaoEncontradaException("Membro", chave);
        }
        return membro;
    }

    // UC01, UC02: consulta

    public IReadOnlyList<Livro> ConsultarAcervo(Usuario usuario, string termo)
    {
        Exigir(usuario, Operacao.ConsultarAcervo);
        return _livros.Values
            .Where(l => string.IsNullOrWhiteSpace(termo) || l.Corresponde(termo.Trim()))
            .OrderBy(l => l.Titulo)
            .ToList();
    }

    // UC07: livros e exemplares

    public Livro CadastrarLivro(Usuario usuario, string isbn, string titulo, string autor)
    {
        Exigir(usuario, Operacao.ManterAcervo);
        var livro = new Livro(isbn, titulo, autor);
        if (_livros.ContainsKey(livro.Isbn))
        {
            throw new RegraNegocioException($"Já existe um livro com o ISBN {livro.Isbn}.");
        }
        _livros.Add(livro.Isbn, livro);
        return livro;
    }

    public void AtualizarLivro(Usuario usuario, string isbn, string titulo, string autor)
    {
        Exigir(usuario, Operacao.ManterAcervo);
        BuscarLivro(isbn).AtualizarDados(titulo, autor);
    }

    public void RemoverLivro(Usuario usuario, string isbn)
    {
        Exigir(usuario, Operacao.ManterAcervo);
        Livro livro = BuscarLivro(isbn);
        if (livro.TemExemplarEmprestado())
        {
            throw new RegraNegocioException("O livro tem exemplar emprestado (S09).");
        }
        foreach (Exemplar exemplar in livro.Exemplares)
        {
            _exemplares.Remove(exemplar.CodigoPatrimonio);
        }
        foreach (Reserva reserva in _reservas.Where(r => r.Livro == livro && r.EstaAtiva))
        {
            reserva.Cancelar();
        }
        _livros.Remove(livro.Isbn);
    }

    public Exemplar AdicionarExemplar(Usuario usuario, string isbn, string codigoPatrimonio, EstadoConservacao estado)
    {
        Exigir(usuario, Operacao.ManterAcervo);
        Livro livro = BuscarLivro(isbn);
        string codigo = codigoPatrimonio.Trim().ToUpperInvariant();
        if (_exemplares.ContainsKey(codigo))
        {
            throw new RegraNegocioException($"Já existe um exemplar com o código {codigo}.");
        }
        Exemplar exemplar = livro.AdicionarExemplar(codigo, estado);
        _exemplares.Add(exemplar.CodigoPatrimonio, exemplar);
        return exemplar;
    }

    public void RemoverExemplar(Usuario usuario, string codigoPatrimonio)
    {
        Exigir(usuario, Operacao.ManterAcervo);
        Exemplar exemplar = BuscarExemplar(codigoPatrimonio);
        if (exemplar.EstaEmprestado)
        {
            throw new RegraNegocioException("O exemplar está emprestado (S09).");
        }
        exemplar.Livro.RemoverExemplar(exemplar);
        _exemplares.Remove(exemplar.CodigoPatrimonio);
    }

    // UC08: regularizar exemplar

    public void RegularizarExemplar(Usuario usuario, string codigoPatrimonio, EstadoConservacao novoEstado)
    {
        Exigir(usuario, Operacao.ManterAcervo);
        Exemplar exemplar = BuscarExemplar(codigoPatrimonio);
        if (exemplar.EstaEmprestado)
        {
            throw new RegraNegocioException("O exemplar está emprestado; o estado é registrado na devolução.");
        }
        exemplar.Regularizar(novoEstado);
    }

    // UC09: membros

    public Membro CadastrarMembro(Usuario usuario, TipoMembro tipo, string matricula, string nome)
    {
        Exigir(usuario, Operacao.ManterMembros);
        Membro membro = tipo switch
        {
            TipoMembro.Aluno => new Aluno(matricula, nome),
            TipoMembro.Professor => new Professor(matricula, nome),
            TipoMembro.Funcionario => new Funcionario(matricula, nome),
            _ => throw new ArgumentOutOfRangeException(nameof(tipo))
        };
        if (_usuarios.ContainsKey(membro.Matricula))
        {
            throw new RegraNegocioException($"Já existe um usuário com a matrícula {membro.Matricula}.");
        }
        _usuarios.Add(membro.Matricula, membro);
        return membro;
    }

    public void AtualizarMembro(Usuario usuario, string matricula, string nome, bool ativo)
    {
        Exigir(usuario, Operacao.ManterMembros);
        Membro membro = BuscarMembro(matricula);
        membro.Renomear(nome);
        if (ativo)
        {
            membro.Reativar();
        }
        else
        {
            membro.Suspender();
        }
    }

    public void RemoverMembro(Usuario usuario, string matricula)
    {
        Exigir(usuario, Operacao.ManterMembros);
        Membro membro = BuscarMembro(matricula);
        if (membro.QuantidadeEmprestimosAtivos > 0)
        {
            throw new RegraNegocioException("O membro tem empréstimo ativo (S09).");
        }
        foreach (Reserva reserva in _reservas.Where(r => r.Membro == membro && r.EstaAtiva))
        {
            reserva.Cancelar();
        }
        _usuarios.Remove(membro.Matricula);
    }

    public IReadOnlyList<Membro> ListarMembros(Usuario usuario)
    {
        Exigir(usuario, Operacao.ManterMembros);
        return _usuarios.Values.OfType<Membro>().OrderBy(m => m.Nome).ToList();
    }

    // UC04: empréstimo

    public Emprestimo RealizarEmprestimo(Usuario usuario, string matricula, string codigoPatrimonio, DateOnly retirada)
    {
        Exigir(usuario, Operacao.ProcessarEmprestimo);
        Membro membro = BuscarMembro(matricula);
        Exemplar exemplar = BuscarExemplar(codigoPatrimonio);

        // S10: confere tudo antes de recusar.
        var motivos = new List<string>();
        if (!membro.CadastroValido)
        {
            motivos.Add("membro sem cadastro válido (RN12)");
        }
        if (membro.QuantidadeEmprestimosAtivos >= Politica.LimiteEmprestimos)
        {
            motivos.Add($"limite de {Politica.LimiteEmprestimos} empréstimos ativos atingido (RN03)");
        }
        if (exemplar.EstaEmprestado)
        {
            motivos.Add("exemplar já emprestado (RN05)");
        }
        if (exemplar.Estado == EstadoConservacao.Danificado)
        {
            motivos.Add("exemplar danificado, precisa ser regularizado (RN10)");
        }
        if (motivos.Count > 0)
        {
            throw new RegraNegocioException(motivos);
        }

        var emprestimo = new Emprestimo(_proximoEmprestimo++, exemplar, membro, retirada,
            Politica.CalcularPrazo(retirada));
        exemplar.RegistrarEmprestimo(emprestimo);
        membro.AdicionarEmprestimo(emprestimo);
        _emprestimos.Add(emprestimo);

        Reserva? reservaDoMembro = _reservas.FirstOrDefault(r =>
            r.EstaAtiva && r.Livro == exemplar.Livro && r.Membro == membro);
        reservaDoMembro?.MarcarAtendida();

        return emprestimo;
    }

    // UC05 e UC06: devolução e multa

    public Emprestimo RealizarDevolucao(Usuario usuario, string codigoPatrimonio, DateOnly dataDevolucao,
        EstadoConservacao estado)
    {
        Exigir(usuario, Operacao.ProcessarDevolucao);
        Exemplar exemplar = BuscarExemplar(codigoPatrimonio);
        Emprestimo emprestimo = exemplar.EmprestimoAtivo
            ?? throw new RegraNegocioException($"O exemplar {exemplar.CodigoPatrimonio} não tem empréstimo ativo.");
        if (dataDevolucao < emprestimo.DataRetirada)
        {
            throw new RegraNegocioException(
                $"A devolução não pode ser antes da retirada ({emprestimo.DataRetirada:dd/MM/yyyy}).");
        }

        emprestimo.Encerrar(dataDevolucao);
        exemplar.RegistrarDevolucao(estado);

        int diasAtraso = emprestimo.DiasAtraso(dataDevolucao);
        if (diasAtraso > 0)
        {
            var multa = new Multa(_proximaMulta++, emprestimo, diasAtraso, Politica.CalcularMulta(diasAtraso));
            emprestimo.VincularMulta(multa);
            emprestimo.Membro.AdicionarMulta(multa);
            _multas.Add(multa);
        }
        return emprestimo;
    }

    // S07: a reserva mais antiga vem primeiro.
    public Reserva? ProximaReserva(Livro livro) =>
        _reservas.Where(r => r.EstaAtiva && r.Livro == livro)
            .OrderBy(r => r.Data).ThenBy(r => r.Id)
            .FirstOrDefault();

    public IReadOnlyList<Emprestimo> ListarEmprestimos(Usuario usuario, bool apenasAtivos)
    {
        Exigir(usuario, Operacao.ProcessarEmprestimo);
        return _emprestimos.Where(e => !apenasAtivos || e.EstaAtivo).ToList();
    }

    // UC03: reserva

    public Reserva Reservar(Membro membro, string isbn, DateOnly data)
    {
        Exigir(membro, Operacao.Reservar);
        Livro livro = BuscarLivro(isbn);

        var motivos = new List<string>();
        if (!membro.CadastroValido)
        {
            motivos.Add("membro sem cadastro válido (RN12)");
        }
        if (livro.Exemplares.Count == 0)
        {
            motivos.Add("o livro não tem exemplares cadastrados (S14)");
        }
        else if (!livro.TemExemplarEmprestado())
        {
            string sugestao = livro.QuantidadeDisponivel() > 0 ? "; há exemplar disponível para empréstimo" : "";
            motivos.Add($"nenhum exemplar está emprestado (RN06){sugestao}");
        }
        if (_reservas.Any(r => r.EstaAtiva && r.Livro == livro && r.Membro == membro))
        {
            motivos.Add("o membro já tem reserva ativa deste livro (S06)");
        }
        if (motivos.Count > 0)
        {
            throw new RegraNegocioException(motivos);
        }

        var reserva = new Reserva(_proximaReserva++, livro, membro, data);
        _reservas.Add(reserva);
        return reserva;
    }

    // UC10: gerenciar reservas

    public IReadOnlyList<Reserva> ListarReservas(Usuario usuario, bool apenasAtivas)
    {
        Exigir(usuario, Operacao.GerenciarReservas);
        return _reservas.Where(r => !apenasAtivas || r.EstaAtiva)
            .OrderBy(r => r.Data).ThenBy(r => r.Id)
            .ToList();
    }

    public IReadOnlyList<Reserva> ReservasDoMembro(Usuario usuario, Membro membro)
    {
        Exigir(usuario, Operacao.ConsultarSituacao);
        return _reservas.Where(r => r.Membro == membro).OrderBy(r => r.Data).ToList();
    }

    public void CancelarReserva(Usuario usuario, int id)
    {
        Exigir(usuario, Operacao.GerenciarReservas);
        Reserva reserva = _reservas.FirstOrDefault(r => r.Id == id)
            ?? throw new EntidadeNaoEncontradaException("Reserva", $"#{id}");
        if (!reserva.EstaAtiva)
        {
            throw new RegraNegocioException($"A reserva #{id} não está ativa.");
        }
        reserva.Cancelar();
    }

    // UC11: gerenciar multas

    public IReadOnlyList<Multa> ListarMultas(Usuario usuario, bool apenasPendentes)
    {
        Exigir(usuario, Operacao.GerenciarMultas);
        return _multas.Where(m => !apenasPendentes || !m.Paga).ToList();
    }

    public void PagarMulta(Usuario usuario, int id)
    {
        Exigir(usuario, Operacao.GerenciarMultas);
        Multa multa = _multas.FirstOrDefault(m => m.Id == id)
            ?? throw new EntidadeNaoEncontradaException("Multa", $"#{id}");
        if (multa.Paga)
        {
            throw new RegraNegocioException($"A multa #{id} já está paga.");
        }
        multa.Pagar();
    }
}
