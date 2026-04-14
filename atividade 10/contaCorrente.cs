using System.Globalization;
using System.Security.Cryptography.X509Certificates;

class contaCorrente
{
    public int id;
    public string dono;
    public decimal saldo;
    public decimal limiteDebito;

    Cauculo cauculos = new Cauculo();
    public bool executarRetirar(decimal valorHaSerRetirado, contaCorrente contaPrincipal)
    {
        if (valorHaSerRetirado <= limiteDebito + saldo)
        {
            cauculos.executarRetira(valorHaSerRetirado, contaPrincipal);
            return true;
        }
        else
            return false;
    }

    public void executarDepositar(decimal valorRecebido, contaCorrente contaPrincipal)
    {
        cauculos.executarDepositar(valorRecebido, contaPrincipal);
    }

    public bool transferir(decimal valorTransferido, contaCorrente destino, contaCorrente contaPrincipal)
    {
        bool saqueConcluido = executarRetirar(valorTransferido, contaPrincipal);

        if (saqueConcluido)
        {
            destino.executarDepositar(valorTransferido, destino);
            return true;
        }
        else
        {
            return false;
        }
    }


}