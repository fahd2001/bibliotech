namespace BibliothequeTP3.WinForms.Forms
{
    partial class FormMenu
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
            this.btnUsagers = new System.Windows.Forms.Button();
            this.btnLivres = new System.Windows.Forms.Button();
            this.btnEmprunts = new System.Windows.Forms.Button();
            this.btnActivites = new System.Windows.Forms.Button();
            this.btnRapports = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnUsagers
            // 
            this.btnUsagers.Location = new System.Drawing.Point(50, 80);
            this.btnUsagers.Name = "btnUsagers";
            this.btnUsagers.Size = new System.Drawing.Size(200, 50);
            this.btnUsagers.TabIndex = 0;
            this.btnUsagers.Text = "Gestion des Usagers";
            this.btnUsagers.UseVisualStyleBackColor = true;
            this.btnUsagers.Click += new System.EventHandler(this.btnUsagers_Click); // Standard event
            // 
            // btnLivres
            // 
            this.btnLivres.Location = new System.Drawing.Point(50, 150);
            this.btnLivres.Name = "btnLivres";
            this.btnLivres.Size = new System.Drawing.Size(200, 50);
            this.btnLivres.TabIndex = 1;
            this.btnLivres.Text = "Gestion des Livres";
            this.btnLivres.UseVisualStyleBackColor = true;
            this.btnLivres.Click += new System.EventHandler(this.btnLivres_Click);
            // 
            // btnEmprunts
            // 
            this.btnEmprunts.Location = new System.Drawing.Point(50, 220);
            this.btnEmprunts.Name = "btnEmprunts";
            this.btnEmprunts.Size = new System.Drawing.Size(200, 50);
            this.btnEmprunts.TabIndex = 2;
            this.btnEmprunts.Text = "Gestion des Emprunts";
            this.btnEmprunts.UseVisualStyleBackColor = true;
            this.btnEmprunts.Click += new System.EventHandler(this.btnEmprunts_Click);
            // 
            // btnActivites
            // 
            this.btnActivites.Location = new System.Drawing.Point(300, 80);
            this.btnActivites.Name = "btnActivites";
            this.btnActivites.Size = new System.Drawing.Size(200, 50);
            this.btnActivites.TabIndex = 3;
            this.btnActivites.Text = "Activités et Inscriptions";
            this.btnActivites.UseVisualStyleBackColor = true;
            this.btnActivites.Click += new System.EventHandler(this.btnActivites_Click);
            // 
            // btnRapports
            // 
            this.btnRapports.Location = new System.Drawing.Point(300, 150);
            this.btnRapports.Name = "btnRapports";
            this.btnRapports.Size = new System.Drawing.Size(200, 50);
            this.btnRapports.TabIndex = 4;
            this.btnRapports.Text = "Rapports";
            this.btnRapports.UseVisualStyleBackColor = true;
            this.btnRapports.Click += new System.EventHandler(this.btnRapports_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(150, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 30);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "Bibliothèque Management";
            // 
            // FormMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnRapports);
            this.Controls.Add(this.btnActivites);
            this.Controls.Add(this.btnEmprunts);
            this.Controls.Add(this.btnLivres);
            this.Controls.Add(this.btnUsagers);
            this.Name = "FormMenu";
            this.Text = "Menu Principal";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnUsagers;
        private System.Windows.Forms.Button btnLivres;
        private System.Windows.Forms.Button btnEmprunts;
        private System.Windows.Forms.Button btnActivites;
        private System.Windows.Forms.Button btnRapports;
        private System.Windows.Forms.Label lblTitle;
    }
}
