# Sistema de Gestão de Biblioteca Universitária

**Modelo de classes, interações e implementação orientada a objetos: TP2**

Aluno: Brice Roduit  
Disciplina: Projeto de Bloco (PB)  
Trilha escolhida: C# (.NET 10)

## 1. Ponto de partida

O TP1 deixou os requisitos (RN01 a RN12, RF01 a RF21), os casos de uso UC01 a UC12, as
suposições S01 a S14 e um programa de console sem classes, em que o operador digitava a situação.
O estado entregue está marcado no repositório com a tag `tp1`.

Neste TP o programa passa a ter as seis entidades da especificação como classes, com os dados
guardados em memória durante a execução. Comecei pelo modelo: a lista de classes, com atributos,
métodos e relações, tirada das entidades e dos casos de uso. O código foi escrito a partir dessa
lista. Quando o código pediu algo que o modelo não previa, a mudança foi para o modelo e ficou
registrada na seção 6. Os diagramas deste documento mostram o modelo já com esses ajustes, e as
interações são as dos três cenários detalhados no TP1 (UC04, UC05 e UC03).

O código saiu de `src/BibliotecaTP1` e foi dividido em dois projetos. `BibliotecaUniversitaria.Nucleo`
é uma biblioteca de classes com o domínio, as regras, o serviço e as exceções.
`BibliotecaUniversitaria` é o programa de console, que só conversa com o usuário. A divisão é o que
torna o `internal` uma proteção de verdade (seção 5.2).

## 2. Diagrama de classes

Dividi o modelo em dois diagramas para que fiquem legíveis: o domínio e, separado, o serviço, as
regras, a interface e as exceções. No segundo, as classes do domínio aparecem só com o nome.

### 2.1 Domínio

![Diagrama de classes do domínio](brice_roduit_PB_TP2_classes_dominio.svg)

**Herança.** O TP1 já tratava Aluno, Professor e Funcionário como especializações de Membro. No
modelo de classes subi mais um nível: `Usuario` é a base abstrata de `Membro` e de `Bibliotecario`,
porque os dois atores se identificam no sistema e o que muda entre eles é a permissão (RN11, RF20).

**Polimorfismo.** Há três pontos:

| Membro | Declarado em | Sobrescrito em | Para quê |
|---|---|---|---|
| `PodeExecutar(Operacao)` | `Usuario` (abstrato) | `Bibliotecario`, `Membro` | Cada perfil diz o que pode fazer. A `Biblioteca` pergunta antes de cada operação, sem saber o tipo concreto |
| `MatriculaValida(string)` | `Membro` (abstrato) | `Aluno`, `Professor`, `Funcionario` | Cada tipo tem seu formato de matrícula (A20260001, P10234, F0042). Entra no `CadastroValido` (UC12) |
| `Perfil`, `Tipo`, `FormatoMatricula` | `Usuario` / `Membro` (abstratos) | Classes concretas | Identificação do perfil nas mensagens |

Pensei em dar prazo ou limite diferente para cada tipo de membro, o que deixaria o polimorfismo
mais visível. Desisti porque a RN01 e a RN03 valem para todos e a suposição S12 continua de pé. A
diferença entre os tipos ficou no cadastro, não na circulação. O prazo e o limite estão na
`PoliticaBiblioteca`; se um dia mudarem por tipo, é ali que a mudança entra.

**Composição.** `Livro` ◆ `Exemplar`: o exemplar só é criado por `Livro.AdicionarExemplar`. Esse
método e o construtor de `Exemplar` são `internal`, e o exemplar sai do acervo quando o livro é
removido.

