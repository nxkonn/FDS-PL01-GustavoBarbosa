Console.WriteLine("Programa para Saber se é Maior de Idade.");
Console.WriteLine("Digite sua Idade: ");
if (!int.TryParse(Console.ReadLine(), out int idade))
{
   Console.WriteLine("Valor Inválido, Encerrando programa...");
   return;
}
if (idade < 0 || idade > 120)
{
   Console.WriteLine("Idade fora do intervalo 0 - 120.");
   return;
}
if (idade >= 18)
   Console.WriteLine("Maior de Idade.");
else
   Console.WriteLine("Menor de Idade.");