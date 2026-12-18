namespace PersonalMovieFilmTrackerForm
{
    partial class main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            HeaderPanel = new Panel();
            logoutBtn = new Button();
            signUser = new Label();
            label1 = new Label();
            summaryPanel = new Panel();
            dropPanel = new Panel();
            label17 = new Label();
            rewatchedNum = new Label();
            pausePanel = new Panel();
            label15 = new Label();
            pauseNum = new Label();
            rewatchPanel = new Panel();
            label13 = new Label();
            rewatchNum = new Label();
            completePanel = new Panel();
            label11 = new Label();
            completeNum = new Label();
            watchingPanel = new Panel();
            label9 = new Label();
            watchNum = new Label();
            planningPanel = new Panel();
            label7 = new Label();
            planNum = new Label();
            totalPanel = new Panel();
            label6 = new Label();
            totalNum = new Label();
            groupBox1 = new GroupBox();
            addBtn = new Button();
            progressBox = new ComboBox();
            label20 = new Label();
            titleBox = new TextBox();
            label19 = new Label();
            groupBox2 = new GroupBox();
            deleteBtn = new Button();
            label23 = new Label();
            saveBtn = new Button();
            titleBoxE = new TextBox();
            progressBoxE = new ComboBox();
            label22 = new Label();
            label21 = new Label();
            panel1 = new Panel();
            resetBtn = new Button();
            statusBox = new ComboBox();
            label4 = new Label();
            searchBox = new TextBox();
            label3 = new Label();
            dataGridView1 = new DataGridView();
            HeaderPanel.SuspendLayout();
            summaryPanel.SuspendLayout();
            dropPanel.SuspendLayout();
            pausePanel.SuspendLayout();
            rewatchPanel.SuspendLayout();
            completePanel.SuspendLayout();
            watchingPanel.SuspendLayout();
            planningPanel.SuspendLayout();
            totalPanel.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // HeaderPanel
            // 
            HeaderPanel.BackColor = Color.FromArgb(0, 0, 64);
            HeaderPanel.Controls.Add(logoutBtn);
            HeaderPanel.Controls.Add(signUser);
            HeaderPanel.Controls.Add(label1);
            HeaderPanel.Location = new Point(2, 2);
            HeaderPanel.Name = "HeaderPanel";
            HeaderPanel.Size = new Size(944, 70);
            HeaderPanel.TabIndex = 0;
            // 
            // logoutBtn
            // 
            logoutBtn.Location = new Point(838, 14);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(86, 42);
            logoutBtn.TabIndex = 2;
            logoutBtn.Text = "Logout";
            logoutBtn.UseVisualStyleBackColor = true;
            logoutBtn.Click += logoutBtn_Click;
            // 
            // signUser
            // 
            signUser.AutoSize = true;
            signUser.ForeColor = Color.White;
            signUser.Location = new Point(21, 43);
            signUser.Name = "signUser";
            signUser.Size = new Size(86, 15);
            signUser.TabIndex = 1;
            signUser.Text = "Sign in as: User";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(18, 11);
            label1.Name = "label1";
            label1.Size = new Size(261, 25);
            label1.TabIndex = 0;
            label1.Text = "Movie Film Personal Tracker";
            // 
            // summaryPanel
            // 
            summaryPanel.BackColor = Color.White;
            summaryPanel.Controls.Add(dropPanel);
            summaryPanel.Controls.Add(pausePanel);
            summaryPanel.Controls.Add(rewatchPanel);
            summaryPanel.Controls.Add(completePanel);
            summaryPanel.Controls.Add(watchingPanel);
            summaryPanel.Controls.Add(planningPanel);
            summaryPanel.Controls.Add(totalPanel);
            summaryPanel.Location = new Point(2, 72);
            summaryPanel.Name = "summaryPanel";
            summaryPanel.Size = new Size(944, 98);
            summaryPanel.TabIndex = 1;
            // 
            // dropPanel
            // 
            dropPanel.Controls.Add(label17);
            dropPanel.Controls.Add(rewatchedNum);
            dropPanel.Location = new Point(803, 9);
            dropPanel.Name = "dropPanel";
            dropPanel.Size = new Size(125, 79);
            dropPanel.TabIndex = 6;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label17.Location = new Point(8, 49);
            label17.Name = "label17";
            label17.Size = new Size(69, 20);
            label17.TabIndex = 13;
            label17.Text = "Dropped";
            // 
            // rewatchedNum
            // 
            rewatchedNum.AutoSize = true;
            rewatchedNum.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rewatchedNum.ForeColor = Color.Red;
            rewatchedNum.Location = new Point(6, 17);
            rewatchedNum.Name = "rewatchedNum";
            rewatchedNum.Size = new Size(25, 30);
            rewatchedNum.TabIndex = 12;
            rewatchedNum.Text = "0";
            // 
            // pausePanel
            // 
            pausePanel.Controls.Add(label15);
            pausePanel.Controls.Add(pauseNum);
            pausePanel.Location = new Point(672, 9);
            pausePanel.Name = "pausePanel";
            pausePanel.Size = new Size(125, 79);
            pausePanel.TabIndex = 5;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label15.Location = new Point(8, 49);
            label15.Name = "label15";
            label15.Size = new Size(55, 20);
            label15.TabIndex = 11;
            label15.Text = "Paused";
            // 
            // pauseNum
            // 
            pauseNum.AutoSize = true;
            pauseNum.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pauseNum.ForeColor = Color.Goldenrod;
            pauseNum.Location = new Point(6, 17);
            pauseNum.Name = "pauseNum";
            pauseNum.Size = new Size(25, 30);
            pauseNum.TabIndex = 10;
            pauseNum.Text = "0";
            // 
            // rewatchPanel
            // 
            rewatchPanel.Controls.Add(label13);
            rewatchPanel.Controls.Add(rewatchNum);
            rewatchPanel.Location = new Point(541, 9);
            rewatchPanel.Name = "rewatchPanel";
            rewatchPanel.Size = new Size(125, 79);
            rewatchPanel.TabIndex = 4;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.Location = new Point(8, 49);
            label13.Name = "label13";
            label13.Size = new Size(65, 20);
            label13.TabIndex = 9;
            label13.Text = "Rewatch";
            // 
            // rewatchNum
            // 
            rewatchNum.AutoSize = true;
            rewatchNum.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rewatchNum.ForeColor = Color.FromArgb(192, 0, 192);
            rewatchNum.Location = new Point(6, 17);
            rewatchNum.Name = "rewatchNum";
            rewatchNum.Size = new Size(25, 30);
            rewatchNum.TabIndex = 8;
            rewatchNum.Text = "0";
            // 
            // completePanel
            // 
            completePanel.Controls.Add(label11);
            completePanel.Controls.Add(completeNum);
            completePanel.Location = new Point(410, 9);
            completePanel.Name = "completePanel";
            completePanel.Size = new Size(125, 79);
            completePanel.TabIndex = 3;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.Location = new Point(5, 49);
            label11.Name = "label11";
            label11.Size = new Size(83, 20);
            label11.TabIndex = 7;
            label11.Text = "Completed";
            // 
            // completeNum
            // 
            completeNum.AutoSize = true;
            completeNum.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            completeNum.ForeColor = Color.Green;
            completeNum.Location = new Point(3, 17);
            completeNum.Name = "completeNum";
            completeNum.Size = new Size(25, 30);
            completeNum.TabIndex = 6;
            completeNum.Text = "0";
            // 
            // watchingPanel
            // 
            watchingPanel.Controls.Add(label9);
            watchingPanel.Controls.Add(watchNum);
            watchingPanel.Location = new Point(279, 9);
            watchingPanel.Name = "watchingPanel";
            watchingPanel.Size = new Size(125, 79);
            watchingPanel.TabIndex = 2;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(8, 49);
            label9.Name = "label9";
            label9.Size = new Size(71, 20);
            label9.TabIndex = 5;
            label9.Text = "Watching";
            // 
            // watchNum
            // 
            watchNum.AutoSize = true;
            watchNum.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            watchNum.ForeColor = Color.Blue;
            watchNum.Location = new Point(6, 17);
            watchNum.Name = "watchNum";
            watchNum.Size = new Size(25, 30);
            watchNum.TabIndex = 4;
            watchNum.Text = "0";
            // 
            // planningPanel
            // 
            planningPanel.Controls.Add(label7);
            planningPanel.Controls.Add(planNum);
            planningPanel.Location = new Point(148, 9);
            planningPanel.Name = "planningPanel";
            planningPanel.Size = new Size(125, 79);
            planningPanel.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(9, 49);
            label7.Name = "label7";
            label7.Size = new Size(100, 20);
            label7.TabIndex = 3;
            label7.Text = "Plan to Watch";
            // 
            // planNum
            // 
            planNum.AutoSize = true;
            planNum.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            planNum.ForeColor = Color.FromArgb(128, 128, 255);
            planNum.Location = new Point(7, 17);
            planNum.Name = "planNum";
            planNum.Size = new Size(25, 30);
            planNum.TabIndex = 2;
            planNum.Text = "0";
            // 
            // totalPanel
            // 
            totalPanel.Controls.Add(label6);
            totalPanel.Controls.Add(totalNum);
            totalPanel.Location = new Point(17, 9);
            totalPanel.Name = "totalPanel";
            totalPanel.Size = new Size(125, 79);
            totalPanel.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(7, 49);
            label6.Name = "label6";
            label6.Size = new Size(93, 20);
            label6.TabIndex = 1;
            label6.Text = "Total Movies";
            // 
            // totalNum
            // 
            totalNum.AutoSize = true;
            totalNum.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            totalNum.Location = new Point(5, 17);
            totalNum.Name = "totalNum";
            totalNum.Size = new Size(25, 30);
            totalNum.TabIndex = 0;
            totalNum.Text = "0";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(addBtn);
            groupBox1.Controls.Add(progressBox);
            groupBox1.Controls.Add(label20);
            groupBox1.Controls.Add(titleBox);
            groupBox1.Controls.Add(label19);
            groupBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(8, 176);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(273, 235);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Add Movie / Film";
            // 
            // addBtn
            // 
            addBtn.BackColor = SystemColors.Highlight;
            addBtn.ForeColor = Color.White;
            addBtn.Location = new Point(16, 170);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(235, 40);
            addBtn.TabIndex = 4;
            addBtn.Text = "Add Movie";
            addBtn.UseVisualStyleBackColor = false;
            addBtn.Click += addBtn_Click;
            // 
            // progressBox
            // 
            progressBox.DropDownStyle = ComboBoxStyle.DropDownList;
            progressBox.FormattingEnabled = true;
            progressBox.Location = new Point(16, 120);
            progressBox.Name = "progressBox";
            progressBox.Size = new Size(235, 25);
            progressBox.TabIndex = 3;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label20.Location = new Point(12, 96);
            label20.Name = "label20";
            label20.Size = new Size(111, 17);
            label20.TabIndex = 2;
            label20.Text = "Progress / Status:";
            // 
            // titleBox
            // 
            titleBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            titleBox.ForeColor = SystemColors.WindowText;
            titleBox.Location = new Point(15, 52);
            titleBox.Name = "titleBox";
            titleBox.PlaceholderText = "Enter movie or film title...";
            titleBox.Size = new Size(236, 25);
            titleBox.TabIndex = 1;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.Location = new Point(12, 32);
            label19.Name = "label19";
            label19.Size = new Size(35, 17);
            label19.TabIndex = 0;
            label19.Text = "Title:";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.White;
            groupBox2.Controls.Add(deleteBtn);
            groupBox2.Controls.Add(label23);
            groupBox2.Controls.Add(saveBtn);
            groupBox2.Controls.Add(titleBoxE);
            groupBox2.Controls.Add(progressBoxE);
            groupBox2.Controls.Add(label22);
            groupBox2.Controls.Add(label21);
            groupBox2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(8, 424);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(273, 235);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Edit Selected Movie";
            // 
            // deleteBtn
            // 
            deleteBtn.BackColor = Color.Crimson;
            deleteBtn.ForeColor = Color.White;
            deleteBtn.Location = new Point(142, 177);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(106, 40);
            deleteBtn.TabIndex = 11;
            deleteBtn.Text = "Delete";
            deleteBtn.UseVisualStyleBackColor = false;
            deleteBtn.Click += btnDelete_Click;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label23.Location = new Point(8, 17);
            label23.Name = "label23";
            label23.Size = new Size(170, 17);
            label23.TabIndex = 10;
            label23.Text = "(Double click Movie to Select)";
            // 
            // saveBtn
            // 
            saveBtn.BackColor = Color.Green;
            saveBtn.ForeColor = Color.White;
            saveBtn.Location = new Point(13, 177);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(123, 40);
            saveBtn.TabIndex = 9;
            saveBtn.Text = "Save Changes";
            saveBtn.UseVisualStyleBackColor = false;
            saveBtn.Click += saveBtn_Click;
            // 
            // titleBoxE
            // 
            titleBoxE.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            titleBoxE.ForeColor = SystemColors.WindowText;
            titleBoxE.Location = new Point(12, 59);
            titleBoxE.Name = "titleBoxE";
            titleBoxE.Size = new Size(236, 25);
            titleBoxE.TabIndex = 6;
            // 
            // progressBoxE
            // 
            progressBoxE.DropDownStyle = ComboBoxStyle.DropDownList;
            progressBoxE.FormattingEnabled = true;
            progressBoxE.Location = new Point(13, 127);
            progressBoxE.Name = "progressBoxE";
            progressBoxE.Size = new Size(235, 25);
            progressBoxE.TabIndex = 8;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label22.Location = new Point(9, 39);
            label22.Name = "label22";
            label22.Size = new Size(35, 17);
            label22.TabIndex = 5;
            label22.Text = "Title:";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label21.Location = new Point(9, 103);
            label21.Name = "label21";
            label21.Size = new Size(111, 17);
            label21.TabIndex = 7;
            label21.Text = "Progress / Status:";
            // 
            // panel1
            // 
            panel1.Controls.Add(resetBtn);
            panel1.Controls.Add(statusBox);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(searchBox);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(287, 176);
            panel1.Name = "panel1";
            panel1.Size = new Size(655, 55);
            panel1.TabIndex = 4;
            // 
            // resetBtn
            // 
            resetBtn.Location = new Point(527, 17);
            resetBtn.Name = "resetBtn";
            resetBtn.Size = new Size(68, 25);
            resetBtn.TabIndex = 4;
            resetBtn.Text = "Reset";
            resetBtn.UseVisualStyleBackColor = true;
            resetBtn.Click += resetBtn_Click;
            // 
            // statusBox
            // 
            statusBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusBox.FormattingEnabled = true;
            statusBox.Location = new Point(344, 19);
            statusBox.Name = "statusBox";
            statusBox.Size = new Size(168, 23);
            statusBox.TabIndex = 3;
            statusBox.SelectedIndexChanged += Filter_changed;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(296, 22);
            label4.Name = "label4";
            label4.Size = new Size(46, 17);
            label4.TabIndex = 2;
            label4.Text = "Status:";
            // 
            // searchBox
            // 
            searchBox.Location = new Point(64, 19);
            searchBox.Name = "searchBox";
            searchBox.Size = new Size(216, 23);
            searchBox.TabIndex = 1;
            searchBox.TextChanged += Filter_changed;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(14, 22);
            label3.Name = "label3";
            label3.Size = new Size(50, 17);
            label3.TabIndex = 0;
            label3.Text = "Search:";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(287, 226);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(655, 433);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // main
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(947, 671);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(summaryPanel);
            Controls.Add(HeaderPanel);
            Name = "main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "main";
            Load += main_Load;
            HeaderPanel.ResumeLayout(false);
            HeaderPanel.PerformLayout();
            summaryPanel.ResumeLayout(false);
            dropPanel.ResumeLayout(false);
            dropPanel.PerformLayout();
            pausePanel.ResumeLayout(false);
            pausePanel.PerformLayout();
            rewatchPanel.ResumeLayout(false);
            rewatchPanel.PerformLayout();
            completePanel.ResumeLayout(false);
            completePanel.PerformLayout();
            watchingPanel.ResumeLayout(false);
            watchingPanel.PerformLayout();
            planningPanel.ResumeLayout(false);
            planningPanel.PerformLayout();
            totalPanel.ResumeLayout(false);
            totalPanel.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel HeaderPanel;
        private Label label1;
        private Label signUser;
        private Button logoutBtn;
        private Panel summaryPanel;
        private Panel totalPanel;
        private Panel dropPanel;
        private Panel pausePanel;
        private Panel rewatchPanel;
        private Panel completePanel;
        private Panel watchingPanel;
        private Panel planningPanel;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Panel panel1;
        private Label label3;
        private TextBox searchBox;
        private Label label4;
        private Button resetBtn;
        private ComboBox statusBox;
        private DataGridView dataGridView1;
        private Label totalNum;
        private Label label6;
        private Label label7;
        private Label planNum;
        private Label label11;
        private Label completeNum;
        private Label label9;
        private Label watchNum;
        private Label label13;
        private Label rewatchNum;
        private Label label17;
        private Label rewatchedNum;
        private Label label15;
        private Label pauseNum;
        private TextBox titleBox;
        private Label label19;
        private Label label20;
        private ComboBox progressBox;
        private Button addBtn;
        private Button saveBtn;
        private TextBox titleBoxE;
        private ComboBox progressBoxE;
        private Label label22;
        private Label label21;
        private Label label23;
        private Button deleteBtn;
    }
}