**Associações.** `Emprestimo` liga um `Exemplar` a um `Membro`. `Reserva` liga um `Livro` a um
`Membro`, nunca um exemplar (RN07). `Multa` pertence a um `Emprestimo`, e o membro da multa é
derivado do empréstimo (`/Membro`). Assim a RN09 não tem como ficar inconsistente. `Exemplar`
aponta para o `EmprestimoAtivo` (0..1), o que garante a RN05. Nas pontas das associações estão a
multiplicidade e o nome da propriedade que faz a navegação no código (`Livro.Exemplares`,
`Exemplar.Livro`, `Membro.Emprestimos` e assim por diante).

### 2.2 Serviço, regras, interface e exceções

![Diagrama de classes de serviço e exceções](brice_roduit_PB_TP2_classes_servicos.svg)

- As molduras tracejadas são os dois projetos. O console só enxerga o que o Nucleo deixa
  público.
- `Biblioteca` guarda os registros e tem um método para cada caso de uso. Todo método público
  que altera dados recebe o `Usuario` que pede a operação e chama `Exigir`, que usa o
  `PodeExecutar` polimórfico. A exceção é `CadastrarBibliotecario`, usado só na carga inicial,
  porque ainda não existe um bibliotecário para autorizar o primeiro.
- `PoliticaBiblioteca` concentra o prazo de 14 dias, o limite de 3 empréstimos e a multa de
  R$ 2,00 por dia (RNF10, S01).
- `MenuConsole` só conversa com o usuário. `Leitura` traz as funções de leitura do TP1.
  `DadosExemplo` carrega um acervo inicial, já que a persistência (RNF04) é das próximas etapas.
- As três exceções próprias herdam de `Exception`. `RegraNegocioException` carrega a lista de
  motivos, para a recusa mostrar todos de uma vez (S10).

### 2.3 Casos de uso no modelo

| Caso de uso | Onde está no modelo |
|---|---|
| UC01 Consultar acervo | `Biblioteca.ConsultarAcervo`, `Livro.Corresponde` |
| UC02 Verificar disponibilidade | `Livro.QuantidadeDisponivel`, `Exemplar.PodeSerEmprestado`, `Exemplar.Situacao` |
| UC03 Reservar livro | `Biblioteca.Reservar`, `Livro.TemExemplarEmprestado`, `Reserva` |
| UC04 Realizar empréstimo | `Biblioteca.RealizarEmprestimo`, `PoliticaBiblioteca.CalcularPrazo`, `Emprestimo`, `Exemplar.RegistrarEmprestimo` |
| UC05 Realizar devolução | `Biblioteca.RealizarDevolucao`, `Emprestimo.Encerrar`, `Exemplar.RegistrarDevolucao` |
| UC06 Calcular multa | `Emprestimo.DiasAtraso`, `PoliticaBiblioteca.CalcularMulta`, `Multa` |
| UC07 Manter livros e exemplares | `Biblioteca.CadastrarLivro`, `AtualizarLivro`, `RemoverLivro`, `AdicionarExemplar`, `RemoverExemplar` |
| UC08 Regularizar exemplar | `Biblioteca.RegularizarExemplar`, `Exemplar.Regularizar` |
| UC09 Manter membros | `Biblioteca.CadastrarMembro`, `AtualizarMembro`, `RemoverMembro`, `ListarMembros`; `Aluno`, `Professor`, `Funcionario` |
| UC10 Gerenciar reservas | `Biblioteca.ListarReservas`, `CancelarReserva`, `ProximaReserva`; `Reserva.Cancelar` |
| UC11 Gerenciar multas | `Biblioteca.ListarMultas`, `PagarMulta`; `Multa.Pagar` |
| UC12 Validar cadastro | `Membro.CadastroValido`, `Membro.MatriculaValida` |
| RF20 Acesso (pré-condição) | `Biblioteca.Autenticar`, `Usuario.PodeExecutar`, `Biblioteca.Exigir`, `AcessoNegadoException` |

## 3. Diagramas de sequência

A numeração das mensagens é a mesma nos diagramas de sequência e nos de comunicação, para que se
possa comparar um com o outro.

### 3.1 UC04 Realizar empréstimo

