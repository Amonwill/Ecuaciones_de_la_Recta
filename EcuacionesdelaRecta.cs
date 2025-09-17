// Programa que halla la ecuacion vectorial, simetrica y parametrica de una recta en el espacio 3D
// Creado por: Cruz Hernandez William
// GitHub: Amonill
// Fecha: 2022
// Esime Culhuacan
// Calculo vectorial

using System;

// se define la clase Recta
class Recta1
{
    // se definen las variables para la clase
    private int x, xx, xxx, y, yy, yyy, z, zz, zzz;

    // se definen los metodos para la clase

    // metodo para asignar el vector director
    public void AsignarVD()
    {
        // se piden los valores del vector director
        Console.WriteLine("Ingresa x del vector director:");
        xx = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingresa y del vector director:");
        yy = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingresa z del vector director:");
        zz = int.Parse(Console.ReadLine());
    }

    // metodo para ingresar el punto 1
    public void IngresarP1()
    {
        // se piden los valores del punto
        Console.WriteLine("Ingresa x del punto:");
        x = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingresa y del punto:");
        y = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese z del punto:");
        z = int.Parse(Console.ReadLine());
    }

    // metodo para ingresar el punto 2
    public void IngresarP2()
    {
        // se piden los valores del punto 2
        Console.WriteLine("Ingresa x del punto2:");
        xxx = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingresa y del punto2:");
        yyy = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese z del punto2:");
        zzz = int.Parse(Console.ReadLine());
    }

    // metodo para calcular el vector director a partir de dos puntos
    public void DosPuntos()
    {
        IngresarP1();
        IngresarP2();
        xx = xxx - x;
        yy = yyy - y;
        zz = zzz - z;
    }

    // metodo para calcular la ecuacion de la recta a partir de un punto y un vector director
    public void Normal()
    {
        IngresarP1();
        AsignarVD();
    }

    // metodo para mostrar la ecuacion vectorial, parametrica y simetrica
    public void Vectorial()
    {
        Console.WriteLine($"Ecuacion Vectorial:\nf(x,y,z)=({x},{y},{z})+t({xx},{yy},{zz}).");
    }

    // metodo para mostrar la ecuacion parametrica
    public void Parametrica()
    {
        Console.WriteLine($"Ecuacion parametrica:\nx = {x} + t*{xx}\nY = {y} + t*{yy}\nZ = {z} + t*{zz}");
    }

    // metodo para mostrar la ecuacion simetrica
    public void Simetrica()
    {
        Console.WriteLine($"Ecuacion simetrica:\n(x - {x})/{xx} = (y - {y})/{yy} = (z - {z})/{zz}");
    }
}

// clase principal
class EcuacionesdelaRecta
{
    static void Main(string[] args)
    {
        Recta1 recta = new Recta1();
        int op;

        do
        {
            // despliegue de menu de opciones
            Console.WriteLine("Hallar la ecuacion vectorial, simetrica y parametrica con:");
            Console.WriteLine("1. Dos puntos.");
            Console.WriteLine("2. Punto y Vector Director.");
            Console.WriteLine("3. Salir.");
            Console.Write("Opcion: ");

            // lectura de variable op, necesaria para poder iniciar la sentencia switch
            op = int.Parse(Console.ReadLine());

            // sentencia switch inicializado con valor de op
            switch (op)
            {
                case 1:
                    recta.DosPuntos();
                    Console.WriteLine();
                    recta.Vectorial();
                    Console.WriteLine();
                    recta.Parametrica();
                    Console.WriteLine();
                    recta.Simetrica();
                    Console.WriteLine();
                    break;
                case 2:
                    recta.Normal();
                    Console.WriteLine();
                    recta.Vectorial();
                    Console.WriteLine();
                    recta.Parametrica();
                    Console.WriteLine();
                    recta.Simetrica();
                    Console.WriteLine();
                    break;
                case 3:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    break;
            }
        } while (op != 3);
    }
}