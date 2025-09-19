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
    public partial class test : Form
    {
        public test()
        {
            InitializeComponent();
        }

        private void lbl_login_MouseHover(object sender, EventArgs e)
        {
            lbl_login.BackColor = Color.Green;
            lbl_login.ForeColor = Color.Blue;
        }

        private void lbl_login_MouseLeave(object sender, EventArgs e)
        {
            lbl_login.BackColor=Color.DimGray;
            lbl_login.ForeColor = Color.Goldenrod;
        }
    }
}
