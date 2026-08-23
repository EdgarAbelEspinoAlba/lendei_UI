using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lendei_Inmobiliaria.Model;

namespace Lendei_Inmobiliaria.Tools
{
    public static class Session
    {
        public static string Jwt { get; set; }
        public static UserDto CurrentUser { get; set; }
    }
}
