/*
using System;

abstract class Figura
{
    public abstract double CalcularArea();
}

class Circulo : Figura
{
    public double Radio { get; set; }

    public Circulo(double radio)
    {
        Radio = radio;
    }

    public override double CalcularArea()
    {
        return Math.PI * Radio * Radio;
    }
}

class Rectangulo : Figura
{
    public double Base { get; set; }
    public double Altura { get; set; }

    public Rectangulo(double baseR, double altura)
    {
        Base = baseR;
        Altura = altura;
    }

    public override double CalcularArea()
    {
        return Base * Altura;
    }
}

class Programa1
{
    static void Main(string[] args)
    {
        Figura circulo = new Circulo(5);
        Figura rectangulo = new Rectangulo(4, 6);

        Console.WriteLine($"Área del círculo: {circulo.CalcularArea():0.00}");
        Console.WriteLine($"Área del rectángulo: {rectangulo.CalcularArea():0.00}");
    }
}
*/

using System;
using System.Collections.Generic;

class Animal
{
    public virtual void HacerSonido()
    {
        Console.WriteLine("El animal hace un sonido genérico.");
    }
}

class Perro : Animal
{
    public override void HacerSonido()
    {
        Console.WriteLine("El perro ladra: ¡Guau guau!");
    }
}

class Gato : Animal
{
    public override void HacerSonido()
    {
        Console.WriteLine("El gato maúlla: ¡Miau!");
    }
}

class Programa2
{
    static void Main(string[] args)
    {
        List<Animal> animales = new List<Animal>()
        {
            new Perro(),
            new Gato(),
            new Animal()
        };

        Console.WriteLine("Demostración de polimorfismo:");
        foreach (Animal animal in animales)
        {
            animal.HacerSonido(); // Se ejecuta el método correspondiente
        }
    }
}
