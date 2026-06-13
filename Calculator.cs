using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculatorApp
{
    public class CalculatorForm : Form
    {
        private TextBox display;
        private string expression = "";

        public CalculatorForm()
        {
            Text = "Calculator";
            Size = new Size(320, 480);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(30, 30, 30);

            display = new TextBox
            {
                Location = new Point(15, 15),
                Size = new Size(275, 40),
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Right,
                ReadOnly = true,
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White,
                Text = "0"
            };
            Controls.Add(display);

            string[,] layout = {
                { "C",  "⌫", "%", "÷" },
                { "7",  "8",  "9", "×" },
                { "4",  "5",  "6", "-" },
                { "1",  "2",  "3", "+" },
                { "±",  "0",  ".", "=" }
            };

            int btnW = 62, btnH = 48, gap = 8;
            int startX = 15, startY = 70;

            for (int r = 0; r < layout.GetLength(0); r++)
            {
                for (int c = 0; c < layout.GetLength(1); c++)
                {
                    string txt = layout[r, c];
                    var btn = new Button
                    {
                        Text = txt,
                        Location = new Point(startX + c * (btnW + gap), startY + r * (btnH + gap)),
                        Size = new Size(btnW, btnH),
                        Font = new Font("Segoe UI", 16),
                        FlatStyle = FlatStyle.Flat,
                        ForeColor = Color.White,
                        BackColor = Color.FromArgb(80, 80, 80),
                    };
                    btn.FlatAppearance.BorderSize = 0;

                    string ops = "+-×÷%";
                    if (txt == "=")
                    {
                        btn.BackColor = Color.FromArgb(255, 149, 0);
                        btn.Click += (s, e) => Evaluate();
                    }
                    else if (ops.IndexOf(txt) >= 0)
                    {
                        btn.Click += (s, e) => AppendOperator(txt);
                    }
                    else if (txt == "C")
                    {
                        btn.Click += (s, e) => Clear();
                    }
                    else if (txt == "⌫")
                    {
                        btn.Click += (s, e) => Backspace();
                    }
                    else if (txt == "±")
                    {
                        btn.Click += (s, e) => ToggleSign();
                    }
                    else
                    {
                        btn.Click += (s, e) => AppendNumber(txt);
                    }

                    btn.MouseEnter += (s, e) =>
                    {
                        var b = s as Button;
                        b.BackColor = b.BackColor == Color.FromArgb(255, 149, 0)
                            ? Color.FromArgb(255, 179, 64)
                            : Color.FromArgb(100, 100, 100);
                    };
                    btn.MouseLeave += (s, e) =>
                    {
                        var b = s as Button;
                        b.BackColor = b.BackColor == Color.FromArgb(255, 179, 64)
                            ? Color.FromArgb(255, 149, 0)
                            : Color.FromArgb(80, 80, 80);
                    };

                    Controls.Add(btn);
                }
            }

            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Return) { Evaluate(); e.Handled = true; }
                else if (e.KeyCode == Keys.Escape) { Clear(); e.Handled = true; }
                else if (e.KeyCode == Keys.Back) { Backspace(); e.Handled = true; }
            };
        }

        private void Clear()
        {
            expression = "";
            display.Text = "0";
        }

        private void Backspace()
        {
            if (expression.Length > 0)
            {
                expression = expression.Substring(0, expression.Length - 1);
                display.Text = string.IsNullOrEmpty(expression) ? "0" : expression;
            }
        }

        private void AppendNumber(string num)
        {
            expression += num;
            display.Text = expression;
        }

        private void AppendOperator(string op)
        {
            if (string.IsNullOrEmpty(expression)) return;
            string last = expression.Substring(expression.Length - 1);
            string ops = "+-×÷%";
            if (ops.IndexOf(last) >= 0)
            {
                expression = expression.Substring(0, expression.Length - 1) + op;
            }
            else
            {
                expression += op;
            }
            display.Text = expression;
        }

        private void ToggleSign()
        {
            if (string.IsNullOrEmpty(expression)) return;
            if (expression.StartsWith("-"))
                expression = expression.Substring(1);
            else
                expression = "-" + expression;
            display.Text = expression;
        }

        private void Evaluate()
        {
            if (string.IsNullOrEmpty(expression)) return;
            try
            {
                string evalExpr = expression.Replace("×", "*").Replace("÷", "/");
                var result = new System.Data.DataTable().Compute(evalExpr, null);
                display.Text = result.ToString();
                expression = result.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Invalid expression", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                expression = "";
                display.Text = "0";
            }
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new CalculatorForm());
        }
    }
}
