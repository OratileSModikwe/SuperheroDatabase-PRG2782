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
        private Button btnView;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Initialize controls
            this.txtHeroID = new TextBox();
            this.txtName = new TextBox();
            this.txtAge = new TextBox();
            this.txtPower = new TextBox();
            this.txtScore = new TextBox();
            this.dgvHeroes = new DataGridView();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnView = new Button();

            // Form settings
            this.ClientSize = new System.Drawing.Size(600, 500);
            this.Text = "Superhero App";

            // TextBoxes
            this.txtHeroID.Location = new System.Drawing.Point(20, 20);
            this.txtHeroID.Width = 150;
            this.txtHeroID.Text = "";

            this.txtName.Location = new System.Drawing.Point(20, 50);
            this.txtName.Width = 150;
            this.txtName.Text = "";

            this.txtAge.Location = new System.Drawing.Point(20, 80);
            this.txtAge.Width = 150;
            this.txtAge.Text = "";

            this.txtPower.Location = new System.Drawing.Point(20, 110);
            this.txtPower.Width = 150;
            this.txtPower.Text = "";

            this.txtScore.Location = new System.Drawing.Point(20, 140);
            this.txtScore.Width = 150;
            this.txtScore.Text = "";

            // Buttons
            this.btnAdd.Text = "Add";
            this.btnAdd.Location = new System.Drawing.Point(200, 20);
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

            this.btnUpdate.Text = "Update";
            this.btnUpdate.Location = new System.Drawing.Point(200, 50);
            this.btnUpdate.Click += new EventHandler(this.btnUpdate_Click);

            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(200, 80);
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            this.btnView.Text = "View";
            this.btnView.Location = new System.Drawing.Point(200, 110);
            this.btnView.Click += new EventHandler(this.btnView_Click);

            // DataGridView
            this.dgvHeroes.Location = new System.Drawing.Point(20, 180);
            this.dgvHeroes.Size = new System.Drawing.Size(550, 280);
            this.dgvHeroes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHeroes.ReadOnly = true;
            this.dgvHeroes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHeroes.CellClick += DgvHeroes_CellClick;

            // Add controls to form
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

            this.Load += new EventHandler(this.MainForm_Load);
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
    }
}
