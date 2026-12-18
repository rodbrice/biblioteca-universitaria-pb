# Sistema de Gestão de Biblioteca Universitária

Aluno: Brice Roduit  
Disciplina: Projeto de Bloco (PB)  
Trilha: C# (.NET 10)

## Entregas

| Entrega | Conteúdo | Onde |
|---|---|---|
| TP1 | Requisitos, casos de uso e programa standalone sem classes | tag `tp1`; `docs/brice_roduit_PB_TP1*` |
| TP2 | Diagrama de classes, diagramas de sequência e comunicação, implementação orientada a objetos e rastreabilidade | `docs/brice_roduit_PB_TP2*`; `src/` |

## Estrutura

- `docs/`: documentos (Markdown e PDF) e diagramas UML (SVG)
- `src/BibliotecaUniversitaria.slnx`: solução com os dois projetos
- `src/BibliotecaUniversitaria.Nucleo/`: biblioteca de classes
  - `Dominio/`: entidades e hierarquia de usuários
  - `Regras/`: prazo, limite e valor da multa
  - `Servicos/`: a classe `Biblioteca`, que executa os casos de uso
  - `Excecoes/`: exceções do sistema
- `src/BibliotecaUniversitaria/`: programa de console
  - `Interface/`: menu, leitura do teclado e dados de exemplo

## Executar

```
dotnet run --project src/BibliotecaUniversitaria
```

Entre com `admin` para o perfil de bibliotecário ou com uma matrícula de membro (`A20260001`,
`A20250417`, `P10234`, `F0042`). Os dados de exemplo estão descritos na seção 7 de
`docs/brice_roduit_PB_TP2.md`.
