using System.Drawing;
using System.Windows.Forms;

namespace Velorental
{
    public sealed class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            Text = "Велопрокат";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(460, 225);
            MinimumSize = new Size(460, 257);
            Font = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.Font;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24),
                ColumnCount = 1,
                RowCount = 3
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            layout.Controls.Add(new Label
            {
                Text = "Пункт велопроката",
                AutoSize = true,
                Font = new Font(Font.FontFamily, 18F, FontStyle.Bold)
            }, 0, 0);
            layout.Controls.Add(new Label
            {
                Text = "Стоимость аренды зависит от типа велосипеда и количества часов.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 1);

            var actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            var close = new Button { Text = "Выход", AutoSize = true };
            close.Click += (sender, args) => Close();
            var openRental = new Button { Name = "OpenRental", Text = "Рассчитать аренду", AutoSize = true };
            openRental.Click += (sender, args) =>
            {
                using (var rental = new RentalForm())
                {
                    rental.ShowDialog(this);
                }
            };
            actions.Controls.Add(openRental);
            actions.Controls.Add(close);
            AcceptButton = openRental;
            layout.Controls.Add(actions, 0, 2);
            Controls.Add(layout);
            CancelButton = close;
        }
    }
}
