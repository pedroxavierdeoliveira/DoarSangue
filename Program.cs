int idade;

Console.WriteLine("digite a sua idade: ");
idade = Convert.ToInt32(Console.ReadLine());

if (idade >= 18 && idade <= 67)
{
    Console.WriteLine("voce pode doar sangue.");
}
else
{
    Console.WriteLine("voce não pode doar sangue.");
}