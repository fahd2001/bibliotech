namespace BibliothequeTP3.WinForms.Forms
{
    partial class FormActivites
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvActivites = new System.Windows.Forms.DataGridView();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.numCapacite = new System.Windows.Forms.NumericUpDown();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            
            // Inscription Section
            this.label4 = new System.Windows.Forms.Label();
            this.dgvParticipations = new System.Windows.Forms.DataGridView();
            this.cmbUsagers = new System.Windows.Forms.ComboBox();
            this.btnInscrire = new System.Windows.Forms.Button();
            this.btnDesinscrire = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvActivites)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParticipations)).BeginInit();
            this.SuspendLayout();

            // dgvActivites
            this.dgvActivites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActivites.Location = new System.Drawing.Point(12, 12);
            this.dgvActivites.Name = "dgvActivites";
            this.dgvActivites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActivites.Size = new System.Drawing.Size(776, 200);
            this.dgvActivites.TabIndex = 0;
            this.dgvActivites.SelectionChanged += new System.EventHandler(this.dgvActivites_SelectionChanged);

            // Inputs
            // Row 1: Horizontal Layout with Generous Spacing
            
            // 1. Nom
            this.label1.Text = "Nom:"; 
            this.label1.Location = new System.Drawing.Point(20, 233);
            this.label1.AutoSize = true;
            
            this.txtNom.Location = new System.Drawing.Point(80, 230);
            this.txtNom.Size = new System.Drawing.Size(160, 30);
            this.txtNom.TabIndex = 1;

            // 2. Type
            this.label2.Text = "Type:"; 
            this.label2.Location = new System.Drawing.Point(300, 233);
            this.label2.AutoSize = true;
            
            this.cmbType.Location = new System.Drawing.Point(360, 230);
            this.cmbType.Size = new System.Drawing.Size(160, 30);
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.TabIndex = 2;

            // 3. Capacite
            this.label3.Text = "Capacité:"; 
            this.label3.Location = new System.Drawing.Point(560, 233);
            this.label3.AutoSize = true;
            
            this.numCapacite.Location = new System.Drawing.Point(640, 230);
            this.numCapacite.TabIndex = 3;
            this.numCapacite.Size = new System.Drawing.Size(80, 30);

            // Buttons - Y=280. Widen buttons to fit 11pt text.
            this.btnAjouter.Location = new System.Drawing.Point(20, 280);
            this.btnAjouter.Size = new System.Drawing.Size(110, 35);
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);

            this.btnModifier.Location = new System.Drawing.Point(140, 280);
            this.btnModifier.Size = new System.Drawing.Size(110, 35);
            this.btnModifier.Text = "Modifier";
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            
            this.btnSupprimer.Location = new System.Drawing.Point(260, 280);
            this.btnSupprimer.Size = new System.Drawing.Size(110, 35);
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);

            // Inscriptions - Shifted Down to Y=330 to give breathing room
            this.label4.Text = "Participants à l'activité:";
            this.label4.Location = new System.Drawing.Point(20, 340);
            this.label4.Size = new System.Drawing.Size(300, 25);
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.dgvParticipations.Location = new System.Drawing.Point(20, 370);
            this.dgvParticipations.Size = new System.Drawing.Size(400, 150);
            this.dgvParticipations.Name = "dgvParticipations";
            
            this.cmbUsagers.Location = new System.Drawing.Point(450, 370);
            this.cmbUsagers.Size = new System.Drawing.Size(200, 30);
            this.cmbUsagers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnInscrire.Location = new System.Drawing.Point(450, 410);
            this.btnInscrire.Text = "Inscrire Usager";
            this.btnInscrire.Size = new System.Drawing.Size(150, 35);
            this.btnInscrire.Click += new System.EventHandler(this.btnInscrire_Click);

            this.btnDesinscrire.Location = new System.Drawing.Point(450, 455);
            this.btnDesinscrire.Text = "Desinscrire Usager";
            this.btnDesinscrire.Size = new System.Drawing.Size(150, 35);
            this.btnDesinscrire.Click += new System.EventHandler(this.btnDesinscrire_Click);

            // FormActivites
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.btnDesinscrire);
            this.Controls.Add(this.btnInscrire);
            this.Controls.Add(this.cmbUsagers);
            this.Controls.Add(this.dgvParticipations);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numCapacite);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.dgvActivites);
            this.Name = "FormActivites";
            this.Text = "Gestion Activités";
            this.Load += new System.EventHandler(this.FormActivites_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivites)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParticipations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvActivites;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.NumericUpDown numCapacite;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvParticipations;
        private System.Windows.Forms.ComboBox cmbUsagers;
        private System.Windows.Forms.Button btnInscrire;
        private System.Windows.Forms.Button btnDesinscrire;
    }
}
