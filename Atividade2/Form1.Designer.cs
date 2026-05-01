namespace Atividade2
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
            labelId = new Label();
            labelNome = new Label();
            labelEndereco = new Label();
            labelTelefone = new Label();
            labelPesquisa = new Label();
            labelId2 = new Label();
            labelNome2 = new Label();
            textBoxId = new TextBox();
            textBoxName = new TextBox();
            textBoxEndereco = new TextBox();
            textBoxTelefone = new TextBox();
            textBoxId2 = new TextBox();
            textBoxNome2 = new TextBox();
            buttonInserirCliente = new Button();
            buttonConsultaCliente = new Button();
            buttonAlterar = new Button();
            buttonExcluir = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Segoe UI", 20F);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(279, 28);
            label1.Name = "label1";
            label1.Size = new Size(261, 37);
            label1.TabIndex = 0;
            label1.Text = "Cadastro de Clientes";
            // 
            // labelId
            // 
            labelId.AutoSize = true;
            labelId.Font = new Font("Segoe UI", 15F);
            labelId.Location = new Point(104, 133);
            labelId.Name = "labelId";
            labelId.Size = new Size(29, 28);
            labelId.TabIndex = 1;
            labelId.Text = "Id";
            // 
            // labelNome
            // 
            labelNome.AutoSize = true;
            labelNome.Font = new Font("Segoe UI", 15F);
            labelNome.Location = new Point(83, 174);
            labelNome.Name = "labelNome";
            labelNome.Size = new Size(66, 28);
            labelNome.TabIndex = 2;
            labelNome.Text = "Nome";
            // 
            // labelEndereco
            // 
            labelEndereco.AutoSize = true;
            labelEndereco.Font = new Font("Segoe UI", 15F);
            labelEndereco.Location = new Point(73, 223);
            labelEndereco.Name = "labelEndereco";
            labelEndereco.Size = new Size(93, 28);
            labelEndereco.TabIndex = 3;
            labelEndereco.Text = "Endereço";
            // 
            // labelTelefone
            // 
            labelTelefone.AutoSize = true;
            labelTelefone.Font = new Font("Segoe UI", 15F);
            labelTelefone.Location = new Point(73, 270);
            labelTelefone.Name = "labelTelefone";
            labelTelefone.Size = new Size(84, 28);
            labelTelefone.TabIndex = 4;
            labelTelefone.Text = "Telefone";
            // 
            // labelPesquisa
            // 
            labelPesquisa.AutoSize = true;
            labelPesquisa.Font = new Font("Segoe UI", 12F);
            labelPesquisa.Location = new Point(178, 336);
            labelPesquisa.Name = "labelPesquisa";
            labelPesquisa.Size = new Size(70, 21);
            labelPesquisa.TabIndex = 5;
            labelPesquisa.Text = "Pesquisa";
            // 
            // labelId2
            // 
            labelId2.AutoSize = true;
            labelId2.Font = new Font("Segoe UI", 12F);
            labelId2.Location = new Point(83, 367);
            labelId2.Name = "labelId2";
            labelId2.Size = new Size(23, 21);
            labelId2.TabIndex = 6;
            labelId2.Text = "Id";
            // 
            // labelNome2
            // 
            labelNome2.AutoSize = true;
            labelNome2.Font = new Font("Segoe UI", 12F);
            labelNome2.Location = new Point(61, 404);
            labelNome2.Name = "labelNome2";
            labelNome2.Size = new Size(53, 21);
            labelNome2.TabIndex = 7;
            labelNome2.Text = "Nome";
            // 
            // textBoxId
            // 
            textBoxId.Location = new Point(163, 133);
            textBoxId.Multiline = true;
            textBoxId.Name = "textBoxId";
            textBoxId.Size = new Size(218, 31);
            textBoxId.TabIndex = 8;
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(163, 174);
            textBoxName.Multiline = true;
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(218, 31);
            textBoxName.TabIndex = 9;
            // 
            // textBoxEndereco
            // 
            textBoxEndereco.Location = new Point(163, 223);
            textBoxEndereco.Multiline = true;
            textBoxEndereco.Name = "textBoxEndereco";
            textBoxEndereco.Size = new Size(218, 31);
            textBoxEndereco.TabIndex = 10;
            // 
            // textBoxTelefone
            // 
            textBoxTelefone.Location = new Point(163, 270);
            textBoxTelefone.Multiline = true;
            textBoxTelefone.Name = "textBoxTelefone";
            textBoxTelefone.Size = new Size(218, 31);
            textBoxTelefone.TabIndex = 11;
            // 
            // textBoxId2
            // 
            textBoxId2.Location = new Point(120, 367);
            textBoxId2.Multiline = true;
            textBoxId2.Name = "textBoxId2";
            textBoxId2.Size = new Size(218, 31);
            textBoxId2.TabIndex = 12;
            // 
            // textBoxNome2
            // 
            textBoxNome2.Location = new Point(120, 404);
            textBoxNome2.Multiline = true;
            textBoxNome2.Name = "textBoxNome2";
            textBoxNome2.Size = new Size(218, 31);
            textBoxNome2.TabIndex = 13;
            // 
            // buttonInserirCliente
            // 
            buttonInserirCliente.Location = new Point(572, 96);
            buttonInserirCliente.Name = "buttonInserirCliente";
            buttonInserirCliente.Size = new Size(157, 65);
            buttonInserirCliente.TabIndex = 14;
            buttonInserirCliente.Text = "Inserir Cliente";
            buttonInserirCliente.UseVisualStyleBackColor = true;
            buttonInserirCliente.Click += buttonInserirCliente_Click;
            // 
            // buttonConsultaCliente
            // 
            buttonConsultaCliente.Location = new Point(572, 189);
            buttonConsultaCliente.Name = "buttonConsultaCliente";
            buttonConsultaCliente.Size = new Size(157, 65);
            buttonConsultaCliente.TabIndex = 15;
            buttonConsultaCliente.Text = "Consulta Cliente";
            buttonConsultaCliente.UseVisualStyleBackColor = true;
            buttonConsultaCliente.Click += buttonConsultaCliente_Click;
            // 
            // buttonAlterar
            // 
            buttonAlterar.Location = new Point(572, 279);
            buttonAlterar.Name = "buttonAlterar";
            buttonAlterar.Size = new Size(157, 65);
            buttonAlterar.TabIndex = 16;
            buttonAlterar.Text = "Alterar";
            buttonAlterar.UseVisualStyleBackColor = true;
            buttonAlterar.Click += buttonAlterar_Click;
            // 
            // buttonExcluir
            // 
            buttonExcluir.Location = new Point(572, 360);
            buttonExcluir.Name = "buttonExcluir";
            buttonExcluir.Size = new Size(157, 65);
            buttonExcluir.TabIndex = 17;
            buttonExcluir.Text = "Excluir";
            buttonExcluir.UseVisualStyleBackColor = true;
            buttonExcluir.Click += buttonExcluir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonExcluir);
            Controls.Add(buttonAlterar);
            Controls.Add(buttonConsultaCliente);
            Controls.Add(buttonInserirCliente);
            Controls.Add(textBoxNome2);
            Controls.Add(textBoxId2);
            Controls.Add(textBoxTelefone);
            Controls.Add(textBoxEndereco);
            Controls.Add(textBoxName);
            Controls.Add(textBoxId);
            Controls.Add(labelNome2);
            Controls.Add(labelId2);
            Controls.Add(labelPesquisa);
            Controls.Add(labelTelefone);
            Controls.Add(labelEndereco);
            Controls.Add(labelNome);
            Controls.Add(labelId);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label labelId;
        private Label labelNome;
        private Label labelEndereco;
        private Label labelTelefone;
        private Label labelPesquisa;
        private Label labelId2;
        private Label labelNome2;
        private TextBox textBoxId;
        private TextBox textBoxName;
        private TextBox textBoxEndereco;
        private TextBox textBoxTelefone;
        private TextBox textBoxId2;
        private TextBox textBoxNome2;
        private Button buttonInserirCliente;
        private Button buttonConsultaCliente;
        private Button buttonAlterar;
        private Button buttonExcluir;
    }
}
