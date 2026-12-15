using System;
using OOPVecindario.Models.Componente;
namespace OOPVecindario.Models.Habitaciones
{
    public abstract class Habitacion
    {
        private readonly List<Mueble> _muebles = new();
        public double AreaHabitacion {get; set;}
        public bool LuzEncendida {get; set;}
        public int NumeroVentanas {get; set;}
        public IReadOnlyList<Mueble> Muebles => _muebles;

        public Habitacion(double AreaHabitacion,
        bool LuzEncendida,
        int NumeroVentanas,
        IEnumerable<Mueble> muebles
        )
        {
            this.AreaHabitacion = AreaHabitacion;
            this.LuzEncendida = LuzEncendida;
            this.NumeroVentanas = NumeroVentanas;
            if (muebles is not null)
            {
                foreach (var mueble in muebles)
                {
                    AgregarMueble(mueble);
                }
            }
        }
        //
        //Dedicado para hacer el ToString();
        //
        public void AgregarMueble(Mueble Mueble)
        {
            ArgumentNullException.ThrowIfNull(Mueble);
            _muebles.Add(Mueble);
        }
    }
}