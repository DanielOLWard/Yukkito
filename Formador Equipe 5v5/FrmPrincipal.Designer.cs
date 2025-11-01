namespace Formador_Equipe_5v5
{
    partial class FrmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            btnFormarTime = new Button();
            label1 = new Label();
            btnHistorico = new Button();
            btnEditarJogadores = new Button();
            SuspendLayout();
            // 
            // btnFormarTime
            // 
            btnFormarTime.AutoSize = true;
            btnFormarTime.BackColor = Color.LightSteelBlue;
            btnFormarTime.Cursor = Cursors.Hand;
            btnFormarTime.Location = new Point(189, 223);
            btnFormarTime.Name = "btnFormarTime";
            btnFormarTime.Size = new Size(91, 50);
            btnFormarTime.TabIndex = 0;
            btnFormarTime.Text = "Formar um\r\ntime";
            btnFormarTime.UseVisualStyleBackColor = false;
            btnFormarTime.Click += btnFormarTime_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.LightSteelBlue;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Malgun Gothic", 40F, FontStyle.Bold);
            label1.ImageAlign = ContentAlignment.BottomCenter;
            label1.Location = new Point(214, 65);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(342, 78);
            label1.TabIndex = 1;
            label1.Text = "YUKKITO";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // btnHistorico
            // 
            btnHistorico.AutoSize = true;
            btnHistorico.BackColor = Color.LightSteelBlue;
            btnHistorico.Cursor = Cursors.Hand;
            btnHistorico.Location = new Point(490, 223);
            btnHistorico.Name = "btnHistorico";
            btnHistorico.Size = new Size(104, 50);
            btnHistorico.TabIndex = 0;
            btnHistorico.Text = "Histórico de \r\npartidas";
            btnHistorico.UseVisualStyleBackColor = false;
            btnHistorico.Click += btnHistorico_Click;
            // 
            // btnEditarJogadores
            // 
            btnEditarJogadores.AutoSize = true;
            btnEditarJogadores.BackColor = Color.LightSteelBlue;
            btnEditarJogadores.Cursor = Cursors.Hand;
            btnEditarJogadores.Location = new Point(339, 223);
            btnEditarJogadores.Name = "btnEditarJogadores";
            btnEditarJogadores.Size = new Size(91, 50);
            btnEditarJogadores.TabIndex = 0;
            btnEditarJogadores.Text = "Editar\r\nJogadores";
            btnEditarJogadores.UseVisualStyleBackColor = false;
            btnEditarJogadores.Click += btnEditarJogadores_Click;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MediumSlateBlue;
            ClientSize = new Size(782, 453);
            Controls.Add(label1);
            Controls.Add(btnHistorico);
            Controls.Add(btnEditarJogadores);
            Controls.Add(btnFormarTime);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            Name = "FrmPrincipal";
            Text = "Yukkito";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnFormarTime;
        private Label label1;
        private Button btnHistorico;
        private Button btnEditarJogadores;
    }
}
