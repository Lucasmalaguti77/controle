namespace Controle
{
    partial class frmcadastro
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
            lblnome = new Label();
            txtnome = new TextBox();
            SuspendLayout();
            // 
            // lblnome
            // 
            lblnome.AutoSize = true;
            lblnome.Location = new Point(260, 217);
            lblnome.Name = "lblnome";
            lblnome.Size = new Size(58, 25);
            lblnome.TabIndex = 0;
            lblnome.Text = "nome";
            // 
            // txtnome
            // 
            txtnome.Location = new Point(324, 217);
            txtnome.Name = "txtnome";
            txtnome.Size = new Size(223, 31);
            txtnome.TabIndex = 1;
            // 
            // frmcadastro
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtnome);
            Controls.Add(lblnome);
            Name = "frmcadastro";
            Text = "cadastro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblnome;
        private TextBox txtnome;
    }
}