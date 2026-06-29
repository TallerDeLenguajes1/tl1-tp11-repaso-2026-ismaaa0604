using Cargas;
namespace Informe
{
    public class InformeClass
    {
        public int CantidadDeCarga{get;set;}
        public double PesoTotal{get; set;}
        public List<Carga> CargaDeMenorDistancia{get;set;}
        public Carga CargaEspecial{get;set;}
    }
}