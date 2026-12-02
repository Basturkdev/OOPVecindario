using System;
using System.Runtime.CompilerServices;
namespace OOPVecindario.Models.Componente
{
    public class Alacena    //HAY QUE CAMBIAR ESTE ALACENA A ALGO MAS GENERAL, COMO MODULO.
    {
        int CantidadRepisas {get; set;}
        //loat MedidaInterna {get;set;}
        string Material {get; set;} //Determinar el espesor del mueble, se usan medidas estandar.
        float Alto {get; set;}
        float Ancho {get; set;}
        float Profundidad {get; set;}
        List<string> ObjetosGuardados {get; set;}   //-> Opcional

        public Alacena(int CantidadRepisas, string Material, float Alto, float Ancho, float Profundidad)
        {
            this.CantidadRepisas = CantidadRepisas;
            this.Material = Material;
            this.Alto = Alto;
            this.Ancho = Ancho;
            this.Profundidad = Profundidad;
        }
    }
}