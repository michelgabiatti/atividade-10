using System.Xml.Serialization;

class telaPrincipal
{
    private decimal valorSaque;
    private decimal valorDeposito;
    private decimal valorTransferido;
    public string? AprasentarMenuOpcoes(contaCorrente contaApresentada)
    {
        Console.Clear();
        System.Console.WriteLine("-------------------------------------------");
        System.Console.WriteLine($"Conta corrente# {contaApresentada.id} de {contaApresentada.dono}");
        System.Console.WriteLine("-------------------------------------------");
        System.Console.WriteLine("1-Saque");
        System.Console.WriteLine("2-Deposito");
        System.Console.WriteLine("3-Consulta de Saldo");
        System.Console.WriteLine("4-Emisão de extrato");
        System.Console.WriteLine("5-Transferencia");
        System.Console.WriteLine("S-Sair");
        System.Console.WriteLine("-------------------------------------------");
        String opcaoMenu = Console.ReadLine().ToUpper();
        return opcaoMenu;
    }
    public void ApresentarOperacaoSaque(contaCorrente contaApresentada)
    {
        System.Console.WriteLine("-------------------------------------------");
        System.Console.WriteLine("Digite o quanto deseja saquar (R$): ");
        valorSaque = Convert.ToDecimal(Console.ReadLine());

        bool saqueConcluido = contaApresentada.executarRetirar(valorSaque, contaApresentada);

        if (saqueConcluido)
        {
            System.Console.WriteLine("-------------------------------------------");
            System.Console.WriteLine("Operação bem sucedida");
            System.Console.WriteLine("-------------------------------------------");
            Console.ReadLine();
        }
        else
        {
            System.Console.WriteLine("-------------------------------------------");
            System.Console.WriteLine("Saldo insuficiente");
            System.Console.WriteLine("-------------------------------------------");
            Console.ReadLine();
        }

    }

    public void ApresentarOperacaoDeposito(contaCorrente contaApresentada)
    {
        System.Console.WriteLine("-------------------------------------------");
        System.Console.WriteLine("Digite quanto quer depositar");
        valorDeposito = Convert.ToDecimal(Console.ReadLine());

        contaApresentada.executarDepositar(valorDeposito, contaApresentada);

        System.Console.WriteLine("-------------------------------------------");
        System.Console.WriteLine("Operaçao bem sucedida");
        System.Console.WriteLine("-------------------------------------------");
        Console.ReadLine();
    }

    public void ApresentarSaldo(contaCorrente contaApresentada)
    {
        System.Console.WriteLine("-------------------------------------------");
        System.Console.WriteLine("Seu saldo é R$:" + contaApresentada.saldo);
        System.Console.WriteLine("-------------------------------------------");
        Console.ReadLine();
    }

    public void AprensetarExtrato(string[] contabilizacaoAcoes, decimal saldo, decimal limiteDebito)
    {
        Console.Clear();
        Cauculo cauculo = new Cauculo();
        for (int a = 0; a <= contabilizacaoAcoes.Length; a++)
        {
            if (contabilizacaoAcoes[a] == null)
            {
                Console.ReadLine();
                break;

            }
            else if (contabilizacaoAcoes[a] == "1")
            {
                decimal resultado = cauculo.retirar(valorSaque, saldo, limiteDebito);
                System.Console.WriteLine("-------------------------------------------");
                System.Console.WriteLine($"seu saldo era de {saldo:c2} " +
                $"foi saquado {valorSaque:c2} e o resto foi de {resultado:c2} ");
                System.Console.WriteLine("-------------------------------------------");
                saldo = Convert.ToDecimal(resultado);


            }
            else if (contabilizacaoAcoes[a] == "2")
            {
                decimal resultado = cauculo.depositar(valorDeposito, saldo);
                System.Console.WriteLine("-------------------------------------------");
                System.Console.WriteLine($"seu saldo era de {saldo:c2} " +
                $"foi depositado {valorDeposito:c2} e o resto foi de {resultado:c2} ");
                System.Console.WriteLine("-------------------------------------------");
                saldo = Convert.ToDecimal(resultado);
            }
            else if (contabilizacaoAcoes[a] == "3")
            {
                continue;
            }
            else if (contabilizacaoAcoes[a] == "4")
            {
                continue;
            }
            else if (contabilizacaoAcoes[a] == "5")
            {
                decimal resultado = cauculo.retirar(valorTransferido, saldo, limiteDebito);
                System.Console.WriteLine("-------------------------------------------");
                System.Console.WriteLine($"seu saldo era de {saldo:c2} " +
                $"foi transferido {valorTransferido:c2} e o resto foi de {resultado:c2} ");
                System.Console.WriteLine("-------------------------------------------");
                saldo = Convert.ToDecimal(resultado);
            }
        }

    }
    public void ApresentarOperaçaoTransferencia(contaCorrente contaApresentada, contaCorrente contaDestino)
    {
        System.Console.WriteLine("-------------------------------------------");
        System.Console.WriteLine("Digite o quanto deseja transferir (R$): ");
        valorTransferido = Convert.ToDecimal(Console.ReadLine());

        bool TransferenciaFinalizada = contaApresentada.transferir(valorTransferido, contaDestino, contaApresentada);

        if (TransferenciaFinalizada)
        {
            System.Console.WriteLine("-------------------------------------------");
            System.Console.WriteLine("Transferencia finalizada com sucesso.");
            System.Console.WriteLine("-------------------------------------------");
            Console.ReadLine();
        }
        else
        {
            System.Console.WriteLine("-------------------------------------------");
            System.Console.WriteLine("Erro na transferencia");
            System.Console.WriteLine("-------------------------------------------");
            Console.ReadLine();
        }
    }
}