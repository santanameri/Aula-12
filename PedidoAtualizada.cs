public class PedidoAtualizada
{ 
    public decimal Valor { get; private set; } 
    public PedidoAtualizada(decimal valor) => Valor = valor;
    public decimal CalcularDesconto() => CalculadoraDesconto.CalcularDescontoPadrao(Valor); 
}
