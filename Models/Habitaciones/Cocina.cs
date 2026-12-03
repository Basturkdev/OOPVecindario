using System;
using OOPVecindario.Models.Componente;
namespace OOPVecindario.Models.Habitaciones
{
    public class Cocina
    //Las cocinas vienen con equipo de fabrica
    //Mas adelante se implementara un mecanismo diferente, donde se diferencie si la casa es usada o nueva.
    {
        int AreaCocina {get; set;}
        bool Lavaplatos {get; set;} //-> Esta equipada para instalar lavaplatos
        Estufa EstufaCocina {get; set;}
        List<Modulo> Modulos {get; set;}    //-> Lista de todos los muebles de la cocina
        //
        public Cocina(int AreaCocina, bool Lavaplatos, Estufa EstufaEquipada, List<Modulo> Modulos)
        {
            
        }
    }
}