using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_FP_G25
{
    public class G25_productos
    {
        public string G25_codigo { get; set; }
        public string G25_nomb { get; set; }
        public string G25_categoria { get; set; }
        public double G25_precio { get; set; }

        public override string ToString()
        {
            return $"[{G25_codigo}] | {G25_categoria} | {G25_nomb} - S/. {G25_precio}";
        }
    }
}
