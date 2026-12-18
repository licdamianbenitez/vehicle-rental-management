using System;
using System.Collections.Generic;
namespace AgenciaAlquiler
{
    public class Agencia
    {
        
        private string nombre;
        private List<Vehiculo> vehiculos;
        private List<Cliente> clientes;
        private List<Alquiler> alquileres;

        
        public Agencia(string nombre)
        {
            this.nombre = nombre;
            vehiculos = new List<Vehiculo>();
            clientes = new List<Cliente>();
            alquileres = new List<Alquiler>();
        }

        
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        
        public void AgregarVehiculo(Vehiculo v)
        {
            vehiculos.Add(v);
        }

        public void EliminarVehiculo(Vehiculo v)
        {
            vehiculos.Remove(v);
        }

        
        public int CantidadVehiculos()
        {
            return vehiculos.Count;
        }

        
        public bool ExisteVehiculo(Vehiculo v)
        {
            return vehiculos.Contains(v);
        }

        
        public Vehiculo VerVehiculo(int pos)
        {
            return vehiculos[pos];
        }

        
        public void AgregarCliente(Cliente c)
        {
            clientes.Add(c);
        }

        
        public void EliminarCliente(Cliente c)
        {
            clientes.Remove(c);
        }

        
        public int CantidadClientes()
        {
            return clientes.Count;
        }

        
        public bool ExisteCliente(Cliente c)
        {
            return clientes.Contains(c);
        }

        
        public Cliente VerCliente(int pos)
        {
            return clientes[pos];
        }

        
        public void AgregarAlquiler(Alquiler a)
        {
            alquileres.Add(a);
        }

        
        public void EliminarAlquiler(Alquiler a)
        {
            alquileres.Remove(a);
        }

        
        public int CantidadAlquileres()
        {
            return alquileres.Count;
        }

        
        public bool ExisteAlquiler(Alquiler a)
        {
            return alquileres.Contains(a);
        }

        
        public Alquiler VerAlquiler(int pos)
        {
            return alquileres[pos];
        }
    }
}