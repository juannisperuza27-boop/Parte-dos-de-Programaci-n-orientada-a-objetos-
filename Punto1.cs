class Punto1
{
    public static void Ejecutar()
    {
        var l1 = new Libro("Cien años de soledad", "García Márquez");
        var l2 = new Libro("El coronel no tiene quien le escriba");
        l1.Prestar();
        Console.WriteLine(l1.Descripcion());
        Console.WriteLine(l2.Descripcion());

        var r = new Rectangulo(3, 4);
        Console.WriteLine(r.Area());
        Console.WriteLine(r.Perimetro());

        var a = new Punto(1, 2);
        var b = a;
        var c = a.Clonar();
        a.X = 99;
        Console.WriteLine($"{b.X} {c.X}");
    }
}

class Libro
{
    private string titulo;
    private string autor;
    private bool prestado;

    public Libro(string titulo, string autor)
    {
        this.titulo = titulo;
        this.autor = autor;
    }

    public Libro(string titulo) : this(titulo, "Anónimo") { }

    public void Prestar() => prestado = true;

    public string Descripcion()
    {
        var estado = prestado ? "prestado" : "disponible";
        return $"{titulo} - {autor} [{estado}]";
    }
}

class Rectangulo(double ancho, double alto)
{
    public double Area() => ancho * alto;
    public double Perimetro() => 2 * (ancho + alto);
}

class Punto(int x, int y)
{
    public int X = x;
    public int Y = y;
    public Punto Clonar() => new Punto(X, Y);
}

