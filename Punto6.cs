class Punto6
{
    public static void Ejecutar()
    {
        var carrito = new Carrito();
        carrito.Agregar("Café", 4500m);
        carrito.Agregar("Pan", 2500m);
        Console.WriteLine($"{carrito.Items.Count} ítems, total {carrito.Total}");

        new Servicio(new ConsoleLogger()).Ejecutar();
    }
}

record Item(string Nombre, decimal Precio);

class Carrito
{
    private readonly List<Item> items = [];

    public IReadOnlyList<Item> Items => items;
    public decimal Total => items.Sum(i => i.Precio);

    public void Agregar(string nombre, decimal precio) =>
        items.Add(new Item(nombre, precio));
}

interface ILogger { void Log(string mensaje); }

class ConsoleLogger : ILogger
{
    public void Log(string mensaje) => Console.WriteLine("LOG: " + mensaje);
}

class Servicio(ILogger logger)
{
    public void Ejecutar() => logger.Log("Ejecutando");
}