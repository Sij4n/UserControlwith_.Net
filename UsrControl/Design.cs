using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UsrControl
{
    public partial class Design : Form
    {
        public Design()
        {
            InitializeComponent();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void login_MouseHover(object sender, EventArgs e)
        {
            add_user.BackColor = Color.Blue;
            add_user.ForeColor = Color.Red;
        }

        private void login_MouseLeave(object sender, EventArgs e)
        {
            add_user.BackColor = Color.LightPink;
            add_user.ForeColor = Color.Black;
        }

        private void login_Click(object sender, EventArgs e)
        {
            UClogin frm=new UClogin();
            Panel_container.Controls.Clear();
            Panel_container.Controls.Add(frm);
        }

        private void Add_Student_Click(object sender, EventArgs e)
        {
            UCAddStudent frm=new UCAddStudent();
            Panel_container.Controls.Clear();
            Panel_container.Controls.Add(frm);
        }

        private void Design_Load(object sender, EventArgs e)
        {
            
        }
    }
}
