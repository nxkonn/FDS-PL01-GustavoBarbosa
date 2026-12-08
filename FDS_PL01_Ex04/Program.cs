Console.WriteLine("Escolha um equipamento.");
Console.WriteLine("1 - Computador\n2 - Portátil\n3 - Impressora\nDigite uma Opção:");
if (!int.TryParse(Console.ReadLine(), out int opcao))
{
   Console.WriteLine("Opção inválida, Escreva um inteiro ( 1 - 3).");
   return;
}
switch (opcao)
{
   case 1:
      Console.WriteLine("Você escolheu Computador.");
      break;
   case 2:
      Console.WriteLine("Você escolheu Portátil.");
      break;
   case 3:
      Console.WriteLine("Você escolheu Impressora.");
      break;
   default:
      Console.WriteLine("Opção inválida.");
      break;
}