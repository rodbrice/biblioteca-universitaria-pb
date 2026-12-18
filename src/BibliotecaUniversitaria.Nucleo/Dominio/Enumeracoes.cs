namespace BibliotecaUniversitaria.Dominio;

// S08: só Danificado impede o empréstimo (RN10).
public enum EstadoConservacao
{
    Bom,
    Regular,
    Danificado
}

public enum TipoMembro
{
    Aluno,
    Professor,
    Funcionario
}

public enum SituacaoReserva
{
    Ativa,
    Atendida,
    Cancelada
}

// Operações conferidas antes de cada caso de uso (RN11, RF20).
public enum Operacao
{
    ConsultarAcervo,
    ConsultarSituacao,
    Reservar,
    ManterAcervo,
    ManterMembros,
    ProcessarEmprestimo,
    ProcessarDevolucao,
    GerenciarReservas,
    GerenciarMultas
}
