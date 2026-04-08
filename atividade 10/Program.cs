using System.Reflection.Metadata;
using System.Runtime.Intrinsics.Arm;

namespace Atividade10
{
    class Programa
    {
        static void Main(String[] args)
        {
            contaCorrente conta1 = new contaCorrente();
            conta1.id = 1;
            conta1.dono = "Joaquim";
            conta1.saldo = 1000;
            conta1.limiteDebito = 100;

            contaCorrente conta2 = new contaCorrente();
            conta2.id = 2;
            conta2.dono = "Renam";
            conta2.saldo = 1200;
            conta2.limiteDebito = 100;

            while (true)
            {
                //Console.Clear();  
                System.Console.WriteLine("-------------------------------------------");
                System.Console.WriteLine($"Conta corrente#{conta1.id} de {conta1.dono}");
                System.Console.WriteLine("-------------------------------------------");
                System.Console.WriteLine("1-Saque");
                System.Console.WriteLine("2-Deposito");
                System.Console.WriteLine("3-Consulta de Saldo");
                System.Console.WriteLine("4-Emisão de extrato");
                System.Console.WriteLine("5-Transferencia");
                System.Console.WriteLine("S-Sair");
                System.Console.WriteLine("-------------------------------------------");
                String? opcaoMenu = Console.ReadLine()?.ToUpper();

                if (opcaoMenu == "S")
                    break;

                else if (opcaoMenu == "1")
                {
                    System.Console.WriteLine("Digite o quanto deseja saquar (R$): ");
                    decimal valorSaque = Convert.ToDecimal(Console.ReadLine());
                    bool saqueConcluido = conta1.Retirar(valorSaque);


                    if (saqueConcluido)
                    {
                        System.Console.WriteLine("Operação bem sucedida");
                        Console.ReadLine();
                    }
                    else
                    {
                        System.Console.WriteLine("Saldo insuficiente");
                        Console.ReadLine();
                    }
                }
                else if (opcaoMenu == "2")
                {

                    System.Console.WriteLine("Digite quanto quer depositar");
                    decimal valorDeposito = Convert.ToDecimal(Console.ReadLine());

                    conta1.Depositar(valorDeposito);

                    System.Console.WriteLine("Operaçao bem sucedida");
                    Console.ReadLine();
                }
                else if (opcaoMenu == "3")
                {
                    System.Console.WriteLine("Seu saldo é R$:" + conta1.saldo);
                    Console.ReadLine();
                }
                else if (opcaoMenu == "4")
                {

                }
                else if (opcaoMenu == "5")
                {
                    System.Console.WriteLine("Digite o quanto deseja transferir (R$): ");
                    decimal valorTransferido = Convert.ToDecimal(Console.ReadLine());

                    bool TransferenciaFinalizada = conta1.transferir(valorTransferido, conta2);

                    if (TransferenciaFinalizada)
                    {
                        System.Console.WriteLine("Transferencia finalizada com sucesso.");
                        Console.ReadLine();
                    }
                    else
                    {
                        System.Console.WriteLine("Erro na transferencia");
                        Console.ReadLine();
                    }

                }
            }
        }
    }
}