using System;
using OOPVecindario.Models.Componente;
namespace OOPVecindario.Models.Habitaciones
{
    class Cuarto : Habitacion
    {
        private readonly List<Mueble> _muebles = new();
        bool CuartoPrincipal {get; set;}
        bool ConexionBano {get; set;}
        public IReadOnlyList<Mueble> Mueble => _muebles;

        public Cuarto(
            double AreaHabitacion,
            bool LuzEncendida,
            int NumeroVentanas,
            bool CuartoPrincipal,
            bool ConexionBano,
            IEnumerable<Mueble> muebles) : base(AreaHabitacion, LuzEncendida, NumeroVentanas)
        {
            this.CuartoPrincipal = CuartoPrincipal;
            this.ConexionBano = ConexionBano;
            if (muebles is not null)
            {
                foreach (var mueble in muebles)
                {
                    //_muebles.AgregarMueble(mueble);
                }
            }
        }
        public override string ToString()
        {
            return $"""
            Detalles del cuarto:
            Dimension del cuarto: {AreaHabitacion},
            CuartoPrincipal: {CuartoPrincipal},
            Cantidad de ventanas: {NumeroVentanas},
            Conexion bano: {ConexionBano}
            """;
        }
        public void AgregarMueble(Mueble Mueble)
        {
            ArgumentNullException.ThrowIfNull(Mueble);
            _muebles.Add(Mueble);
        }
    }
}