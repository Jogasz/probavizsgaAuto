namespace AutoGUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            autoGyartokListBox = new ListBox();
            label1 = new Label();
            label2 = new Label();
            autokKiirasTxtBox = new RichTextBox();
            KeresesBtn = new Button();
            label3 = new Label();
            ajtokSzamaRadio2 = new RadioButton();
            ajtokSzamaRadio3 = new RadioButton();
            ajtokSzamaRadio4 = new RadioButton();
            ajtokSzamaRadio5 = new RadioButton();
            label4 = new Label();
            KarosszeriaTipusCombo = new ComboBox();
            label5 = new Label();
            ValtoTipusCombo = new ComboBox();
            label6 = new Label();
            EvMin = new TextBox();
            evMax = new TextBox();
            label7 = new Label();
            SuspendLayout();

            autoGyartokListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            autoGyartokListBox.FormattingEnabled = true;
            autoGyartokListBox.Location = new Point(12, 27);
            autoGyartokListBox.Name = "autoGyartokListBox";
            autoGyartokListBox.Size = new Size(311, 289);
            autoGyartokListBox.TabIndex = 0;

            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 2;
            label1.Text = "Autó gyártók";
            label1.Click += label1_Click;

            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(374, 60);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 3;
            label2.Text = "Ajtók száma";

            autokKiirasTxtBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            autokKiirasTxtBox.Location = new Point(508, 27);
            autokKiirasTxtBox.Name = "autokKiirasTxtBox";
            autokKiirasTxtBox.Size = new Size(318, 398);
            autokKiirasTxtBox.TabIndex = 5;
            autokKiirasTxtBox.Text = "";

            KeresesBtn.Anchor = AnchorStyles.Bottom;
            KeresesBtn.Location = new Point(329, 461);
            KeresesBtn.Name = "KeresesBtn";
            KeresesBtn.Size = new Size(195, 56);
            KeresesBtn.TabIndex = 6;
            KeresesBtn.Text = "Keresés";
            KeresesBtn.UseVisualStyleBackColor = true;

            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Location = new Point(508, 9);
            label3.Name = "label3";
            label3.Size = new Size(164, 15);
            label3.TabIndex = 7;
            label3.Text = "A keresésnek megfelelő autók";

            ajtokSzamaRadio2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ajtokSzamaRadio2.AutoSize = true;
            ajtokSzamaRadio2.Location = new Point(374, 78);
            ajtokSzamaRadio2.Name = "ajtokSzamaRadio2";
            ajtokSzamaRadio2.Size = new Size(31, 19);
            ajtokSzamaRadio2.TabIndex = 8;
            ajtokSzamaRadio2.TabStop = true;
            ajtokSzamaRadio2.Text = "2";
            ajtokSzamaRadio2.UseVisualStyleBackColor = true;

            ajtokSzamaRadio3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ajtokSzamaRadio3.AutoSize = true;
            ajtokSzamaRadio3.Location = new Point(374, 103);
            ajtokSzamaRadio3.Name = "ajtokSzamaRadio3";
            ajtokSzamaRadio3.Size = new Size(31, 19);
            ajtokSzamaRadio3.TabIndex = 9;
            ajtokSzamaRadio3.TabStop = true;
            ajtokSzamaRadio3.Text = "3";
            ajtokSzamaRadio3.UseVisualStyleBackColor = true;

            ajtokSzamaRadio4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ajtokSzamaRadio4.AutoSize = true;
            ajtokSzamaRadio4.Location = new Point(374, 128);
            ajtokSzamaRadio4.Name = "ajtokSzamaRadio4";
            ajtokSzamaRadio4.Size = new Size(31, 19);
            ajtokSzamaRadio4.TabIndex = 10;
            ajtokSzamaRadio4.TabStop = true;
            ajtokSzamaRadio4.Text = "4";
            ajtokSzamaRadio4.UseVisualStyleBackColor = true;

            ajtokSzamaRadio5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ajtokSzamaRadio5.AutoSize = true;
            ajtokSzamaRadio5.Location = new Point(374, 153);
            ajtokSzamaRadio5.Name = "ajtokSzamaRadio5";
            ajtokSzamaRadio5.Size = new Size(31, 19);
            ajtokSzamaRadio5.TabIndex = 11;
            ajtokSzamaRadio5.TabStop = true;
            ajtokSzamaRadio5.Text = "5";
            ajtokSzamaRadio5.UseVisualStyleBackColor = true;

            label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Location = new Point(12, 384);
            label4.Name = "label4";
            label4.Size = new Size(100, 15);
            label4.TabIndex = 12;
            label4.Text = "Karosszéria típusa";

            KarosszeriaTipusCombo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            KarosszeriaTipusCombo.FormattingEnabled = true;
            KarosszeriaTipusCombo.Location = new Point(12, 402);
            KarosszeriaTipusCombo.Name = "KarosszeriaTipusCombo";
            KarosszeriaTipusCombo.Size = new Size(121, 23);
            KarosszeriaTipusCombo.TabIndex = 13;

            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Location = new Point(12, 474);
            label5.Name = "label5";
            label5.Size = new Size(68, 15);
            label5.TabIndex = 14;
            label5.Text = "Váltó típusa";

            ValtoTipusCombo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            ValtoTipusCombo.FormattingEnabled = true;
            ValtoTipusCombo.Location = new Point(12, 494);
            ValtoTipusCombo.Name = "ValtoTipusCombo";
            ValtoTipusCombo.Size = new Size(121, 23);
            ValtoTipusCombo.TabIndex = 15;

            label6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Location = new Point(374, 201);
            label6.Name = "label6";
            label6.Size = new Size(67, 15);
            label6.TabIndex = 16;
            label6.Text = "Évek száma";

            EvMin.Location = new Point(376, 219);
            EvMin.Name = "EvMin";
            EvMin.Size = new Size(31, 23);
            EvMin.TabIndex = 17;

            evMax.Location = new Point(431, 219);
            evMax.Name = "evMax";
            evMax.Size = new Size(31, 23);
            evMax.TabIndex = 18;

            label7.AutoSize = true;
            label7.Location = new Point(411, 222);
            label7.Name = "label7";
            label7.Size = new Size(12, 15);
            label7.TabIndex = 19;
            label7.Text = "-";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(838, 529);
            Controls.Add(label7);
            Controls.Add(evMax);
            Controls.Add(EvMin);
            Controls.Add(label6);
            Controls.Add(ValtoTipusCombo);
            Controls.Add(label5);
            Controls.Add(KarosszeriaTipusCombo);
            Controls.Add(label4);
            Controls.Add(ajtokSzamaRadio5);
            Controls.Add(ajtokSzamaRadio4);
            Controls.Add(ajtokSzamaRadio3);
            Controls.Add(ajtokSzamaRadio2);
            Controls.Add(label3);
            Controls.Add(KeresesBtn);
            Controls.Add(autokKiirasTxtBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(autoGyartokListBox);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox autoGyartokListBox;
        private Label label1;
        private Label label2;
        private RichTextBox autokKiirasTxtBox;
        private Button KeresesBtn;
        private Label label3;
        private RadioButton ajtokSzamaRadio2;
        private RadioButton ajtokSzamaRadio3;
        private RadioButton ajtokSzamaRadio4;
        private RadioButton ajtokSzamaRadio5;
        private Label label4;
        private ComboBox KarosszeriaTipusCombo;
        private Label label5;
        private ComboBox ValtoTipusCombo;
        private Label label6;
        private TextBox EvMin;
        private TextBox evMax;
        private Label label7;
    }
}
