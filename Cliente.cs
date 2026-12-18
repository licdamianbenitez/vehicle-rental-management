using System;
namespace AgenciaAlquiler
{
    public class Cliente
    {
        
        private string nombre;
        private string apellido;
        private int dni;
        private string telefono;

        
        public Cliente(string nombre, string apellido, int dni, string telefono)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.dni = dni;
            this.telefono = telefono;
        }

        
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public string Apellido
        {
            get { return apellido; }
            set { apellido = value; }
        }
        public int Dni
        {
            get { return dni; }
            set { dni = value; }
        }
        public string Telefono
        {
            get { return telefono; }
            set { telefono = value; }
        }

        
        public void Mostrar()
        {
            Console.WriteLine("Nombre: " + nombre + " " + apellido);
            Console.WriteLine("DNI: " + dni);
            Console.WriteLine("Telefono: " + telefono);
        }
    }
}