using System;
namespace OOPVecindario.Models.Componente
{
    public class Estufa
    {
        string NombreModelo {get; set;}
        //Dimensiones
        int Alto {get; set;}
        int Ancho {get; set;}
        int Profundidad {get; set;}
        //
        bool Electrica {get; set;}
        int Voltaje {get; set;}
        //
        public Estufa(string NombreModelo, int Alto, int Ancho, int Profundidad, bool Electrica, int Voltaje)
        {
            this.NombreModelo = NombreModelo;
            this.Alto = Alto;
            this. Ancho = Ancho;
            this.Profundidad = Profundidad;
            this.Electrica = Electrica;
            this.Voltaje = Voltaje;
        }
    }
}