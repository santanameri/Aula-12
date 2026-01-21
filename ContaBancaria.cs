public class ContaBancaria
{
    public string Numero {get; private set;}
    public string Titular {get; set;}

    public static int TotalContas {get; set;} = 0;
    public ContaBancaria (string numero, string titular)
    {
        Numero = numero;
        Titular = titular;

        TotalContas++; //TotalContas = TotalContas +1;
    }
}