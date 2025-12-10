using System;
using System.Collections.Generic;

namespace BibliotecaConGrafos
{
    class Program
    {
        // ----- Estructuras -----
        static List<Libro> libros = new List<Libro>();                  // Libros almacenados
        static ArbolUsuarios arbolUsuarios = new ArbolUsuarios();       // Árbol binario de usuarios
        static ArbolProveedores arbolProveedores = new ArbolProveedores(); // Árbol binario de proveedores
        static Stack<string> historialPrestamos = new Stack<string>();  // Pila de historial de préstamos
        static Queue<string> colaSolicitudes = new Queue<string>();     // Cola de solicitudes
        static GrafoBiblioteca grafoBiblioteca = new GrafoBiblioteca(); // Grafo de relaciones usuario-libro
        static string[] categorias = { "Ficción", "No Ficción", "Ciencia", "Historia", "Tecnología" }; // Array

        static void Main(string[] args)
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE GESTIÓN DE BIBLIOTECA (ÁRBOLES + GRAFOS) ===");
                Console.WriteLine("1. Registrar libro");
                Console.WriteLine("2. Registrar usuario (Árbol)");
                Console.WriteLine("3. Listar libros");
                Console.WriteLine("4. Listar usuarios (Inorden)");
                Console.WriteLine("5. Registrar proveedor");
                Console.WriteLine("6. Listar proveedores");
                Console.WriteLine("7. Prestar libro (Grafo)");
                Console.WriteLine("8. Devolver libro (Elimina relación del grafo)");
                Console.WriteLine("9. Ver historial de préstamos");
                Console.WriteLine("10. Ver solicitudes en cola");
                Console.WriteLine("11. Ver categorías");
                Console.WriteLine("12. Ver relaciones Usuario ↔ Libro (Listar Grafo)");
                Console.WriteLine("13. Ver libros prestados por usuario");
                Console.WriteLine("0. Salir");
                Console.Write("\nSeleccione una opción: ");
                opcion = int.Parse(Console.ReadLine() ?? "0");

                switch (opcion)
                {
                    case 1: RegistrarLibro(); break;
                    case 2: RegistrarUsuario(); break;
                    case 3: ListarLibros(); break;
                    case 4: ListarUsuarios(); break;
                    case 5: RegistrarProveedor(); break;
                    case 6: ListarProveedores(); break;
                    case 7: PrestarLibro(); break;
                    case 8: DevolverLibro(); break;
                    case 9: VerHistorial(); break;
                    case 10: VerCola(); break;
                    case 11: MostrarCategorias(); break;
                    case 12: grafoBiblioteca.MostrarRelaciones(); break;
                    case 13: BuscarLibrosPorUsuario(); break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }

        // ----- FUNCIONES -----

        // Registro de libros
        static void RegistrarLibro()
        {
            Console.Write("\nIngrese título del libro: ");
            string titulo = Console.ReadLine();
            Console.Write("Ingrese autor del libro: ");
            string autor = Console.ReadLine();
            libros.Add(new Libro { Titulo = titulo, Autor = autor, Disponible = true });
            Console.WriteLine("\n✅ Libro registrado correctamente.");
        }

        // Registro de usuarios con Árbol Binario
        static void RegistrarUsuario()
        {
            Console.Write("\nIngrese nombre del usuario: ");
            string nombre = Console.ReadLine();

            Usuario nuevo = new Usuario { Nombre = nombre };
            arbolUsuarios.Insertar(nuevo);

            Console.WriteLine("✅ Usuario registrado correctamente en el árbol.");
        }

        // Registro de proveedores con Árbol Binario
        static void RegistrarProveedor()
        {
            Console.Write("\nIngrese nombre del proveedor: ");
            string nombre = Console.ReadLine();
            Console.Write("Ingrese contacto del proveedor: ");
            string contacto = Console.ReadLine();

            arbolProveedores.Insertar(new Proveedor { Nombre = nombre, Contacto = contacto });
            Console.WriteLine("✅ Proveedor registrado correctamente en el árbol.");
        }

