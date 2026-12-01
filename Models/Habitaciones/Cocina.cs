using System;
using OOPVecindario.Models.Componente;
namespace OOPVecindario.Models.Habitaciones
{
    class Cocina
    //Las cocinas vienen con equipo de fabrica
    //Mas adelante se implementara un mecanismo diferente, donde se diferencie si la casa es usada o nueva.
    {
        int AreaCocina {get; set;}
        bool Lavaplatos {get; set;} //-> Esta equipada para instalar lavaplatos
        Alacena Alacenas {get; set;}
        Estufa EstufaCocina {get; set;}
    }
}