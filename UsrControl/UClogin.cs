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
    public partial class UClogin : UserControl
    {
        string constrng = "Server=localhost\\SQLEXPRESS01;Database=tech_aspire;Trusted_Connection=True;";
        public UClogin()
        {
            InitializeComponent();
        }
        
        private void UClogin_Load(object sender, EventArgs e)
        {
            cbousertype.SelectedIndex = 0;
        }

       

        private void btn_login_Click(object sender, EventArgs e)
        {
            if(txt_password.Text==txtretypepass.Text)
            {
                SqlConnection conn = new SqlConnection(constrng);
                string sql = "insert into add_user(ID,Username, Password, Usertype) values(@ID,@username,@password,@usertype)";
                SqlCommand cmd=new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ID", txt_ID.Text);
                cmd.Parameters.AddWithValue("@username",txt_username.Text);
                cmd.Parameters.AddWithValue("@password",txt_password.Text);
                cmd.Parameters.AddWithValue("@usertype",cbousertype.Text);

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
                    txt_ID.Text = "";
                    txt_username.Text = "";
                    txt_password.Text = "";
                    txtretypepass.Text = "";
                    cbousertype.SelectedIndex = 0;
                    MessageBox.Show("User Added Successfully!!");
                }

            }
            else
            {
                MessageBox.Show("Password Mismatch");
                txtretypepass.Text = "";
                txtretypepass.Focus();
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            txt_ID.Text = "";
            txt_username.Text = "";
            txt_password.Text = "";
            txtretypepass.Text = "";
            cbousertype.SelectedIndex = 0;
        }
    }
}
