public class Carrinho 
{ 
    public decimal Total { get; private set;} 
    public Carrinho(decimal total) => Total = total; 
    public decimal CalcularDesconto() => CalculadoraDesconto.CalcularDescontoPadrao(Total);
}
