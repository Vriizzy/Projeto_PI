namespace Projeto_PI
{
    partial class FormCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCliente));
            this.lboDados = new System.Windows.Forms.ListBox();
            this.btnEndereco = new System.Windows.Forms.TextBox();
            this.btnTelefone = new System.Windows.Forms.TextBox();
            this.btnCpf = new System.Windows.Forms.TextBox();
            this.btnNome = new System.Windows.Forms.TextBox();
            this.btnEmail = new System.Windows.Forms.TextBox();
            this.btnTipoSanguineo = new System.Windows.Forms.TextBox();
            this.btnEstado = new System.Windows.Forms.TextBox();
            this.btnCodigoPostal = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSair = new System.Windows.Forms.Button();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnGerarRelatorio = new System.Windows.Forms.Button();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.btnRegistro = new System.Windows.Forms.Button();
            this.txtVoltar = new System.Windows.Forms.TextBox();
            this.lblCliente = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lboDados
            // 
            this.lboDados.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(8)))), ((int)(((byte)(14)))));
            this.lboDados.ForeColor = System.Drawing.SystemColors.MenuBar;
            this.lboDados.FormattingEnabled = true;
            this.lboDados.Location = new System.Drawing.Point(570, 267);
            this.lboDados.Name = "lboDados";
            this.lboDados.Size = new System.Drawing.Size(302, 225);
            this.lboDados.TabIndex = 20;
            // 
            // btnEndereco
            // 
            this.btnEndereco.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnEndereco.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.btnEndereco.Location = new System.Drawing.Point(188, 172);
            this.btnEndereco.Name = "btnEndereco";
            this.btnEndereco.Size = new System.Drawing.Size(314, 13);
            this.btnEndereco.TabIndex = 24;
            this.btnEndereco.Text = "ENDEREÇO";
            this.btnEndereco.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnTelefone
            // 
            this.btnTelefone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnTelefone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.btnTelefone.Location = new System.Drawing.Point(188, 230);
            this.btnTelefone.Name = "btnTelefone";
            this.btnTelefone.Size = new System.Drawing.Size(314, 13);
            this.btnTelefone.TabIndex = 23;
            this.btnTelefone.Text = "TELEFONE";
            this.btnTelefone.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnCpf
            // 
            this.btnCpf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnCpf.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.btnCpf.Location = new System.Drawing.Point(188, 118);
            this.btnCpf.Name = "btnCpf";
            this.btnCpf.Size = new System.Drawing.Size(314, 13);
            this.btnCpf.TabIndex = 22;
            this.btnCpf.Text = "CPF";
            this.btnCpf.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnNome
            // 
            this.btnNome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnNome.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.btnNome.Location = new System.Drawing.Point(188, 66);
            this.btnNome.Multiline = true;
            this.btnNome.Name = "btnNome";
            this.btnNome.Size = new System.Drawing.Size(314, 20);
            this.btnNome.TabIndex = 21;
            this.btnNome.Text = "NOME";
            this.btnNome.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnEmail
            // 
            this.btnEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.btnEmail.Location = new System.Drawing.Point(188, 283);
            this.btnEmail.Name = "btnEmail";
            this.btnEmail.Size = new System.Drawing.Size(314, 13);
            this.btnEmail.TabIndex = 25;
            this.btnEmail.Text = "EMAIL";
            this.btnEmail.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnTipoSanguineo
            // 
            this.btnTipoSanguineo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnTipoSanguineo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.btnTipoSanguineo.Location = new System.Drawing.Point(188, 341);
            this.btnTipoSanguineo.Name = "btnTipoSanguineo";
            this.btnTipoSanguineo.Size = new System.Drawing.Size(314, 13);
            this.btnTipoSanguineo.TabIndex = 26;
            this.btnTipoSanguineo.Text = "TIPO SANGUINEO";
            this.btnTipoSanguineo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnEstado
            // 
            this.btnEstado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnEstado.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.btnEstado.Location = new System.Drawing.Point(508, 172);
            this.btnEstado.Name = "btnEstado";
            this.btnEstado.Size = new System.Drawing.Size(149, 13);
            this.btnEstado.TabIndex = 27;
            this.btnEstado.Text = "ESTADO";
            this.btnEstado.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnCodigoPostal
            // 
            this.btnCodigoPostal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.btnCodigoPostal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.btnCodigoPostal.Location = new System.Drawing.Point(663, 172);
            this.btnCodigoPostal.Name = "btnCodigoPostal";
            this.btnCodigoPostal.Size = new System.Drawing.Size(186, 13);
            this.btnCodigoPostal.TabIndex = 28;
            this.btnCodigoPostal.Text = "CÓDIGO POSTAL";
            this.btnCodigoPostal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.panel1.Controls.Add(this.btnSair);
            this.panel1.Controls.Add(this.btnAtualizar);
            this.panel1.Controls.Add(this.btnExcluir);
            this.panel1.Controls.Add(this.btnGerarRelatorio);
            this.panel1.Controls.Add(this.btnConsultar);
            this.panel1.Controls.Add(this.btnRegistro);
            this.panel1.Location = new System.Drawing.Point(12, 34);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(148, 474);
            this.panel1.TabIndex = 29;
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(87)))), ((int)(((byte)(9)))), ((int)(((byte)(1)))));
            this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSair.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSair.ForeColor = System.Drawing.Color.Black;
            this.btnSair.Location = new System.Drawing.Point(13, 422);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(122, 36);
            this.btnSair.TabIndex = 11;
            this.btnSair.Text = "SAIR";
            this.btnSair.UseVisualStyleBackColor = false;
            // 
            // btnAtualizar
            // 
            this.btnAtualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(75)))), ((int)(((byte)(217)))));
            this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAtualizar.ForeColor = System.Drawing.Color.Black;
            this.btnAtualizar.Location = new System.Drawing.Point(13, 320);
            this.btnAtualizar.Name = "btnAtualizar";
            this.btnAtualizar.Size = new System.Drawing.Size(122, 36);
            this.btnAtualizar.TabIndex = 10;
            this.btnAtualizar.Text = "ATUALIZAR";
            this.btnAtualizar.UseVisualStyleBackColor = false;
            // 
            // btnExcluir
            // 
            this.btnExcluir.BackColor = System.Drawing.Color.Red;
            this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluir.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcluir.ForeColor = System.Drawing.Color.Black;
            this.btnExcluir.Location = new System.Drawing.Point(13, 248);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(122, 36);
            this.btnExcluir.TabIndex = 9;
            this.btnExcluir.Text = "EXCLUIR";
            this.btnExcluir.UseVisualStyleBackColor = false;
            // 
            // btnGerarRelatorio
            // 
            this.btnGerarRelatorio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(178)))), ((int)(((byte)(0)))));
            this.btnGerarRelatorio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGerarRelatorio.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGerarRelatorio.ForeColor = System.Drawing.Color.Black;
            this.btnGerarRelatorio.Location = new System.Drawing.Point(13, 154);
            this.btnGerarRelatorio.Name = "btnGerarRelatorio";
            this.btnGerarRelatorio.Size = new System.Drawing.Size(122, 55);
            this.btnGerarRelatorio.TabIndex = 8;
            this.btnGerarRelatorio.Text = "GERAR RELATORIO";
            this.btnGerarRelatorio.UseVisualStyleBackColor = false;
            // 
            // btnConsultar
            // 
            this.btnConsultar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(119)))), ((int)(((byte)(224)))));
            this.btnConsultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultar.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultar.ForeColor = System.Drawing.Color.Black;
            this.btnConsultar.Location = new System.Drawing.Point(13, 84);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(122, 36);
            this.btnConsultar.TabIndex = 7;
            this.btnConsultar.Text = "CONSULTAR";
            this.btnConsultar.UseVisualStyleBackColor = false;
            // 
            // btnRegistro
            // 
            this.btnRegistro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(146)))), ((int)(((byte)(66)))));
            this.btnRegistro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistro.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistro.ForeColor = System.Drawing.Color.Black;
            this.btnRegistro.Location = new System.Drawing.Point(13, 16);
            this.btnRegistro.Name = "btnRegistro";
            this.btnRegistro.Size = new System.Drawing.Size(122, 36);
            this.btnRegistro.TabIndex = 6;
            this.btnRegistro.Text = "REGISTRO";
            this.btnRegistro.UseVisualStyleBackColor = false;
            // 
            // txtVoltar
            // 
            this.txtVoltar.BackColor = System.Drawing.Color.White;
            this.txtVoltar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVoltar.Location = new System.Drawing.Point(12, 8);
            this.txtVoltar.Multiline = true;
            this.txtVoltar.Name = "txtVoltar";
            this.txtVoltar.Size = new System.Drawing.Size(84, 20);
            this.txtVoltar.TabIndex = 31;
            this.txtVoltar.Text = "VOLTAR";
            this.txtVoltar.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblCliente
            // 
            this.lblCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCliente.Location = new System.Drawing.Point(380, 9);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(299, 40);
            this.lblCliente.TabIndex = 32;
            this.lblCliente.Text = "CLIENTES";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(320, 8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(54, 48);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 33;
            this.pictureBox1.TabStop = false;
     
            // 
            // FormCliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(904, 539);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.txtVoltar);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnCodigoPostal);
            this.Controls.Add(this.btnEstado);
            this.Controls.Add(this.btnTipoSanguineo);
            this.Controls.Add(this.btnEmail);
            this.Controls.Add(this.btnEndereco);
            this.Controls.Add(this.btnTelefone);
            this.Controls.Add(this.btnCpf);
            this.Controls.Add(this.btnNome);
            this.Controls.Add(this.lboDados);
            this.Name = "FormCliente";
            this.ShowInTaskbar = false;
            this.Text = "Form2";
 
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lboDados;
        private System.Windows.Forms.TextBox btnEndereco;
        private System.Windows.Forms.TextBox btnTelefone;
        private System.Windows.Forms.TextBox btnCpf;
        private System.Windows.Forms.TextBox btnNome;
        private System.Windows.Forms.TextBox btnEmail;
        private System.Windows.Forms.TextBox btnTipoSanguineo;
        private System.Windows.Forms.TextBox btnEstado;
        private System.Windows.Forms.TextBox btnCodigoPostal;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnGerarRelatorio;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btnRegistro;
        private System.Windows.Forms.TextBox txtVoltar;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}