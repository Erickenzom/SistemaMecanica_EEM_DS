namespace SistemaMecanica_EEM
{
    partial class CadCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CadCliente));
            lblCódigo = new Label();
            txtCodigo = new TextBox();
            dtpNasc = new DateTimePicker();
            rbMasc = new RadioButton();
            cbEstado = new ComboBox();
            txtNome = new TextBox();
            lblNome = new Label();
            lblDataNasc = new Label();
            lblGenero = new Label();
            txtTelefone = new TextBox();
            lblTelefone = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtCEP = new TextBox();
            lblCEP = new Label();
            txtCidade = new TextBox();
            lblCidade = new Label();
            lblBairro = new Label();
            txtRua = new TextBox();
            lblN = new Label();
            txtN = new TextBox();
            lblRua = new Label();
            txtPais = new TextBox();
            lblPais = new Label();
            lblEstado = new Label();
            txtBairro = new TextBox();
            rbFemin = new RadioButton();
            rbOutro = new RadioButton();
            label14 = new Label();
            FotoSantos = new PictureBox();
            btnLimpar = new Button();
            btnCadastro = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)FotoSantos).BeginInit();
            SuspendLayout();
            // 
            // lblCódigo
            // 
            lblCódigo.Font = new Font("Segoe UI", 18F);
            lblCódigo.Location = new Point(48, 59);
            lblCódigo.Name = "lblCódigo";
            lblCódigo.Size = new Size(100, 42);
            lblCódigo.TabIndex = 1;
            lblCódigo.Text = "Código";
            lblCódigo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(140, 75);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);
            txtCodigo.TabIndex = 2;
            // 
            // dtpNasc
            // 
            dtpNasc.Location = new Point(181, 159);
            dtpNasc.Name = "dtpNasc";
            dtpNasc.Size = new Size(200, 23);
            dtpNasc.TabIndex = 3;
            // 
            // rbMasc
            // 
            rbMasc.AutoSize = true;
            rbMasc.Location = new Point(52, 316);
            rbMasc.Name = "rbMasc";
            rbMasc.Size = new Size(80, 19);
            rbMasc.TabIndex = 4;
            rbMasc.TabStop = true;
            rbMasc.Text = "Masculino";
            rbMasc.UseVisualStyleBackColor = true;
            // 
            // cbEstado
            // 
            cbEstado.FormattingEnabled = true;
            cbEstado.Items.AddRange(new object[] { "São Paulo, Rj" });
            cbEstado.Location = new Point(424, 295);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(100, 23);
            cbEstado.TabIndex = 5;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(130, 116);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(100, 23);
            txtNome.TabIndex = 7;
            // 
            // lblNome
            // 
            lblNome.Font = new Font("Segoe UI", 18F);
            lblNome.Location = new Point(48, 101);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(111, 42);
            lblNome.TabIndex = 6;
            lblNome.Text = "Nome";
            lblNome.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDataNasc
            // 
            lblDataNasc.Font = new Font("Segoe UI", 13F);
            lblDataNasc.Location = new Point(12, 142);
            lblDataNasc.Name = "lblDataNasc";
            lblDataNasc.Size = new Size(175, 48);
            lblDataNasc.TabIndex = 8;
            lblDataNasc.Text = "Data de nascimento";
            lblDataNasc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblGenero
            // 
            lblGenero.Font = new Font("Segoe UI", 18F);
            lblGenero.Location = new Point(52, 264);
            lblGenero.Name = "lblGenero";
            lblGenero.Size = new Size(107, 55);
            lblGenero.TabIndex = 10;
            lblGenero.Text = "Gênero";
            lblGenero.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(159, 245);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(100, 23);
            txtTelefone.TabIndex = 13;
            // 
            // lblTelefone
            // 
            lblTelefone.Font = new Font("Segoe UI", 18F);
            lblTelefone.Location = new Point(48, 231);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new Size(137, 44);
            lblTelefone.TabIndex = 12;
            lblTelefone.Text = "Telefone";
            lblTelefone.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(118, 194);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(100, 23);
            txtEmail.TabIndex = 15;
            // 
            // lblEmail
            // 
            lblEmail.Font = new Font("Segoe UI", 18F);
            lblEmail.Location = new Point(48, 177);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(79, 53);
            lblEmail.TabIndex = 14;
            lblEmail.Text = "Email";
            lblEmail.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtCEP
            // 
            txtCEP.Location = new Point(407, 72);
            txtCEP.Name = "txtCEP";
            txtCEP.Size = new Size(100, 23);
            txtCEP.TabIndex = 17;
            // 
            // lblCEP
            // 
            lblCEP.Font = new Font("Segoe UI", 18F);
            lblCEP.Location = new Point(345, 64);
            lblCEP.Name = "lblCEP";
            lblCEP.Size = new Size(56, 34);
            lblCEP.TabIndex = 16;
            lblCEP.Text = "CEP";
            lblCEP.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(435, 248);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(100, 23);
            txtCidade.TabIndex = 25;
            // 
            // lblCidade
            // 
            lblCidade.Font = new Font("Segoe UI", 18F);
            lblCidade.Location = new Point(346, 237);
            lblCidade.Name = "lblCidade";
            lblCidade.Size = new Size(112, 37);
            lblCidade.TabIndex = 24;
            lblCidade.Text = "Cidade";
            lblCidade.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBairro
            // 
            lblBairro.Font = new Font("Segoe UI", 18F);
            lblBairro.Location = new Point(345, 193);
            lblBairro.Name = "lblBairro";
            lblBairro.Size = new Size(111, 44);
            lblBairro.TabIndex = 22;
            lblBairro.Text = "Bairro";
            lblBairro.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtRua
            // 
            txtRua.Location = new Point(407, 162);
            txtRua.Name = "txtRua";
            txtRua.Size = new Size(100, 23);
            txtRua.TabIndex = 21;
            // 
            // lblN
            // 
            lblN.Font = new Font("Segoe UI", 18F);
            lblN.Location = new Point(345, 101);
            lblN.Name = "lblN";
            lblN.Size = new Size(56, 44);
            lblN.TabIndex = 20;
            lblN.Text = "Nº";
            lblN.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtN
            // 
            txtN.Location = new Point(407, 116);
            txtN.Name = "txtN";
            txtN.Size = new Size(69, 23);
            txtN.TabIndex = 19;
            // 
            // lblRua
            // 
            lblRua.Font = new Font("Segoe UI", 18F);
            lblRua.Location = new Point(346, 142);
            lblRua.Name = "lblRua";
            lblRua.Size = new Size(100, 52);
            lblRua.TabIndex = 18;
            lblRua.Text = "Rua";
            lblRua.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPais
            // 
            txtPais.Location = new Point(407, 332);
            txtPais.Name = "txtPais";
            txtPais.Size = new Size(100, 23);
            txtPais.TabIndex = 30;
            // 
            // lblPais
            // 
            lblPais.Font = new Font("Segoe UI", 18F);
            lblPais.Location = new Point(345, 317);
            lblPais.Name = "lblPais";
            lblPais.Size = new Size(84, 50);
            lblPais.TabIndex = 29;
            lblPais.Text = "Pais";
            lblPais.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblEstado
            // 
            lblEstado.Font = new Font("Segoe UI", 18F);
            lblEstado.Location = new Point(345, 274);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(84, 52);
            lblEstado.TabIndex = 28;
            lblEstado.Text = "Estado";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(424, 207);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(100, 23);
            txtBairro.TabIndex = 31;
            // 
            // rbFemin
            // 
            rbFemin.AutoSize = true;
            rbFemin.Location = new Point(52, 341);
            rbFemin.Name = "rbFemin";
            rbFemin.Size = new Size(75, 19);
            rbFemin.TabIndex = 32;
            rbFemin.TabStop = true;
            rbFemin.Text = "Feminino";
            rbFemin.UseVisualStyleBackColor = true;
            // 
            // rbOutro
            // 
            rbOutro.AutoSize = true;
            rbOutro.Location = new Point(52, 366);
            rbOutro.Name = "rbOutro";
            rbOutro.Size = new Size(56, 19);
            rbOutro.TabIndex = 33;
            rbOutro.TabStop = true;
            rbOutro.Text = "Outro";
            rbOutro.UseVisualStyleBackColor = true;
            // 
            // label14
            // 
            label14.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label14.Location = new Point(221, -14);
            label14.Name = "label14";
            label14.Size = new Size(379, 82);
            label14.TabIndex = 34;
            label14.Text = "Cadastro do Cliente";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FotoSantos
            // 
            FotoSantos.BackgroundImage = (Image)resources.GetObject("FotoSantos.BackgroundImage");
            FotoSantos.BackgroundImageLayout = ImageLayout.Stretch;
            FotoSantos.Location = new Point(651, 9);
            FotoSantos.Name = "FotoSantos";
            FotoSantos.Size = new Size(137, 73);
            FotoSantos.TabIndex = 35;
            FotoSantos.TabStop = false;
            // 
            // btnLimpar
            // 
            btnLimpar.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLimpar.Location = new Point(661, 231);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(107, 44);
            btnLimpar.TabIndex = 38;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // btnCadastro
            // 
            btnCadastro.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCadastro.Location = new Point(661, 150);
            btnCadastro.Name = "btnCadastro";
            btnCadastro.Size = new Size(107, 44);
            btnCadastro.TabIndex = 39;
            btnCadastro.Text = "Cadastro";
            btnCadastro.UseVisualStyleBackColor = true;
            btnCadastro.Click += btnCadastro_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(661, 316);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(107, 44);
            btnCancelar.TabIndex = 40;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // CadCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SlateGray;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelar);
            Controls.Add(btnCadastro);
            Controls.Add(btnLimpar);
            Controls.Add(FotoSantos);
            Controls.Add(label14);
            Controls.Add(rbOutro);
            Controls.Add(rbFemin);
            Controls.Add(txtBairro);
            Controls.Add(txtPais);
            Controls.Add(lblPais);
            Controls.Add(lblEstado);
            Controls.Add(txtCidade);
            Controls.Add(lblCidade);
            Controls.Add(lblBairro);
            Controls.Add(txtRua);
            Controls.Add(lblN);
            Controls.Add(txtN);
            Controls.Add(lblRua);
            Controls.Add(txtCEP);
            Controls.Add(lblCEP);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtTelefone);
            Controls.Add(lblTelefone);
            Controls.Add(lblGenero);
            Controls.Add(lblDataNasc);
            Controls.Add(txtNome);
            Controls.Add(lblNome);
            Controls.Add(cbEstado);
            Controls.Add(rbMasc);
            Controls.Add(dtpNasc);
            Controls.Add(txtCodigo);
            Controls.Add(lblCódigo);
            Name = "CadCliente";
            Text = "CadCliente";
            ((System.ComponentModel.ISupportInitialize)FotoSantos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCódigo;
        private TextBox txtCodigo;
        private DateTimePicker dtpNasc;
        private RadioButton rbMasc;
        private ComboBox cbEstado;
        private TextBox txtNome;
        private Label lblNome;
        private Label lblDataNasc;
        private Label lblGenero;
        private TextBox txtTelefone;
        private Label lblTelefone;
        private TextBox txtEmail;
        private Label lblEmail;
        private TextBox txtCEP;
        private Label lblCEP;
        private TextBox txtCidade;
        private Label lblCidade;
        private Label lblBairro;
        private TextBox txtRua;
        private Label lblN;
        private TextBox txtN;
        private Label lblRua;
        private TextBox txtPais;
        private Label lblPais;
        private Label lblEstado;
        private TextBox txtBairro;
        private RadioButton rbFemin;
        private RadioButton rbOutro;
        private Label label14;
        private PictureBox FotoSantos;
        private Button btnLimpar;
        private Button btnCadastro;
        private Button btnCancelar;
    }
}