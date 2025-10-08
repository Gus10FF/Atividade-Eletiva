namespace Atividade_dia_01_de_outubro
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txbCédito = new TextBox();
            txbDébito = new TextBox();
            btnAdicionar = new Button();
            btnAdicionar2 = new Button();
            label4 = new Label();
            label5 = new Label();
            txbNome = new TextBox();
            txbData = new TextBox();
            btnSalvar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(275, 31);
            label1.Name = "label1";
            label1.Size = new Size(156, 15);
            label1.TabIndex = 0;
            label1.Text = "Cadastro de crédito e débito";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(93, 76);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 1;
            label2.Text = "Crédito";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(521, 76);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 2;
            label3.Text = "Débito";
            // 
            // txbCédito
            // 
            txbCédito.Location = new Point(93, 94);
            txbCédito.Name = "txbCédito";
            txbCédito.Size = new Size(100, 23);
            txbCédito.TabIndex = 3;
            // 
            // txbDébito
            // 
            txbDébito.Location = new Point(521, 94);
            txbDébito.Name = "txbDébito";
            txbDébito.Size = new Size(100, 23);
            txbDébito.TabIndex = 4;
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(93, 123);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(75, 23);
            btnAdicionar.TabIndex = 5;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = true;
            // 
            // btnAdicionar2
            // 
            btnAdicionar2.Location = new Point(521, 123);
            btnAdicionar2.Name = "btnAdicionar2";
            btnAdicionar2.Size = new Size(75, 23);
            btnAdicionar2.TabIndex = 6;
            btnAdicionar2.Text = "Adicionar";
            btnAdicionar2.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(234, 190);
            label4.Name = "label4";
            label4.Size = new Size(96, 15);
            label4.TabIndex = 7;
            label4.Text = "Nome/Descrição";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(234, 259);
            label5.Name = "label5";
            label5.Size = new Size(31, 15);
            label5.TabIndex = 8;
            label5.Text = "Data";
            // 
            // txbNome
            // 
            txbNome.Location = new Point(234, 220);
            txbNome.Name = "txbNome";
            txbNome.Size = new Size(100, 23);
            txbNome.TabIndex = 9;
            // 
            // txbData
            // 
            txbData.Location = new Point(234, 277);
            txbData.Name = "txbData";
            txbData.Size = new Size(100, 23);
            txbData.TabIndex = 10;
            // 
            // btnSalvar
            // 
            btnSalvar.Location = new Point(275, 335);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(75, 23);
            btnSalvar.TabIndex = 11;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalvar);
            Controls.Add(txbData);
            Controls.Add(txbNome);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnAdicionar2);
            Controls.Add(btnAdicionar);
            Controls.Add(txbDébito);
            Controls.Add(txbCédito);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txbCédito;
        private TextBox txbDébito;
        private Button btnAdicionar;
        private Button btnAdicionar2;
        private Label label4;
        private Label label5;
        private TextBox txbNome;
        private TextBox txbData;
        private Button btnSalvar;
    }
}
