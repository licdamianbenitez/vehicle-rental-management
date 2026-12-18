
using System;
namespace AgenciaAlquiler
{
    public class Camioneta : Vehiculo, ISeguroAdicional
    {
        private double capacidadCarga;
        private bool es4x4;

        public Camioneta(string patente, string marca, string modelo,
                         int año, double precioPorDia, bool disponible,
                         double capacidadCarga, bool es4x4)
            : base(patente, marca, modelo, año, precioPorDia, disponible)
        {
            this.capacidadCarga = capacidadCarga;
            this.es4x4 = es4x4;
        }

        public double CapacidadCarga
        {
            get { return capacidadCarga; }
            set { capacidadCarga = value; }
        }
        public bool Es4x4
        {
            get { return es4x4; }
            set { es4x4 = value; }
        }

        public override double CalcularCosto(int dias)
        {
            double costo = PrecioPorDia * dias;
            if (es4x4)
            {
                costo = costo + (5000 * dias);
            }
            return costo;
        }

        public double CalcularSeguro(int dias)
        {
            return 12000 * dias;
        }

        public override void Mostrar()
        {
            base.Mostrar();
            Console.WriteLine("Capacidad de carga: " + capacidadCarga + " kg");
            Console.WriteLine("Es 4x4: " + es4x4);
        }
    }
}