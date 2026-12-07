using System;
namespace OOPVecindario.Models.Habitaciones
{
    public abstract class Habitacion
    {
        //Clase de donde se derivan el resto de habitaciones.
        public double AreaHabitacion {get; set;}
        public bool LuzEncendida {get; set;}
        public int NumeroVentanas {get; set;}

        public Habitacion(double AreaHabitacion, bool LuzEncendida, int NumeroVentanas)
        {
            this.AreaHabitacion = AreaHabitacion;
            this.LuzEncendida = LuzEncendida;
            this.NumeroVentanas = NumeroVentanas;
        }
    }
}