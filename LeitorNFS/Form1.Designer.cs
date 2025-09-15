namespace LeitorNFS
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
            txtCaminhoArquivos = new TextBox();
            btnProcessar = new Button();
            btnSalvar = new Button();
            SuspendLayout();
            // 
            // txtCaminhoArquivos
            // 
            txtCaminhoArquivos.Location = new Point(201, 190);
            txtCaminhoArquivos.Name = "txtCaminhoArquivos";
            txtCaminhoArquivos.Size = new Size(329, 23);
            txtCaminhoArquivos.TabIndex = 0;
            // 
            // btnProcessar
            // 
            btnProcessar.Location = new Point(536, 190);
            btnProcessar.Name = "btnProcessar";
            btnProcessar.Size = new Size(41, 23);
            btnProcessar.TabIndex = 1;
            btnProcessar.Text = "...";
            btnProcessar.UseVisualStyleBackColor = true;
            btnProcessar.Click += btnProcessar_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(328, 219);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 23);
            btnSalvar.TabIndex = 2;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalvar);
            Controls.Add(btnProcessar);
            Controls.Add(txtCaminhoArquivos);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCaminhoArquivos;
        private Button btnProcessar;
        internal Button btnSalvar;
        private Button button2;
    }
}
