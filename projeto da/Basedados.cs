using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using iTasks.Classes;

namespace iTasks
{
    public class Basedados : DbContext
    {
        public DbSet<utilizador> utilizador {  get; set; }
        public DbSet<Tarefa> tarefas { get; set; }

       // public DbSet<TipoTarefa> TipoTarefas { get; set; }

        //public DbSet<Gestor> Gestors { get; set; }
        //public DbSet<Programador> programador { get; set; }


    }

    
}
