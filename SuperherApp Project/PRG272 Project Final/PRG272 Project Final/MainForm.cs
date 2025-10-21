using System;
using System.Windows.Forms;

namespace SuperheroApp
{
    public partial class MainForm : Form
    {
        // Controls
        private TextBox txtHeroID;
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtPower;
        private TextBox txtScore;
        private DataGridView dgvHeroes;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
        private Button btnView;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtHeroID = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.txtPower = new System.Windows.Forms.TextBox();
            this.txtScore = new System.Windows.Forms.TextBox();
            this.dgvHeroes = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHeroes)).BeginInit();
            this.SuspendLayout();
            // 
            // txtHeroID
            // 
            this.txtHeroID.Location = new System.Drawing.Point(108, 17);
            this.txtHeroID.Name = "txtHeroID";
            this.txtHeroID.Size = new System.Drawing.Size(150, 20);
            this.txtHeroID.TabIndex = 0;
            this.txtHeroID.TextChanged += new System.EventHandler(this.txtHeroID_TextChanged);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(108, 58);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(150, 20);
            this.txtName.TabIndex = 1;
            // 
            // txtAge
            // 
            this.txtAge.Location = new System.Drawing.Point(108, 94);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(150, 20);
            this.txtAge.TabIndex = 2;
            this.txtAge.TextChanged += new System.EventHandler(this.txtAge_TextChanged);
            // 
            // txtPower
            // 
            this.txtPower.Location = new System.Drawing.Point(108, 132);
            this.txtPower.Name = "txtPower";
            this.txtPower.Size = new System.Drawing.Size(150, 20);
            this.txtPower.TabIndex = 3;
            // 
            // txtScore
            // 
            this.txtScore.Location = new System.Drawing.Point(108, 169);
            this.txtScore.Name = "txtScore";
            this.txtScore.Size = new System.Drawing.Size(150, 20);
            this.txtScore.TabIndex = 4;
            // 
            // dgvHeroes
            // 
            this.dgvHeroes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHeroes.ColumnHeadersHeight = 46;
            this.dgvHeroes.Location = new System.Drawing.Point(15, 219);
            this.dgvHeroes.Name = "dgvHeroes";
            this.dgvHeroes.ReadOnly = true;
            this.dgvHeroes.RowHeadersWidth = 82;
            this.dgvHeroes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHeroes.Size = new System.Drawing.Size(571, 288);
            this.dgvHeroes.TabIndex = 9;
            this.dgvHeroes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHeroes_CellContentClick);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(395, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(89, 28);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Add";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(395, 52);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(89, 31);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(395, 89);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(89, 28);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnView
            // 
            this.btnView.Location = new System.Drawing.Point(395, 132);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(89, 27);
            this.btnView.TabIndex = 8;
            this.btnView.Text = "View";
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "HeroID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Hero Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 101);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 13);
            this.label3.TabIndex = 12;
            this.label3.Text = "Age";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 135);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 13);
            this.label4.TabIndex = 13;
            this.label4.Text = "Superpower";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 169);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Exam Score";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.button1.Location = new System.Drawing.Point(395, 165);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(89, 33);
            this.button1.TabIndex = 15;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // MainForm
            // 
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(653, 519);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtHeroID);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtAge);
            this.Controls.Add(this.txtPower);
            this.Controls.Add(this.txtScore);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.dgvHeroes);
            this.Name = "MainForm";
            this.Text = "Superhero App";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHeroes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInputs(out int heroID, out int age, out double score))
            {
                HeroBusiness.AddHero(heroID, txtName.Text, age, txtPower.Text, score);
                MessageBox.Show("Hero added!");
                RefreshGrid();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (ValidateInputs(out int heroID, out int age, out double score))
            {
                HeroBusiness.UpdateHero(heroID, txtName.Text, age, txtPower.Text, score);
                MessageBox.Show("Hero updated!");
                RefreshGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtHeroID.Text, out int heroID))
            {
                HeroBusiness.DeleteHero(heroID);
                MessageBox.Show("Hero deleted!");
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Invalid Hero ID for deletion.");
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvHeroes.DataSource = null;
            dgvHeroes.DataSource = HeroBusiness.ViewAllHeroes();
        }

        // Validates inputs and parses numbers safely
        private bool ValidateInputs(out int heroID, out int age, out double score)
        {
            heroID = 0; age = 0; score = 0;

            if (string.IsNullOrWhiteSpace(txtHeroID.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) ||
                string.IsNullOrWhiteSpace(txtPower.Text) ||
                string.IsNullOrWhiteSpace(txtScore.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return false;
            }

            if (!int.TryParse(txtHeroID.Text, out heroID))
            {
                MessageBox.Show("Hero ID must be a valid integer.");
                return false;
            }

            if (!int.TryParse(txtAge.Text, out age))
            {
                MessageBox.Show("Age must be a valid integer.");
                return false;
            }

            if (!double.TryParse(txtScore.Text, out score))
            {
                MessageBox.Show("Score must be a valid number (use . for decimal).");
                return false;
            }

            return true;
        }

        // Auto-fill TextBoxes when a DataGridView row is clicked
        private void DgvHeroes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHeroes.Rows[e.RowIndex];
                txtHeroID.Text = row.Cells["HeroID"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
                txtPower.Text = row.Cells["Power"].Value.ToString();
                txtScore.Text = row.Cells["Score"].Value.ToString();
            }
        }

        private void dgvHeroes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtHeroID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                LoadAllHeroes();  // Reloads filtered
                if (dgvHeroes.Rows.Count == 0)
                {
                    MessageBox.Show("No heroes found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Person 5: Enhance with specific handling (e.g., file load fail).
            }
           
        }

        private void LoadAllHeroes()
        {
            throw new NotImplementedException();
        }

        // Optional: Search on Enter key in txtSearch.
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Trigger the existing Search button action
                button1.PerformClick();

                // Prevent the default "ding" and further processing of the Enter key
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // Existing: Call LoadAllHeroes() after Add/Update/Delete for refresh.
        // e.g., in btnAdd_Click: ... manager.AddSuperhero(...); LoadAllHeroes();
    }

}