![Sequência do empréstimo](brice_roduit_PB_TP2_seq_emprestimo.svg)

As verificações 1.4 a 1.6 são todas feitas antes de decidir, como manda o fluxo alternativo do
UC04. Se alguma falhar, nada é criado e o menu mostra todos os motivos. Em 1.11 e 1.12, se o membro
tinha reserva ativa do livro, ela passa a Atendida (D2).

### 3.2 UC05 Realizar devolução, com UC06

![Sequência da devolução](brice_roduit_PB_TP2_seq_devolucao.svg)

O fragmento `opt` é o `extend` do diagrama de casos de uso: a multa só existe quando há atraso.
A mensagem 2 implementa a ordem da S07: depois da devolução, o menu avisa quem tem a reserva mais
antiga do livro.

### 3.3 UC03 Reservar livro

![Sequência da reserva](brice_roduit_PB_TP2_seq_reserva.svg)

Aqui quem chama `Reservar` é o próprio membro, e a mensagem 1.1 vai para `m:Aluno`. É o mesmo
`PodeExecutar` do UC04, mas atendido pela versão de `Membro`.

## 4. Diagramas de comunicação

### 4.1 UC04 Realizar empréstimo

![Comunicação do empréstimo](brice_roduit_PB_TP2_com_emprestimo.svg)

### 4.2 UC05 Realizar devolução, com UC06

![Comunicação da devolução](brice_roduit_PB_TP2_com_devolucao.svg)

### 4.3 UC03 Reservar livro

![Comunicação da reserva](brice_roduit_PB_TP2_com_reserva.svg)

Passar as mesmas interações para a outra notação mostrou duas coisas. A `Biblioteca` fala com
todos os objetos, e isso é esperado, porque ela coordena o caso de uso. Já entre os objetos do
domínio só existe o vínculo `Livro`–`Exemplar` (1.4.1 da reserva): o membro, o exemplar e o
empréstimo não se chamam entre si. Mantive assim para que as regras que envolvem mais de uma
entidade fiquem num lugar só.

## 5. Implementação

### 5.1 Estrutura

```
src/
  BibliotecaUniversitaria.slnx
  BibliotecaUniversitaria.Nucleo/      biblioteca de classes
    Dominio/                 Usuario, Bibliotecario, Membro, Aluno, Professor, Funcionario,
                             Livro, Exemplar, Emprestimo, Reserva, Multa, Enumeracoes
    Regras/                  PoliticaBiblioteca
    Servicos/                Biblioteca
    Excecoes/                RegraNegocioException, EntidadeNaoEncontradaException,
                             AcessoNegadoException
  BibliotecaUniversitaria/             console (referencia o Nucleo)
    Program.cs               ponto de entrada
    Interface/               MenuConsole, Leitura, DadosExemplo
```

### 5.2 Encapsulamento e visibilidade

A regra é: o console lê qualquer dado, mas só altera algo pela `Biblioteca`, que confere a
permissão antes.

- Nenhuma propriedade do domínio tem `set` público. As que não mudam (ISBN, código de patrimônio,
  matrícula, datas do empréstimo) só têm `get`. As que mudam têm `private set` e mudam por um
  método com nome de regra: `Renomear`, `Suspender`, `Reativar`, `AtualizarDados`, `Regularizar`,
  `Encerrar`, `Cancelar`, `Pagar`.
- Esses métodos, e os que ligam objetos (`AdicionarExemplar`, `RegistrarEmprestimo`,
  `AdicionarMulta`, `MarcarAtendida`), são `internal`. Como o domínio e a `Biblioteca` estão no
  projeto Nucleo e o menu está em outro, o menu não consegue chamá-los. Testei isso: um arquivo no
  console tentando `livro.Titulo = ...`, `membro.Ativo = false`, `multa.Pagar()` e outras cinco
  alterações não compilou (erros CS0200 e CS1061 em todas as oito linhas).
