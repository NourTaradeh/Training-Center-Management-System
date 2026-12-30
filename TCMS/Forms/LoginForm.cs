using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TCMS.Data;

namespace TCMS.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "admin" && password == "admin123")
            {
                OpenMainForm(new AdminForm());
                return;
            }

            using var context = new TCMSContext();
            bool isSecretary = context.Secretaries.Any(s => s.Username == username && s.Password == password);

            if (isSecretary)
            {
                OpenMainForm(new SecretaryForm());
            }
            else
            {
                MessageBox.Show("Incorrect username or password");
            }
        }

        private void OpenMainForm(Form mainForm)
        {
            this.Hide();
            mainForm.ShowDialog();
            txtUsername.Clear();
            txtPassword.Clear();
            this.Show();
        }

        
    }
}
