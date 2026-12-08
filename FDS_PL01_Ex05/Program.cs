using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

decimal estudante = 0m;
decimal urgente = 12m;
decimal preco = 0m;
decimal desconto = 0.1m;

Console.WriteLine("Escolha um Serviço.");
Console.WriteLine("1 - Diagnóstico => 18,00 €");
Console.WriteLine("2 - Configuração => 25,00 €");
Console.WriteLine("3 - Instalação => 40,00 €");
Console.WriteLine("Digite uma Opção:");

if (!int.TryParse(Console.ReadLine(), out int opcao) || opcao < 1 || opcao > 3)
{
   Console.WriteLine("Opção inválida, Escreva um inteiro (1 - 3).");
   return;
}

Console.WriteLine("Você é Estudante (S/N)?");
string resposta = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
if (resposta != "S" && resposta != "N")
{
   Console.WriteLine("Erro em Estudante, Terminando o Programa, Escreva (S/N).");
   return;
}
if (resposta == "N")
{
   desconto = 0;
}

Console.WriteLine("Precisa de Urgência (S/N)?");
resposta = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
if (resposta != "S" && resposta != "N")
{
   Console.WriteLine("Erro em Urgência, Terminando o Programa, Escreva (S/N).");
   return;
}
if (resposta == "N")
{
   urgente = 0;
}

switch (opcao)
{
   case 1:
      preco = 18m;
      break;
   case 2:
      preco = 25m;
      break;
   case 3:
      preco = 40m;
      break;
}

estudante = preco * desconto;
decimal total = (preco - estudante) + urgente;

Console.WriteLine($"Preço Base: {preco:C2}");
Console.WriteLine($"Desconto Estudante: {estudante:C2}");
Console.WriteLine($"Urgência: {urgente:C2}");
Console.WriteLine($"Total a Pagar: {total:C2}");