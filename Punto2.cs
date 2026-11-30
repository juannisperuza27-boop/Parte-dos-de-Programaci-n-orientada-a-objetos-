class Punto2
{
    public static void Ejecutar()
    {
        var cuenta = new CuentaBancaria { Titular = "  Laura Gómez  " };
        cuenta.Depositar(500_000m);
        bool ok = cuenta.Retirar(700_000m);
        Console.WriteLine($"{cuenta.Titular}|{cuenta.Saldo}|{ok}");
        cuenta.Retirar(200_000m);
        Console.WriteLine(cuenta.Saldo);

        var t = new Temperatura { Celsius = 100 };
        Console.WriteLine(t.Fahrenheit);

        var u = new Usuario { Email = "a@b.co" };
        Console.WriteLine($"{u.Email} {u.Rol}");
    }
}

class CuentaBancaria
{
    public string Titular
    {
        get;
        set => field = value?.Trim() ?? "";
    } = "";

    public decimal Saldo { get; private set; }

    public void Depositar(decimal monto)
    {
        if (monto <= 0)
            throw new ArgumentException("El monto debe ser positivo");
        Saldo += monto;
    }

    public bool Retirar(decimal monto)
    {
        if (monto <= 0 || monto > Saldo) return false;
        Saldo -= monto;
        return true;
    }
}

class Temperatura
{
    public double Celsius
    {
        get;
        set
        {
            if (value < -273.15)
                throw new ArgumentOutOfRangeException(nameof(value));
            field = value;
        }
    }

    public double Fahrenheit => Celsius * 9 / 5 + 32;
}

class Usuario
{
    public required string Email { get; init; }
    public string Rol { get; init; } = "invitado";
}