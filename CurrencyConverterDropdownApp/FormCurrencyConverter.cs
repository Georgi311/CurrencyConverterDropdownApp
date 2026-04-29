using System;
using System.Windows.Forms;

namespace CurrencyConverterDropdownApp
{
    public partial class FormCurrencyConverter : Form
    {
        public FormCurrencyConverter()
        {
            InitializeComponent();
        }

        private void buttonConvert_Click(object sender, EventArgs e)
        {
            // 1. Вземане на първоначалната сума
            double initialSum = (double)this.numericUpDownAmountBGN.Value;

            // 2. Вземане на избраната валута
            if (this.comboBoxCurrency.SelectedItem == null) return;
            string targetCurrency = this.comboBoxCurrency.SelectedItem.ToString();

            double convertedSum = 0.0;

            // 3. Проверка с if-else за избраната валута
            if (targetCurrency == "EUR")
            {
                convertedSum = initialSum / 1.95583;
            }
            else if (targetCurrency == "USD")
            {
                // Изчисляване на сумата в USD
                convertedSum = initialSum / 1.80;
            }
            else if (targetCurrency == "GBP")
            {
                // Изчисляване на сумата в GBP
                convertedSum = initialSum / 2.30;
            }

            // 4. Визуализиране на резултата в labelResult
            this.labelResult.Text = $"Result: {initialSum} BGN = {convertedSum:F2} {targetCurrency}";
        }
    }
}