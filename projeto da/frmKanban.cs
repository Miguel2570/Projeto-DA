using iTasks.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static iTasks.Classes.Tarefa;

namespace iTasks
{
    public partial class frmKanban : Form
    {
        public frmKanban()
        {
            InitializeComponent();
        }

        private void btNova_Click(object sender, EventArgs e)
        {
            frmDetalhesTarefa newForm = new frmDetalhesTarefa();
            newForm.ShowDialog();
        }

        private void gerirUtilizadoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmGereUtilizadores newForm = new frmGereUtilizadores();
            newForm.Show();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void frmKanban_Load(object sender, EventArgs e)
        {

        }

        private void exportarParaCSVToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var csv = new StringBuilder();


            using (var userbd = new Basedados())
            {
                var tarefaconcluida = from tarefa in userbd.tarefas
                                      where tarefa.Estados == Estados.Tratado
                                      select tarefas;
            }



            File.WriteAllText("output.csv", csv.ToString());
            MessageBox.Show("Tarefas exportadas com sucesso");
            //File.WriteAllText(, csv.ToString());
        }
    }
}
