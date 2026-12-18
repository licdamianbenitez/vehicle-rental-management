using System;
namespace AgenciaAlquiler
{
  
    public class VehiculoNoDisponibleException : Exception
    {
        public VehiculoNoDisponibleException()
            : base("Vehículo no disponible")
        {
        }
    }
}