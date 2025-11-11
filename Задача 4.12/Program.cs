
Console.Write("Введите радиус круга: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину стороны квадрата: ");
double b = Convert.ToDouble(Console.ReadLine());

double t;
t = 3.14 * Math.Pow(a, 2);
double z = Math.Round(t, 2);
double f;
f = Math.Pow(b, 2);
double g = Math.Round(f, 2);

if (z > g)
{
    Console.WriteLine($"Площадь круга больше.");
}
else if (g > z)
{
    Console.WriteLine($"Площадь квадрата больше.");
}