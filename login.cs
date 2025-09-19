using System.Drawing.Drawing2D;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace WinFormsApp1
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        private void login_Load(object sender, EventArgs e)
        {
            panel1.BackColor = Color.FromArgb(155, 0, 0, 0);
            txtPassword.Clear();                  
            txtPassword.PasswordChar = '•';       
            txtPassword.UseSystemPasswordChar = true;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

  

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            button1.BackColor = Color.FromArgb(120, 0, 0, 0);
            button1.FlatAppearance.BorderColor = Color.White;
            button1.FlatAppearance.BorderSize = 1;
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 155, 89, 182);
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 155, 89, 182);
            button1.ForeColor = Color.White;
            button1.Font = new Font(button1.Font.FontFamily, 22);
        }
        private void txtUsername_MouseEnter(object sender, EventArgs e)
        {

        }
        private void txtUsername_MouseClick(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Username")
            {
                txtUsername.Clear();
            }

        }

        private void txtPassword_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtPassword.Text == "Password")
            {
                txtPassword.Clear();
                txtPassword.PasswordChar = '*';
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True"))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT S* FROM loginnTable WHERE username=@username AND pass=@password", con))
                {
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    if (ds.Tables[0].Rows.Count != 0)
                    {

                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        dashboard dsa = new dashboard();
                        dsa.Show();
                    }
                    else
                    {
                        MessageBox.Show("Wrong username OR Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


    }
}

