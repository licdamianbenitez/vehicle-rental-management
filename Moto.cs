using System;
namespace AgenciaAlquiler
{
    public class Moto : Vehiculo
    {
        private int cilindrada;

        public Moto(string patente, string marca, string modelo,
                    int año, double precioPorDia, bool disponible,
                    int cilindrada)
            : base(patente, marca, modelo, año, precioPorDia, disponible)
        {
            this.cilindrada = cilindrada;
        }

        public int Cilindrada
        {
            get { return cilindrada; }
            set { cilindrada = value; }
        }

        public override double CalcularCosto(int dias)
        {
            double costo = PrecioPorDia * dias;
            if (cilindrada < 250)
            {
                costo = costo * 0.85;
            }
            return costo;
        }

        public override void Mostrar()
        {
            base.Mostrar();
            Console.WriteLine("Cilindrada: " + cilindrada + " cc");
        }
    }
}