using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsCalculator
{
    public class CalculatorForm : Form
    {
        // State
        private double _prevValue = 0;
        private double _currentValue = 0;
        private string _operator = "";
        private bool _newEntry = true;
        private bool _justEvaled = false;
        private string _expression = "";
        private double _memory = 0;

        // Controls
        private Label _lblExpression;
        private Label _lblDisplay;
        private Panel _btnPanel;

        public CalculatorForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Form
            this.Text = ".NET Calculator";
            this.Size = new Size(380, 580);
            this.MinimumSize = new Size(380, 580);
            this.MaximumSize = new Size(380, 580);
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.Font = new Font("Segoe UI", 11f);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Expression label (top small text)
            _lblExpression = new Label
            {
                Text = "",
                Dock = DockStyle.None,
                Location = new Point(10, 10),
                Size = new Size(340, 24),
                ForeColor = Color.FromArgb(160, 160, 160),
                Font = new Font("Segoe UI", 10f),
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true
            };

            // Main display
            _lblDisplay = new Label
            {
                Text = "0",
                Dock = DockStyle.None,
                Location = new Point(10, 38),
                Size = new Size(340, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 30f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true
            };

            // Display panel
            Panel displayPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(344, 110),
                BackColor = Color.FromArgb(20, 20, 20)
            };
            displayPanel.Controls.Add(_lblExpression);
            displayPanel.Controls.Add(_lblDisplay);

            // Button panel
            _btnPanel = new Panel
            {
                Location = new Point(10, 130),
                Size = new Size(344, 420),
                BackColor = Color.FromArgb(30, 30, 30)
            };

            BuildButtons();

            this.Controls.Add(displayPanel);
            this.Controls.Add(_btnPanel);
        }

        private void BuildButtons()
        {
            int btnW = 80, btnH = 60, gap = 6;

            // Button layout: [label, col, row, colSpan, type]
            // types: num, op, eq, fn, mem
            var buttons = new (string Label, int Col, int Row, int ColSpan, string Type)[]
            {
                ("MC",  0, 0, 1, "mem"), ("MR",  1, 0, 1, "mem"), ("MS", 2, 0, 1, "mem"), ("M+", 3, 0, 1, "mem"),
                ("AC",  0, 1, 1, "fn"),  ("+/−", 1, 1, 1, "fn"),  ("%",  2, 1, 1, "fn"),  ("÷",  3, 1, 1, "op"),
                ("7",   0, 2, 1, "num"), ("8",   1, 2, 1, "num"), ("9",  2, 2, 1, "num"), ("×",  3, 2, 1, "op"),
                ("4",   0, 3, 1, "num"), ("5",   1, 3, 1, "num"), ("6",  2, 3, 1, "num"), ("−",  3, 3, 1, "op"),
                ("1",   0, 4, 1, "num"), ("2",   1, 4, 1, "num"), ("3",  2, 4, 1, "num"), ("+",  3, 4, 1, "op"),
                ("0",   0, 5, 2, "num"), (".",   2, 5, 1, "num"), ("=",  3, 5, 1, "eq"),
                ("√",   0, 6, 1, "fn"),  ("x²",  1, 6, 1, "fn"), ("1/x",2, 6, 1, "fn"),  ("⌫",  3, 6, 1, "fn"),
            };

            foreach (var b in buttons)
            {
                int x = b.Col * (btnW + gap);
                int y = b.Row * (btnH + gap);
                int w = b.ColSpan == 2 ? btnW * 2 + gap : btnW;

                Color bg = b.Type switch
                {
                    "op"  => Color.FromArgb(255, 159, 10),
                    "eq"  => Color.FromArgb(10, 132, 255),
                    "fn"  => Color.FromArgb(58, 58, 60),
                    "mem" => Color.FromArgb(44, 44, 46),
                    _     => Color.FromArgb(72, 72, 74)
                };

                Color fg = b.Type == "op" || b.Type == "eq" ? Color.White : Color.White;

                var btn = new Button
                {
                    Text = b.Label,
                    Location = new Point(x, y),
                    Size = new Size(w, btnH),
                    BackColor = bg,
                    ForeColor = fg,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 14f),
                    Cursor = Cursors.Hand,
                    Tag = b.Label
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += ButtonClick;
                _btnPanel.Controls.Add(btn);
            }
        }

        private void ButtonClick(object sender, EventArgs e)
        {
            string label = ((Button)sender).Tag.ToString();
            ProcessInput(label);
        }

        private void ProcessInput(string label)
        {
            string display = _lblDisplay.Text;

            // Digits and decimal
            if ("0123456789.".Contains(label))
            {
                if (_justEvaled) { display = "0"; _expression = ""; _justEvaled = false; }
                if (label == "." && display.Contains(".")) return;
                if (_newEntry || display == "0")
                    display = label == "." ? "0." : label;
                else
                    display += label;
                _newEntry = false;
                SetDisplay(display);
                return;
            }

            double current = TryParse(display);

            switch (label)
            {
                case "AC":
                    _prevValue = 0; _currentValue = 0; _operator = "";
                    _expression = ""; _newEntry = true; _justEvaled = false;
                    SetDisplay("0"); SetExpr(""); return;

                case "⌫":
                    if (display.Length > 1) display = display[..^1];
                    else display = "0";
                    SetDisplay(display); return;

                case "+/−":
                    SetDisplay((-current).ToString("G")); return;

                case "%":
                    SetDisplay((current / 100).ToString("G")); return;

                case "√":
                    if (current < 0) { SetDisplay("Error"); return; }
                    double sqrtRes = Math.Sqrt(current);
                    SetExpr($"√({current})"); SetDisplay(Format(sqrtRes));
                    _justEvaled = true; _newEntry = true; return;

                case "x²":
                    SetExpr($"({current})²"); SetDisplay(Format(current * current));
                    _justEvaled = true; _newEntry = true; return;

                case "1/x":
                    if (current == 0) { SetDisplay("Error"); return; }
                    SetExpr($"1/({current})"); SetDisplay(Format(1.0 / current));
                    _justEvaled = true; _newEntry = true; return;

                case "MC": _memory = 0; return;
                case "MR": SetDisplay(_memory.ToString("G")); _newEntry = true; return;
                case "MS": _memory = current; return;
                case "M+": _memory += current; return;

                case "=":
                    if (_operator == "") return;
                    double eqResult = Calculate(_prevValue, current, _operator);
                    string opSym = _operator;
                    SetExpr($"{_prevValue} {opSym} {current} =");
                    SetDisplay(Format(eqResult));
                    _operator = ""; _justEvaled = true; _newEntry = true;
                    return;

                default: // Operator (+, −, ×, ÷)
                    if (_operator != "" && !_newEntry)
                    {
                        double midResult = Calculate(_prevValue, current, _operator);
                        SetDisplay(Format(midResult));
                        _prevValue = midResult;
                    }
                    else
                    {
                        _prevValue = current;
                    }
                    _operator = label;
                    SetExpr($"{_prevValue} {label}");
                    _newEntry = true; _justEvaled = false;
                    return;
            }
        }

        private double Calculate(double a, double b, string op) => op switch
        {
            "+" => a + b,
            "−" => a - b,
            "×" => a * b,
            "÷" => b == 0 ? double.NaN : a / b,
            _ => b
        };

        private string Format(double val)
        {
            if (double.IsNaN(val)) return "Error";
            if (double.IsInfinity(val)) return "Infinity";
            return Math.Round(val, 10).ToString("G");
        }

        private double TryParse(string s)
        {
            return double.TryParse(s, out double v) ? v : 0;
        }

        private void SetDisplay(string text) => _lblDisplay.Text = text;
        private void SetExpr(string text) => _lblExpression.Text = text;
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new CalculatorForm());
        }
    }
}
