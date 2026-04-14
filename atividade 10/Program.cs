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

            telaPrincipal tela = new telaPrincipal();
            decimal saldo = conta1.saldo;
            decimal limiteDebito = conta1.limiteDebito;

            int j = 0;
            string[] contabilizacaoAcoes = new string[100];

            Cauculo cauculo = new Cauculo();

            while (true)
            {
                string opcaoMenu = tela.AprasentarMenuOpcoes(conta1);

                j++;

                contabilizacaoAcoes[j - 1] = opcaoMenu;

                if (opcaoMenu == "S")
                    break;

                else if (opcaoMenu == "1")
                {
                    tela.ApresentarOperacaoSaque(conta1);
                }
                else if (opcaoMenu == "2")
                {
                    tela.ApresentarOperacaoDeposito(conta1);
                }
                else if (opcaoMenu == "3")
                {
                    tela.ApresentarSaldo(conta1);
                }
                else if (opcaoMenu == "4")
                {
                    tela.AprensetarExtrato(contabilizacaoAcoes, saldo, limiteDebito);
                }
                else if (opcaoMenu == "5")
                {
                    tela.ApresentarOperaçaoTransferencia(conta1, conta2);
                }
            }
        }
    }
}