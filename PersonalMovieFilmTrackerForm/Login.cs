using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MovieFilmTrackerBusinessLogic;

namespace PersonalMovieFilmTrackerForm
{
    public partial class Login : Form
    {
        private readonly AuthenticationLogic authLogic = new AuthenticationLogic();

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (authLogic.IsLoginCorrect(username, password))
            {
                MessageBox.Show($"Welcome, {username}!");
                this.Hide();
                using (main form = new main(username))
                {
                    form.ShowDialog();
                }
                this.Close();
            }
            else
            {
                MessageBox.Show("Wrong username or password.");
            }
        }

        public Login()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}   
