namespace BibliothequeTP3.WinForms.Forms
{
    partial class FormRapports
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
            this.dgvRapport = new System.Windows.Forms.DataGridView();
            this.btnEmpruntsParUsager = new System.Windows.Forms.Button();
            this.btnParticipationsParActivite = new System.Windows.Forms.Button();
            this.btnEvaluationsLivres = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvRapport)).BeginInit();
            this.SuspendLayout();

            // Grid
            this.dgvRapport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRapport.Location = new System.Drawing.Point(12, 60);
            this.dgvRapport.Size = new System.Drawing.Size(776, 300);
            this.dgvRapport.Name = "dgvRapport";
            
            // Buttons
            this.btnEmpruntsParUsager.Location = new System.Drawing.Point(12, 12);
            this.btnEmpruntsParUsager.Size = new System.Drawing.Size(150, 40);
            this.btnEmpruntsParUsager.Text = "Emprunts / Usager";
            this.btnEmpruntsParUsager.Click += new System.EventHandler(this.btnEmpruntsParUsager_Click);

            this.btnParticipationsParActivite.Location = new System.Drawing.Point(180, 12);
            this.btnParticipationsParActivite.Size = new System.Drawing.Size(160, 40);
            this.btnParticipationsParActivite.Text = "Participants / Activité";
            this.btnParticipationsParActivite.Click += new System.EventHandler(this.btnParticipationsParActivite_Click);

            this.btnEvaluationsLivres.Location = new System.Drawing.Point(360, 12);
            this.btnEvaluationsLivres.Size = new System.Drawing.Size(150, 40);
            this.btnEvaluationsLivres.Text = "Évaluations Livres";
            this.btnEvaluationsLivres.Click += new System.EventHandler(this.btnEvaluationsLivres_Click);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(600, 25);
            this.lblTitle.Text = "Sélectionnez un rapport";

            // Form
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnEvaluationsLivres);
            this.Controls.Add(this.btnParticipationsParActivite);
            this.Controls.Add(this.btnEmpruntsParUsager);
            this.Controls.Add(this.dgvRapport);
            this.Name = "FormRapports";
            this.Text = "Rapports";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvRapport;
        private System.Windows.Forms.Button btnEmpruntsParUsager;
        private System.Windows.Forms.Button btnParticipationsParActivite;
        private System.Windows.Forms.Button btnEvaluationsLivres;
        private System.Windows.Forms.Label lblTitle;
    }
}
