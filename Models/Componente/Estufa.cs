using System;
using System.Security;
namespace OOPVecindario.Models.Componente
{
    public class Estufa
    {
        public string NombreModelo {get; set;}
        //Dimensiones
        public int Alto {get; set;}
        public int Ancho {get; set;}
        public int Profundidad {get; set;}
        public bool Electrica {get; set;}
        public int Voltaje {get; set;}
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
        public override string ToString()
        {
            return $"""
            Nombre modelo: {NombreModelo},
            Altura: {Alto} mm,
            Ancho {Ancho} mm,
            Profundidad: {Profundidad} mm,
            Es electrica: {Electrica},
            Voltaje del equipo: {Voltaje}
            """;
        }
    }
}