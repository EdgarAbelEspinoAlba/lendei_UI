using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lendei_Inmobiliaria.Model
{
    public class UserDto
    {
        public string _id { get; set; }
        public string handle { get; set; }
        public string name { get; set; }
        public int role { get; set; }
        public string email { get; set; }
        public string description { get; set; }
        public string image { get; set; }
    }
}
