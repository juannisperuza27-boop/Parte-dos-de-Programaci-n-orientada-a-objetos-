var gato = new Mascota("Misu", 3);
gato.Presentarse();

Console.WriteLine(new Saludo().Decir("Ana"));
Punto1.Ejecutar();
Punto2.Ejecutar();
Punto3.Ejecutar();
Punto4.Ejecutar();
Punto5.Ejecutar();
Punto6.Ejecutar();
class Mascota(string nombre, int edad)
{
    public void Presentarse() =>
        Console.WriteLine($"Soy {nombre} y tengo {edad} años.");
}

class Saludo
{
    public string Decir(string nombre) => $"Hola, {nombre}";
}