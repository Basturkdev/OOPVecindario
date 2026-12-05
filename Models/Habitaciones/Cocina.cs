using System;
using OOPVecindario.Models.Componente;
namespace OOPVecindario.Models.Habitaciones
{
    public class Cocina
    //Las cocinas vienen con equipo de fabrica
    //Mas adelante se implementara un mecanismo diferente, donde se diferencie si la casa es usada o nueva.
    {
        private readonly List<Mueble> _muebles = new();
        public int AreaCocina {get; set;}
        public bool Lavaplatos {get; set;} //-> Esta equipada para instalar lavaplatos
        public Estufa EstufaCocina {get; set;}
        public IReadOnlyList<Mueble> Mueble => _muebles;        
        public Cocina(int AreaCocina, bool Lavaplatos, Estufa EstufaEquipada, IEnumerable<Mueble> muebles)
        {
            this.AreaCocina = AreaCocina;
            this.Lavaplatos = Lavaplatos;
            EstufaCocina = EstufaEquipada;
            if (muebles is not null)
            {
                foreach (var mueble in muebles)
                {
                    //Agregar item.
                }
            }
        }
        //
        public void AgregarMueble(Mueble Mueble)
        {
            ArgumentNullException.ThrowIfNull(Mueble);
            _muebles.Add(Mueble);
        }
    }
}