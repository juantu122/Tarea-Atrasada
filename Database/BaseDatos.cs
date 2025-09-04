using ActividadAtrasada.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActividadAtrasada.Database
{
    public static class BaseDatos
    {
        public static List<Clases.Persona> Personas = new List<Clases.Persona>();
        public static List<Clases.Cliente> Clientes = new List<Clases.Cliente>();
        public static List<Clases.Factura> Facturas = new List<Clases.Factura>();
        public static List<Clases.Articulo> Articulos = new List<Clases.Articulo>();

        public static Cliente GetClienteByCedula(string cedula)
        {
            return Clientes.FirstOrDefault(c => c.Cedula == cedula);
        }
        public static Articulo GetArticuloByCodigo(string codigo)
        {
            return Articulos.FirstOrDefault(c => c.Codigo == codigo);
        }

    }
}
