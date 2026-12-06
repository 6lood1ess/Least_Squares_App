using System.Windows.Forms.DataVisualization.Charting;
using LeastSquaresApp.Models;
using LeastSquaresApp.Presenters;
using LeastSquaresApp.Services;
using LeastSquaresApp.Theme;
using LeastSquaresApp.Views;
using GdiFont = System.Drawing.Font;

namespace LeastSquaresApp.Forms {
  public class MainForm : Form, IMainView {
    private DataGridView _gridPoints;
    private Chart _chart;
    private Label _lblEquation;
    private Label _lblPredicted;
    
    private TextBox _txtPredictX;
    private Button _btnCalculate, _btnGenerate, _btnClear;

    private readonly MainPresenter _presenter;

    public MainForm() {
      BuildUi();
      var solver = new RegressionSolver();
      _presenter = new MainPresenter(this, solver);
    }

    // Реализация IMainView
    public string PredictionXText => _txtPredictX.Text;

    public IEnumerable<(string xText, string yText)> GetRawPoints() {
      var list = new List<(string, string)>();
      foreach (DataGridViewRow row in _gridPoints.Rows) {
        if (row.IsNewRow) continue;
        string x = row.Cells[0].Value?.ToString() ?? "";
        string y = row.Cells[1].Value?.ToString() ?? "";
        list.Add((x, y));
      }

      return list;
    }

    public void AddPointToGrid(string x, string y) => _gridPoints.Rows.Add(x, y);

    public void ClearGrid() {
      _gridPoints.Rows.Clear();
      _chart.Series.Clear();
      _lblEquation.Text = "—";
      _lblPredicted.Text = "—";
      _txtPredictX.Text = "";
    }

    public void ShowResults(RegressionResult result, PointData predictedPoint) {
      DrawChart(result, predictedPoint);

      string eq = result.Type == RegressionType.Linear
        ? $"y = {result.Coefficients[0]:F4} + ({result.Coefficients[1]:F4})*x"
        : $"y = {result.Coefficients[0]:F4} + ({result.Coefficients[1]:F4})*x + ({result.Coefficients[2]:F4})*x²";
      
      string typeName = result.Type == RegressionType.Linear ? "линейная" : "квадратичная";
      string altTypeName = result.AlternativeType == RegressionType.Linear ? "линейная" : "квадратичная";
      
      // Вычисляем разницу в процентах (если альтернативный R^2 не отрицательный и не 0)
      double diff = result.R2 - result.AlternativeR2;
      string comparisonText = diff > 0.001 
        ? $" (на {diff * 100:F1}% лучше, чем {altTypeName})" 
        : " (модели практически равнозначны)";

      // Вывод уравнения с указанием метода и сравнением
      _lblEquation.Text = $"Уравнение ({typeName} модель, R² = {result.R2:F4}):\r\n{eq}\r\n" +
                          $"Метод решения СЛАУ: метод Крамера\r\n" +
                          $"Сравнение: {altTypeName} модель дала R² = {result.AlternativeR2:F4}{comparisonText}";
      
      _lblPredicted.Text = $"Предсказанная точка:\r\nX = {predictedPoint.X:F4}\r\nY = {predictedPoint.Y:F4}";
    }

    public void ShowError(string message) => MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    public void ShowInfo(string message) => MessageBox.Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public event EventHandler CalculateRequested;
    public event EventHandler GenerateDataRequested;
    public event EventHandler ClearRequested;

