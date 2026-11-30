class Punto3
{
    public static void Ejecutar()
    {
        Console.WriteLine(new Auto("ABC123", 4).Detalle());
        Console.WriteLine(new Moto("XYZ987").Detalle());

        var g = new Gerente("Ana", 5_000_000m, 800_000m);
        Console.WriteLine($"{g.Nombre}: {g.Total()}");

        var p = new Perro("Rex", "Labrador");
        Console.WriteLine($"{p.Nombre} ({p.Raza})");
    }
}

class Vehiculo(string placa)
{
    protected string Placa { get; } = placa;
    public string Describir() => $"Vehículo {Placa}";
}

class Auto(string placa, int puertas) : Vehiculo(placa)
{
    public string Detalle() => $"{Describir()} con {puertas} puertas";
}

class Moto(string placa) : Vehiculo(placa)
{
    public string Detalle() => $"{Describir()} de dos ruedas";
}

class Empleado(string nombre, decimal salario)
{
    public string Nombre { get; } = nombre;
    public decimal Salario { get; } = salario;
}

sealed class Gerente(string nombre, decimal salario, decimal bono)
    : Empleado(nombre, salario)
{
    public decimal Total() => Salario + bono;
}

class Animal
{
    public string Nombre { get; }
    public Animal(string nombre) { Nombre = nombre; }
}

class Perro : Animal
{
    public string Raza { get; }
    public Perro(string nombre, string raza) : base(nombre)
    {
        Raza = raza;
    }
}