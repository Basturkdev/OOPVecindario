using System;
using OOPVecindario.Models.Componente;
namespace OOPVecindario.Models.Habitaciones
{
    public class Cocina : Habitacion
    //Las cocinas vienen con equipo de fabrica
    //Mas adelante se implementara un mecanismo diferente, donde se diferencie si la casa es usada o nueva.
    {
        private readonly List<Mueble> _muebles = new();
        public bool Lavaplatos {get; set;} //-> Esta equipada para instalar lavaplatos
        public Estufa EstufaCocina {get; set;}
        public IReadOnlyList<Mueble> Muebles => _muebles;        
        public Cocina(
            double AreaHabitacion,
            bool LuzEncendida,
            int NumeroVentanas,
            bool Lavaplatos,
            Estufa EstufaEquipada,
            IEnumerable<Mueble> muebles) : base(AreaHabitacion, LuzEncendida, NumeroVentanas)
        {
            this.Lavaplatos = Lavaplatos;
            EstufaCocina = EstufaEquipada;
            if (muebles is not null)
            {
                foreach (var mueble in muebles)
                {
                    AgregarMueble(mueble);
                }
            }
        }
        public override string ToString()
        {
            return $"""
            Detalles de la cocina.
            Equipada para lavaplatos {Lavaplatos},
            Detalles estufa: {EstufaCocina},
            Cantidad de muebles: {_muebles.Count}
            """;
        }
        //
        public void AjusteEspacial()
        {
            
        }
        public void AgregarMueble(Mueble Mueble)
        {
            ArgumentNullException.ThrowIfNull(Mueble);
            _muebles.Add(Mueble);
        }
        public void DetalleMuebles()    //Escalar la funcion.
        {
            foreach (var mueble in _muebles)
            {
                Console.WriteLine(mueble);
            }
        }
    }
}