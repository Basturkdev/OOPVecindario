using System;
namespace OOPVecindario.Models.Componente
{
    class Mueble
    {
        string NombreMueble {get; set;}
        int Alto {get; set;}
        int Ancho {get; set;}
        int Profundidad {get; set;}
        bool EsEmpotrado {get; set;}
        bool Seccionado {get; set;}
        
        Mueble(string NombreMueble, int Alto, int Ancho, int Profundidad, bool EsEmpotrado, bool Seccionado)
        {
            this.NombreMueble = NombreMueble;
            this.Alto = Alto;
            this.Ancho = Ancho;
            this.Profundidad = Profundidad;
            this.EsEmpotrado = EsEmpotrado;
            this. Seccionado = Seccionado;
        }
    }
}