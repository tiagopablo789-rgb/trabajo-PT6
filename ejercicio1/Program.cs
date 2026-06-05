using System;

namespace EjercicioPOO
{
    // 1. CREAMOS EL MOLDE (LA CLASE)
    class Temperatura
    {
        // Atributo: Lo ponemos en 'private' para que no se pueda modificar desde afuera sin usar el Setter
        private float gradosCelsius;

        // Constructor: Es lo primero que se ejecuta cuando creamos un nuevo objeto.
        // Sirve para darle el valor inicial.
        public Temperatura(float valorInicial)
        {
            gradosCelsius = valorInicial;
        }

        // Método Getter: Nos permite "leer" el valor del atributo desde afuera
        public float GetGradosCelsius()
        {
            return gradosCelsius;
        }

        // Método Setter: Nos permite "cambiar" el valor del atributo desde afuera de forma segura
        public void SetGradosCelsius(float nuevoValor)
        {
            gradosCelsius = nuevoValor;
        }

        // Método: esNegativa
        public bool esNegativa()
        {
            if (gradosCelsius < 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // Método: convertirAFahrenheit
        public float convertirAFahrenheit()
        {
            // Fórmula: (C * 9/5) + 32
            // Le ponemos la 'f' a los números para que C# entienda que son cálculos con float
            float fahrenheit = (gradosCelsius * 9f / 5f) + 32f;
            return fahrenheit;
        }

        // Método: esMayorA
        public bool esMayorA(float otraTemperatura)
        {
            if (gradosCelsius > otraTemperatura)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    // 2. NUESTRA CLASE PRINCIPAL DONDE CORRE EL PROGRAMA
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE TEMPERATURAS (POO) ===");

            // a) Crear un objeto Temperatura con el valor 25. 
            // (Le ponemos la 'f' al 25 para indicar que es un float).
            Temperatura climaDeHoy = new Temperatura(25f);

            Console.WriteLine("Se creó un objeto con la temperatura de " + climaDeHoy.GetGradosCelsius() + "°C\n");

            // b) Mostrar por consola si la temperatura es negativa o no.
            if (climaDeHoy.esNegativa() == true)
            {
                Console.WriteLine("- ¿La temperatura es negativa? Sí, hace frío.");
            }
            else
            {
                Console.WriteLine("- ¿La temperatura es negativa? No, es positiva.");
            }

            // c) Mostrar la conversión a Fahrenheit.
            float tempEnFahrenheit = climaDeHoy.convertirAFahrenheit();
            Console.WriteLine("- La temperatura en grados Fahrenheit es: " + tempEnFahrenheit + "°F");

            // d) Mostrar si la temperatura es mayor a 18 grados.
            if (climaDeHoy.esMayorA(18f) == true)
            {
                Console.WriteLine("- ¿La temperatura es mayor a 18°C? Sí.");
            }
            else
            {
                Console.WriteLine("- ¿La temperatura es mayor a 18°C? No.");
            }

            Console.WriteLine("\n=====================================");
            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}