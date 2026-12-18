using MovieFilmTrackerBusinessLogic;
using MovieFilmTrackerData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PersonalMovieFilmTrackerForm
{
    public partial class main : Form
    {
        private readonly MovieLogic movieLogic = new MovieLogic();
        private readonly string currentUser;

        public main(string username = "")
        {
            InitializeComponent();
            currentUser = username.Trim();
            Shown += main_Shown;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
        }
        private void main_Shown(object sender, EventArgs e)
        {
            ClearGridSelection();
        }

        private void ClearGridSelection()
        {
            dataGridView1.CurrentCell = null;   
            dataGridView1.ClearSelection();     
            UpdateEditPanel();                  
        }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            MovieEntry selected = (MovieEntry)dataGridView1.Rows[e.RowIndex].DataBoundItem;
            UpdateEditPanel(selected);
            titleBoxE.Focus();
        }
        private void UpdateEditPanel(MovieEntry selected = null)
        {
            bool editing = selected != null;

            titleBoxE.Text = editing ? selected.Title : "";

            if (editing)
                progressBoxE.SelectedItem = selected.Status;
            else
                progressBoxE.SelectedIndex = -1;

            titleBoxE.Enabled = editing;
            progressBoxE.Enabled = editing;
            saveBtn.Enabled = editing;
            deleteBtn.Enabled = editing;
        }

        private void main_Load(object sender, EventArgs e)
        {
            if (currentUser != "")
            {
                signUser.Text = "Signed in as: " + currentUser;
            }

            string[] statuses = new string[]
            {
                "Plan to Watch", "Watching", "Completed", "Rewatch", "Paused", "Dropped"
            };

            progressBox.Items.AddRange(statuses);
            progressBox.SelectedIndex = -1;

            progressBoxE.Items.AddRange(statuses);

            statusBox.Items.Add("All");
            statusBox.Items.AddRange(statuses);
            statusBox.SelectedIndex = 0;

            ApplyFilter();
        }

        private void Filter_changed(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            List<MovieEntry> allMovies = movieLogic.GetMovies(currentUser);
            List<MovieEntry> movieList = allMovies.ToList();

            string search = searchBox.Text.Trim().ToLower();
            if (search != "")
            {
                movieList = movieList.Where(x => x.Title.ToLower().Contains(search)).ToList();
            }

            if (statusBox.Text != "All" && statusBox.Text != "")
            {
                movieList = movieList.Where(x => x.Status == statusBox.Text).ToList();
            }

            dataGridView1.DataSource = movieList;

            if (dataGridView1.Columns["MovieID"] != null)
            {
                dataGridView1.Columns["MovieID"].Visible = false;
            }

            if (dataGridView1.Columns["Username"] != null)
            {
                dataGridView1.Columns["Username"].Visible = false;
            }

            totalNum.Text = allMovies.Count.ToString();
            planNum.Text = allMovies.Count(x => x.Status == "Plan to Watch").ToString();
            watchNum.Text = allMovies.Count(x => x.Status == "Watching").ToString();
            completeNum.Text = allMovies.Count(x => x.Status == "Completed").ToString();
            rewatchNum.Text = allMovies.Count(x => x.Status == "Rewatch").ToString();
            pauseNum.Text = allMovies.Count(x => x.Status == "Paused").ToString();
            rewatchedNum.Text = allMovies.Count(x => x.Status == "Dropped").ToString();

            UpdateEditPanel();
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void resetBtn_Click(object sender, EventArgs e)
        {
            searchBox.Clear();
            statusBox.SelectedIndex = 0;
            ApplyFilter();
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            string title = titleBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a movie or film title.", "Missing Title",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                titleBox.Focus();
                return;
            }

            movieLogic.AddMovie(currentUser, title, progressBox.Text);

            titleBox.Clear();
            titleBox.Focus();
            ApplyFilter();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Select a movie to edit.");
                return;
            }

            string newTitle = titleBoxE.Text.Trim();
            if (string.IsNullOrWhiteSpace(newTitle))
            {
                MessageBox.Show("Title cannot be empty.", "Invalid Title",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                titleBoxE.Focus();
                return;
            }

            MovieEntry selected = (MovieEntry)dataGridView1.CurrentRow.DataBoundItem;
            List<MovieEntry> allMovies = movieLogic.GetMovies(currentUser);
            int number = allMovies.FindIndex(m => m.MovieID == selected.MovieID) + 1;

            if (number <= 0)
            {
                return;
            }

            movieLogic.UpdateTitle(currentUser, number, newTitle);
            movieLogic.UpdateStatus(currentUser, number, progressBoxE.Text);

            ApplyFilter();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            UpdateEditPanel();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                dataGridView1.Columns[e.ColumnIndex].DataPropertyName == "Status" &&
                e.CellStyle != null)
            {
                string status = e.Value?.ToString() ?? "";

                if (status == "Plan to Watch") e.CellStyle.ForeColor = Color.DarkBlue;
                else if (status == "Watching") e.CellStyle.ForeColor = Color.Blue;
                else if (status == "Completed") e.CellStyle.ForeColor = Color.Green;
                else if (status == "Rewatch") e.CellStyle.ForeColor = Color.Purple;
                else if (status == "Paused") e.CellStyle.ForeColor = Color.Goldenrod;
                else if (status == "Dropped") e.CellStyle.ForeColor = Color.Red;
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Please select a movie to delete.");
                return;
            }

            int movieId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MovieID"].Value);
            string title = dataGridView1.CurrentRow.Cells["Title"].Value?.ToString() ?? "this movie";

            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to delete \"{title}\"?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            if (movieLogic.DeleteMovie(movieId))
            {
                ApplyFilter();
                MessageBox.Show("Movie deleted.");
            }
            else
            {
                MessageBox.Show("Could not delete the movie.");
            }
        }
    }
}
