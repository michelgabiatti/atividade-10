class Cauculo
{
    public decimal retirar(decimal valorHaSerRetirado, decimal saldo, decimal limiteDebito)
    {
        if (valorHaSerRetirado <= saldo + limiteDebito)

            saldo -= valorHaSerRetirado;
        return saldo;
    }
    public decimal depositar(decimal saldo, decimal valorRecebido)
    {
        saldo += valorRecebido;
        return saldo;
    }
    public bool executarRetira(decimal valorHaSerRetirado, contaCorrente contaPrincipal)
    {
        if (valorHaSerRetirado <= contaPrincipal.saldo + contaPrincipal.limiteDebito)
        {
            contaPrincipal?.saldo -= valorHaSerRetirado;
            return true;
        }
        else
        {
            return false;
        }

    }
    public void executarDepositar(decimal valorRecebido, contaCorrente contaPrincipal)
    {
        contaPrincipal?.saldo += valorRecebido;
    }
}

