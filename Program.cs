using System;
using System.Collections.Generic;

namespace SimuladorAtencionClientes
{
    // --- Enumeración para prioridades ---
    enum Prioridad
    {
        Alta = 1,
        Media = 2,
        Baja = 3
    }

    // --- Clase Cliente ---
    class Cliente
    {
        public string Nombre { get; set; }
        public Prioridad NivelPrioridad { get; set; }

        public Cliente(string nombre, Prioridad prioridad)
        {
            Nombre = nombre;
            NivelPrioridad = prioridad;
        }

        public override string ToString()
        {
            return $"Cliente: {Nombre} | Prioridad: {NivelPrioridad}";
        }
    }

    // --- Comparador de prioridades ---
    class ComparadorPrioridad : IComparer<Cliente>
    {
        public int Compare(Cliente x, Cliente y)
        {
            // Si las prioridades son iguales, ordenar alfabéticamente por nombre
            int resultado = x.NivelPrioridad.CompareTo(y.NivelPrioridad);
            if (resultado == 0)
                resultado = x.Nombre.CompareTo(y.Nombre);

            return resultado;
        }
    }

    // --- Clase Simulador ---
    class Simulador
    {
        private SortedSet<Cliente> colaPrioridad;

        public Simulador()
        {
            colaPrioridad = new SortedSet<Cliente>(new ComparadorPrioridad());
        }

        // Agregar cliente
        public void AgregarCliente()
        {
            Console.Write("Ingrese el nombre del cliente: ");
            string nombre = Console.ReadLine();

            Console.WriteLine("Seleccione la prioridad: 1. Alta | 2. Media | 3. Baja");
            int nivel = int.Parse(Console.ReadLine());
            Prioridad prioridad = (Prioridad)nivel;

            colaPrioridad.Add(new Cliente(nombre, prioridad));
            Console.WriteLine($"✔ Cliente {nombre} agregado con prioridad {prioridad}");
        }

        // Atender cliente
        public void AtenderCliente()
        {
            if (colaPrioridad.Count > 0)
            {
                Cliente siguiente = null;
                foreach (var c in colaPrioridad)
                {
                    siguiente = c;
                    break; // el primero en la cola
                }
                colaPrioridad.Remove(siguiente);
                Console.WriteLine($"👨‍💼 Atendiendo a: {siguiente}");
            }
            else
            {
                Console.WriteLine("❌ No hay clientes en la cola.");
            }
        }

        // Mostrar lista de espera
        public void MostrarClientes()
        {
            if (colaPrioridad.Count > 0)
            {
                Console.WriteLine("\n📋 Clientes en espera:");
                foreach (var c in colaPrioridad)
                {
                    Console.WriteLine(c);
                }
            }
            else
            {
                Console.WriteLine("📭 La cola está vacía.");
            }
        }

        // Menú principal
        public void Menu()
        {
            int opcion;
            do
            {
                Console.WriteLine("\n--- Simulador de Atención al Cliente ---");
                Console.WriteLine("1. Agregar cliente");
                Console.WriteLine("2. Atender cliente");
                Console.WriteLine("3. Ver clientes en espera");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1: AgregarCliente(); break;
                    case 2: AtenderCliente(); break;
                    case 3: MostrarClientes(); break;
                    case 0: Console.WriteLine("👋 Saliendo del sistema..."); break;
                    default: Console.WriteLine("⚠ Opción inválida."); break;
                }

            } while (opcion != 0);
        }
    }

    // --- Programa Principal ---
    class Program
    {
        static void Main(string[] args)
        {
            Simulador simulador = new Simulador();
            simulador.Menu(); // Aquí comienza la ejecución del sistema
        }
    }
}
