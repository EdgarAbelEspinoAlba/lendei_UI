using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lendei_Inmobiliaria.Model
{
    public sealed class ClientDto
    {
        public string nss { get; set; }        
        public string credito { get; set; }
        public string rfc { get; set; }
        public string curp { get; set; }
        public string nombre { get; set; }
        public string paterno { get; set; }
        public string materno { get; set; }
        public DateTime? nacimiento { get; set; }
        public string calle { get; set; }
        public string interior { get; set; }
        public string exterior { get; set; }
        public string colonia { get; set; }
        public string ciudad { get; set; }
        public string estado { get; set; }
        public string cp { get; set; }
        public string telefono { get; set; }
        public string celular { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string adeudo { get; set; }
        public string agua { get; set; }
        public string luz { get; set; }
        public string predial { get; set; }
        public string infonavit { get; set; }
        public string gastos { get; set; }
    }
}
