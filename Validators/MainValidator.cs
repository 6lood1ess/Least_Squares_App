using LeastSquaresApp.Infrastructure;

namespace LeastSquaresApp.Validators {
  public class MainValidator {
    public ValidationResult ValidatePoints(IEnumerable<(string xText, string yText)> rawPoints) {
      var list = rawPoints.ToList();
      if (list.Count == 0) return ValidationResult.Fail("Добавьте хотя бы одну точку");
      if (list.Count < 3) return ValidationResult.Fail("Для выбора модели необходимо хотя бы 3 точки");

      int rowIndex = 1;
      foreach (var (xText, yText) in list) {
        if (!NumberParser.TryParse(xText, out double _)) {
          return ValidationResult.Fail($"Некорректное значение X в строке {rowIndex}");
        }

        if (!NumberParser.TryParse(yText, out double _)) {
          return ValidationResult.Fail($"Некорректное значение Y в строке {rowIndex}");
        }

        rowIndex++;
      }

      return ValidationResult.Ok();
    }
  }
}