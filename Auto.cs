using System;
namespace AgenciaAlquiler
{
    public class Auto : Vehiculo, ISeguroAdicional
    {
        private int cantidadPuertas;
        private bool cajaAutomatica;

        public Auto(string patente, string marca, string modelo,
                    int año, double precioPorDia, bool disponible,
                    int cantidadPuertas, bool cajaAutomatica)
            : base(patente, marca, modelo, año, precioPorDia, disponible)
        {
            this.cantidadPuertas = cantidadPuertas;
            this.cajaAutomatica = cajaAutomatica;
        }

        public int CantidadPuertas
        {
            get { return cantidadPuertas; }
            set { cantidadPuertas = value; }
        }
        public bool CajaAutomatica
        {
            get { return cajaAutomatica; }
            set { cajaAutomatica = value; }
        }

        public override double CalcularCosto(int dias)
        {
            double costo = PrecioPorDia * dias;
            if (cajaAutomatica)
            {
                costo = costo * 1.10;
            }
            return costo;
        }

        public double CalcularSeguro(int dias)
        {
            return 8000 * dias;
        }

        public override void Mostrar()
        {
            base.Mostrar();
            Console.WriteLine("Cantidad de puertas: " + cantidadPuertas);
            Console.WriteLine("Caja automatica: " + cajaAutomatica);
        }
    }
}