namespace Conta_tempo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            labelTempo = new Label();
            txb_tempoEscolhido = new TextBox();
            btn_iniciar = new Button();
            SuspendLayout();
            // 
            // labelTempo
            // 
            labelTempo.Anchor = AnchorStyles.None;
            labelTempo.AutoSize = true;
            labelTempo.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            labelTempo.Location = new Point(33, 92);
            labelTempo.Name = "labelTempo";
            labelTempo.Size = new Size(265, 30);
            labelTempo.TabIndex = 0;
            labelTempo.Text = "Tempo Restante: 00:00:00";
            labelTempo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txb_tempoEscolhido
            // 
            txb_tempoEscolhido.BorderStyle = BorderStyle.FixedSingle;
            txb_tempoEscolhido.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
            txb_tempoEscolhido.Location = new Point(33, 184);
            txb_tempoEscolhido.Name = "txb_tempoEscolhido";
            txb_tempoEscolhido.Size = new Size(266, 50);
            txb_tempoEscolhido.TabIndex = 1;
            txb_tempoEscolhido.TextAlign = HorizontalAlignment.Right;
            // 
            // btn_iniciar
            // 
            btn_iniciar.FlatStyle = FlatStyle.Flat;
            btn_iniciar.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            btn_iniciar.Location = new Point(33, 301);
            btn_iniciar.Name = "btn_iniciar";
            btn_iniciar.Size = new Size(266, 49);
            btn_iniciar.TabIndex = 2;
            btn_iniciar.Text = "Iniciar";
            btn_iniciar.UseVisualStyleBackColor = true;
            btn_iniciar.Click += btn_iniciar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(336, 406);
            Controls.Add(btn_iniciar);
            Controls.Add(txb_tempoEscolhido);
            Controls.Add(labelTempo);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            RightToLeftLayout = true;
            Text = "Conta tempo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTempo;
		private TextBox txb_tempoEscolhido;
		private Button btn_iniciar;
	}
}