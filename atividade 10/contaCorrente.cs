class contaCorrente
{
    public int id;
    public string dono;
    public decimal saldo;
    public decimal limiteDebito;

    public bool Retirar(decimal valorRetirado){
        if (valorRetirado < limiteDebito + saldo){
           saldo -= valorRetirado; 
           return true;
        }else 
        return false;  
    }
    public void Depositar(decimal valorDeposito)
    {
        saldo += valorDeposito;
    }
   
    public bool transferir(decimal valorTransferido, contaCorrente destino)
    {
        bool saqueConcluido = Retirar(valorTransferido);
        
        if(saqueConcluido){
            destino.Depositar(valorTransferido);
            return true;
        }else{
            return false;
        }
    }

 
}