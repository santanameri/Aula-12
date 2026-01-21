// See https://aka.ms/new-console-template for more information


using System.IO.MemoryMappedFiles;

    Console.WriteLine(Validador.EhMaiorDeIdade(50));
    Console.WriteLine(Validador.EhMaiorDeIdade(4));

    Console.WriteLine(Validador.EmailValido("merisantana@gmail.com"));
    Console.WriteLine(Validador.EmailValido("merisantanagmail.com"));
    Console.WriteLine(Validador.EmailValido("merisantana@gmail"));
    Console.WriteLine(Validador.EmailValido("merisantanagmail"));

    Usuario usuario = Usuario.CriarUsuario("Merielly", "merielly@gmail.com");
    if (usuario == null)
    {
        Console.WriteLine("Erro");
    }
    Console.WriteLine(usuario.Nome);

   if (Pedido.ValorEhValido(100))
    {
        var pedido = new Pedido(100);
    } else
    {
        Console.WriteLine("Inválido");
    }

    ContaBancaria c1 = new ContaBancaria ("478", "Merielly");
    ContaBancaria c2 = new ContaBancaria ("846", "Walace");

    Console.WriteLine("Titular da Conta 1:");
    Console.WriteLine(c1.Titular);

    Console.WriteLine("Total de Contas Cadastradas");
    Console.WriteLine(ContaBancaria.TotalContas);

    Console.WriteLine("---xxx---");
      
    Console.WriteLine("Titular da Conta 2:");
    Console.WriteLine(c2.Titular);

    Console.WriteLine("Total de Contas Cadastradas");
    Console.WriteLine(ContaBancaria.TotalContas);

    var sessao1 = new SessaoUsuario ("Meri");
    Console.WriteLine(SessaoUsuario.UsuarioAtivo.NomeUsuario);

    var sessao2 = new SessaoUsuario ("Wally");
    Console.WriteLine(SessaoUsuario.UsuarioAtivo.NomeUsuario);

decimal valorEntrada = 150.00m;
if (valorEntrada > 0) 
{
    decimal descontoPrevisto = CalculadoraDesconto.CalcularDescontoPadrao(valorEntrada); 
    var novoPedido = new Pedido(valorEntrada); 

    Console.WriteLine($"Valor: {novoPedido.Valor:C}"); 
    Console.WriteLine($"Desconto calculado: {descontoPrevisto:C}");
} 
else 
{ 
    Console.WriteLine("Valor inválido para processamento.");
}
