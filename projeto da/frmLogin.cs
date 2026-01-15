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
using System.Data.Entity;
using System.Runtime.Remoting.Contexts;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;


namespace iTasks
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btLogin_Click(object sender, EventArgs e)
        {
            Basedados BaseDados = new Basedados();
            var utilizadoresdb = new Basedados();
            string username = txtUsername.Text;
            string passe = txtPassword.Text;
            string nome = "Gestor";
            string cargo = "Gestor";
            var user = utilizadoresdb.utilizador.FirstOrDefault(u => u.username == username && u.password == passe);
            if (user != null)
            {
                frmKanban frmKanban = new frmKanban();
                frmKanban.ShowDialog();
            
                this.Hide();
            }
            else
            {
                MessageBox.Show("Erro");
            }





            // Codigo para criar user
             using (var utilizadores = new Basedados())
             {

                 var utilizador = new utilizador { username = username, password = passe, nome = nome, cargo = cargo };
                 utilizadores.utilizador.Add(utilizador);


                 utilizadores.SaveChanges();


             }

             

            /*if (utilizador==utl && passe==pass) { 
            frmKanban frmKanban = new frmKanban();
            
            frmKanban.ShowDialog();

            this.Close();
            }
            else
            {
                MessageBox.Show("Erro");
            }*/







        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