        // Listado de libros (List)
        static void ListarLibros()
        {
            Console.WriteLine("\n=== Lista de libros ===");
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

        // Listado de usuarios (Inorden)
        static void ListarUsuarios()
        {
            Console.WriteLine("\n=== Lista de usuarios (Árbol Binario - Inorden) ===");
            if (arbolUsuarios.Raiz == null)
            {
                Console.WriteLine("No hay usuarios registrados.");
                return;
            }
            arbolUsuarios.MostrarInorden(arbolUsuarios.Raiz);
        }

        // Listado de proveedores (Inorden)
        static void ListarProveedores()
        {
            Console.WriteLine("\n=== Lista de proveedores (Árbol Binario - Inorden) ===");
            if (arbolProveedores.Raiz == null)
            {
                Console.WriteLine("No hay proveedores registrados.");
                return;
            }
            arbolProveedores.MostrarInorden(arbolProveedores.Raiz);
        }

        // Préstamo de libros
        static void PrestarLibro()
        {
            if (libros.Count == 0)
            {
                Console.WriteLine("\nNo hay libros registrados.");
                return;
            }
            Console.Write("\nIngrese título del libro a prestar: ");
            string titulo = Console.ReadLine();

            Libro libro = libros.Find(l => l.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase));
            if (libro == null)
            {
                Console.WriteLine("\n❌ Libro no encontrado.");
                return;
            }
            if (!libro.Disponible)
            {
                Console.WriteLine("\n⚠️ Libro no disponible. Se agregó a la cola de solicitudes.");
                colaSolicitudes.Enqueue(libro.Titulo);
                return;
            }
            Console.Write("\nIngrese nombre del usuario que realiza el préstamo: ");
            string nombreUsuario = Console.ReadLine();
            Usuario usuario = arbolUsuarios.Buscar(nombreUsuario);

            if (usuario == null)
            {
                Console.WriteLine("\n❌ Usuario no registrado.");
                return;
            }
            libro.Disponible = false;
            string registro = $"{usuario.Nombre} prestó '{libro.Titulo}'";
            historialPrestamos.Push(registro);
            Console.WriteLine("\n✅ Préstamo registrado correctamente.");

            // Crear relación en el grafo
            grafoBiblioteca.AgregarUsuario(usuario.Nombre);
            grafoBiblioteca.AgregarRelacion(usuario.Nombre, libro.Titulo);
        }

        // Devolución de libros
        static void DevolverLibro()
        {
            Console.Write("\nIngrese título del libro a devolver: ");
            string titulo = Console.ReadLine();
            Libro libro = libros.Find(l => l.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase));

            if (libro == null)
            {
                Console.WriteLine("\n❌ Libro no encontrado.");
                return;
            }

            if (libro.Disponible)
            {
                Console.WriteLine("\n⚠️ El libro ya estaba disponible.");
                return;
            }

            Console.Write("\nIngrese nombre del usuario que devuelve el libro: ");
            string nombreUsuario = Console.ReadLine();

            libro.Disponible = true;
            Console.WriteLine("\n✅ Libro devuelto correctamente.");

            // Eliminar relación del grafo
            grafoBiblioteca.EliminarRelacion(nombreUsuario, libro.Titulo);

            // Revisar si alguien lo solicitó
            if (colaSolicitudes.Count > 0)
            {
                string siguiente = colaSolicitudes.Dequeue();
                Console.WriteLine($"📚 El libro '{siguiente}' estaba solicitado y ahora está disponible.");
            }
        }

