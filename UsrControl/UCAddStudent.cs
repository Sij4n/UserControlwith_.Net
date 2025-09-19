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
    public partial class UCAddStudent : UserControl
    {
        string constrng = "Server=localhost\\SQLEXPRESS01;Database=tech_aspire;Trusted_Connection=True;";
        string gnd;
        public UCAddStudent()
        {
            InitializeComponent();
        }

        private void UCAddStudent_Load(object sender, EventArgs e)
        {
            cbo_state.SelectedIndex = 0;
        }

        private void btn_addstudent_Click(object sender, EventArgs e)
        {
            if (txt_fname.Text == "" || txt_lname.Text == "" || txt_address.Text == "")
            {
                MessageBox.Show("Missing Firstnane or Lastname or Address");
            }
            else if (txt_mobileno.Text == "" || txt_email.Text == "" || cbo_state.SelectedIndex == 0)
            {
                MessageBox.Show("Missing Mobile Number or Email or Select State");
            }
            else if (rbtn_male.Checked || rbtn_female.Checked)
            {
                if(rbtn_male.Checked)
                {
                    gnd= "Male";
                }
                else if(rbtn_female.Checked)
                {
                    gnd = "Female";
                }
                    SqlConnection conn = new SqlConnection(constrng);
                string sql = "insert into add_student(ID,f_name, l_name, address,gender,mobile,email,state) values" +
                             "(@ID,@fname,@lname,@address,@gender,@mobile,@email,@state)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", txt_SID.Text);
                cmd.Parameters.AddWithValue("@fname", txt_fname.Text);
                cmd.Parameters.AddWithValue("@lname", txt_lname.Text);
                cmd.Parameters.AddWithValue("@address", txt_address.Text);
                cmd.Parameters.AddWithValue("@gender", gnd);
                cmd.Parameters.AddWithValue("@mobile", txt_mobileno.Text);
                cmd.Parameters.AddWithValue("@email", txt_email.Text);
                cmd.Parameters.AddWithValue("@state", cbo_state.Text);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                }
                catch (Exception ex)
                {
                    throw ex;

                }
                finally
                {
                    conn.Close();
                    txt_SID.Text = "";
                    txt_fname.Text = "";
                    txt_lname.Text = "";
                    txt_address.Text = "";
                    cbo_state.SelectedIndex = 0;
                    txt_email.Text = "";
                    txt_mobileno.Text = "";
                    rbtn_female.Checked=false;
                    rbtn_male.Checked=false;
                    MessageBox.Show("Student Added Successfully!!");
                }
            }
        }
    }
}
