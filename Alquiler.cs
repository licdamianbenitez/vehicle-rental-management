using System;
namespace AgenciaAlquiler
{
    public class Alquiler
    {
        
        private Cliente cliente;
        private Vehiculo vehiculo;
        private int dias;
        private double costoTotal;

        
        public Alquiler(Cliente cliente, Vehiculo vehiculo,
                       int dias, double costoTotal)
        {
            this.cliente = cliente;
            this.vehiculo = vehiculo;
            this.dias = dias;
            this.costoTotal = costoTotal;
        }

        
        public Cliente Cliente
        {
            get { return cliente; }
            set { cliente = value; }
        }
        public Vehiculo Vehiculo
        {
            get { return vehiculo; }
            set { vehiculo = value; }
        }
        public int Dias
        {
            get { return dias; }
            set { dias = value; }
        }
        public double CostoTotal
        {
            get { return costoTotal; }
            set { costoTotal = value; }
        }

        
        public void Mostrar()
        {
            Console.WriteLine("Cliente: " + cliente.Nombre +
                              " " + cliente.Apellido);
            Console.WriteLine("DNI: " + cliente.Dni);
            Console.WriteLine("Vehiculo: " + vehiculo.Marca +
                              " " + vehiculo.Modelo);
            Console.WriteLine("Patente: " + vehiculo.Patente);
            Console.WriteLine("Dias: " + dias);
            Console.WriteLine("Costo total: $" + costoTotal);
        }
    }
}