- As listas internas são `private readonly` e saem como `IReadOnlyList`. Quem está de fora lê,
  mas não consegue adicionar nem remover.
- `MatriculaValida` e `PrefixoComDigitos` são `protected`: servem só às subclasses de `Membro`.
- Nome, título e autor são validados no método que os altera. `AtualizarDados` confere os dois
  campos antes de trocar qualquer um, para não deixar o livro pela metade.

### 5.3 Exceções nos pontos críticos

| Ponto | O que pode dar errado | Tratamento |
|---|---|---|
| Leitura do teclado | Texto no lugar de número, data inválida, fim da entrada | `Leitura` repete a pergunta (RNF07). No fim da entrada lança `EndOfStreamException` e o `Program` encerra sem erro |
| Construtores do domínio | ISBN fora do padrão, nome vazio, matrícula no formato errado | `ArgumentException` com a explicação |
| Buscas por chave | ISBN, código, matrícula ou número que não existe | `EntidadeNaoEncontradaException` |
| Regras de negócio | Limite, exemplar indisponível, cadastro inválido, reserva sem exemplar emprestado, remoção com empréstimo ativo | `RegraNegocioException` com todos os motivos |
| Permissão | Perfil sem direito à operação | `AcessoNegadoException` |
| Estado impossível | Emprestar exemplar já emprestado, encerrar empréstimo duas vezes, pagar multa paga | `InvalidOperationException` no próprio objeto, como última barreira, mesmo que a `Biblioteca` já confira antes |
| Menu | Qualquer uma das anteriores | `MenuConsole.Tentar` captura cada tipo e mostra a mensagem certa. O programa continua |

### 5.4 Coleções

| Dado | Coleção | Motivo |
|---|---|---|
| Livros | `Dictionary<string, Livro>` pelo ISBN | Busca direta pelo identificador e ISBN repetido barrado na inserção |
| Exemplares (índice) | `Dictionary<string, Exemplar>` pelo código | Empréstimo e devolução começam pelo código de patrimônio |
| Exemplares de um livro | `List<Exemplar>` dentro de `Livro` | A composição: contar disponíveis, saber se há emprestado |
| Usuários | `Dictionary<string, Usuario>` pela matrícula ou login | A autenticação procura nos dois perfis com uma chave só |
| Empréstimos, reservas, multas | `List<T>` na `Biblioteca` | Histórico em ordem de registro, filtrado com LINQ (ativos, pendentes, por data) |
| Empréstimos e multas do membro | `List<T>` dentro de `Membro` | Conta de ativos (RN03) e total pendente sem varrer a biblioteca toda |
| Motivos da recusa | `List<string>` em `RegraNegocioException` | Vários motivos de uma vez (S10) |

## 6. Rastreabilidade modelo-código

### 6.1 Classe por classe

Caminhos relativos a `src/BibliotecaUniversitaria.Nucleo/` (N) e `src/BibliotecaUniversitaria/` (C).

| Classe do diagrama | Arquivo | Situação |
|---|---|---|
| Usuario | N `Dominio/Usuario.cs` | Ajustado (D11) |
| Bibliotecario | N `Dominio/Bibliotecario.cs` | Ajustado (D7) |
| Membro | N `Dominio/Membro.cs` | Ajustado (D6, D10, D11) |
| Aluno, Professor, Funcionario | N `Dominio/Aluno.cs`, `Professor.cs`, `Funcionario.cs` | Ajustado (D6) |
| Livro | N `Dominio/Livro.cs` | Ajustado (D10, D11) |
| Exemplar | N `Dominio/Exemplar.cs` | Ajustado (D3, D11) |
| Emprestimo | N `Dominio/Emprestimo.cs` | Conforme |
| Reserva | N `Dominio/Reserva.cs` | Ajustado (D2, D11) |
| Multa | N `Dominio/Multa.cs` | Ajustado (D4, D11) |
| EstadoConservacao, TipoMembro, SituacaoReserva, Operacao | N `Dominio/Enumeracoes.cs` | SituacaoReserva incluída (D2) |
| PoliticaBiblioteca | N `Regras/PoliticaBiblioteca.cs` | Conforme |
| Biblioteca | N `Servicos/Biblioteca.cs` | Ajustado (D5, D10) |
| RegraNegocioException, EntidadeNaoEncontradaException, AcessoNegadoException | N `Excecoes/` | Conforme |
| MenuConsole | C `Interface/MenuConsole.cs` | Ajustado (D1, D8) |
| Leitura | C `Interface/Leitura.cs` | Incluída (D1) |
| DadosExemplo | C `Interface/DadosExemplo.cs` | Incluída (D9) |

