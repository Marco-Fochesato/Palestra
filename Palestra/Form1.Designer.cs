namespace Palestra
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
            lstElenco = new ListBox();
            btnAdd = new Button();
            lblTempo = new Label();
            lblAttività = new Label();
            lblLuogo = new Label();
            txtLuogo = new TextBox();
            numDurata = new NumericUpDown();
            txtOutput = new TextBox();
            buttonRichiesta1 = new Button();
            cmbAttività = new ComboBox();
            buttonRichiesta2 = new Button();
            buttonRichiesta3 = new Button();
            buttonRichiesta4 = new Button();
            btnSalva = new Button();
            ((System.ComponentModel.ISupportInitialize)numDurata).BeginInit();
            SuspendLayout();
            // 
            // lstElenco
            // 
            lstElenco.FormattingEnabled = true;
            lstElenco.Location = new Point(29, 136);
            lstElenco.Name = "lstElenco";
            lstElenco.Size = new Size(1026, 356);
            lstElenco.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(1447, 42);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(152, 54);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Aggiungi";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblTempo
            // 
            lblTempo.AutoSize = true;
            lblTempo.Location = new Point(29, 42);
            lblTempo.Name = "lblTempo";
            lblTempo.Size = new Size(260, 32);
            lblTempo.TabIndex = 2;
            lblTempo.Text = "Scrivi la durata (minuti)";
            // 
            // lblAttività
            // 
            lblAttività.AutoSize = true;
            lblAttività.Location = new Point(507, 42);
            lblAttività.Name = "lblAttività";
            lblAttività.Size = new Size(177, 32);
            lblAttività.TabIndex = 4;
            lblAttività.Text = "Inserisci attività";
            // 
            // lblLuogo
            // 
            lblLuogo.AutoSize = true;
            lblLuogo.Location = new Point(999, 42);
            lblLuogo.Name = "lblLuogo";
            lblLuogo.Size = new Size(167, 32);
            lblLuogo.TabIndex = 6;
            lblLuogo.Text = "Inserisci luogo";
            // 
            // txtLuogo
            // 
            txtLuogo.Location = new Point(1184, 39);
            txtLuogo.Multiline = true;
            txtLuogo.Name = "txtLuogo";
            txtLuogo.Size = new Size(195, 42);
            txtLuogo.TabIndex = 7;
            // 
            // numDurata
            // 
            numDurata.Location = new Point(311, 42);
            numDurata.Maximum = new decimal(new int[] { 180, 0, 0, 0 });
            numDurata.Name = "numDurata";
            numDurata.Size = new Size(132, 39);
            numDurata.TabIndex = 8;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(29, 576);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(978, 340);
            txtOutput.TabIndex = 9;
            // 
            // buttonRichiesta1
            // 
            buttonRichiesta1.Location = new Point(1143, 176);
            buttonRichiesta1.Name = "buttonRichiesta1";
            buttonRichiesta1.Size = new Size(381, 94);
            buttonRichiesta1.TabIndex = 10;
            buttonRichiesta1.Text = "Stampare il numero di allenamenti per ciascun tipo";
            buttonRichiesta1.UseVisualStyleBackColor = true;
            buttonRichiesta1.Click += buttonRichiesta1_Click;
            // 
            // cmbAttività
            // 
            cmbAttività.FormattingEnabled = true;
            cmbAttività.Location = new Point(732, 39);
            cmbAttività.Name = "cmbAttività";
            cmbAttività.Size = new Size(242, 40);
            cmbAttività.TabIndex = 11;
            // 
            // buttonRichiesta2
            // 
            buttonRichiesta2.Location = new Point(1143, 298);
            buttonRichiesta2.Name = "buttonRichiesta2";
            buttonRichiesta2.Size = new Size(370, 102);
            buttonRichiesta2.TabIndex = 12;
            buttonRichiesta2.Text = "Stampare la durata massima degli allenamenti per ogni tipo";
            buttonRichiesta2.UseVisualStyleBackColor = true;
            buttonRichiesta2.Click += buttonRichiesta2_Click;
            // 
            // buttonRichiesta3
            // 
            buttonRichiesta3.Location = new Point(1143, 420);
            buttonRichiesta3.Name = "buttonRichiesta3";
            buttonRichiesta3.Size = new Size(469, 98);
            buttonRichiesta3.TabIndex = 13;
            buttonRichiesta3.Text = "Stampare l’elenco dei luoghi in cui l’allenamento è durato almeno 40 minuti";
            buttonRichiesta3.UseVisualStyleBackColor = true;
            buttonRichiesta3.Click += buttonRichiesta3_Click;
            // 
            // buttonRichiesta4
            // 
            buttonRichiesta4.Location = new Point(1143, 556);
            buttonRichiesta4.Name = "buttonRichiesta4";
            buttonRichiesta4.Size = new Size(477, 106);
            buttonRichiesta4.TabIndex = 14;
            buttonRichiesta4.Text = "Verificare se esiste una sequenza di tre allenamenti consecutivi dello stesso";
            buttonRichiesta4.UseVisualStyleBackColor = true;
            buttonRichiesta4.Click += buttonRichiesta4_Click;
            // 
            // btnSalva
            // 
            btnSalva.Location = new Point(1184, 804);
            btnSalva.Name = "btnSalva";
            btnSalva.Size = new Size(220, 78);
            btnSalva.TabIndex = 15;
            btnSalva.Text = "Salva";
            btnSalva.UseVisualStyleBackColor = true;
            btnSalva.Click += btnSalva_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1636, 1000);
            Controls.Add(btnSalva);
            Controls.Add(buttonRichiesta4);
            Controls.Add(buttonRichiesta3);
            Controls.Add(buttonRichiesta2);
            Controls.Add(cmbAttività);
            Controls.Add(buttonRichiesta1);
            Controls.Add(txtOutput);
            Controls.Add(numDurata);
            Controls.Add(txtLuogo);
            Controls.Add(lblLuogo);
            Controls.Add(lblAttività);
            Controls.Add(lblTempo);
            Controls.Add(btnAdd);
            Controls.Add(lstElenco);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numDurata).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstElenco;
        private Button btnAdd;
        private Label lblTempo;
        private Label lblAttività;
        private Label lblLuogo;
        private TextBox txtLuogo;
        private NumericUpDown numDurata;
        private TextBox txtOutput;
        private Button buttonRichiesta1;
        private ComboBox cmbAttività;
        private Button buttonRichiesta2;
        private Button buttonRichiesta3;
        private Button buttonRichiesta4;
        private Button btnSalva;
    }
}
