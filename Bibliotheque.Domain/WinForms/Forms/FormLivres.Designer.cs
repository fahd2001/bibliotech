namespace BibliothequeTP3.WinForms.Forms
{
    partial class FormLivres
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
            this.dgvLivres = new System.Windows.Forms.DataGridView();
            this.txtTitre = new System.Windows.Forms.TextBox();
            this.txtAuteur = new System.Windows.Forms.TextBox();
            this.txtCategorie = new System.Windows.Forms.TextBox();
            this.numQuantite = new System.Windows.Forms.NumericUpDown();
            this.chkDisponible = new System.Windows.Forms.CheckBox();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvLivres)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantite)).BeginInit();
            this.SuspendLayout();

            // dgvLivres
            this.dgvLivres.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLivres.Location = new System.Drawing.Point(12, 12);
            this.dgvLivres.Name = "dgvLivres";
            this.dgvLivres.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLivres.Size = new System.Drawing.Size(776, 300);
            this.dgvLivres.TabIndex = 0;
            this.dgvLivres.SelectionChanged += new System.EventHandler(this.dgvLivres_SelectionChanged);

            // Inputs
            this.txtTitre.Location = new System.Drawing.Point(120, 330);
            this.txtTitre.Size = new System.Drawing.Size(150, 30);
            this.txtTitre.TabIndex = 1;

            this.txtAuteur.Location = new System.Drawing.Point(400, 330);
            this.txtAuteur.Size = new System.Drawing.Size(150, 30);
            this.txtAuteur.TabIndex = 2;

            this.txtCategorie.Location = new System.Drawing.Point(120, 370);
            this.txtCategorie.Size = new System.Drawing.Size(150, 30);
            this.txtCategorie.TabIndex = 3;

            this.numQuantite.Location = new System.Drawing.Point(400, 370);
            this.numQuantite.Size = new System.Drawing.Size(150, 30);
            this.numQuantite.TabIndex = 4;

            this.chkDisponible.Location = new System.Drawing.Point(580, 330);
            this.chkDisponible.Text = "Est Disponible";
            this.chkDisponible.Checked = true;
            this.chkDisponible.TabIndex = 5;

            // Labels
            this.label1.Text = "Titre:"; this.label1.Location = new System.Drawing.Point(20, 333);
            this.label2.Text = "Auteur:"; this.label2.Location = new System.Drawing.Point(300, 333);
            this.label3.Text = "Catégorie:"; this.label3.Location = new System.Drawing.Point(10, 373);
            this.label4.Text = "Quantité:"; this.label4.Location = new System.Drawing.Point(300, 373);

            // Buttons
            this.btnAjouter.Location = new System.Drawing.Point(20, 410);
            this.btnAjouter.Size = new System.Drawing.Size(110, 35);
            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);

            this.btnModifier.Location = new System.Drawing.Point(140, 410);
            this.btnModifier.Size = new System.Drawing.Size(110, 35);
            this.btnModifier.Text = "Modifier";
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);

            this.btnSupprimer.Location = new System.Drawing.Point(260, 410);
            this.btnSupprimer.Size = new System.Drawing.Size(110, 35);
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);

            // FormLivres
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkDisponible);
            this.Controls.Add(this.numQuantite);
            this.Controls.Add(this.txtCategorie);
            this.Controls.Add(this.txtAuteur);
            this.Controls.Add(this.txtTitre);
            this.Controls.Add(this.dgvLivres);
            this.Name = "FormLivres";
            this.Text = "Gestion Livres";
            this.Load += new System.EventHandler(this.FormLivres_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivres)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantite)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvLivres;
        private System.Windows.Forms.TextBox txtTitre;
        private System.Windows.Forms.TextBox txtAuteur;
        private System.Windows.Forms.TextBox txtCategorie;
        private System.Windows.Forms.NumericUpDown numQuantite;
        private System.Windows.Forms.CheckBox chkDisponible;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}