Para conferir, comparei cada compartimento do diagrama com o arquivo: atributos com propriedades
e campos, métodos com assinaturas, visibilidade (+ - # ~) com `public`, `private`, `protected` e
`internal`, e multiplicidades com o tipo do campo (referência, referência anulável ou lista). Na
primeira conferência faltavam membros no diagrama (D10). Depois da correção, refiz a busca membro
a membro: todo membro não privado do código aparece nos diagramas de classes, como atributo, como
método ou como nome de papel numa associação.

Ficaram de fora, de propósito: os construtores públicos (que só repetem os atributos), os
`ToString` sobrescritos nas entidades (o de `Usuario` aparece) e os membros privados do
`MenuConsole`, que só desenham a tela.

### 6.2 Divergências e decisões

| ID | O que divergiu | Decisão |
|---|---|---|
| D1 | No primeiro rascunho, as funções de leitura ficavam dentro do `MenuConsole`. Com todos os menus, a classe ficou grande demais | Separei a classe estática `Leitura`, que aparece no diagrama de serviço |
| D2 | O rascunho não previa estado da reserva. O UC10 precisa cancelar, e a reserva de quem pega o livro não pode continuar ativa | Incluí `SituacaoReserva` (Ativa, Atendida, Cancelada). `Biblioteca.RealizarEmprestimo` marca como atendida a reserva do próprio membro |
| D3 | O rascunho tinha um enum `Disponibilidade` no `Exemplar`. Seriam duas fontes para a mesma informação: o enum e o empréstimo ativo | Removi o enum. A disponibilidade é derivada de `EmprestimoAtivo` e `Estado` (`PodeSerEmprestado`, `Situacao`) |
| D4 | A especificação lista "membro" como dado da multa | No modelo é derivado (`/Membro`, vindo do empréstimo). Guardar o membro duas vezes permitiria uma multa apontar para alguém que não fez o empréstimo |
| D5 | O rascunho tinha um dicionário só de membros | Usei um `Dictionary<string, Usuario>` com membros e bibliotecários. `Autenticar` procura num lugar só e `BuscarMembro` filtra pelo tipo |
| D6 | Na primeira versão, `Membro.Perfil` devolvia o nome do enum, e "Funcionario" aparecia sem acento | `Perfil` passou a ser sobrescrito em cada classe concreta, como mostra o diagrama de domínio |
| D7 | O UC03 tem só o Membro como ator, mas a regra geral daria tudo ao bibliotecário | `Bibliotecario.PodeExecutar` responde `false` para `Reservar`. O bibliotecário gerencia as reservas (UC10), mas não reserva em nome do membro |
| D8 | O fluxo A2 do UC05 diz que a data anterior à retirada é recusada e pedida de novo. A primeira versão só recusava no fim, depois de perguntar o estado | O `MenuConsole` repete a pergunta da data. A `Biblioteca` mantém a verificação, porque não pode depender da interface |
| D9 | Sem persistência, o programa abriria vazio e cada teste exigiria cadastrar tudo | Incluí `DadosExemplo` no diagrama de serviço, marcada como apoio. Sai quando houver banco (RNF04) |
| D10 | A primeira versão do diagrama não tinha `Livro.Exemplares`, `Membro.Emprestimos`, `Membro.Multas`, `Membro.PrefixoComDigitos` e `Biblioteca.CadastrarBibliotecario`, nem os nomes de papel nas associações. O relatório dizia que só faltavam os `ToString` | Incluí tudo no diagrama e refiz a conferência membro a membro (6.1) |
| D11 | `Usuario.Nome`, `Membro.Ativo`, `Livro.Titulo` e `Livro.Autor` tinham `set` público, e `Exemplar.Regularizar`, `Reserva.Cancelar`, `Multa.Pagar` e `Livro.AdicionarExemplar` eram públicos. Qualquer código podia suspender um membro, renomear um livro ou dar uma multa por paga sem passar pela permissão da `Biblioteca`. `Livro.AdicionarExemplar` chamado direto ainda deixava o exemplar fora do índice. E, com tudo num projeto só, `internal` não impedia o menu de chamar nada | `set` privado e métodos `internal` com nome de regra (`Renomear`, `Suspender`, `Reativar`, `AtualizarDados`). Separei o projeto Nucleo do console. O diagrama mostra a nova visibilidade e os dois projetos |
| D12 | O diagrama de sequência do UC04 não mostrava a reserva do membro passando a Atendida, que a D2 descreve e o código faz | Incluí as mensagens 1.11 e 1.12 nos diagramas de sequência e de comunicação do UC04 |

### 6.3 O que ainda não está coberto

| Item | Situação |
|---|---|
| Autenticação com senha (RNF05) | A identificação é só pela matrícula ou pelo login. O controle de permissão já existe e não muda quando a senha entrar |
| Persistência (RNF04) | Os dados duram enquanto o programa está aberto |
| Validade da reserva (S07) | Continua em aberto na especificação |

## 7. Execução

```
dotnet run --project src/BibliotecaUniversitaria
```

O `dotnet build` terminou com 0 avisos e 0 erros. No Rider, abra `src/BibliotecaUniversitaria.slnx`. Ao abrir, o programa carrega estes dados:

| Login / matrícula | Quem | Situação inicial |
|---|---|---|
| `admin` | Carla Mendes, bibliotecária | |
| `A20260001` | Ana Souza, aluna | Sem empréstimos |
| `A20250417` | Bruno Lima, aluno | 3 empréstimos (no limite), um deles atrasado 6 dias (PP-001) |
| `P10234` | Marcos Oliveira, professor | Sem empréstimos |
| `F0042` | Júlia Santos, funcionária | Cadastro suspenso |

Os livros são Código Limpo (CL-001 emprestado, CL-002 disponível), Engenharia de Software (ES-001
emprestado, ES-002 danificado), Padrões de Projeto (PP-001 emprestado) e Introdução à Programação
com Python, sem exemplares.

Trechos de uma execução:

```
Matrícula ou login (Enter para sair): admin
Olá, Carla Mendes (Bibliotecário).
Opção: 2
Matrícula do membro: F0042
Código de patrimônio: ES-002
Data da retirada (dd/mm/aaaa, Enter = 18/12/2026):
Operação recusada:
- membro sem cadastro válido (RN12)
- exemplar danificado, precisa ser regularizado (RN10)

Opção: 3
Código de patrimônio: PP-001
Empréstimo: #1 Padrões de Projeto [PP-001] - Bruno Lima - retirado em 28/11/2026, devolver até 12/12/2026
Data da devolução (dd/mm/aaaa, Enter = 18/12/2026):
Estado: 1

Devolução registrada em 18/12/2026 (prazo 12/12/2026).
Atraso de 6 dia(s). Multa de R$ 12,00 para Bruno Lima.
Atenção: o livro tem reserva de Marcos Oliveira desde 18/12/2026.
```
