using Cargas;
namespace Procesos
{
    public class ProcesamientoDeDatos
    {
        public int ContarCarga(List<Carga> Lista)
        {
            int Cant = 0;
            foreach (var Bloque in Lista)
            {
                Cant++;
            }
            return Cant;  // Otra forma return Lista.Cant();
        }
        public int ContarCargasPor(List<Carga> Lista, int Distancia, double Peso)
        {
            int Cant=0;
            foreach (var Bloque in Lista)
            {
                if (Bloque.Distancia>Distancia && Bloque.Peso>Peso)
                {
                    Cant++;
                }
            }
            return Cant;
        }
        public double PesoTotal(List<Carga> Lista)
        {
            double PesoTotal=0;
            foreach (var Bloque in Lista)
            {
                PesoTotal += Bloque.Peso;
            }
            return PesoTotal;
        }
        public List<Carga> CargasDeMenorDistancia(List<Carga> Lista, int Distancia)
        {
            var ListaCargaMenor = new List<Carga>();
            foreach (var Bloque in Lista)
            {
                if (Bloque.Distancia <= Distancia)
                {
                    ListaCargaMenor.Add(Bloque);
                }
            }
            return ListaCargaMenor;
        }
        public Carga GetCarga(List<Carga> Lista, int ID)
        {
            var IdCarga = new Carga();
            foreach (var Bloque in Lista)
            {
                if (Bloque.Id==ID)
                {
                    IdCarga = Bloque;
                }
            }
            if(IdCarga!=null)
            {
                return IdCarga;
            } else
            {
                return null;
            }
        }
    }
}