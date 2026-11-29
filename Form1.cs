using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BbaalePhilemon
{
    public partial class Form1 : Form
    {
        // Declare controls
        TextBox txtStudentId, txtFullName, txtArea, txtWasteWeight, txtLocation;
        ComboBox cmbFaculty, cmbActivity, cmbSpecies;
        RadioButton rdoUndergraduate, rdoPostgraduate;
        NumericUpDown numSeedlings, numHouseholds;
        GroupBox grpTree, grpCleaning, grpHygiene;
        Button btnLogActivity, btnReset, btnExport;
        Label lblFeedback;
        DataGridView dgvLog;
        ProgressBar pbTarget;

        // Tracking variables
        int totalSemesterPoints = 0;
        bool hasCongratulated = false;

        // Unique Eco-Theme Colors
        Color ecoGreen = Color.FromArgb(34, 139, 34); 
        Color ecoDark = Color.FromArgb(46, 46, 46); 

        public Form1()
        {
            InitializeComponent();
            SetupUI(); 
        }

        private void SetupUI()
        {
            // PERSONALIZED TITLE HERE
            this.Text = "🌿 Eco Serve - Bbaale Philemon (24BSIT0208)";
            this.Size = new Size(760, 780); 
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 245, 245); 
            this.Font = new Font("Segoe UI", 9, FontStyle.Regular);

            // 1. Student Identification Group
            GroupBox grpStudent = new GroupBox { Text = "👤 Student Identification", ForeColor = ecoDark, Location = new Point(20, 20), Size = new Size(700, 130) };
            grpStudent.Controls.Add(new Label { Text = "Reg No / ID:", Location = new Point(20, 30), AutoSize = true });
            txtStudentId = new TextBox { Location = new Point(150, 27), Width = 150, Text = "24BSIT0208" }; // Pre-filled for you
            grpStudent.Controls.Add(txtStudentId);

            grpStudent.Controls.Add(new Label { Text = "Full Name:", Location = new Point(330, 30), AutoSize = true });
            txtFullName = new TextBox { Location = new Point(420, 27), Width = 200, Text = "Bbaale Philemon" }; // Pre-filled for you
            grpStudent.Controls.Add(txtFullName);

            grpStudent.Controls.Add(new Label { Text = "Faculty:", Location = new Point(20, 70), AutoSize = true });
            cmbFaculty = new ComboBox { Location = new Point(150, 67), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFaculty.Items.AddRange(new object[] { "CMB", "Other" });
            cmbFaculty.SelectedIndex = 0;
            grpStudent.Controls.Add(cmbFaculty);

            rdoUndergraduate = new RadioButton { Text = "Undergraduate", Location = new Point(330, 70), Checked = true, AutoSize = true };
            rdoPostgraduate = new RadioButton { Text = "Postgraduate", Location = new Point(450, 70), AutoSize = true };
            grpStudent.Controls.Add(rdoUndergraduate);
            grpStudent.Controls.Add(rdoPostgraduate);
            this.Controls.Add(grpStudent);

            // 2. Activity Definition Group
            GroupBox grpActivity = new GroupBox { Text = "🎯 Activity Definition", ForeColor = ecoDark, Location = new Point(20, 160), Size = new Size(700, 60) };
            grpActivity.Controls.Add(new Label { Text = "Activity Type:", Location = new Point(20, 25), AutoSize = true });
            cmbActivity = new ComboBox { Location = new Point(150, 22), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbActivity.Items.AddRange(new object[] { "Indigenous Tree Planting", "Community Cleaning", "Hygiene & Sanitation Drive" });
            cmbActivity.SelectedIndexChanged += CmbActivity_SelectedIndexChanged;
            grpActivity.Controls.Add(cmbActivity);
            this.Controls.Add(grpActivity);

            // 3. Dynamic Panels
            grpTree = new GroupBox { Text = "🌱 Tree Planting Details", ForeColor = ecoGreen, Location = new Point(20, 230), Size = new Size(700, 80), Visible = false };
            grpTree.Controls.Add(new Label { Text = "Species:", Location = new Point(20, 30), AutoSize = true });
            cmbSpecies = new ComboBox { Location = new Point(150, 27), Width = 200 };
            grpTree.Controls.Add(cmbSpecies);
            grpTree.Controls.Add(new Label { Text = "Seedlings:", Location = new Point(380, 30), AutoSize = true });
            numSeedlings = new NumericUpDown { Location = new Point(480, 27), Width = 150, Maximum = 10000 };
            grpTree.Controls.Add(numSeedlings);
            this.Controls.Add(grpTree);

            grpCleaning = new GroupBox { Text = "🧹 Cleaning Details", ForeColor = ecoGreen, Location = new Point(20, 230), Size = new Size(700, 80), Visible = false };
            grpCleaning.Controls.Add(new Label { Text = "Area (sqm):", Location = new Point(20, 30), AutoSize = true });
            txtArea = new TextBox { Location = new Point(150, 27), Width = 150 };
            grpCleaning.Controls.Add(txtArea);
            grpCleaning.Controls.Add(new Label { Text = "Waste (kg):", Location = new Point(380, 30), AutoSize = true });
            txtWasteWeight = new TextBox { Location = new Point(480, 27), Width = 150 };
            grpCleaning.Controls.Add(txtWasteWeight);
            this.Controls.Add(grpCleaning);

            grpHygiene = new GroupBox { Text = "🚰 Hygiene Details", ForeColor = ecoGreen, Location = new Point(20, 230), Size = new Size(700, 80), Visible = false };
            grpHygiene.Controls.Add(new Label { Text = "Target Parish:", Location = new Point(20, 30), AutoSize = true });
            txtLocation = new TextBox { Location = new Point(150, 27), Width = 200 };
            grpHygiene.Controls.Add(txtLocation);
            grpHygiene.Controls.Add(new Label { Text = "Households:", Location = new Point(380, 30), AutoSize = true });
            numHouseholds = new NumericUpDown { Location = new Point(480, 27), Width = 150, Maximum = 10000 };
            grpHygiene.Controls.Add(numHouseholds);
            this.Controls.Add(grpHygiene);

            // 4. Action Controls (Modern Flat Buttons)
            btnLogActivity = new Button { Text = "✅ Log Activity", Location = new Point(150, 330), Size = new Size(130, 40), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnLogActivity.FlatStyle = FlatStyle.Flat; btnLogActivity.FlatAppearance.BorderSize = 0;
            btnLogActivity.BackColor = ecoGreen; btnLogActivity.ForeColor = Color.White;
            btnLogActivity.Click += BtnLogActivity_Click;
            this.Controls.Add(btnLogActivity);

            btnReset = new Button { Text = "🔄 Reset Form", Location = new Point(300, 330), Size = new Size(120, 40), Font = new Font("Segoe UI", 10) };
            btnReset.FlatStyle = FlatStyle.Flat; btnReset.FlatAppearance.BorderSize = 0;
            btnReset.BackColor = Color.Gray; btnReset.ForeColor = Color.White;
            btnReset.Click += BtnReset_Click;
            this.Controls.Add(btnReset);

            btnExport = new Button { Text = "📥 Export CSV", Location = new Point(590, 330), Size = new Size(130, 40), Font = new Font("Segoe UI", 10) };
            btnExport.FlatStyle = FlatStyle.Flat; btnExport.FlatAppearance.BorderSize = 0;
            btnExport.BackColor = Color.SteelBlue; btnExport.ForeColor = Color.White;
            btnExport.Click += BtnExport_Click;
            this.Controls.Add(btnExport);

            lblFeedback = new Label { Location = new Point(430, 335), Size = new Size(150, 30), Font = new Font("Segoe UI", 9, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            this.Controls.Add(lblFeedback);

            // 5. Progress Bar
            Label lblProgress = new Label { Text = "Semester Target (100 pts):", Location = new Point(20, 390), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            this.Controls.Add(lblProgress);
            pbTarget = new ProgressBar { Location = new Point(200, 388), Size = new Size(520, 25), Minimum = 0, Maximum = 100 };
            this.Controls.Add(pbTarget);

            // 6. DataGridView
            dgvLog = new DataGridView 
            { 
                Location = new Point(20, 430), 
                Size = new Size(700, 280),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };
            dgvLog.EnableHeadersVisualStyles = false;
            dgvLog.ColumnHeadersDefaultCellStyle.BackColor = ecoGreen;
            dgvLog.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLog.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvLog.ColumnHeadersHeight = 35;
            
            dgvLog.Columns.Add("RegNo", "Reg No");
            dgvLog.Columns.Add("Name", "Full Name");
            dgvLog.Columns.Add("Activity", "Activity Type");
            dgvLog.Columns.Add("Metric", "Impact Metric");
            dgvLog.Columns.Add("Points", "Points Earned");
            this.Controls.Add(dgvLog);

            cmbActivity.SelectedIndex = 0;
        }

        private void CmbActivity_SelectedIndexChanged(object? sender, EventArgs e)
        {
            grpTree.Visible = false;
            grpCleaning.Visible = false;
            grpHygiene.Visible = false;

            string selected = cmbActivity.SelectedItem?.ToString() ?? "";

            if (selected == "Indigenous Tree Planting") grpTree.Visible = true;
            else if (selected == "Community Cleaning") grpCleaning.Visible = true;
            else if (selected == "Hygiene & Sanitation Drive") grpHygiene.Visible = true;
        }

        private void BtnLogActivity_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStudentId.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
                    throw new Exception("Reg No and Name required.");

                string selectedActivity = cmbActivity.SelectedItem?.ToString() ?? "";
                int points = 0;
                string impactMetric = "";

                if (selectedActivity == "Indigenous Tree Planting")
                {
                    if (string.IsNullOrWhiteSpace(cmbSpecies.Text)) throw new Exception("Enter tree species.");
                    points = (int)numSeedlings.Value * 10;
                    impactMetric = $"{numSeedlings.Value} seedlings";
                }
                else if (selectedActivity == "Community Cleaning")
                {
                    if (!double.TryParse(txtArea.Text, out double area) || !double.TryParse(txtWasteWeight.Text, out double weight))
                        throw new FormatException("Area and Waste must be numbers.");
                    
                    points = (int)(weight * 20); 
                    impactMetric = $"{weight} kg waste";
                }
                else if (selectedActivity == "Hygiene & Sanitation Drive")
                {
                    if (string.IsNullOrWhiteSpace(txtLocation.Text)) throw new Exception("Target Parish required.");
                    points = (int)numHouseholds.Value * 50; 
                    impactMetric = $"{numHouseholds.Value} households";
                }

                dgvLog.Rows.Add(txtStudentId.Text, txtFullName.Text, selectedActivity, impactMetric, points);

                totalSemesterPoints += points;
                pbTarget.Value = Math.Min(totalSemesterPoints, 100);

                lblFeedback.Text = $"Logged! +{points} pts.";
                lblFeedback.ForeColor = ecoGreen;

                if (totalSemesterPoints >= 100 && !hasCongratulated)
                {
                    MessageBox.Show("🌳 FANTASTIC WORK! 🌳\n\nYou have reached the 100-point semester target for Eco Serve!\nKeep saving the planet!", "Target Achieved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    hasCongratulated = true; 
                }
            }
            catch (Exception ex)
            {
                lblFeedback.Text = "Error: " + ex.Message;
                lblFeedback.ForeColor = Color.Crimson;
            }
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            txtStudentId.Text = "24BSIT0208";
            txtFullName.Text = "Bbaale Philemon";
            rdoUndergraduate.Checked = true;
            cmbActivity.SelectedIndex = 0;
            cmbSpecies.Text = "";
            numSeedlings.Value = 0;
            txtArea.Clear();
            txtWasteWeight.Clear();
            txtLocation.Clear();
            numHouseholds.Value = 0;
            lblFeedback.Text = "";
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            if (dgvLog.Rows.Count == 0)
            {
                MessageBox.Show("No data to export!", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (StreamWriter sw = new StreamWriter("BbaalePhilemon_EcoServe_Report.csv"))
                {
                    sw.WriteLine("Reg No,Full Name,Activity Type,Impact Metric,Points Earned");
                    
                    foreach (DataGridViewRow row in dgvLog.Rows)
                    {
                        sw.WriteLine($"{row.Cells[0].Value},{row.Cells[1].Value},{row.Cells[2].Value},{row.Cells[3].Value},{row.Cells[4].Value}");
                    }
                }
                MessageBox.Show("Data exported successfully! File saved as 'BbaalePhilemon_EcoServe_Report.csv'.", "Export Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting: " + ex.Message);
            }
        }
    }
}