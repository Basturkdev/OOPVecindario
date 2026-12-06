using System;
using OOPVecindario.Models.Otros;
namespace OOPVecindario.Models.Componente
{
    public class Mueble
    {
        private readonly List<Modulo> _modulos = new();
        public string NombreMueble {get; set;} = string.Empty;
        public int AltoTotal {get; set;}
        public int AnchoTotal {get; set;}
        public int ProfundidadTotal {get; set;}
        public Material MateriaPrima {get; set;}
        public bool EsEmpotrado {get; set;}
        public bool Seccionado {get; set;}
        public IReadOnlyList<Modulo> Modulos => _modulos;
        
        public Mueble(string NombreMueble, int AltoTotal, int AnchoTotal, int ProfundidadTotal,
        Material MateriaPrima, bool EsEmpotrado, bool Seccionado, IEnumerable<Modulo>? modulos = null)
        {
            this.NombreMueble = NombreMueble;
            this.AltoTotal = AltoTotal;
            this.AnchoTotal = AnchoTotal;
            this.ProfundidadTotal = ProfundidadTotal;
            this.MateriaPrima = MateriaPrima;
            this.EsEmpotrado = EsEmpotrado;
            this. Seccionado = Seccionado;
            if (modulos is not null)
            {
                foreach (var modulo in modulos)
                {
                    AgregarModulo(modulo);
                }
            }
        }
        public override string ToString()
        {
            return $"""
            Nombre del mueble {NombreMueble},
            Alto total: {AltoTotal},
            Ancho total: {AnchoTotal}
            Profundidad total: {ProfundidadTotal},
            Material: {MateriaPrima},
            Cantidad de modulos: {_modulos.Count}
            """;
        }
        //
        public void AgregarModulo(Modulo Modulo)
        {
            ArgumentNullException.ThrowIfNull(Modulo);
            _modulos.Add(Modulo);
        }
        public void EliminarUltimoModulo()
        {
            _modulos.RemoveAt(_modulos.Count);
        }
        public void MostrarModulos()
        {
            foreach (Modulo modulo in _modulos)
            {
                Console.WriteLine(modulo);
            }
        }
    }
}