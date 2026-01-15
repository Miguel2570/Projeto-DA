using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iTasks.Classes
{
    public class Tarefa
    {
        public enum Estados
        {
            Espera,
            Resolucao,
            Tratado
        }
       public  int id { get; set; }


        public string descricao { get; set; }
        public DateTime datetimeinicio { get; set; }
        public DateTime datetimefim { get; set; }


    }
}
