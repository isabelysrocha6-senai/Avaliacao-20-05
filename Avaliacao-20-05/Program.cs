using Avaliacao_20_05;

// Aluno aluno = new Aluno();
// aluno.Nome = "Isa";
// aluno.Idade = 17;
// aluno.Nota = 10;
// aluno.Apresentar();

// Professor professor = new Professor();
// professor.Nome = "Flexa";
// professor.Idade = 40;
// professor.Salario = 10000;
// professor.Apresentar();

// Diretor diretor = new Diretor();
// diretor.Nome = "Maria";
// diretor.Idade = 60;
// diretor.Salario = 20000;
// diretor.Apresentar();

// List<Funcionario> Funcionario = new List<Funcionario>();
// Funcionario.Add(new Gerente() { Nome = "João", Salario = 20000 });
// Funcionario.Add(new Desenvolvedor() { Nome = "Isabely", Salario = 15000 });
// Funcionario.Add(new Estagiario() { Nome = "Amanda", Salario = 1500 });

// foreach (var item in Funcionario)
// {
//     item.SomarBonus();
//     item.Exibir();
// }

// ContaCorrente contaCorrente = new ContaCorrente();
// contaCorrente.Numero = 12345;
// contaCorrente.Titular = "João";

// ContaPoupanca contaPoupanca = new ContaPoupanca();
// contaPoupanca.Numero = 54321;
// contaPoupanca.Titular = "Maria";

// Console.WriteLine("Digite o número da conta: ");
// int numeroConta = int.Parse(Console.ReadLine());
// if(numeroConta == contaCorrente.Numero)
// {
//     Console.WriteLine($"Titular: {contaCorrente.Titular}");
//     Console.WriteLine("Digite o que deseja fazer: 1-Depositar, 2-Sacar, 3-Exibir Saldo, 4-Aplicar Rendimento Mensal 5-Sair");
//     int opcao = int.Parse(Console.ReadLine());
//     if (opcao == 5)
//     {
//         Console.WriteLine("Saindo...");
//     }
//     while(opcao != 5)
//     {
//         switch (opcao)
//         {
//             case 1:
//                 Console.WriteLine("Digite o valor para depositar: ");
//                 decimal valorDeposito = decimal.Parse(Console.ReadLine());
//                 contaCorrente.Depositar(valorDeposito);
//                 break;
//             case 2:
//                 Console.WriteLine("Digite o valor para sacar: ");
//                 decimal valorSaque = decimal.Parse(Console.ReadLine());
//                 contaCorrente.Sacar(valorSaque);
//                 break;
//             case 3:
//                 contaCorrente.ExibirSaldo();
//                 break;
//             case 4:
//                 Console.WriteLine("Conta corrente não possui rendimento mensal.");
//                 break;
//             case 5:
//                 Console.WriteLine("Saindo...");
//                 break;
//         }
//         Console.WriteLine("Digite o que deseja fazer: 1-Depositar, 2-Sacar, 3-Exibir Saldo, 4-Aplicar Rendimento Mensal 5-Sair");
//         opcao = int.Parse(Console.ReadLine());
//         if (opcao == 5)
//         {
//             Console.WriteLine("Saindo...");
//         }
//     }
// }
// else if (numeroConta == contaPoupanca.Numero)
// {
//     Console.WriteLine($"Titular: {contaPoupanca.Titular}");
//     Console.WriteLine("Digite o que deseja fazer: 1-Depositar, 2-Sacar, 3-Exibir Saldo, 4-Aplicar Rendimento Mensal");
//     int opcao = int.Parse(Console.ReadLine());
//     if (opcao == 5)
//     {
//         Console.WriteLine("Saindo...");
//     }
//     while (opcao != 5)
//     {
//         switch (opcao)
//         {
//             case 1:
//                 Console.WriteLine("Digite o valor para depositar: ");
//                 decimal valorDeposito = decimal.Parse(Console.ReadLine());
//                 contaPoupanca.Depositar(valorDeposito);
//                 break;
//             case 2:
//                 Console.WriteLine("Digite o valor para sacar: ");
//                 decimal valorSaque = decimal.Parse(Console.ReadLine());
//                 contaPoupanca.Sacar(valorSaque);
//                 break;
//             case 3:
//                 contaPoupanca.ExibirSaldo();
//                 break;
//             case 4:
//                 Console.WriteLine("Digite a taxa de rendimento mensal (em decimal, ex: 0.005 para 0,5%): ");
//                 decimal taxaRendimento = decimal.Parse(Console.ReadLine());
//                 contaPoupanca.AplicarRendimentoMensal(taxaRendimento);
//                 break;
//             case 5:
//                 Console.WriteLine("Saindo...");
//                 break;
//         }
//         Console.WriteLine("Digite o que deseja fazer: 1-Depositar, 2-Sacar, 3-Exibir Saldo, 4-Aplicar Rendimento Mensal 5-Sair");
//         opcao = int.Parse(Console.ReadLine());
//         if (opcao == 5)
//         {
//             Console.WriteLine("Saindo...");
//         }
//     }
// }
// else
// {
//     Console.WriteLine("Número de conta inválido.");
// }

// Guerreiro guerreiro = new Guerreiro();
// guerreiro.Nome = "Conan";
// guerreiro.Vida = 100;
// if(guerreiro.Vida < 0 || guerreiro.Vida > 100)
// {
//     Console.WriteLine("Vida deve estar entre 0 e 100.");
//     guerreiro.Vida = 100;
// }
// guerreiro.Ataque = 20;
// guerreiro.Espada = "Madeira";
// guerreiro.Exibir();

// Mago mago = new Mago();
// mago.Nome = "Gandalf";
// mago.Vida = 80;
// if(mago.Vida < 0 || mago.Vida > 100)
// {
//     Console.WriteLine("Vida deve estar entre 0 e 100.");
//     mago.Vida = 100;
// }
// mago.Ataque = 30;
// mago.Mana = "Alta";
// mago.Exibir();

// Arqueiro arqueiro = new Arqueiro();
// arqueiro.Nome = "Legolas";
// arqueiro.Vida = 90;
// if(arqueiro.Vida < 0 || arqueiro.Vida > 100)
// {
//     Console.WriteLine("Vida deve estar entre 0 e 100.");
//     arqueiro.Vida = 100;
// }
// arqueiro.Ataque = 25;
// arqueiro.Flecha = 50;
// arqueiro.Exibir();

Pedido pedido = new Pedido();
pedido.ValorTotal = 100;
pedido.CalcularEntrega();

Expresso expresso = new Expresso();
expresso.ValorTotal = 150;
expresso.CalcularEntrega();

Internacional internacional = new Internacional();
internacional.ValorTotal = 200;
internacional.CalcularEntrega();