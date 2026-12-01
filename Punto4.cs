class Punto4
{
    public static void Ejecutar()
    {
        List<Figura> figuras = [new Figura(), new RectanguloFigura(2, 3), new Triangulo(4, 5)];
        foreach (var f in figuras)
        {
            Console.WriteLine($"{f.Nombre()}: {f.Area()}");
        }

        Console.WriteLine(Describir(42));
        Console.WriteLine(Describir("hola"));
        Console.WriteLine(Describir(null));
        Console.WriteLine(Describir(3.5));

        Console.WriteLine(new Producto("Café", 4500));
    }

    static string Describir(object? o) => o switch
    {
        int n => $"entero {n}",
        string s => $"texto {s}",
        null => "nada",
        _ => "otro"
    };
}

class Figura
{
    public virtual string Nombre() => "Figura genérica";
    public virtual double Area() => 0;
}

class RectanguloFigura(double ancho, double alto) : Figura
{
    public override string Nombre() => "Rectángulo";
    public override double Area() => ancho * alto;
}

class Triangulo(double b, double h) : Figura
{
    public override string Nombre() => "Triángulo";
    public override double Area() => b * h / 2;
}

class Producto(string nombre, decimal precio)
{
    public override string ToString() => $"{nombre} - {precio}";
}