using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PersonalMovieFilmTrackerForm
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }
        private void loginBtn_Click(object sender, EventArgs e)
        {
            using (Login loginForm = new Login())
            {
                loginForm.ShowDialog(this);
            }
        }

        private void signupBtn_Click(object sender, EventArgs e)
        {
            using (Signup signupForm = new Signup())
            {
                signupForm.ShowDialog(this);
            }
        }
    }
}
