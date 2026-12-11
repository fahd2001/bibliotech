namespace BibliothequeTP3.WinForms.Forms
{
    partial class FormEmprunts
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
            this.dgvEmprunts = new System.Windows.Forms.DataGridView();
            this.cmbUsagers = new System.Windows.Forms.ComboBox();
            this.cmbLivres = new System.Windows.Forms.ComboBox();
            this.btnEmprunter = new System.Windows.Forms.Button();
            this.btnRetourner = new System.Windows.Forms.Button();
            this.btnMarquerRetard = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.numNote = new System.Windows.Forms.NumericUpDown();
            this.txtCommentaire = new System.Windows.Forms.TextBox();
            this.btnEvaluer = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvEmprunts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNote)).BeginInit();
            this.SuspendLayout();

            // dgvEmprunts
            this.dgvEmprunts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmprunts.Location = new System.Drawing.Point(12, 12);
            this.dgvEmprunts.Name = "dgvEmprunts";
            this.dgvEmprunts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmprunts.Size = new System.Drawing.Size(776, 250);
            this.dgvEmprunts.TabIndex = 0;

            // Inputs
            this.label3.Text = "Nouvel Emprunt";
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(20, 280);
            this.label3.Size = new System.Drawing.Size(200, 30);

            this.label1.Text = "Usager:";
            this.label1.Location = new System.Drawing.Point(20, 320);
            
            this.cmbUsagers.Location = new System.Drawing.Point(80, 317);
            this.cmbUsagers.Name = "cmbUsagers";
            this.cmbUsagers.Size = new System.Drawing.Size(200, 23);
            this.cmbUsagers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.label2.Text = "Livre:";
            this.label2.Location = new System.Drawing.Point(300, 320);

            this.cmbLivres.Location = new System.Drawing.Point(340, 317);
            this.cmbLivres.Name = "cmbLivres";
            this.cmbLivres.Size = new System.Drawing.Size(200, 23);
            this.cmbLivres.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnEmprunter.Location = new System.Drawing.Point(560, 312);
            this.btnEmprunter.Size = new System.Drawing.Size(110, 35);
            this.btnEmprunter.Text = "Emprunter";
            this.btnEmprunter.Click += new System.EventHandler(this.btnEmprunter_Click);

            this.btnRetourner.Location = new System.Drawing.Point(20, 380);
            this.btnRetourner.Text = "Retourner Livre (Selection)";
            this.btnRetourner.Size = new System.Drawing.Size(180, 30);
            this.btnRetourner.Click += new System.EventHandler(this.btnRetourner_Click);
            
            this.btnMarquerRetard.Location = new System.Drawing.Point(220, 380);
            this.btnMarquerRetard.Text = "Marquer En Retard";
            this.btnMarquerRetard.Size = new System.Drawing.Size(180, 30);
            this.btnMarquerRetard.Click += new System.EventHandler(this.btnMarquerRetard_Click);

            // Evaluation Section
            this.label4.Text = "Évaluer le livre (Sélection)";
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(20, 430);
            this.label4.Size = new System.Drawing.Size(250, 25);

            this.label5.Text = "Note (1-5):";
            this.label5.Location = new System.Drawing.Point(20, 465);
            this.label5.AutoSize = true;

            this.numNote.Location = new System.Drawing.Point(100, 463);
            this.numNote.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numNote.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numNote.Value = new decimal(new int[] { 5, 0, 0, 0 });
            this.numNote.Size = new System.Drawing.Size(50, 23);

            this.label6.Text = "Commentaire:";
            this.label6.Location = new System.Drawing.Point(170, 465);
            this.label6.AutoSize = true;

            this.txtCommentaire.Location = new System.Drawing.Point(270, 463);
            this.txtCommentaire.Multiline = true;
            this.txtCommentaire.Size = new System.Drawing.Size(350, 60);

            this.btnEvaluer.Location = new System.Drawing.Point(640, 463);
            this.btnEvaluer.Text = "Ajouter Évaluation";
            this.btnEvaluer.Size = new System.Drawing.Size(130, 60);
            this.btnEvaluer.Click += new System.EventHandler(this.btnEvaluer_Click);

            // FormEmprunts
            this.ClientSize = new System.Drawing.Size(800, 560);
            this.Controls.Add(this.btnEvaluer);
            this.Controls.Add(this.txtCommentaire);
            this.Controls.Add(this.numNote);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnMarquerRetard);
            this.Controls.Add(this.btnRetourner);
            this.Controls.Add(this.btnEmprunter);
            this.Controls.Add(this.cmbLivres);
            this.Controls.Add(this.cmbUsagers);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvEmprunts);
            this.Name = "FormEmprunts";
            this.Text = "Gestion Emprunts";
            this.Load += new System.EventHandler(this.FormEmprunts_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmprunts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNote)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvEmprunts;
        private System.Windows.Forms.ComboBox cmbUsagers;
        private System.Windows.Forms.ComboBox cmbLivres;
        private System.Windows.Forms.Button btnEmprunter;
        private System.Windows.Forms.Button btnRetourner;
        private System.Windows.Forms.Button btnMarquerRetard;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numNote;
        private System.Windows.Forms.TextBox txtCommentaire;
        private System.Windows.Forms.Button btnEvaluer;
    }
}
