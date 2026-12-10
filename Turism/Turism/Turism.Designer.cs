namespace Turism
{
    partial class Turism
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
            this.lblTitlu = new System.Windows.Forms.Label();
            this.btnPoster = new System.Windows.Forms.Button();
            this.btnExcursie = new System.Windows.Forms.Button();
            this.btnInitializare = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Location = new System.Drawing.Point(196, 35);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.Size = new System.Drawing.Size(80, 13);
            this.lblTitlu.TabIndex = 0;
            this.lblTitlu.Text = "Turismul durabil";
            // 
            // btnPoster
            // 
            this.btnPoster.Location = new System.Drawing.Point(171, 128);
            this.btnPoster.Name = "btnPoster";
            this.btnPoster.Size = new System.Drawing.Size(140, 31);
            this.btnPoster.TabIndex = 1;
            this.btnPoster.Text = "Genereaza Poster";
            this.btnPoster.UseVisualStyleBackColor = true;
            this.btnPoster.Click += new System.EventHandler(this.btnPoster_Click);
            // 
            // btnExcursie
            // 
            this.btnExcursie.Location = new System.Drawing.Point(171, 191);
            this.btnExcursie.Name = "btnExcursie";
            this.btnExcursie.Size = new System.Drawing.Size(140, 31);
            this.btnExcursie.TabIndex = 2;
            this.btnExcursie.Text = "Vizualizare excursie";
            this.btnExcursie.UseVisualStyleBackColor = true;
            this.btnExcursie.Click += new System.EventHandler(this.btnExcursie_Click);
            // 
            // btnInitializare
            // 
            this.btnInitializare.Location = new System.Drawing.Point(171, 67);
            this.btnInitializare.Name = "btnInitializare";
            this.btnInitializare.Size = new System.Drawing.Size(140, 31);
            this.btnInitializare.TabIndex = 3;
            this.btnInitializare.Text = "Initializare";
            this.btnInitializare.UseVisualStyleBackColor = true;
            this.btnInitializare.Click += new System.EventHandler(this.btnInitializare_Click);
            // 
            // Turism
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 311);
            this.Controls.Add(this.btnInitializare);
            this.Controls.Add(this.btnExcursie);
            this.Controls.Add(this.btnPoster);
            this.Controls.Add(this.lblTitlu);
            this.Name = "Turism";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.Button btnPoster;
        private System.Windows.Forms.Button btnExcursie;
        private System.Windows.Forms.Button btnInitializare;
    }
}

