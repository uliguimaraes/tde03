# tde03: Caixa Eletrônico em C#

> Um caixa eletrônico de terminal com saldo, depósito, saque e validação de opções.

## Visão geral

O **tde03** é um projeto de console em C# que simula operações básicas de um caixa eletrônico. O programa mantém um saldo inicial, apresenta um menu em laço e permite consultar saldo, depositar, sacar ou sair. O exercício pratica `do...while`, `switch`, validação com `TryParse` e manipulação de valores monetários com `decimal`.[1]

| Opção | Ação |
|---|---|
| `1` | Consulta o saldo atual. |
| `2` | Solicita um valor e realiza depósito. |
| `3` | Solicita um valor e realiza saque se houver saldo suficiente. |
| `4` | Encerra o sistema. |

## Como executar

```bash
git clone https://github.com/uliguimaraes/tde03.git
cd tde03
dotnet run
```

## Possíveis melhorias

O projeto pode evoluir com senha de acesso, extrato de transações, tratamento de erros para valores inválidos e separação da lógica em métodos.

## Referências

[1]: https://learn.microsoft.com/dotnet/csharp/ "C# documentation"
