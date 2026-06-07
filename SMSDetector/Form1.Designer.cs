namespace SMSDetector
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtPoruka = new TextBox();
            btnProveri = new Button();
            lblRezultat = new Label();
            SuspendLayout();
            // 
            // txtPoruka
            // 
            txtPoruka.Location = new Point(82, 96);
            txtPoruka.Name = "txtPoruka";
            txtPoruka.Size = new Size(125, 27);
            txtPoruka.TabIndex = 0;
            // 
            // btnProveri
            // 
            btnProveri.Location = new Point(113, 164);
            btnProveri.Name = "btnProveri";
            btnProveri.Size = new Size(94, 29);
            btnProveri.TabIndex = 1;
            btnProveri.Text = "Proveri";
            btnProveri.UseVisualStyleBackColor = true;
            btnProveri.Click += btnProveri_Click;
            // 
            // lblRezultat
            // 
            lblRezultat.AutoSize = true;
            lblRezultat.Location = new Point(135, 237);
            lblRezultat.Name = "lblRezultat";
            lblRezultat.Size = new Size(0, 20);
            lblRezultat.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblRezultat);
            Controls.Add(btnProveri);
            Controls.Add(txtPoruka);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPoruka;
        private Button btnProveri;
        private Label lblRezultat;
    }
}
