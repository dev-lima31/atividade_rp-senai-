using Questao3;

Retangulo r1 = new Retangulo();
Circulo c1 = new Circulo();

Console.WriteLine("Deseja calcular que tipo de forma geométrica?");
Console.WriteLine("1-Retângulo");
Console.WriteLine("2-Círculo");
Console.WriteLine("Digite sua entrada: ");
int poss1 = int.Parse(Console.ReadLine());

if (poss1 == 1)
{
    Console.WriteLine("Deseja calcular a área ou o perímetro da forma geométrica?");
    Console.WriteLine("1-Área");
    Console.WriteLine("2-Perímetro");
    Console.WriteLine("Digite sua entrada: ");
    int poss2 = int.Parse(Console.ReadLine());
    if (poss2 == 1)
    {
        Console.WriteLine("Digite a largura do seu retângulo(em metros):");
        double l1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite a largura do seu retângulo(em metros):");
        double l2 = double.Parse(Console.ReadLine());
        r1.TransporValorRetangulo(l1, l2);
        r1.CalcularArea();
    }
    else if (poss2 == 2)
    {
        Console.WriteLine("Digite a largura do seu retângulo(em metros):");
        double l1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite a largura do seu retângulo(em metros):");
        double l2 = double.Parse(Console.ReadLine());
        r1.TransporValorRetangulo(l1, l2);
        r1.CalcularPerimetro();
    }
    else
    {
        Console.WriteLine("Erro");
        
    }
}
else if (poss1 == 2)
{
    Console.WriteLine("Deseja calcular a área ou o perímetro da forma geométrica?");
    Console.WriteLine("1-Área");
    Console.WriteLine("2-Perímetro");
    Console.WriteLine("Digite sua entrada: ");
    int poss3 = int.Parse(Console.ReadLine());
    if (poss3 == 1)
    {
        Console.WriteLine("Insira o raio do seu círculo:");
        double raio = double.Parse(Console.ReadLine());
        c1.TransporValorCirculo(raio);
        c1.CalcularArea();
    }
    else if (poss3 == 2)
    {
        Console.WriteLine("Insira o raio do seu círculo:");
        double raio = double.Parse(Console.ReadLine());
        c1.TransporValorCirculo(raio);
        c1.CalcularPerimetro();
    }
    else
    {
        Console.WriteLine("Erro");
    }
}
else
{
    Console.WriteLine("Erro");
}