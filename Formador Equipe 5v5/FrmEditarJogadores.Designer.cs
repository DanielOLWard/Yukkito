namespace Formador_Equipe_5v5
{
    partial class Editar_jogadores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Editar_jogadores));
            chkEditarJogadores = new CheckBox();
            chkAdicionarJogadores = new CheckBox();
            lstNomesJogadores = new ListBox();
            txtNomeJogador = new TextBox();
            lblNomeJogador = new Label();
            lblPosicaoPrincipal = new Label();
            lblPosicaoSecundaria = new Label();
            cmbPosicaoSecundaria = new ComboBox();
            cmbPosicaoPrincipal = new ComboBox();
            lblHabilidade = new Label();
            cmbHabilidade = new ComboBox();
            btnVoltar = new Button();
            SuspendLayout();
            // 
            // chkEditarJogadores
            // 
            chkEditarJogadores.AutoSize = true;
            chkEditarJogadores.Location = new Point(19, 33);
            chkEditarJogadores.Name = "chkEditarJogadores";
            chkEditarJogadores.Size = new Size(222, 24);
            chkEditarJogadores.TabIndex = 1;
            chkEditarJogadores.Text = "Eitar jogadores existententes";
            chkEditarJogadores.UseVisualStyleBackColor = true;
            // 
            // chkAdicionarJogadores
            // 
            chkAdicionarJogadores.AutoSize = true;
            chkAdicionarJogadores.Location = new Point(465, 33);
            chkAdicionarJogadores.Name = "chkAdicionarJogadores";
            chkAdicionarJogadores.Size = new Size(207, 24);
            chkAdicionarJogadores.TabIndex = 2;
            chkAdicionarJogadores.Text = "adicionar novos jogadores";
            chkAdicionarJogadores.UseVisualStyleBackColor = true;
            // 
            // lstNomesJogadores
            // 
            lstNomesJogadores.FormattingEnabled = true;
            lstNomesJogadores.HorizontalScrollbar = true;
            lstNomesJogadores.Items.AddRange(new object[] { "WARD#YKS", "kirashi", "eletrolucas" });
            lstNomesJogadores.Location = new Point(19, 63);
            lstNomesJogadores.MultiColumn = true;
            lstNomesJogadores.Name = "lstNomesJogadores";
            lstNomesJogadores.Size = new Size(385, 364);
            lstNomesJogadores.TabIndex = 4;
            lstNomesJogadores.SelectedIndexChanged += lstNomesJogadores_SelectedIndexChanged;
            // 
            // txtNomeJogador
            // 
            txtNomeJogador.AcceptsReturn = true;
            txtNomeJogador.AcceptsTab = true;
            txtNomeJogador.AccessibleDescription = "";
            txtNomeJogador.AccessibleName = "";
            txtNomeJogador.BorderStyle = BorderStyle.FixedSingle;
            txtNomeJogador.Location = new Point(465, 99);
            txtNomeJogador.Name = "txtNomeJogador";
            txtNomeJogador.Size = new Size(257, 27);
            txtNomeJogador.TabIndex = 5;
            txtNomeJogador.UseWaitCursor = true;
            txtNomeJogador.TextChanged += txtNomeJogador_TextChanged;
            // 
            // lblNomeJogador
            // 
            lblNomeJogador.AutoSize = true;
            lblNomeJogador.Location = new Point(465, 73);
            lblNomeJogador.Name = "lblNomeJogador";
            lblNomeJogador.Size = new Size(164, 20);
            lblNomeJogador.TabIndex = 6;
            lblNomeJogador.Text = "Nome/Nick do jogador";
            // 
            // lblPosicaoPrincipal
            // 
            lblPosicaoPrincipal.AutoSize = true;
            lblPosicaoPrincipal.Location = new Point(465, 145);
            lblPosicaoPrincipal.Name = "lblPosicaoPrincipal";
            lblPosicaoPrincipal.Size = new Size(114, 20);
            lblPosicaoPrincipal.TabIndex = 7;
            lblPosicaoPrincipal.Text = "Posição favorita";
            // 
            // lblPosicaoSecundaria
            // 
            lblPosicaoSecundaria.AutoSize = true;
            lblPosicaoSecundaria.Location = new Point(465, 212);
            lblPosicaoSecundaria.Name = "lblPosicaoSecundaria";
            lblPosicaoSecundaria.Size = new Size(123, 20);
            lblPosicaoSecundaria.TabIndex = 8;
            lblPosicaoSecundaria.Text = "Segunda posição";
            // 
            // cmbPosicaoSecundaria
            // 
            cmbPosicaoSecundaria.FormattingEnabled = true;
            cmbPosicaoSecundaria.Items.AddRange(new object[] { "adc", "mid", "sup" });
            cmbPosicaoSecundaria.Location = new Point(465, 235);
            cmbPosicaoSecundaria.Name = "cmbPosicaoSecundaria";
            cmbPosicaoSecundaria.Size = new Size(257, 28);
            cmbPosicaoSecundaria.TabIndex = 9;
            // 
            // cmbPosicaoPrincipal
            // 
            cmbPosicaoPrincipal.FormattingEnabled = true;
            cmbPosicaoPrincipal.IntegralHeight = false;
            cmbPosicaoPrincipal.Items.AddRange(new object[] { "adc", "mid", "sup" });
            cmbPosicaoPrincipal.Location = new Point(465, 168);
            cmbPosicaoPrincipal.Name = "cmbPosicaoPrincipal";
            cmbPosicaoPrincipal.Size = new Size(257, 28);
            cmbPosicaoPrincipal.TabIndex = 9;
            // 
            // lblHabilidade
            // 
            lblHabilidade.AutoSize = true;
            lblHabilidade.Location = new Point(465, 280);
            lblHabilidade.Name = "lblHabilidade";
            lblHabilidade.Size = new Size(83, 20);
            lblHabilidade.TabIndex = 10;
            lblHabilidade.Text = "Habilidade";
            // 
            // cmbHabilidade
            // 
            cmbHabilidade.FormattingEnabled = true;
            cmbHabilidade.Items.AddRange(new object[] { "Mais ou menos", "Bom", "Nem Noé" });
            cmbHabilidade.Location = new Point(465, 303);
            cmbHabilidade.Name = "cmbHabilidade";
            cmbHabilidade.Size = new Size(257, 28);
            cmbHabilidade.TabIndex = 9;
            // 
            // btnVoltar
            // 
            btnVoltar.Location = new Point(578, 398);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(94, 29);
            btnVoltar.TabIndex = 11;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // Editar_jogadores
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(750, 480);
            Controls.Add(btnVoltar);
            Controls.Add(lblHabilidade);
            Controls.Add(cmbPosicaoPrincipal);
            Controls.Add(cmbHabilidade);
            Controls.Add(cmbPosicaoSecundaria);
            Controls.Add(lblPosicaoSecundaria);
            Controls.Add(lblPosicaoPrincipal);
            Controls.Add(lblNomeJogador);
            Controls.Add(txtNomeJogador);
            Controls.Add(lstNomesJogadores);
            Controls.Add(chkAdicionarJogadores);
            Controls.Add(chkEditarJogadores);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Editar_jogadores";
            Text = "Editar Jogadores";
            Load += Editar_jogadores_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkEditarJogadores;
        private CheckBox chkAdicionarJogadores;
        private ListBox lstNomesJogadores;
        private TextBox txtNomeJogador;
        private Label lblNomeJogador;
        private Label lblPosicaoPrincipal;
        private Label lblPosicaoSecundaria;
        private ComboBox cmbPosicaoSecundaria;
        private ComboBox cmbPosicaoPrincipal;
        private Label lblHabilidade;
        private ComboBox cmbHabilidade;
        private Button btnVoltar;
    }
}