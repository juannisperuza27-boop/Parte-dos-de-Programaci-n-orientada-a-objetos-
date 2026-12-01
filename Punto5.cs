class Punto5
{
    public static void Ejecutar()
    {
        Notificador[] canales = [new Email("ana@mail.com"), new Sms("3001234567")];
        foreach (var c in canales)
        {
            c.Notificar("Tu pedido salió");
        }

        IDescontable item = new Camiseta(50_000m);
        Console.WriteLine(item.PrecioConDescuento(20));

        var r = new Robot();
        r.Mover();
        r.Hablar();
    }
}

abstract class Notificador
{
    protected abstract string Canal { get; }
    protected abstract void Enviar(string mensaje);

    public void Notificar(string mensaje)
    {
        Console.WriteLine($"[LOG] Enviando por {Canal}");
        Enviar(mensaje);
    }
}

class Email(string direccion) : Notificador
{
    protected override string Canal => "Email";
    protected override void Enviar(string mensaje) =>
        Console.WriteLine($"Email a {direccion}: {mensaje}");
}

class Sms(string numero) : Notificador
{
    protected override string Canal => "Sms";
    protected override void Enviar(string mensaje) =>
        Console.WriteLine($"Sms a {numero}: {mensaje}");
}

interface IDescontable
{
    decimal Precio { get; }
    decimal PrecioConDescuento(decimal pct) => Precio - Precio * pct / 100;
}

class Camiseta(decimal precio) : IDescontable
{
    public decimal Precio { get; } = precio;
}

interface IMovible { void Mover(); }
interface IHablante { void Hablar(); }

class Robot : IMovible, IHablante
{
    public void Mover() => Console.WriteLine("Avanzo");
    public void Hablar() => Console.WriteLine("Hola, soy Robot");
}