namespace Turism
{
    partial class GenereazaPoster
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GenereazaPoster));
            this.lblLocalitate = new System.Windows.Forms.Label();
            this.lblImagine = new System.Windows.Forms.Label();
            this.lblTitlu = new System.Windows.Forms.Label();
            this.lblLista = new System.Windows.Forms.Label();
            this.cmbLocalitate = new System.Windows.Forms.ComboBox();
            this.cmbImagine = new System.Windows.Forms.ComboBox();
            this.picImagine = new System.Windows.Forms.PictureBox();
            this.lstImagini = new System.Windows.Forms.ListBox();
            this.txtTitlu = new System.Windows.Forms.TextBox();
            this.btnAdauga = new System.Windows.Forms.Button();
            this.btnGenerare = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picImagine)).BeginInit();
            this.SuspendLayout();
            // 
            // lblLocalitate
            // 
            this.lblLocalitate.AutoSize = true;
            this.lblLocalitate.Location = new System.Drawing.Point(21, 25);
            this.lblLocalitate.Name = "lblLocalitate";
            this.lblLocalitate.Size = new System.Drawing.Size(53, 13);
            this.lblLocalitate.TabIndex = 0;
            this.lblLocalitate.Text = "Localitate";
            // 
            // lblImagine
            // 
            this.lblImagine.AutoSize = true;
            this.lblImagine.Location = new System.Drawing.Point(21, 104);
            this.lblImagine.Name = "lblImagine";
            this.lblImagine.Size = new System.Drawing.Size(44, 13);
            this.lblImagine.TabIndex = 1;
            this.lblImagine.Text = "Imagine";
            // 
            // lblTitlu
            // 
            this.lblTitlu.AutoSize = true;
            this.lblTitlu.Location = new System.Drawing.Point(21, 400);
            this.lblTitlu.Name = "lblTitlu";
            this.lblTitlu.Size = new System.Drawing.Size(27, 13);
            this.lblTitlu.TabIndex = 2;
            this.lblTitlu.Text = "Titlu";
            // 
            // lblLista
            // 
            this.lblLista.AutoSize = true;
            this.lblLista.Location = new System.Drawing.Point(21, 216);
            this.lblLista.Name = "lblLista";
            this.lblLista.Size = new System.Drawing.Size(66, 13);
            this.lblLista.TabIndex = 3;
            this.lblLista.Text = "LIsta Imagini";
            // 
            // cmbLocalitate
            // 
            this.cmbLocalitate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocalitate.FormattingEnabled = true;
            this.cmbLocalitate.Location = new System.Drawing.Point(24, 52);
            this.cmbLocalitate.Name = "cmbLocalitate";
            this.cmbLocalitate.Size = new System.Drawing.Size(200, 21);
            this.cmbLocalitate.TabIndex = 4;
            this.cmbLocalitate.SelectedIndexChanged += new System.EventHandler(this.cmbLocalitate_SelectedIndexChanged);
            // 
            // cmbImagine
            // 
            this.cmbImagine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbImagine.FormattingEnabled = true;
            this.cmbImagine.Location = new System.Drawing.Point(24, 140);
            this.cmbImagine.Name = "cmbImagine";
            this.cmbImagine.Size = new System.Drawing.Size(200, 21);
            this.cmbImagine.TabIndex = 5;
            this.cmbImagine.SelectedIndexChanged += new System.EventHandler(this.cmbImagine_SelectedIndexChanged);
            // 
            // picImagine
            // 
            this.picImagine.Image = ((System.Drawing.Image)(resources.GetObject("picImagine.Image")));
            this.picImagine.Location = new System.Drawing.Point(254, 52);
            this.picImagine.Name = "picImagine";
            this.picImagine.Size = new System.Drawing.Size(450, 300);
            this.picImagine.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picImagine.TabIndex = 6;
            this.picImagine.TabStop = false;
            this.picImagine.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // lstImagini
            // 
            this.lstImagini.FormattingEnabled = true;
            this.lstImagini.Location = new System.Drawing.Point(24, 257);
            this.lstImagini.Name = "lstImagini";
            this.lstImagini.Size = new System.Drawing.Size(200, 95);
            this.lstImagini.TabIndex = 7;
            // 
            // txtTitlu
            // 
            this.txtTitlu.Location = new System.Drawing.Point(62, 397);
            this.txtTitlu.Name = "txtTitlu";
            this.txtTitlu.Size = new System.Drawing.Size(162, 20);
            this.txtTitlu.TabIndex = 8;
            // 
            // btnAdauga
            // 
            this.btnAdauga.Location = new System.Drawing.Point(24, 167);
            this.btnAdauga.Name = "btnAdauga";
            this.btnAdauga.Size = new System.Drawing.Size(200, 34);
            this.btnAdauga.TabIndex = 9;
            this.btnAdauga.Text = "Adauga";
            this.btnAdauga.UseVisualStyleBackColor = true;
            // 
            // btnGenerare
            // 
            this.btnGenerare.Location = new System.Drawing.Point(463, 390);
            this.btnGenerare.Name = "btnGenerare";
            this.btnGenerare.Size = new System.Drawing.Size(75, 23);
            this.btnGenerare.TabIndex = 10;
            this.btnGenerare.Text = "Genereaza Poster";
            this.btnGenerare.UseVisualStyleBackColor = true;
            // 
            // GenereazaPoster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(834, 461);
            this.Controls.Add(this.btnGenerare);
            this.Controls.Add(this.btnAdauga);
            this.Controls.Add(this.txtTitlu);
            this.Controls.Add(this.lstImagini);
            this.Controls.Add(this.picImagine);
            this.Controls.Add(this.cmbImagine);
            this.Controls.Add(this.cmbLocalitate);
            this.Controls.Add(this.lblLista);
            this.Controls.Add(this.lblTitlu);
            this.Controls.Add(this.lblImagine);
            this.Controls.Add(this.lblLocalitate);
            this.Name = "GenereazaPoster";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GenereazaPoster";
            ((System.ComponentModel.ISupportInitialize)(this.picImagine)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLocalitate;
        private System.Windows.Forms.Label lblImagine;
        private System.Windows.Forms.Label lblTitlu;
        private System.Windows.Forms.Label lblLista;
        private System.Windows.Forms.ComboBox cmbLocalitate;
        private System.Windows.Forms.ComboBox cmbImagine;
        private System.Windows.Forms.PictureBox picImagine;
        private System.Windows.Forms.ListBox lstImagini;
        private System.Windows.Forms.TextBox txtTitlu;
        private System.Windows.Forms.Button btnAdauga;
        private System.Windows.Forms.Button btnGenerare;
    }
}