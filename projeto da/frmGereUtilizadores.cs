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

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace iTasks
{
    public partial class frmGereUtilizadores : Form
    {

        
        public frmGereUtilizadores()
        {
            InitializeComponent();

            cbNivelProg.Items.Insert(0, "Junior");
            cbNivelProg.Items.Insert(1, "Senior");

        }

        private void btGravarGestor_Click(object sender, EventArgs e)
        {
            using (var userbd = new Basedados()) 
            {
                var user = new utilizador
                {
                    nome = txtNomeGestor.Text,
                    username = txtUsernameGestor.Text,
                    password = txtPasswordGestor.Text
                };

                //userbd.utilizadores.Add(user); 
               // userbd.SaveChanges(); 
            }


        }

        private void btGravarProg_Click(object sender, EventArgs e)
        {
            using (var userbd = new Basedados()) 
            {
                var user = new utilizador
                {
                    nome = txtNomeGestor.Text,
                    username = txtUsernameGestor.Text,
                    password = txtPasswordGestor.Text
                };

               // userbd.utilizadores.Add(user);
                userbd.SaveChanges();
            }
        }

        private void cbNivelProg_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void cbNivelProg_DropDown(object sender, EventArgs e)
        {
         

        }
       
    }
}