    private void BuildUi() {
      Text = "Метод наименьших квадратов";
      ClientSize = new Size(1100, 700);
      MinimumSize = new Size(900, 600);
      StartPosition = FormStartPosition.CenterScreen;
      BackColor = AppTheme.Background;
      Font = AppTheme.FontRegular;

      var sidebar = new Panel {
        Dock = DockStyle.Left, Width = 320,
        BackColor = AppTheme.Sidebar
      };
      var mainArea = new Panel {
        Dock = DockStyle.Fill, BackColor = AppTheme.Background,
        Padding = new Padding(16)
      };
      Controls.Add(mainArea);
      Controls.Add(sidebar);

      int top = 20;
      sidebar.Controls.Add(new Label {
        Text = "Метод наименьших квадратов", Font = AppTheme.FontTitle,
        ForeColor = Color.White, Location = new Point(9, top), 
        AutoSize = true
      });
      top += 40;
      sidebar.Controls.Add(new Label {
        Text = "Введите точки (x, y):", Font = AppTheme.FontBold,
        ForeColor = AppTheme.SidebarText, Location = new Point(20, top),
        AutoSize = true
      });
      top += 25;

      _gridPoints = new DataGridView {
        Location = new Point(20, top),
        Size = new Size(280, 300),
        BackgroundColor = AppTheme.Sidebar,
        BorderStyle = BorderStyle.None,
        AllowUserToAddRows = true,
        AllowUserToDeleteRows = true,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        ColumnHeadersHeight = 30,
        RowHeadersVisible = false,
        EnableHeadersVisualStyles = false,
        GridColor = Color.FromArgb(58, 68, 90)
      };
      _gridPoints.Columns.Add("x", "X");
      _gridPoints.Columns.Add("y", "Y");
      _gridPoints.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(58, 68, 90);
      _gridPoints.ColumnHeadersDefaultCellStyle.ForeColor = AppTheme.SidebarText;
      _gridPoints.DefaultCellStyle.BackColor = AppTheme.Sidebar;
      _gridPoints.DefaultCellStyle.ForeColor = Color.White;
      _gridPoints.DefaultCellStyle.SelectionBackColor = AppTheme.Accent;
      _gridPoints.DefaultCellStyle.SelectionForeColor = Color.White;
      sidebar.Controls.Add(_gridPoints);

      top += 315;

      sidebar.Controls.Add(new Label {
        Text = "Предсказать для x:", Font = AppTheme.FontBold,
        ForeColor = AppTheme.SidebarText, Location = new Point(20, top),
        AutoSize = true
      });
      top += 25;
      _txtPredictX = new TextBox {
        Location = new Point(20, top), Width = 280,
        Font = AppTheme.FontRegular
      };
      sidebar.Controls.Add(_txtPredictX);
      top += 40;

      _btnCalculate = CreateButton("Рассчитать", AppTheme.Accent, ref top, sidebar);
      _btnCalculate.Click += (s, e) => CalculateRequested?.Invoke(this, EventArgs.Empty);

      _btnGenerate = CreateButton("Сгенерировать", AppTheme.AccentHover, ref top, sidebar);
      _btnGenerate.Click += (s, e) => {
        using (var genForm = new GeneratorForm()) {
          if (genForm.ShowDialog(this) == DialogResult.OK) {
            ClearGrid();

            var rnd = new Random();
            for (int i = 0; i < genForm.Count; ++i) {
              double x = rnd.NextDouble() * (genForm.MaxX - genForm.MinX) + genForm.MinX;
              double y = rnd.NextDouble() * (genForm.MaxY - genForm.MinY) + genForm.MinY;
              
              AddPointToGrid(
                Math.Round(x, genForm.Decimals).ToString(), 
                Math.Round(y, genForm.Decimals).ToString()
              );
            }

            ShowInfo("Данные сгенерированы");
          }
        }
      };

      _btnClear = CreateButton("Очистить", Color.FromArgb(58, 68, 90), ref top, sidebar);
      _btnClear.Click += (s, e) => ClearRequested?.Invoke(this, EventArgs.Empty);

      // Правая часть
      var chartCard = new Panel {
        Dock = DockStyle.Fill, BackColor = AppTheme.Card,
        Padding = new Padding(10)
      };
      chartCard.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, chartCard.ClientRectangle, AppTheme.Border, ButtonBorderStyle.Solid);
      
