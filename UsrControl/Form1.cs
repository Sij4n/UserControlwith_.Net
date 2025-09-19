using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UsrControl
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lbl_AddStudent_Click(object sender, EventArgs e)
        {
            UCAddStudent frm = new UCAddStudent();
            pnl_content.Controls.Clear();
            pnl_content.Controls.Add(frm);
        }

        private void lbl_login_Click(object sender, EventArgs e)
        {
            UClogin frm=new UClogin();
            pnl_content.Controls.Clear();
            pnl_content.Controls.Add(frm);
        }

        private void lbl_Editstudent_Click(object sender, EventArgs e)
        {
            UCEdit frm = new UCEdit();
            pnl_content.Controls.Clear();
            pnl_content.Controls.Add(frm);
        }

        private void lbl_search_Click(object sender, EventArgs e)
        {
            UCSearch frm = new UCSearch();
            pnl_content.Controls.Clear();
            pnl_content.Controls.Add(frm);
        }

        private void lbl_Attendance_Click(object sender, EventArgs e)
        {
            UCViewStd frm = new UCViewStd();
            pnl_content.Controls.Clear();
            pnl_content.Controls.Add(frm);
        }

        private void lbl_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lbl_login_MouseHover(object sender, EventArgs e)
        {
            lbl_login.ForeColor= Color.Red;
            lbl_login.BackColor= Color.Green;
        }

        private void lbl_login_MouseLeave(object sender, EventArgs e)
        {
            lbl_login.ForeColor = Color.Black;
            lbl_login.BackColor = Color.Tomato;
        }

        private void lbl_AddStudent_MouseHover(object sender, EventArgs e)
        {
            lbl_AddStudent.ForeColor=Color.Red;
            lbl_AddStudent.BackColor= Color.Green;
        }

        private void lbl_AddStudent_ClientSizeChanged(object sender, EventArgs e)
        {
            
        }

        private void lbl_AddStudent_MouseLeave(object sender, EventArgs e)
        {
            lbl_AddStudent.ForeColor = Color.Black;
            lbl_AddStudent.BackColor = Color.Tomato;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }
    }
}
