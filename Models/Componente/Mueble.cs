using System;
using OOPVecindario.Models.Otros;
namespace OOPVecindario.Models.Componente
{
    public class Mueble
    {
        private readonly List<Modulo> _modulos;
        string NombreMueble {get; set;}
        int AltoTotal {get; set;}
        int AnchoTotal {get; set;}
        int ProfundidadTotal {get; set;}
        Material MateriaPrima {get; set;}
        bool EsEmpotrado {get; set;}
        bool Seccionado {get; set;}
        List<Modulo> Modulos {get; set;}
        
        
        public Mueble(string NombreMueble, int AltoTotal, int AnchoTotal, int ProfundidadTotal, Material MateriaPrima, bool EsEmpotrado, bool Seccionado, List<Modulo> Modulos)
        {
            this.NombreMueble = NombreMueble;
            this.AltoTotal = AltoTotal;
            this.AnchoTotal = AnchoTotal;
            this.ProfundidadTotal = ProfundidadTotal;
            this.MateriaPrima = MateriaPrima;
            this.EsEmpotrado = EsEmpotrado;
            this. Seccionado = Seccionado;
            this.Modulos = Modulos;
        }
        //
        public void AgregarModulo(Modulo Modulo)
        {
            ArgumentNullException.ThrowIfNull(Modulo);
            _modulos.Add(Modulo);
        }
    }
}