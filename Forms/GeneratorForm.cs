using LeastSquaresApp.Infrastructure;
using LeastSquaresApp.Theme;

namespace LeastSquaresApp.Forms {
  public class GeneratorForm : Form {
    public int Count { get; private set; }
    public int Decimals { get; private set; }
    
    // Параметры для X
    public double MinX { get; private set; }
    public double MaxX { get; private set; }
    
    // Параметры для Y
    public double MinY { get; private set; }
    public double MaxY { get; private set; }

    public GeneratorForm() {
      Text = "Генерация случайных данных";
      Size = new Size(340, 480);
      StartPosition = FormStartPosition.CenterParent;
      FormBorderStyle = FormBorderStyle.FixedDialog;
      MaximizeBox = false; MinimizeBox = false;
      BackColor = AppTheme.Background;
      Font = AppTheme.FontRegular;

      int top = 20;
      var txtCount = CreateField("Количество точек:", "", ref top);
      var txtDecimals = CreateField("Знаков после запятой:", "", ref top);
      
      var txtMinX = CreateField("Минимум для X:", "", ref top);
      var txtMaxX = CreateField("Максимум для X:", "", ref top);
      
      var txtMinY = CreateField("Минимум для Y:", "", ref top);
      var txtMaxY = CreateField("Максимум для Y:", "", ref top);

      var btnOk = new Button {
        Text = "Сгенерировать",
        Location = new Point(20, top + 10), Size = new Size(280, 40),
        BackColor = AppTheme.Accent, ForeColor = Color.White, FlatStyle = FlatStyle.Flat
      };
      btnOk.FlatAppearance.BorderSize = 0;
      Controls.Add(btnOk);

      btnOk.Click += (s, e) => {
        // Валидация всех полей
        if (!int.TryParse(txtCount.Text, out int count) || count <= 0 ||
            !int.TryParse(txtDecimals.Text, out int dec) || dec < 0 || dec > 10 ||
            !NumberParser.TryParse(txtMinX.Text, out double minX) ||
            !NumberParser.TryParse(txtMaxX.Text, out double maxX) ||
            !NumberParser.TryParse(txtMinY.Text, out double minY) ||
            !NumberParser.TryParse(txtMaxY.Text, out double maxY)) {
            
          MessageBox.Show("Проверьте корректность введённых данных (числа и целые значения)", 
            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
          return;
        }

        if (minX >= maxX || minY >= maxY) {
          MessageBox.Show("Минимум должен быть строго меньше максимума для обоих интервалов", 
            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
          return;
        }

        Count = count; Decimals = dec;
        MinX = minX; MaxX = maxX;
        MinY = minY; MaxY = maxY;
        
        DialogResult = DialogResult.OK;
      };
    }

    private TextBox CreateField(string label, string def, ref int top) {
      Controls.Add(new Label { Text = label, Location = new Point(20, top), AutoSize = true });
      var txt = new TextBox { Text = def, Location = new Point(20, top + 22), Width = 280 };
      Controls.Add(txt);

      top += 55;

      return txt;
    }
  }
}