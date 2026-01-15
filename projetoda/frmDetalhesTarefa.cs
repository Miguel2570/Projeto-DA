using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTasks.Classes;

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
            /*
            using (var tarefabd = new Basedados())
            {
                var tarefa = new Tarefa
                {

                    descricao = txtDesc.Text,
                    datetimeinicio = DateTime.Now,
                    datetimefim = DateTime.Now,


                };

                tarefabd.tarefas.Add(tarefa);
                tarefabd.SaveChanges();
            }
            */
        }

        private void btFechar_Click(object sender, EventArgs e)
        {
            frmDetalhesTarefa frmDetalhesTarefa = new frmDetalhesTarefa();
            frmDetalhesTarefa.Close();
        }

        private void cbTipoTarefa_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
