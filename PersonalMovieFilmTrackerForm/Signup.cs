using MovieFilmTrackerBusinessLogic;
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
    public partial class Signup : Form
    {
        private readonly AuthenticationLogic authLogic = new AuthenticationLogic();


        public Signup()
        {
            InitializeComponent();
        }

        private void SignupBtn_Click(object sender, EventArgs e)
        {
            string newName = textBox1.Text;
            string newPass = textBox2.Text;
            string confirmPass = textBox3.Text;

            if (string.IsNullOrWhiteSpace(newName) || string.IsNullOrWhiteSpace(newPass))
            {
                MessageBox.Show("Username and password cannot be empty.");
            }
            else if (newPass != confirmPass)
            {
                MessageBox.Show("Passwords do not match. Account was not created.");
            }
            else if (authLogic.Register(newName, newPass))
            {
                MessageBox.Show("Account created! You can now log in.");
                this.Close();
            }
            else
            {
                MessageBox.Show("Username is already taken.");
            }
        }
    }
}
