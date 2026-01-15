using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTasks.Classes;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace iTasks
{
    public partial class frmDetalhesTarefa : Form
    {
        public frmDetalhesTarefa()
        {
            InitializeComponent();

         
            
        }

        private void btGravar_Click(object sender, EventArgs e)
        {

            using (var tarefabd = new Basedados())
            {
                var tarefa = new Tarefa
                {

                    descricao = txtDesc.Text,
                    datetimeinicio = dtInicio.Value,
                    datetimefim = dtFim.Value,


                };

                tarefabd.tarefas.Add(tarefa);
                tarefabd.SaveChanges();
            }
            
        }

        private void btFechar_Click(object sender, EventArgs e)
        {
            frmDetalhesTarefa frmDetalhesTarefa = new frmDetalhesTarefa();
            frmDetalhesTarefa.Close();
        }

        private void cbTipoTarefa_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void mostrarprogamadores()
        {
            /*using (var conteudo = new Basedados())
            {
                var items = (Select * from utilizador where );
            }*/
        }
    }
}
