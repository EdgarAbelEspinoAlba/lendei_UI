using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lendei_Inmobiliaria.Model
{
    public class Client
    {
        public string Telefono { get; set; }
        public string Celular { get; set; }
        public string Id { get; set; }
        public string Nss { get; set; }
        public string Credito { get; set; }
        public string Rfc { get; set; }
        public string Curp { get; set; }
        public string Nombre { get; set; }
        public string Paterno { get; set; }
        public string Materno { get; set; }
        public DateTime? Nacimiento { get; set; }
        public string Calle { get; set; }
        public string Interior { get; set; }
        public string Exterior { get; set; }
        public string Colonia { get; set; }
        public string Ciudad { get; set; }
        public string Estado { get; set; }
        public string Cp { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public decimal Adeudo { get; set; }
        public decimal Gastos { get; set; }
        public int Agua { get; set; }
        public int Infonavit { get; set; }
        public int Luz { get; set; }
        public int Predial { get; set; }
    }
}
