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
    public partial class UCViewStd : UserControl
    {
        public UCViewStd()
        {
            InitializeComponent();
        }
        string constrng = "Server=localhost\\SQLEXPRESS01;Database=tech_aspire;Trusted_Connection=True;";
        private void UCViewStd_Load(object sender, EventArgs e)
        {
            cboview.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (cboview.SelectedIndex==1)
            {
                SqlConnection conn = new SqlConnection(constrng);
                string sql = "select * from add_user";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter da= new SqlDataAdapter(cmd);
                DataSet ds= new DataSet();
                da.Fill(ds,"users");
                dataGridView1.DataSource=ds.Tables["users"];
                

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
                   
                }

            }
            else if(cboview.SelectedIndex==2) 
                {
                SqlConnection conn = new SqlConnection(constrng);
                string sql = "select * from add_student";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds, "student");
                dataGridView1.DataSource = ds.Tables["student"];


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

                }

            }
        }

    }
}

