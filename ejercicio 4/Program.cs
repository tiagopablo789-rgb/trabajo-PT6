using System;

namespace SistemaDeBiblioteca
{
    // 1. CREAMOS EL MOLDE DEL LIBRO
    class Libro
    {
        // Atributos privados
        private string titulo;
        private string autor;
        private int cantidadPaginas;
        private int anioPublicacion;

        // Constructor
        public Libro(string t, string a, int cp, int ap)
        {
            titulo = t;
            autor = a;
            cantidadPaginas = cp;
            anioPublicacion = ap;
        }

        // --- Getters ---
        public string GetTitulo() { return titulo; }
        public string GetAutor() { return autor; }
        public int GetCantidadPaginas() { return cantidadPaginas; }
        public int GetAnioPublicacion() { return anioPublicacion; }

        // --- Setters ---
        public void SetTitulo(string t) { titulo = t; }
        public void SetAutor(string a) { autor = a; }
        public void SetCantidadPaginas(int cp) { cantidadPaginas = cp; }
        public void SetAnioPublicacion(int ap) { anioPublicacion = ap; }
    }

    // 2. CREAMOS EL MOLDE DE LA BIBLIOTECA
    class Biblioteca
    {
        private string nombre;
        private string direccion;

        // Creamos un arreglo de tamaño 4 para guardar los libros
        private Libro[] libros = new Libro[4];

        // Esta variable nos sirve como contador para saber cuántos lugares ocupamos
        private int cantidadAgregados = 0;

        // Constructor de la biblioteca
        public Biblioteca(string n, string d)
        {
            nombre = n;
            direccion = d;
        }

        // Método: agregarLibro (Recibe un OBJETO Libro entero por parámetro)
        public void agregarLibro(Libro nuevoLibro)
        {
            // Verificamos si todavía hay espacio (si el contador es menor a 4)
            if (cantidadAgregados < 4)
            {
                // Guardamos el libro en la posición actual y sumamos 1 al contador
                libros[cantidadAgregados] = nuevoLibro;
                cantidadAgregados++;
                Console.WriteLine("  -> Libro '" + nuevoLibro.GetTitulo() + "' agregado con éxito.");
            }
            else
            {
                // Mensaje exacto que pide la consigna si ya no hay espacio
                Console.WriteLine("  -> Error: No se pueden agregar más libros.");
            }
        }

        // Método: libroMasLargo
        public Libro libroMasLargo()
        {
            Libro masLargo = null; // Acá vamos a guardar el ganador
            int maxPaginas = 0;    // Acá guardamos el récord de páginas para ir comparando

            // Recorremos solamente hasta la cantidad de libros que agregamos
            for (int i = 0; i < cantidadAgregados; i++)
            {
                // Le preguntamos al libro actual cuántas páginas tiene usando su Getter
                if (libros[i].GetCantidadPaginas() > maxPaginas)
                {
                    // Si supera el récord, actualizamos el máximo y guardamos ese libro como el nuevo rey
                    maxPaginas = libros[i].GetCantidadPaginas();
                    masLargo = libros[i];
                }
            }

            // La función devuelve el objeto Libro entero que ganó
            return masLargo;
        }
    }

    // 3. NUESTRA CLASE PRINCIPAL
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE BIBLIOTECA ===");

            // a) Crear una Biblioteca
            Biblioteca miBiblioteca = new Biblioteca("Biblioteca Central", "Av. San Martín 123");
            Console.WriteLine("Se abrió la biblioteca.\n");

            // b) Crear 5 libros
            Libro libro1 = new Libro("Harry Potter", "J.K. Rowling", 350, 1997);
            Libro libro2 = new Libro("El Señor de los Anillos", "J.R.R. Tolkien", 1200, 1954);
            Libro libro3 = new Libro("El Principito", "Antoine de Saint-Exupéry", 96, 1943);
            Libro libro4 = new Libro("Cien Años de Soledad", "Gabriel García Márquez", 470, 1967);
            Libro libro5 = new Libro("Don Quijote", "Miguel de Cervantes", 860, 1605);

            // c) Agregar los libros a la biblioteca (los primeros 4)
            Console.WriteLine("Agregando libros a los estantes:");
            miBiblioteca.agregarLibro(libro1);
            miBiblioteca.agregarLibro(libro2);
            miBiblioteca.agregarLibro(libro3);
            miBiblioteca.agregarLibro(libro4);

            // d) Mostrar qué sucede al intentar agregar el quinto libro
            Console.WriteLine("\nIntentando agregar el 5to libro (Don Quijote)...");
            miBiblioteca.agregarLibro(libro5);

            // e) Mostrar los datos del libro con mayor cantidad de páginas
            Console.WriteLine("\n=== BUSCANDO EL LIBRO MÁS LARGO ===");

            // Llamamos a la función y guardamos el objeto que nos devuelve
            Libro elMasLargo = miBiblioteca.libroMasLargo();

            // Usamos los Getters del objeto ganador para mostrar sus datos
            Console.WriteLine("El libro con más páginas es:");
            Console.WriteLine("- Título: " + elMasLargo.GetTitulo());
            Console.WriteLine("- Autor: " + elMasLargo.GetAutor());
            Console.WriteLine("- Páginas: " + elMasLargo.GetCantidadPaginas());
            Console.WriteLine("- Año: " + elMasLargo.GetAnioPublicacion());

            Console.WriteLine("\n=============================");
            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}