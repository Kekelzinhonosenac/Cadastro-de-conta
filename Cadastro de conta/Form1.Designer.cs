namespace Cadastro_de_conta
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblTelefone = new System.Windows.Forms.Label();
            this.txtTelefone = new System.Windows.Forms.TextBox();
            this.lblLocal = new System.Windows.Forms.Label();
            this.rbInterno = new System.Windows.Forms.RadioButton();
            this.rbExterno = new System.Windows.Forms.RadioButton();
            this.lblVip = new System.Windows.Forms.Label();
            this.chk1Ano = new System.Windows.Forms.CheckBox();
            this.chk6Meses = new System.Windows.Forms.CheckBox();
            this.chk3Meses = new System.Windows.Forms.CheckBox();
            this.lblData = new System.Windows.Forms.Label();
            this.dtpCadastro = new System.Windows.Forms.DateTimePicker();
            this.lblProspect = new System.Windows.Forms.Label();
            this.cmbProspect = new System.Windows.Forms.ComboBox();
            this.btnIncluir = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnConsultar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.dgvContatos = new System.Windows.Forms.DataGridView();
            this.picUsuario = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUsuario)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(20, 20);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(90, 13);
            this.lblCodigo.TabIndex = 0;
            this.lblCodigo.Text = "Código do Cliente";
            // 
            // txtCodigo
            // 
            this.txtCodigo.Location = new System.Drawing.Point(20, 45);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Size = new System.Drawing.Size(190, 20);
            this.txtCodigo.TabIndex = 1;
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(20, 130);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(380, 20);
            this.txtNome.TabIndex = 2;
            // 
            // lblNome
            // 
            this.lblNome.AllowDrop = true;
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(20, 105);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(85, 13);
            this.lblNome.TabIndex = 3;
            this.lblNome.Text = "Nome do Cliente";
            // 
            // lblTelefone
            // 
            this.lblTelefone.AutoSize = true;
            this.lblTelefone.Location = new System.Drawing.Point(20, 175);
            this.lblTelefone.Name = "lblTelefone";
            this.lblTelefone.Size = new System.Drawing.Size(99, 13);
            this.lblTelefone.TabIndex = 4;
            this.lblTelefone.Text = "Telefone do Cliente";
            // 
            // txtTelefone
            // 
            this.txtTelefone.Location = new System.Drawing.Point(20, 200);
            this.txtTelefone.Name = "txtTelefone";
            this.txtTelefone.Size = new System.Drawing.Size(190, 20);
            this.txtTelefone.TabIndex = 5;
            // 
            // lblLocal
            // 
            this.lblLocal.AutoSize = true;
            this.lblLocal.Location = new System.Drawing.Point(235, 20);
            this.lblLocal.Name = "lblLocal";
            this.lblLocal.Size = new System.Drawing.Size(33, 13);
            this.lblLocal.TabIndex = 6;
            this.lblLocal.Text = "Local";
            this.lblLocal.Click += new System.EventHandler(this.label2_Click);
            // 
            // rbInterno
            // 
            this.rbInterno.AutoSize = true;
            this.rbInterno.Location = new System.Drawing.Point(235, 45);
            this.rbInterno.Name = "rbInterno";
            this.rbInterno.Size = new System.Drawing.Size(58, 17);
            this.rbInterno.TabIndex = 7;
            this.rbInterno.TabStop = true;
            this.rbInterno.Text = "Interno";
            this.rbInterno.UseVisualStyleBackColor = true;
            // 
            // rbExterno
            // 
            this.rbExterno.AutoSize = true;
            this.rbExterno.Location = new System.Drawing.Point(235, 70);
            this.rbExterno.Name = "rbExterno";
            this.rbExterno.Size = new System.Drawing.Size(61, 17);
            this.rbExterno.TabIndex = 8;
            this.rbExterno.TabStop = true;
            this.rbExterno.Text = "Externo";
            this.rbExterno.UseVisualStyleBackColor = true;
            // 
            // lblVip
            // 
            this.lblVip.AutoSize = true;
            this.lblVip.Location = new System.Drawing.Point(235, 175);
            this.lblVip.Name = "lblVip";
            this.lblVip.Size = new System.Drawing.Size(57, 13);
            this.lblVip.TabIndex = 9;
            this.lblVip.Text = "Cliente Vip";
            // 
            // chk1Ano
            // 
            this.chk1Ano.AutoSize = true;
            this.chk1Ano.Location = new System.Drawing.Point(235, 200);
            this.chk1Ano.Name = "chk1Ano";
            this.chk1Ano.Size = new System.Drawing.Size(54, 17);
            this.chk1Ano.TabIndex = 10;
            this.chk1Ano.Text = "1 Ano";
            this.chk1Ano.UseVisualStyleBackColor = true;
            // 
            // chk6Meses
            // 
            this.chk6Meses.AutoSize = true;
            this.chk6Meses.Location = new System.Drawing.Point(295, 200);
            this.chk6Meses.Name = "chk6Meses";
            this.chk6Meses.Size = new System.Drawing.Size(66, 17);
            this.chk6Meses.TabIndex = 11;
            this.chk6Meses.Text = "6 Meses";
            this.chk6Meses.UseVisualStyleBackColor = true;
            // 
            // chk3Meses
            // 
            this.chk3Meses.AutoSize = true;
            this.chk3Meses.Location = new System.Drawing.Point(365, 200);
            this.chk3Meses.Name = "chk3Meses";
            this.chk3Meses.Size = new System.Drawing.Size(66, 17);
            this.chk3Meses.TabIndex = 12;
            this.chk3Meses.Text = "3 Meses";
            this.chk3Meses.UseVisualStyleBackColor = true;
            // 
            // lblData
            // 
            this.lblData.AutoSize = true;
            this.lblData.Location = new System.Drawing.Point(235, 230);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(90, 13);
            this.lblData.TabIndex = 13;
            this.lblData.Text = "Data do Cadastro";
            // 
            // dtpCadastro
            // 
            this.dtpCadastro.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCadastro.Location = new System.Drawing.Point(235, 255);
            this.dtpCadastro.Name = "dtpCadastro";
            this.dtpCadastro.Size = new System.Drawing.Size(165, 20);
            this.dtpCadastro.TabIndex = 14;
            // 
            // lblProspect
            // 
            this.lblProspect.AutoSize = true;
            this.lblProspect.Location = new System.Drawing.Point(235, 295);
            this.lblProspect.Name = "lblProspect";
            this.lblProspect.Size = new System.Drawing.Size(49, 13);
            this.lblProspect.TabIndex = 15;
            this.lblProspect.Text = "Prospect";
            // 
            // cmbProspect
            // 
            this.cmbProspect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProspect.FormattingEnabled = true;
            this.cmbProspect.Items.AddRange(new object[] {
            "Sim",
            "Não",
            "Em negociação"});
            this.cmbProspect.Location = new System.Drawing.Point(235, 320);
            this.cmbProspect.Name = "cmbProspect";
            this.cmbProspect.Size = new System.Drawing.Size(121, 21);
            this.cmbProspect.TabIndex = 16;
            // 
            // btnIncluir
            // 
            this.btnIncluir.BackColor = System.Drawing.Color.OliveDrab;
            this.btnIncluir.Location = new System.Drawing.Point(20, 365);
            this.btnIncluir.Name = "btnIncluir";
            this.btnIncluir.Size = new System.Drawing.Size(72, 30);
            this.btnIncluir.TabIndex = 17;
            this.btnIncluir.Text = "Incluir";
            this.btnIncluir.UseVisualStyleBackColor = false;
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.Orange;
            this.btnEditar.Location = new System.Drawing.Point(98, 365);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(72, 30);
            this.btnEditar.TabIndex = 18;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            // 
            // btnConsultar
            // 
            this.btnConsultar.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btnConsultar.Location = new System.Drawing.Point(176, 365);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(82, 30);
            this.btnConsultar.TabIndex = 19;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.UseVisualStyleBackColor = false;
            // 
            // btnExcluir
            // 
            this.btnExcluir.BackColor = System.Drawing.Color.Red;
            this.btnExcluir.Location = new System.Drawing.Point(264, 365);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(72, 30);
            this.btnExcluir.TabIndex = 20;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.UseVisualStyleBackColor = false;
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.Chocolate;
            this.btnSair.Location = new System.Drawing.Point(342, 365);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(72, 30);
            this.btnSair.TabIndex = 21;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            // 
            // dgvContatos
            // 
            this.dgvContatos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvContatos.BackgroundColor = System.Drawing.Color.DimGray;
            this.dgvContatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContatos.Location = new System.Drawing.Point(20, 405);
            this.dgvContatos.Name = "dgvContatos";
            this.dgvContatos.ReadOnly = true;
            this.dgvContatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContatos.Size = new System.Drawing.Size(394, 100);
            this.dgvContatos.TabIndex = 22;
            // 
            // picUsuario
            // 
            this.picUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picUsuario.Image = ((System.Drawing.Image)(resources.GetObject("picUsuario.Image")));
            this.picUsuario.Location = new System.Drawing.Point(330, 35);
            this.picUsuario.Name = "picUsuario";
            this.picUsuario.Size = new System.Drawing.Size(70, 65);
            this.picUsuario.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUsuario.TabIndex = 23;
            this.picUsuario.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(424, 511);
            this.Controls.Add(this.picUsuario);
            this.Controls.Add(this.dgvContatos);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnConsultar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnIncluir);
            this.Controls.Add(this.cmbProspect);
            this.Controls.Add(this.lblProspect);
            this.Controls.Add(this.dtpCadastro);
            this.Controls.Add(this.lblData);
            this.Controls.Add(this.chk3Meses);
            this.Controls.Add(this.chk6Meses);
            this.Controls.Add(this.chk1Ano);
            this.Controls.Add(this.lblVip);
            this.Controls.Add(this.rbExterno);
            this.Controls.Add(this.rbInterno);
            this.Controls.Add(this.lblLocal);
            this.Controls.Add(this.txtTelefone);
            this.Controls.Add(this.lblTelefone);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.txtCodigo);
            this.Controls.Add(this.lblCodigo);
            this.Location = new System.Drawing.Point(20, 20);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro de Cliente";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvContatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picUsuario)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblTelefone;
        private System.Windows.Forms.TextBox txtTelefone;
        private System.Windows.Forms.Label lblLocal;
        private System.Windows.Forms.RadioButton rbInterno;
        private System.Windows.Forms.RadioButton rbExterno;
        private System.Windows.Forms.Label lblVip;
        private System.Windows.Forms.CheckBox chk1Ano;
        private System.Windows.Forms.CheckBox chk6Meses;
        private System.Windows.Forms.CheckBox chk3Meses;
        private System.Windows.Forms.Label lblData;
        private System.Windows.Forms.DateTimePicker dtpCadastro;
        private System.Windows.Forms.Label lblProspect;
        private System.Windows.Forms.ComboBox cmbProspect;
        private System.Windows.Forms.Button btnIncluir;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.DataGridView dgvContatos;
        private System.Windows.Forms.PictureBox picUsuario;
    }
}

