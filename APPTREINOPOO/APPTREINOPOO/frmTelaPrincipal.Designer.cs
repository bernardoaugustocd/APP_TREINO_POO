namespace APPTREINOPOO
{
    partial class frmTelaPrincipal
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
            lblTitulo_Tela_Principal = new Label();
            SuspendLayout();
            // 
            // lblTitulo_Tela_Principal
            // 
            lblTitulo_Tela_Principal.AutoSize = true;
            lblTitulo_Tela_Principal.Font = new Font("Arial", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo_Tela_Principal.Location = new Point(287, 31);
            lblTitulo_Tela_Principal.Name = "lblTitulo_Tela_Principal";
            lblTitulo_Tela_Principal.Size = new Size(227, 37);
            lblTitulo_Tela_Principal.TabIndex = 0;
            lblTitulo_Tela_Principal.Text = "Tela Principal";
            // 
            // frmTelaPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblTitulo_Tela_Principal);
            Name = "frmTelaPrincipal";
            Text = "frmTelaPrincipal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo_Tela_Principal;
    }
}