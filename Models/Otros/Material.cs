using System;
using System.Security.Cryptography.X509Certificates;
namespace OOPVecindario.Models.Otros
{
    public class Material
    {
        string NombreMaterial {get; set;}
        public int EspesorMaterial {get; set;}
        
        //
        public Material(string NombreMaterial, int EspesorMaterial)
        {
            this.NombreMaterial = NombreMaterial;
            this.EspesorMaterial = EspesorMaterial;
        }
    }
}