using System;
using System.Collections.Generic;
namespace AgenciaAlquiler
{
    public abstract class Vehiculo
    	//clases Vehiculo
    {
        private string patente;
        private string marca;
        private string modelo;
        private int año;
        private double precioPorDia;
        private bool disponible;

        public Vehiculo(string patente, string marca, string modelo,
                        int año, double precioPorDia, bool disponible)
        {
            this.patente = patente;
            this.marca = marca;
            this.modelo = modelo;
            this.año = año;
            this.precioPorDia = precioPorDia;
            this.disponible = disponible;
        }

        public string Patente
        {
            get { return patente; }
            set { patente = value; }
        }
        public string Marca
        {
            get { return marca; }
            set { marca = value; }
        }
        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }
        public int Año
        {
            get { return año; }
            set { año = value; }
        }
        public double PrecioPorDia
        {
            get { return precioPorDia; }
            set { precioPorDia = value; }
        }
        public bool Disponible
        {
            get { return disponible; }
            set { disponible = value; }
        }

        public abstract double CalcularCosto(int dias);

        public virtual void Mostrar()
        {
            Console.WriteLine("Patente: " + patente);
            Console.WriteLine("Marca: " + marca);
            Console.WriteLine("Modelo: " + modelo);
            Console.WriteLine("Año: " + año);
            Console.WriteLine("Precio por dia: $" + precioPorDia);
            Console.WriteLine("Disponible: " + disponible);
        }
    }
}