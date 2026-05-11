namespace Controle
{
    partial class frmprincipal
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
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btnentrar = new Button();
            btnlimpar = new Button();
            lblusuario = new Label();
            lblsenha = new Label();
            txtusuario = new TextBox();
            txtsenha = new TextBox();
            SuspendLayout();
            // 
            // btnentrar
            // 
            btnentrar.Location = new Point(340, 110);
            btnentrar.Name = "btnentrar";
            btnentrar.Size = new Size(112, 34);
            btnentrar.TabIndex = 0;
            btnentrar.Text = "Entrar";
            btnentrar.UseVisualStyleBackColor = true;
            btnentrar.Click += btnentrar_Click;
            // 
            // btnlimpar
            // 
            btnlimpar.Location = new Point(340, 289);
            btnlimpar.Name = "btnlimpar";
            btnlimpar.Size = new Size(112, 34);
            btnlimpar.TabIndex = 1;
            btnlimpar.Text = "Limpar";
            btnlimpar.UseVisualStyleBackColor = true;
            btnlimpar.Click += btnlimpar_Click;
            // 
            // lblusuario
            // 
            lblusuario.AutoSize = true;
            lblusuario.Location = new Point(147, 85);
            lblusuario.Name = "lblusuario";
            lblusuario.Size = new Size(70, 25);
            lblusuario.TabIndex = 2;
            lblusuario.Text = "usuario";
            // 
            // lblsenha
            // 
            lblsenha.AutoSize = true;
            lblsenha.Location = new Point(147, 264);
            lblsenha.Name = "lblsenha";
            lblsenha.Size = new Size(58, 25);
            lblsenha.TabIndex = 3;
            lblsenha.Text = "senha";
            // 
            // txtusuario
            // 
            txtusuario.Location = new Point(147, 113);
            txtusuario.MaxLength = 17;
            txtusuario.Name = "txtusuario";
            txtusuario.Size = new Size(150, 31);
            txtusuario.TabIndex = 4;
            // 
            // txtsenha
            // 
            txtsenha.Location = new Point(147, 292);
            txtsenha.MaxLength = 20;
            txtsenha.Name = "txtsenha";
            txtsenha.Size = new Size(150, 31);
            txtsenha.TabIndex = 5;
            txtsenha.UseSystemPasswordChar = true;
            // 
            // frmprincipal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtsenha);
            Controls.Add(txtusuario);
            Controls.Add(lblsenha);
            Controls.Add(lblusuario);
            Controls.Add(btnlimpar);
            Controls.Add(btnentrar);
            Name = "frmprincipal";
            Text = "login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnentrar;
        private Button btnlimpar;
        private Label lblusuario;
        private Label lblsenha;
        private TextBox txtusuario;
        private TextBox txtsenha;
    }
}
