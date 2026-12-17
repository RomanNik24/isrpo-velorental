using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Velorental
{
    public sealed class RentalForm : Form
    {
        private readonly ComboBox bicycle;
        private readonly NumericUpDown hours;
        private readonly NumericUpDown visit;
        private readonly Label result;

        public RentalForm()
        {
            Text = "Расчёт аренды";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(480, 275);
            MinimumSize = new Size(480, 310);
            Font = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.Font;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24),
                ColumnCount = 2,
                RowCount = 5
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            bicycle = new ComboBox
            {
                Name = "Bicycle",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Dock = DockStyle.Fill
            };
            bicycle.Items.Add(new Tariff("Городской", 200m));
            bicycle.Items.Add(new Tariff("Горный", 300m));
            bicycle.SelectedIndex = 0;
            hours = new NumericUpDown { Name = "Hours", Minimum = 1, Maximum = 24, Value = 1, Width = 90 };
            layout.Controls.Add(new Label { Text = "Тип велосипеда", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 0);
            layout.Controls.Add(bicycle, 1, 0);
            layout.Controls.Add(new Label { Text = "Часы аренды", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 1);
            layout.Controls.Add(hours, 1, 1);
            visit = new NumericUpDown { Name = "Visit", Minimum = 1, Maximum = int.MaxValue, Value = 1, Width = 90 };
            layout.Controls.Add(new Label { Text = "Номер обращения", Anchor = AnchorStyles.Left, AutoSize = true }, 0, 2);
            layout.Controls.Add(visit, 1, 2);

            result = new Label
            {
                Name = "Result",
                Text = "С третьего обращения действует скидка 5%.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(result, 0, 3);
            layout.SetColumnSpan(result, 2);

            var calculate = new Button { Name = "Calculate", Text = "Рассчитать", AutoSize = true };
            calculate.Click += (sender, args) => RenderTotal();
            var back = new Button { Name = "Back", Text = "Назад", AutoSize = true, DialogResult = DialogResult.Cancel };
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            actions.Controls.Add(calculate);
            actions.Controls.Add(back);
            layout.Controls.Add(actions, 0, 4);
            layout.SetColumnSpan(actions, 2);
            Controls.Add(layout);
            AcceptButton = calculate;
            CancelButton = back;
            bicycle.SelectedIndexChanged += (sender, args) => RenderTotal();
            hours.ValueChanged += (sender, args) => RenderTotal();
            visit.ValueChanged += (sender, args) => RenderTotal();
        }

        private void RenderTotal()
        {
            var tariff = (Tariff)bicycle.SelectedItem;
            int visitNumber = (int)visit.Value;
            decimal total = RentalPricing.Calculate(tariff.Rate, (int)hours.Value, visitNumber);
            result.Text = "К оплате: " + total.ToString("N2", CultureInfo.GetCultureInfo("ru-RU")) + " ₽";
            if (visitNumber >= RentalPricing.FirstDiscountedVisit)
            {
                result.Text += " (скидка " + RentalPricing.LoyaltyDiscountPercent + "%)";
            }
        }

        private sealed class Tariff
        {
            public Tariff(string name, decimal rate)
            {
                Name = name;
                Rate = rate;
            }

            public string Name { get; }
            public decimal Rate { get; }

            public override string ToString()
            {
                return Name + " — " + Rate.ToString("0", CultureInfo.InvariantCulture) + " ₽/ч";
            }
        }
    }
}
