namespace CurrencyConverterDropdownApp
{
    partial class FormCurrencyConverter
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
            numericUpDownAmountBGN = new NumericUpDown();
            label1 = new Label();
            labelResult = new Label();
            comboBoxCurrency = new ComboBox();
            buttonConvert = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAmountBGN).BeginInit();
            SuspendLayout();
            // 
            // numericUpDownAmountBGN
            // 
            numericUpDownAmountBGN.Location = new Point(38, 75);
            numericUpDownAmountBGN.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numericUpDownAmountBGN.Name = "numericUpDownAmountBGN";
            numericUpDownAmountBGN.Size = new Size(120, 23);
            numericUpDownAmountBGN.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(181, 77);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 1;
            label1.Text = "BGN →";
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.BackColor = Color.LightGreen;
            labelResult.Font = new Font("Segoe UI", 12F);
            labelResult.Location = new Point(38, 127);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(56, 21);
            labelResult.TabIndex = 2;
            labelResult.Text = "Result:";
            // 
            // comboBoxCurrency
            // 
            comboBoxCurrency.FormattingEnabled = true;
            comboBoxCurrency.Items.AddRange(new object[] { "EUR", "USD", "GBP" });
            comboBoxCurrency.Location = new Point(258, 75);
            comboBoxCurrency.Name = "comboBoxCurrency";
            comboBoxCurrency.Size = new Size(121, 23);
            comboBoxCurrency.TabIndex = 3;
            // 
            // buttonConvert
            // 
            buttonConvert.Location = new Point(38, 180);
            buttonConvert.Name = "buttonConvert";
            buttonConvert.Size = new Size(341, 46);
            buttonConvert.TabIndex = 4;
            buttonConvert.Text = "Convert";
            buttonConvert.UseVisualStyleBackColor = true;
            buttonConvert.Click += buttonConvert_Click;
            // 
            // FormCurrencyConverter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonConvert);
            Controls.Add(comboBoxCurrency);
            Controls.Add(labelResult);
            Controls.Add(label1);
            Controls.Add(numericUpDownAmountBGN);
            Name = "FormCurrencyConverter";
            Text = "Currency Converter";
            ((System.ComponentModel.ISupportInitialize)numericUpDownAmountBGN).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericUpDownAmountBGN;
        private Label label1;
        private Label labelResult;
        private ComboBox comboBoxCurrency;
        private Button buttonConvert;
    }
}
