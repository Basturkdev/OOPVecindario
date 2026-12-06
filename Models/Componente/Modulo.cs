using System;
using System.Reflection.Metadata.Ecma335;
using OOPVecindario.Models.Otros;
namespace OOPVecindario.Models.Componente
{
    public class Modulo
    {
        //Parte individual del mueble en total
        public string NombreModulo {get; set;}
        public int AltoInterno {get; set;}
        public int AnchoInterno {get; set;}
        public int ProfundidadInterna {get; set;}
        public Material MaterialModulo {get; set;}
        public int CantRepisas {get; set;}
        public bool TienePuerta {get; set;}

        //
        public Modulo(string NombreModulo, int AltoInterno, int AnchoInterno, int ProfundidadInterna, Material MaterialModulo, bool TienePuerta)
        {
            this.NombreModulo = NombreModulo;
            this.AltoInterno = AltoInterno;
            this.AnchoInterno = AnchoInterno;
            this.TienePuerta = TienePuerta;
            this.ProfundidadInterna = ProfundidadInterna;
            this.MaterialModulo = MaterialModulo;
        }
        public override string ToString()
        {
            return $"""
            Nombre: {NombreModulo},
            Altura interna {AltoInterno} mm,
            Ancho interno: {AnchoInterno} mm,
            Profundidad: {ProfundidadInterna} mm,
            """;
        }
        //
        public static void NombreEscala(){Console.WriteLine("Todas las medidas se encuentan en milimetros.");}
        public int EspesorRepisas() => MaterialModulo.EspesorMaterial;  //Solamente si el modulo tiene repisas.
        public float EspacioEntreRepisas(int Altura, int CantRepisas)   //usando la altura interna del mueble
        {
            int EspacioAux = Altura - (CantRepisas + MaterialModulo.EspesorMaterial);
            float EspacioIndiviual = EspacioAux / CantRepisas;
            return EspacioIndiviual;
        }
        //
        public bool DetallesRepisas(int CantidadRepisas)
        {
            return CantidadRepisas > 0;
        }
        public void GetDetallesModulo()
        {
            Console.WriteLine("Altura interna: " + AltoInterno);
            Console.WriteLine("Ancho interno: " + AnchoInterno);
            Console.WriteLine("Profundidad interna: " + ProfundidadInterna);
            if (DetallesRepisas(CantRepisas))
            {
                Console.WriteLine("Catidad de Repisas " + CantRepisas);
                Console.WriteLine("Espacio entre repisas: " + EspacioEntreRepisas(AltoInterno, CantRepisas));
            }
        }
        //
    }
}