using System;

class Libreria
{
    private string[] nombres = new string[0];
    private decimal[] precios = new decimal[0];

    // Función para buscar índice de un libro
    int BuscarIndice(string nombre)
    {
        for (int i = 0; i < nombres.Length; i++)
        {
            if (nombres[i].ToUpper() == nombre.ToUpper())
                return i;
        }
        return -1;
    }

    // Función para registrar un libro
    public void Registrar()
    {
        Console.Clear();
        Console.WriteLine("-> Registrar Libro");
        string nombre;
        decimal precio;

        while (true)
        {
            Console.Write("Nombre: ");
            nombre = Console.ReadLine();
            if (nombre == "")
            {
                Console.WriteLine("Error: nombre vacío");
            }
            else if (BuscarIndice(nombre) != -1)
            {
                Console.WriteLine("Ese libro ya existe");
            }
            else
            {
                break;
            }
        }

        while (true)
        {
            Console.Write("Precio (0-1000): ");
            if (!decimal.TryParse(Console.ReadLine(), out precio) || precio < 0 || precio > 1000)
            {
                Console.WriteLine("Precio inválido");
            }
            else
            {
                break;
            }
        }

        // Crear nuevos arrays con un elemento más
        string[] tempNombres = new string[nombres.Length + 1];
        decimal[] tempPrecios = new decimal[precios.Length + 1];
        for (int i = 0; i < nombres.Length; i++)
        {
            tempNombres[i] = nombres[i];
            tempPrecios[i] = precios[i];
        }
        tempNombres[nombres.Length] = nombre;
        tempPrecios[precios.Length] = precio;
        nombres = tempNombres;
        precios = tempPrecios;

        Console.WriteLine("¡Libro registrado!");
        Console.ReadKey();
    }

    // Función para mostrar libros
    public void Mostrar()
    {
        Console.Clear();
        Console.WriteLine("-> Lista de Libros");
        if (nombres.Length == 0)
        {
            Console.WriteLine("No hay libros registrados");
        }
        else
        {
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine("- " + nombres[i] + " | Precio: " + precios[i]);
            }
        }
        Console.ReadKey();
    }

    // Función para modificar libro
    public void Modificar()
    {
        Console.Clear();
        Console.WriteLine("-> Modificar Libro");
        Console.Write("Nombre a modificar: ");
        string nombreBuscar = Console.ReadLine();

        int indice = BuscarIndice(nombreBuscar);
        if (indice == -1)
        {
            Console.WriteLine("Libro no encontrado");
            Console.ReadKey();
            return;
        }

        Console.Write("Nuevo nombre: ");
        string nuevoNombre = Console.ReadLine();
        Console.Write("Nuevo precio: ");
        decimal nuevoPrecio;
        decimal.TryParse(Console.ReadLine(), out nuevoPrecio);

        nombres[indice] = nuevoNombre;
        precios[indice] = nuevoPrecio;

        Console.WriteLine("¡Libro modificado!");
        Console.ReadKey();
    }

    // Función para eliminar libro
    public void Eliminar()
    {
        Console.Clear();
        Console.WriteLine("-> Eliminar Libro");
        Console.Write("Nombre a eliminar: ");
        string nombreBuscar = Console.ReadLine();

        int indice = BuscarIndice(nombreBuscar);
        if (indice == -1)
        {
            Console.WriteLine("Libro no encontrado");
            Console.ReadKey();
            return;
        }

        string[] tempNombres = new string[nombres.Length - 1];
        decimal[] tempPrecios = new decimal[precios.Length - 1];
        int j = 0;
        for (int i = 0; i < nombres.Length; i++)
        {
            if (i != indice)
            {
                tempNombres[j] = nombres[i];
                tempPrecios[j] = precios[i];
                j++;
            }
        }
        nombres = tempNombres;
        precios = tempPrecios;

        Console.WriteLine("¡Libro eliminado!");
        Console.ReadKey();
    }
}

class Program
{
    static void Main()
    {
        Libreria libreria = new Libreria();
        string[] opciones = { "Registrar", "Mostrar", "Modificar", "Eliminar", "Salir" };
        int seleccion = 0;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Menú de Librería ===");
            for (int i = 0; i < opciones.Length; i++)
            {
                if (i == seleccion)
                    Console.Write("> " + opciones[i]);
                else
                    Console.WriteLine("  " + opciones[i]);
            }

            ConsoleKeyInfo tecla = Console.ReadKey(true);
            if (tecla.Key == ConsoleKey.UpArrow)
            {
                seleccion--;
                if (seleccion < 0) seleccion = opciones.Length - 1;
            }
            else if (tecla.Key == ConsoleKey.DownArrow)
            {
                seleccion++;
                if (seleccion >= opciones.Length) seleccion = 0;
            }
            else if (tecla.Key == ConsoleKey.Enter)
            {
                if (seleccion == 0) libreria.Registrar();
                else if (seleccion == 1) libreria.Mostrar();
                else if (seleccion == 2) libreria.Modificar();
                else if (seleccion == 3) libreria.Eliminar();
                else if (seleccion == 4) break;
            }
        }
    }
}
