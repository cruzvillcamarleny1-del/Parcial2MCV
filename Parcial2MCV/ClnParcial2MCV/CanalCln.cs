using CadParcial2MCV;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace ClnParcial2MCV
{
    public class CanalCln
    {
        public static List<Canal> listar()
        {
            using (var context = new Parcial2MCVEntities())
            {
                return context.Canal
                    .Where(x => x.estado == 1)
                    .OrderBy(x => x.nombre)
                    .ToList();
            }
        }
    }
}
