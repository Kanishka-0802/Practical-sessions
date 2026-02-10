using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.LoginSuccess += OnLoginSuccess;
            login.ShowDialog();

        }
        private void OnLoginSuccess(object sender, LoginEventArgs e)
        {
            MessageBox.Show($"Welcome, {e.Username}!", "Event Triggered", MessageBoxButtons.OK, MessageBoxIcon.Information);
            labelUsername.Text = $"Welcome, {e.Username}!";
        }


        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Label clicked!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
    }
}
