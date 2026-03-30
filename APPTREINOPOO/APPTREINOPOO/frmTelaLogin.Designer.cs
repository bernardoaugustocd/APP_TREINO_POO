namespace APPTREINOPOO
{
    partial class frmTelaLogin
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
            lblNome_Usuario = new Label();
            txtNome_Usuario = new TextBox();
            lblMatricula_Usuario = new Label();
            txtMatricula_Usuario = new TextBox();
            lblSenha_Usuario = new Label();
            txtSenha_Usuario = new TextBox();
            btnEntrar = new Button();
            SuspendLayout();
            // 
            // lblNome_Usuario
            // 
            lblNome_Usuario.AutoSize = true;
            lblNome_Usuario.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome_Usuario.Location = new Point(311, 57);
            lblNome_Usuario.Name = "lblNome_Usuario";
            lblNome_Usuario.Size = new Size(175, 29);
            lblNome_Usuario.TabIndex = 0;
            lblNome_Usuario.Text = "Nome Usuário";
            // 
            // txtNome_Usuario
            // 
            txtNome_Usuario.Location = new Point(311, 106);
            txtNome_Usuario.Name = "txtNome_Usuario";
            txtNome_Usuario.Size = new Size(175, 23);
            txtNome_Usuario.TabIndex = 1;
            // 
            // lblMatricula_Usuario
            // 
            lblMatricula_Usuario.AutoSize = true;
            lblMatricula_Usuario.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMatricula_Usuario.Location = new Point(291, 150);
            lblMatricula_Usuario.Name = "lblMatricula_Usuario";
            lblMatricula_Usuario.Size = new Size(215, 29);
            lblMatricula_Usuario.TabIndex = 2;
            lblMatricula_Usuario.Text = "Matrícula Usuário";
            // 
            // txtMatricula_Usuario
            // 
            txtMatricula_Usuario.Location = new Point(311, 205);
            txtMatricula_Usuario.Name = "txtMatricula_Usuario";
            txtMatricula_Usuario.Size = new Size(175, 23);
            txtMatricula_Usuario.TabIndex = 3;
            // 
            // lblSenha_Usuario
            // 
            lblSenha_Usuario.AutoSize = true;
            lblSenha_Usuario.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenha_Usuario.Location = new Point(311, 253);
            lblSenha_Usuario.Name = "lblSenha_Usuario";
            lblSenha_Usuario.Size = new Size(181, 29);
            lblSenha_Usuario.TabIndex = 4;
            lblSenha_Usuario.Text = "Senha Usuário";
            // 
            // txtSenha_Usuario
            // 
            txtSenha_Usuario.Location = new Point(311, 305);
            txtSenha_Usuario.Name = "txtSenha_Usuario";
            txtSenha_Usuario.Size = new Size(175, 23);
            txtSenha_Usuario.TabIndex = 5;
            // 
            // btnEntrar
            // 
            btnEntrar.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.Location = new Point(364, 353);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(75, 28);
            btnEntrar.TabIndex = 6;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // frmTelaLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEntrar);
            Controls.Add(txtSenha_Usuario);
            Controls.Add(lblSenha_Usuario);
            Controls.Add(txtMatricula_Usuario);
            Controls.Add(lblMatricula_Usuario);
            Controls.Add(txtNome_Usuario);
            Controls.Add(lblNome_Usuario);
            ForeColor = SystemColors.ControlText;
            Name = "frmTelaLogin";
            Text = "frmTelaLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome_Usuario;
        private TextBox txtNome_Usuario;
        private Label lblMatricula_Usuario;
        private TextBox txtMatricula_Usuario;
        private Label lblSenha_Usuario;
        private TextBox txtSenha_Usuario;
        private Button btnEntrar;
    }
}
