using System;
using System.Collections.Generic;

namespace BibliotecaConsola
{
    class Program
    {
        // ----- Estructuras -----
        static List<Libro> libros = new List<Libro>();
        static List<Usuario> usuarios = new List<Usuario>();
        static Stack<string> historialPrestamos = new Stack<string>();
        static Queue<string> colaSolicitudes = new Queue<string>();
        static string[] categorias = { "Ficción", "No Ficción", "Ciencia", "Historia", "Tecnología" };

        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE GESTIÓN DE BIBLIOTECA ===");
                Console.WriteLine("1. Registrar libro");
                Console.WriteLine("2. Registrar usuario");
                Console.WriteLine("3. Listar libros");
                Console.WriteLine("4. Listar usuarios");
                Console.WriteLine("5. Prestar libro");
                Console.WriteLine("6. Ver historial de préstamos");
                Console.WriteLine("7. Solicitud en cola");
                Console.WriteLine("8. Ver categorías");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine() ?? "0");

                switch (opcion)
                {
                    case 1: RegistrarLibro(); break;
                    case 2: RegistrarUsuario(); break;
                    case 3: ListarLibros(); break;
                    case 4: ListarUsuarios(); break;
                    case 5: PrestarLibro(); break;
                    case 6: VerHistorial(); break;
                    case 7: GestionarCola(); break;
                    case 8: MostrarCategorias(); break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }

        // ----- Funciones -----
        static void RegistrarLibro()
        {
            Console.Write("Ingrese título del libro: ");
            string titulo = Console.ReadLine();
            Console.Write("Ingrese autor del libro: ");
            string autor = Console.ReadLine();
            libros.Add(new Libro { Titulo = titulo, Autor = autor, Disponible = true });
            Console.WriteLine("Libro registrado correctamente.");
        }

        static void RegistrarUsuario()
        {
            Console.Write("Ingrese nombre del usuario: ");
            string nombre = Console.ReadLine();
            usuarios.Add(new Usuario { Nombre = nombre });
            Console.WriteLine("Usuario registrado correctamente.");
        }

        static void ListarLibros()
        {
            Console.WriteLine("=== Lista de libros ===");
            if (libros.Count == 0)
            {
                Console.WriteLine("No hay libros registrados.");
                return;
            }
            int i = 1;
            foreach (var libro in libros)
            {
                Console.WriteLine($"{i++}. {libro.Titulo} - {libro.Autor} - {(libro.Disponible ? "Disponible" : "Prestado")}");
            }
        }

        static void ListarUsuarios()
        {
            Console.WriteLine("=== Lista de usuarios ===");
            if (usuarios.Count == 0)
            {
                Console.WriteLine("No hay usuarios registrados.");
                return;
            }
            int i = 1;
            foreach (var usuario in usuarios)
            {
                Console.WriteLine($"{i++}. {usuario.Nombre}");
            }
        }

        static void PrestarLibro()
        {
            ListarLibros();
            Console.Write("Seleccione número del libro a prestar: ");
            int num = int.Parse(Console.ReadLine() ?? "0") - 1;

            if (num >= 0 && num < libros.Count)
            {
                if (libros[num].Disponible)
                {
                    ListarUsuarios();
                    Console.Write("Seleccione número del usuario: ");
                    int numUser = int.Parse(Console.ReadLine() ?? "0") - 1;

                    if (numUser >= 0 && numUser < usuarios.Count)
                    {
                        libros[num].Disponible = false;
                        string registro = $"{usuarios[numUser].Nombre} prestó '{libros[num].Titulo}'";
                        historialPrestamos.Push(registro);
                        Console.WriteLine("Préstamo registrado correctamente.");
                    }
                }
                else
                {
                    Console.WriteLine("Libro no disponible, agregado a la cola de solicitudes.");
                    colaSolicitudes.Enqueue(libros[num].Titulo);
                }
            }
        }

        static void VerHistorial()
        {
            Console.WriteLine("=== Historial de préstamos ===");
            if (historialPrestamos.Count == 0)
            {
                Console.WriteLine("No hay préstamos registrados.");
                return;
            }
            foreach (var h in historialPrestamos)
            {
                Console.WriteLine(h);
            }
        }

        static void GestionarCola()
        {
            Console.WriteLine("=== Cola de solicitudes ===");
            if (colaSolicitudes.Count == 0)
            {
                Console.WriteLine("No hay solicitudes pendientes.");
                return;
            }
            foreach (var solicitud in colaSolicitudes)
            {
                Console.WriteLine($"Solicitud pendiente: {solicitud}");
            }
        }

        static void MostrarCategorias()
        {
            Console.WriteLine("=== Categorías disponibles (Array) ===");
            for (int i = 0; i < categorias.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {categorias[i]}");
            }
        }
    }

    // ----- Clases auxiliares -----
    class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public bool Disponible { get; set; }
    }

    class Usuario
    {
        public string Nombre { get; set; }
    }
}
