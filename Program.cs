
using System;
using System.Collections.Generic;



namespace AgenciaAlquiler
{
    public class Program
    {
        public static void Main(string[] args)
        {
          
            Agencia agencia = new Agencia("Agencia de Alquiler");
            string opcion;

          
            do
            {
                Console.WriteLine("===== AGENCIA DE ALQUILER DAMI=====");
                Console.WriteLine("a) Agregar vehiculo");
                Console.WriteLine("b) Eliminar vehiculo");
                Console.WriteLine("c) Registrar cliente");
                Console.WriteLine("d) Realizar alquiler");
                Console.WriteLine("e) Mostrar vehiculos");
                Console.WriteLine("f) Mostrar clientes");
                Console.WriteLine("g) Historial de alquileres");
                Console.WriteLine("h) Vehiculos con seguro adicional");
                Console.WriteLine("x) Salir");
                Console.Write("Ingrese opcion: ");
            
                opcion = Console.ReadLine();

               
                if (opcion == null)
                {
                    opcion = "x";
                }
                opcion = opcion.ToLower();

                
                switch (opcion)
                {
                    case "a":
                        AgregarVehiculo(agencia);
                        break;
                    case "b":
                        EliminarVehiculo(agencia);
                        break;
                    case "c":
                        RegistrarCliente(agencia);
                        break;
                    case "d":
                        RealizarAlquiler(agencia);
                        break;
                    case "e":
                        MostrarVehiculos(agencia);
                        break;
                    case "f":
                        MostrarClientes(agencia);
                        break;
                    case "g":
                        MostrarAlquileres(agencia);
                        break;
                    case "h":
                        MostrarConSeguro(agencia);
                        break;
                    case "x":
                        Console.WriteLine("Fin del programa.");
                        break;
                    default:
                        Console.WriteLine("Opcion incorrecta.");
                        break;
                }

                if (opcion != "x")
                {
                    Console.WriteLine("Presione una tecla...");
                    Console.ReadKey();
                }

            } while (opcion != "x");
        }

       
        static void AgregarVehiculo(Agencia a)
        {
            Console.WriteLine("1. Auto");
            Console.WriteLine("2. Moto");
            Console.WriteLine("3. Camioneta");
            int tipo = PedirEntero("Tipo de vehiculo: ");

            if (tipo < 1 || tipo > 3)
            {
                Console.WriteLine("Tipo incorrecto.");
                return;
            }

            Console.Write("Patente: ");
            string patente = Console.ReadLine().Trim().ToUpper();

         
            if (BuscarVehiculo(a, patente) != null)
            {
                Console.WriteLine("Ya existe esa patente.");
                return;
            }

            Console.Write("Marca: ");
            string marca = Console.ReadLine();
            Console.Write("Modelo: ");
            string modelo = Console.ReadLine();
            int año = PedirEntero("Año: ");
            double precio = PedirDouble("Precio por dia: ");

        
            bool disponible = true;
            Vehiculo v = null;

            if (tipo == 1)
            {
                int puertas = PedirEntero("Cantidad de puertas: ");
                bool automatica = PedirSiNo("Caja automatica (s/n): ");

                v = new Auto(patente, marca, modelo, año,
                             precio, disponible, puertas, automatica);
            }
            else if (tipo == 2)
            {
                int cilindrada = PedirEntero("Cilindrada en cc: ");

                v = new Moto(patente, marca, modelo, año,
                             precio, disponible, cilindrada);
            }
            else
            {
                double carga = PedirDouble("Capacidad de carga en kg: ");
                bool es4x4 = PedirSiNo("Es 4x4 (s/n): ");

                v = new Camioneta(patente, marca, modelo, año,
                                  precio, disponible, carga, es4x4);
            }

        
            a.AgregarVehiculo(v);
            Console.WriteLine("Vehiculo agregado correctamente.");
        }

        
        static void EliminarVehiculo(Agencia a)
        {
            Console.Write("Patente a eliminar: ");
            string patente = Console.ReadLine().Trim().ToUpper();

            Vehiculo v = BuscarVehiculo(a, patente);

            if (v == null)
            {
                Console.WriteLine("Vehiculo inexistente.");
                return;
            }

            
            if (!v.Disponible)
            {
                Console.WriteLine("No se puede eliminar un vehiculo alquilado.");
                return;
            }

            a.EliminarVehiculo(v);
            Console.WriteLine("Vehiculo eliminado.");
        }

        
        static void RegistrarCliente(Agencia a)
        {
            int dni = PedirDni("DNI: ");

            
            if (BuscarCliente(a, dni) != null)
            {
                Console.WriteLine("El cliente ya esta registrado.");
                return;
            }

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();
            Console.Write("Telefono: ");
            string telefono = Console.ReadLine();

            Cliente c = new Cliente(nombre, apellido, dni, telefono);

            
            a.AgregarCliente(c);
            Console.WriteLine("Cliente registrado correctamente.");
        }

        
        static void RealizarAlquiler(Agencia a)
        {
            int dni = PedirDni("DNI del cliente: ");
            Cliente c = BuscarCliente(a, dni);

            if (c == null)
            {
                Console.WriteLine("Cliente inexistente.");
                return;
            }

            Console.Write("Patente del vehiculo: ");
            string patente = Console.ReadLine().Trim().ToUpper();
            Vehiculo v = BuscarVehiculo(a, patente);

            if (v == null)
            {
                Console.WriteLine("Vehiculo inexistente.");
                return;
            }

            try
            {
                
                if (!v.Disponible)
                {
                    throw new VehiculoNoDisponibleException();
                }

                int dias = PedirEntero("Cantidad de dias: ");

                if (dias <= 0)
                {
                    Console.WriteLine("Los dias deben ser mayores a cero.");
                    return;
                }

                
                double total = v.CalcularCosto(dias);

              
                if (v is ISeguroAdicional)
                {
                    bool contratar = PedirSiNo(
                        "Contratar seguro adicional (s/n): ");

                    if (contratar)
                    {
                        ISeguroAdicional seguro = (ISeguroAdicional)v;
                        total = total + seguro.CalcularSeguro(dias);
                    }
                }

                
                Alquiler al = new Alquiler(c, v, dias, total);

                
                a.AgregarAlquiler(al);
                v.Disponible = false;

                Console.WriteLine("Alquiler realizado correctamente.");
                Console.WriteLine("Costo total: $" + total);
            }
            catch (VehiculoNoDisponibleException e)
            {
                
                Console.WriteLine(e.Message);
            }
        }

        
        static void MostrarVehiculos(Agencia a)
        {
            if (a.CantidadVehiculos() == 0)
            {
                Console.WriteLine("No hay vehiculos.");
                return;
            }

            for (int i = 0; i < a.CantidadVehiculos(); i++)
            {
                Vehiculo v = a.VerVehiculo(i);
                Console.WriteLine("--------------------");
                v.Mostrar();
            }
        }

        
        static void MostrarClientes(Agencia a)
        {
            if (a.CantidadClientes() == 0)
            {
                Console.WriteLine("No hay clientes.");
                return;
            }

            for (int i = 0; i < a.CantidadClientes(); i++)
            {
                Cliente c = a.VerCliente(i);
                Console.WriteLine("--------------------");
                c.Mostrar();
            }
        }

        
        static void MostrarAlquileres(Agencia a)
        {
            if (a.CantidadAlquileres() == 0)
            {
                Console.WriteLine("No hay alquileres realizados.");
                return;
            }

            for (int i = 0; i < a.CantidadAlquileres(); i++)
            {
                Alquiler al = a.VerAlquiler(i);
                Console.WriteLine("--------------------");
                al.Mostrar();
            }
        }

        
        static void MostrarConSeguro(Agencia a)
        {
            for (int i = 0; i < a.CantidadVehiculos(); i++)
            {
                Vehiculo v = a.VerVehiculo(i);

                
                if (v is ISeguroAdicional)
                {
                    ISeguroAdicional s = (ISeguroAdicional)v;

                    Console.WriteLine("Patente: " + v.Patente);
                    Console.WriteLine("Marca: " + v.Marca);
                    Console.WriteLine("Modelo: " + v.Modelo);

                    
                    Console.WriteLine("Seguro por dia: $" +
                                      s.CalcularSeguro(1));
                }
            }
        }

        
        static Cliente BuscarCliente(Agencia a, int dni)
        {
            for (int i = 0; i < a.CantidadClientes(); i++)
            {
                Cliente c = a.VerCliente(i);

                if (c.Dni == dni)
                {
                    return c;
                }
            }
            return null;
        }

        
        static Vehiculo BuscarVehiculo(Agencia a, string patente)
        {
            for (int i = 0; i < a.CantidadVehiculos(); i++)
            {
                Vehiculo v = a.VerVehiculo(i);

                if (v.Patente == patente)
                {
                    return v;
                }
            }
            return null;
        }

        
        static int PedirEntero(string mensaje)
        {
            int numero;
            string texto;

            do
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();

                if (!int.TryParse(texto, out numero))
                {
                    Console.WriteLine("Ingrese un numero entero.");
                }
                else
                {
                    return numero;
                }
            } while (true);
        }

        
        static double PedirDouble(string mensaje)
        {
            double numero;
            string texto;

            do
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();

                if (double.TryParse(texto, out numero))
                {
                    return numero;
                }

                Console.WriteLine("Ingrese un numero valido.");
            } while (true);
        }

        
        static int PedirDni(string mensaje)
        {
            string texto;
            bool valido;

            do
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();
                valido = true;

                if (texto == null || texto.Length != 8)
                {
                    valido = false;
                }
                else
                {
                    foreach (char letra in texto)
                    {
                        if (!char.IsDigit(letra))
                        {
                            valido = false;
                        }
                    }
                }

                if (valido)
                {
                    return int.Parse(texto);
                }

                Console.WriteLine("El DNI debe tener 8 digitos.");
            } while (true);
        }

        
        static bool PedirSiNo(string mensaje)
        {
            string respuesta;

            do
            {
                Console.Write(mensaje);
                respuesta = Console.ReadLine();

                if (respuesta != null)
                {
                    respuesta = respuesta.ToLower().Trim();
                }

                if (respuesta == "s")
                {
                    return true;
                }
                if (respuesta == "n")
                {
                    return false;
                }

                Console.WriteLine("Responda s o n.");
            } while (true);
        }
    }
}