        // Historial (Stack)
        static void VerHistorial()
        {
            Console.WriteLine("\n=== Historial de préstamos ===");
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

        // Cola de solicitudes
        static void VerCola()
        {
            Console.WriteLine("\n=== Solicitudes en cola ===");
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

        // Categorías (Array)
        static void MostrarCategorias()
        {
            Console.WriteLine("\n=== Categorías disponibles ===");
            for (int i = 0; i < categorias.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {categorias[i]}");
            }
        }

        // Buscar libros por usuario (grafo)
        static void BuscarLibrosPorUsuario()
        {
            Console.Write("\nIngrese nombre del usuario: ");
            string usuario = Console.ReadLine();
            grafoBiblioteca.MostrarLibrosPorUsuario(usuario);
        }
    }

    // ----- CLASES AUXILIARES -----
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

    class Proveedor
    {
        public string Nombre { get; set; }
        public string Contacto { get; set; }
    }

    // ----- ÁRBOL DE USUARIOS -----
    class NodoUsuario
    {
        public Usuario Usuario { get; set; }
        public NodoUsuario Izquierdo { get; set; }
        public NodoUsuario Derecho { get; set; }

        public NodoUsuario(Usuario usuario)
        {
            Usuario = usuario;
            Izquierdo = Derecho = null;
        }
    }

    class ArbolUsuarios
    {
        public NodoUsuario Raiz { get; set; }

        public void Insertar(Usuario usuario)
        {
            Raiz = InsertarRec(Raiz, usuario);
        }

        private NodoUsuario InsertarRec(NodoUsuario nodo, Usuario usuario)
        {
            if (nodo == null)
                return new NodoUsuario(usuario);

            if (string.Compare(usuario.Nombre, nodo.Usuario.Nombre, true) < 0)
                nodo.Izquierdo = InsertarRec(nodo.Izquierdo, usuario);
            else
                nodo.Derecho = InsertarRec(nodo.Derecho, usuario);

            return nodo;
        }

        public void MostrarInorden(NodoUsuario nodo)
        {
            if (nodo != null)
            {
                MostrarInorden(nodo.Izquierdo);
                Console.WriteLine($"👤 {nodo.Usuario.Nombre}");
                MostrarInorden(nodo.Derecho);
            }
        }

        public Usuario Buscar(string nombre)
        {
            NodoUsuario actual = Raiz;
            while (actual != null)
            {
                int comp = string.Compare(nombre, actual.Usuario.Nombre, true);
                if (comp == 0)
                    return actual.Usuario;
                else if (comp < 0)
                    actual = actual.Izquierdo;
                else
                    actual = actual.Derecho;
            }
            return null;
        }
    }

    // ----- ÁRBOL DE PROVEEDORES -----
    class NodoProveedor
    {
        public Proveedor Proveedor { get; set; }
        public NodoProveedor Izquierdo { get; set; }
        public NodoProveedor Derecho { get; set; }

        public NodoProveedor(Proveedor proveedor)
        {
            Proveedor = proveedor;
            Izquierdo = Derecho = null;
        }
    }

    class ArbolProveedores
    {
        public NodoProveedor Raiz { get; set; }

        public void Insertar(Proveedor proveedor)
        {
            Raiz = InsertarRec(Raiz, proveedor);
        }

        private NodoProveedor InsertarRec(NodoProveedor nodo, Proveedor proveedor)
        {
            if (nodo == null)
                return new NodoProveedor(proveedor);

            if (string.Compare(proveedor.Nombre, nodo.Proveedor.Nombre, true) < 0)
                nodo.Izquierdo = InsertarRec(nodo.Izquierdo, proveedor);
            else
                nodo.Derecho = InsertarRec(nodo.Derecho, proveedor);

            return nodo;
        }

        public void MostrarInorden(NodoProveedor nodo)
        {
            if (nodo != null)
            {
                MostrarInorden(nodo.Izquierdo);
                Console.WriteLine($"🏢 {nodo.Proveedor.Nombre} - {nodo.Proveedor.Contacto}");
                MostrarInorden(nodo.Derecho);
            }
        }

        public Proveedor Buscar(string nombre)
        {
            NodoProveedor actual = Raiz;
            while (actual != null)
            {
                int comp = string.Compare(nombre, actual.Proveedor.Nombre, true);
                if (comp == 0)
                    return actual.Proveedor;
                else if (comp < 0)
                    actual = actual.Izquierdo;
                else
                    actual = actual.Derecho;
            }
            return null;
        }
    }

    // ----- GRAFO DE RELACIONES -----
    class GrafoBiblioteca
    {
        private Dictionary<string, List<string>> relaciones = new Dictionary<string, List<string>>();

        public void AgregarUsuario(string nombre)
        {
            if (!relaciones.ContainsKey(nombre))
                relaciones[nombre] = new List<string>();
        }

        public void AgregarRelacion(string usuario, string libro)
        {
            if (!relaciones.ContainsKey(usuario))
                relaciones[usuario] = new List<string>();

            if (!relaciones[usuario].Contains(libro))
                relaciones[usuario].Add(libro);
        }

        public void EliminarRelacion(string usuario, string libro)
        {
            if (relaciones.ContainsKey(usuario))
                relaciones[usuario].Remove(libro);
        }

        public void MostrarRelaciones()
        {
            Console.WriteLine("\n=== Relaciones Usuarios ↔ Libros (Grafo) ===");
            if (relaciones.Count == 0)
            {
                Console.WriteLine("No existen relaciones registradas.");
                return;
            }
            foreach (var kvp in relaciones)
            {
                Console.WriteLine($"👤 {kvp.Key} → {string.Join(", ", kvp.Value)}");
            }
        }

        public void MostrarLibrosPorUsuario(string usuario)
        {
            if (relaciones.ContainsKey(usuario))
            {
                Console.WriteLine($"\n📚 Libros prestados por {usuario}:");
                foreach (var libro in relaciones[usuario])
                    Console.WriteLine($"- {libro}");
            }
            else
            {
                Console.WriteLine($"\n❌ El usuario {usuario} no tiene préstamos registrados.");
            }
        }
    }
}
