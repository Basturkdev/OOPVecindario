using System;
using OOPVecindario.Models.Otros;
namespace OOPVecindario.Models.Componente
{
    public class Modulo
    {
        //Parte individual del mueble en total
        string NombreModulo {get; set;}
        int AltoInterno {get; set;}
        int AnchoInterno {get; set;}
        int ProfundidadInterna {get; set;}
        Material MaterialModulo {get; set;}
        int CantidadRepisas {get; set;}

        //
        public Modulo(string NombreModulo, int AltoInterno, int Acho, int ProfundidadInterna, Material MaterialModulo)
        {
            this.NombreModulo = NombreModulo;
            this.AltoInterno = AltoInterno;
            this.AnchoInterno = AnchoInterno;
            this.ProfundidadInterna = ProfundidadInterna;
            this.MaterialModulo = MaterialModulo;
        }
        public static void NombreEscala(){Console.WriteLine("Todas las medidas se encuentan en milimetros.");}
        //
        public int EspesorRepisas() => MaterialModulo.EspesorMaterial;  //Solamente si el modulo tiene repisas.
        public float EspacioEntreRepisas(int Altura, int CantRepisas)   
        {
            int RestaInterna = MaterialModulo.EspesorMaterial * CantRepisas;
            float ParticionInterna = 0;
            return 0;
        }
    }
}