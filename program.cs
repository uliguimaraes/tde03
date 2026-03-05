decimal saldo = 1000.0m;
int opcao = 0;

Console.WriteLine("--- Bem-vindo ao Caixa Eletrônico ---");

do
{
    Console.WriteLine("\n1- Ver Saldo\n2- Depositar\n3- Sacar\n4- Sair");
    Console.Write("Escolha uma opção: ");
    

    if (!int.TryParse(Console.ReadLine(), out opcao)) 
    {
        Console.WriteLine("Por favor, digite um número válido.");
        continue;
    }

    
    switch (opcao)
    {
        case 1:
            Console.WriteLine($"Seu saldo atual é: {saldo:C}");
            break;

        case 2:
            Console.Write("Digite o valor para depósito: ");
            decimal deposito = decimal.Parse(Console.ReadLine());
            if (deposito > 0)
            {
                saldo += deposito;
                Console.WriteLine("Depósito realizado com sucesso!");
            }
            break;

        case 3:
            Console.Write("Digite o valor para saque: ");
            decimal saque = decimal.Parse(Console.ReadLine());
            
        
            if (saque > 0 && saque <= saldo)
            {
                saldo -= saque;
                Console.WriteLine("Saque realizado. Retire o dinheiro.");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente ou valor inválido.");
            }
            break;

        case 4:
            Console.WriteLine("Saindo do sistema...");
            break;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }

} while (opcao != 4);