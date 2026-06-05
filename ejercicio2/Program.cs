using System;

namespace EjercicioPOOTriangulo
{
    // 1. CREAMOS EL MOLDE (LA CLASE)
    class Triangulo
    {
        // Atributos privados
        // Nota: Le ponemos "baseTriangulo" porque "base" es una palabra reservada en C#
        private double baseTriangulo;
        private double altura;
        private double lado1;
        private double lado2;
        private double lado3;

        // Constructor para inicializar todos los atributos cuando se crea el objeto
        public Triangulo(double b, double a, double l1, double l2, double l3)
        {
            baseTriangulo = b;
            altura = a;
            lado1 = l1;
            lado2 = l2;
            lado3 = l3;
        }

        // --- MÉTODOS GETTER ---
        public double GetBase() { return baseTriangulo; }
        public double GetAltura() { return altura; }
        public double GetLado1() { return lado1; }
        public double GetLado2() { return lado2; }
        public double GetLado3() { return lado3; }

        // --- MÉTODOS SETTER ---
        public void SetBase(double nuevaBase) { baseTriangulo = nuevaBase; }
        public void SetAltura(double nuevaAltura) { altura = nuevaAltura; }
        public void SetLado1(double nuevoLado1) { lado1 = nuevoLado1; }
        public void SetLado2(double nuevoLado2) { lado2 = nuevoLado2; }
        public void SetLado3(double nuevoLado3) { lado3 = nuevoLado3; }

        // --- MÉTODOS ADICIONALES ---

        // Método: calcularArea (Base por altura dividido 2)
        public double calcularArea()
        {
            return (baseTriangulo * altura) / 2;
        }

        // Método: calcularPerimetro (Suma de los 3 lados)
        public double calcularPerimetro()
        {
            return lado1 + lado2 + lado3;
        }

        // Método: esEquilatero (Los 3 lados tienen que ser exactamente iguales)
        public bool esEquilatero()
        {
            if (lado1 == lado2 && lado2 == lado3)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    // 2. NUESTRA CLASE PRINCIPAL
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE TRIÁNGULOS (POO) ===");

            // a) Crear un objeto Triangulo. 
            // Le paso valores de un triángulo escaleno (lados todos distintos)
            // Base: 4, Altura: 3, Lado1: 3, Lado2: 4, Lado3: 5
            Triangulo miTriangulo = new Triangulo(4, 3, 3, 4, 5);
            Console.WriteLine("¡Se creó un triángulo con lados de 3, 4 y 5 cm!\n");

            // b) Mostrar el área
            Console.WriteLine("- El área del triángulo es: " + miTriangulo.calcularArea());

            // c) Mostrar el perímetro
            Console.WriteLine("- El perímetro del triángulo es: " + miTriangulo.calcularPerimetro());

            // d) Mostrar si es equilátero o no
            if (miTriangulo.esEquilatero() == true)
            {
                Console.WriteLine("- ¿Es un triángulo equilátero?: Sí.");
            }
            else
            {
                Console.WriteLine("- ¿Es un triángulo equilátero?: No, sus lados son distintos.");
            }

            // e) Modificar los lados utilizando los setter para convertirlo en equilátero
            Console.WriteLine("\n=== MODIFICANDO EL TRIÁNGULO ===");
            Console.WriteLine("Cambiando los lados para que midan 10 cada uno...");

            // Usamos los setters para pisar los valores viejos por los nuevos
            miTriangulo.SetLado1(10);
            miTriangulo.SetLado2(10);
            miTriangulo.SetLado3(10);

            // Volvemos a preguntar si es equilátero para confirmar que el cambio funcionó
            if (miTriangulo.esEquilatero() == true)
            {
                Console.WriteLine("- ¿Es un triángulo equilátero ahora?: ¡SÍ! Modificación exitosa.");
            }

            Console.WriteLine("\n=====================================");
            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}