      _chart = new Chart {
        Dock = DockStyle.Fill,
        BackColor = AppTheme.Card
      };
      var area = new ChartArea("MainArea") {
        BackColor = AppTheme.Card
      };
      area.AxisX.Title = "x"; area.AxisY.Title = "y";
      area.AxisX.MajorGrid.LineColor = AppTheme.Border;
      area.AxisY.MajorGrid.LineColor = AppTheme.Border;
      area.Position.Auto = false;
      area.Position = new ElementPosition(10, 5, 85, 80);
      area.InnerPlotPosition.Auto = false;
      area.InnerPlotPosition = new ElementPosition(15, 5, 80, 80);
      
      _chart.ChartAreas.Add(area);
      _chart.Legends.Add(new Legend("MainLegend") {
        Docking = Docking.Bottom,
        Alignment = StringAlignment.Center
      });

      var resultPanel = new Panel {
        Dock = DockStyle.Bottom, Height = 130,
        BackColor = AppTheme.Card, Padding = new Padding(10)
      };
      
      _lblEquation = new Label {
        Dock = DockStyle.Left, Width = 520,
        Font = new GdiFont("Consolas", 10f, FontStyle.Bold),
        ForeColor = AppTheme.TextPrimary,
        TextAlign = ContentAlignment.TopLeft,
        AutoSize = false
      };

      _lblPredicted = new Label {
        Dock = DockStyle.Fill,
        Font = new GdiFont("Consolas", 10f, FontStyle.Bold),
        ForeColor = AppTheme.Success,
        TextAlign = ContentAlignment.TopLeft,
        AutoSize = false
      };

      resultPanel.Controls.Add(_lblPredicted);
      resultPanel.Controls.Add(_lblEquation);
      
      chartCard.Controls.Add(resultPanel);
      chartCard.Controls.Add(_chart);
      _chart.SendToBack();

      mainArea.Controls.Add(chartCard);
    }

    private Button CreateButton(string text, Color color, ref int top, Control parent) {
      var btn = new Button {
        Text = text, Location = new Point(20, top), Size = new Size(280, 40),
        FlatStyle = FlatStyle.Flat, BackColor = color, ForeColor = Color.White,
        Font = AppTheme.FontBold, Cursor = Cursors.Hand
      };
      btn.FlatAppearance.BorderSize = 0;
      parent.Controls.Add(btn);

      top += 50;

      return btn;
    }

    private void DrawChart(RegressionResult result, PointData predictedPoint) {
      _chart.Series.Clear();

      var pointsSeries = new Series("Точки данных") {
        ChartType = SeriesChartType.Point, MarkerStyle = MarkerStyle.Circle,
        MarkerSize = 8, Color = Color.RoyalBlue, ChartArea = "MainArea"
      };
      
      var rawPoints = GetRawPoints().Select(p => {
        Infrastructure.NumberParser.TryParse(p.xText, out double x);
        Infrastructure.NumberParser.TryParse(p.yText, out double y);
        return (x, y);
      }).ToList();

      foreach (var p in rawPoints) pointsSeries.Points.AddXY(p.x, p.y);
      _chart.Series.Add(pointsSeries);

      if (rawPoints.Count > 0) {
        var lineSeries = new Series("Линия регрессии") {
          ChartType = SeriesChartType.Line, BorderWidth = 2,
          Color = AppTheme.Accent, ChartArea = "MainArea"
        };

        double minX = rawPoints.Min(p => p.x);
        double maxX = predictedPoint.X; 
        if (minX > predictedPoint.X) minX = predictedPoint.X;
        
        int steps = 100;
        for (int i = 0; i <= steps; ++i) {
          double x = minX + (maxX - minX) * i / steps;
          lineSeries.Points.AddXY(x, result.Predict(x));
        }
        _chart.Series.Add(lineSeries);
      }

      var predSeries = new Series("Предсказание") {
        ChartType = SeriesChartType.Point, MarkerStyle = MarkerStyle.Diamond,
        MarkerSize = 12, MarkerColor = AppTheme.Danger, ChartArea = "MainArea"
      };
      predSeries.Points.AddXY(predictedPoint.X, predictedPoint.Y);
      _chart.Series.Add(predSeries);
    }
  }
}