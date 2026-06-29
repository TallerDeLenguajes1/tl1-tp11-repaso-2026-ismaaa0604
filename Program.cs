using System;
using System.Text.Json;
using CargaDatos;
using Cargas;
using Informe;
using Procesos;

var Leerdatos = new CargaDeDatos();
var TextoJson = Leerdatos.LeerCarga("carga.json");
var ListaDeCarga = JsonSerializer.Deserialize<List<Carga>>(TextoJson);

var ListaMoto = new List<Carga>();
var ListaCamion = new List<Carga>();
var ListaAvio = new List<Carga>();

foreach (var CargaVehiculo in ListaDeCarga)
{
    if (CargaVehiculo.Peso < 20 && CargaVehiculo.Valor< 10000 && CargaVehiculo.Distancia<30)
    {
        ListaMoto.Add(CargaVehiculo);
    } else if ((CargaVehiculo.Peso >= 20 || CargaVehiculo.Peso <= 300) && CargaVehiculo.Valor <= 100000 && CargaVehiculo.Distancia <= 1000)
    {
        ListaCamion.Add(CargaVehiculo);
    } else
    {
        ListaAvio.Add(CargaVehiculo); 
    }
}
var Proceso = new ProcesamientoDeDatos();
var NuevoInforme = new InformeClass();
NuevoInforme.CantidadDeCarga = Proceso.ContarCarga(ListaDeCarga);
NuevoInforme.PesoTotal = Proceso.PesoTotal(ListaDeCarga);
NuevoInforme.CargaDeMenorDistancia = Proceso.CargasDeMenorDistancia(ListaDeCarga, 500);
NuevoInforme.CargaEspecial = Proceso.GetCarga(ListaDeCarga, 27);

var InformeJson = JsonSerializer.Serialize(NuevoInforme);
Leerdatos.GuardarInforme("Informe.json", InformeJson);
