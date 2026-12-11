namespace BibliothequeTP3.WinForms.Forms
{
    partial class FormUsagers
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
            this.dgvUsagers = new System.Windows.Forms.DataGridView();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.txtPrenom = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTelephone = new System.Windows.Forms.TextBox();
            this.chkActif = new System.Windows.Forms.CheckBox();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnCacher = new System.Windows.Forms.Button(); // Activer/Désactiver
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvUsagers)).BeginInit();
            this.SuspendLayout();

            // dgvUsagers
            this.dgvUsagers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsagers.Location = new System.Drawing.Point(12, 12);
            this.dgvUsagers.Name = "dgvUsagers";
            this.dgvUsagers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsagers.Size = new System.Drawing.Size(776, 300);
            this.dgvUsagers.TabIndex = 0;
            this.dgvUsagers.SelectionChanged += new System.EventHandler(this.dgvUsagers_SelectionChanged);

            // Inputs
            this.txtNom.Location = new System.Drawing.Point(120, 330);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(150, 30);
            this.txtNom.TabIndex = 1;

            this.txtPrenom.Location = new System.Drawing.Point(400, 330);
            this.txtPrenom.Name = "txtPrenom";
            this.txtPrenom.Size = new System.Drawing.Size(150, 30);
            this.txtPrenom.TabIndex = 2;

            this.txtEmail.Location = new System.Drawing.Point(120, 370);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(150, 30);
            this.txtEmail.TabIndex = 3;

            this.txtTelephone.Location = new System.Drawing.Point(400, 370);
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Size = new System.Drawing.Size(150, 30);
            this.txtTelephone.TabIndex = 4;

            this.chkActif.Location = new System.Drawing.Point(580, 330);
            this.chkActif.Name = "chkActif";
            this.chkActif.Size = new System.Drawing.Size(100, 24);
            this.chkActif.Text = "Actif";
            this.chkActif.Checked = true;
            this.chkActif.TabIndex = 5;

            // Labels
            this.label1.Text = "Nom:"; this.label1.Location = new System.Drawing.Point(20, 333);
            this.label2.Text = "Prénom:"; this.label2.Location = new System.Drawing.Point(300, 333);
            this.label3.Text = "Email:"; this.label3.Location = new System.Drawing.Point(20, 373);
            this.label4.Text = "Tel:"; this.label4.Location = new System.Drawing.Point(300, 373);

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

            this.btnCacher.Location = new System.Drawing.Point(385, 410);
            this.btnCacher.Size = new System.Drawing.Size(180, 35);
            this.btnCacher.Text = "Activer/Désactiver";
            this.btnCacher.Click += new System.EventHandler(this.btnCacher_Click);

            // FormUsagers
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCacher);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnAjouter);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkActif);
            this.Controls.Add(this.txtTelephone);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtPrenom);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.dgvUsagers);
            this.Name = "FormUsagers";
            this.Text = "Gestion Usagers";
            this.Load += new System.EventHandler(this.FormUsagers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsagers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvUsagers;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.TextBox txtPrenom;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtTelephone;
        private System.Windows.Forms.CheckBox chkActif;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnCacher;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}
