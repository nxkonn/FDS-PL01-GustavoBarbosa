using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

decimal subtotal = 0.00m;
decimal total = 0.00m;
decimal desconto;

Console.WriteLine("Iniciando Programa de Orçamento de Material");
Console.WriteLine("Digite o Preço Unitário (1 - 500): ");
if (!decimal.TryParse(Console.ReadLine(), out decimal preco))
{
   Console.WriteLine("Valor Inválido.");
   return;
} 
if (preco < 1 || preco > 500)
{
   Console.WriteLine("Valor fora do Intervalo (1 - 500).");
   return;
}
Console.WriteLine("Digite uma Quantidade (1 - 20): ");
if (!int.TryParse(Console.ReadLine(), out int quantidade))
{
   Console.WriteLine("Valor Inválido.");
   return;
} 
if (quantidade < 1 || quantidade > 20)
{
   Console.WriteLine("Valor fora do Intervalo (1 - 20).");
   return;
}

subtotal = preco * quantidade;
if (subtotal >= 100)
{
   desconto = subtotal * 0.10m;
   total = subtotal - desconto;
}
else
{
   total = subtotal;
   desconto = 0.00m;
}

Console.WriteLine($"Subtotal: {subtotal:C}");
Console.WriteLine($"Desconto: {desconto:C}");
Console.WriteLine($"Total: {total:C}");