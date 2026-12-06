using LeastSquaresApp.Models;

namespace LeastSquaresApp.Services {
  public interface IRegressionSolver {
    RegressionResult Solve(IEnumerable<PointData> points);
  }

  public class RegressionSolver : IRegressionSolver {
    public RegressionResult Solve(IEnumerable<PointData> points) {
      var data = points.ToList();
      if (data.Count < 3) {
        throw new InvalidOperationException("Для выбора лучшей модели (линейной или квадратичной) необходимо минимум 3 точки");
      }

      // 1. Расчёт обеих моделей
      var linear = CalculateLinear(data);
      var quadratic = CalculateQuadratic(data);

      // 2. Выбор той модели, у которой R^2 больше (т.е. лучше объясняет данные)
      // При равенстве выбор падёт на линейную
      if (linear.R2 >= quadratic.R2) {
        linear.AlternativeR2 = quadratic.R2;
        linear.AlternativeType = RegressionType.Quadratic;
        return linear;
      } else {
        quadratic.AlternativeR2 = linear.R2;
        quadratic.AlternativeType = RegressionType.Linear;
        return quadratic;
      }
    }

    // Линейная регрессия: y = a + b*x
    private RegressionResult CalculateLinear(List<PointData> data) {
      int n = data.Count;
      double sumX = 0, sumY = 0, sumXY = 0, sumX2 = 0;
      double sumY2 = 0; // Для R^2

      foreach (var p in data) {
        sumX += p.X;
        sumY += p.Y;
        sumXY += p.X * p.Y;
        sumX2 += p.X * p.X;
        sumY2 += p.Y * p.Y;
      }

      // Система нормальных уравнений через определители (Крамер)
      double det = n * sumX2 - sumX * sumX;
      if (Math.Abs(det) < 1e-12) {
        throw new InvalidOperationException("Невозможно построить линейную регрессию: все значения X одинаковы");
      }

      double a = (sumY * sumX2 - sumX * sumXY) / det;
      double b = (n * sumXY - sumX * sumY) / det;

      double r2 = CalculateR2(data, x => a + b * x, sumY, sumY2, n);

      return new RegressionResult {
        Type = RegressionType.Linear,
        Coefficients = new[] { a, b },
        R2 = r2
      };
    }

    // Квадратичная регрессия: y = a0 + a1*x + a2*x^2
    private RegressionResult CalculateQuadratic(List<PointData> data) {
      int n = data.Count;
      double sumX = 0, sumX2 = 0, sumX3 = 0, sumX4 = 0;
      double sumY = 0, sumXY = 0, sumX2Y = 0;
      double sumY2 = 0;

      foreach (var p in data) {
        double x = p.X, y = p.Y;
        double x2 = x * x;
        sumX += x;
        sumX2 += x2;
        sumX3 += x2 * x;
        sumX4 += x2 * x2;
        sumY += y;
        sumXY += x * y;
        sumX2Y += x2 * y;
        sumY2 += y * y;
      }

      // Решение системы 3x3 методом Крамера (определители)
      // | n     sumX   sumX2 | |a0|   |sumY  |
      // | sumX  sumX2  sumX3 | |a1| = |sumXY |
      // | sumX2 sumX3  sumX4 | |a2|   |sumX2Y|

      double det = n * (sumX2 * sumX4 - sumX3 * sumX3)
                 - sumX * (sumX * sumX4 - sumX3 * sumX2)
                 + sumX2 * (sumX * sumX3 - sumX2 * sumX2);

      if (Math.Abs(det) < 1e-12) {
        throw new InvalidOperationException("Невозможно построить квадратичную регрессию: точки вырождены");
      }

      double detA0 = sumY * (sumX2 * sumX4 - sumX3 * sumX3)
                   - sumX * (sumXY * sumX4 - sumX3 * sumX2Y)
                   + sumX2 * (sumXY * sumX3 - sumX2 * sumX2Y);

      double detA1 = n * (sumXY * sumX4 - sumX3 * sumX2Y)
                   - sumY * (sumX * sumX4 - sumX3 * sumX2)
                   + sumX2 * (sumX * sumX2Y - sumXY * sumX2);

      double detA2 = n * (sumX2 * sumX2Y - sumXY * sumX3)
                   - sumX * (sumX * sumX2Y - sumXY * sumX2)
                   + sumY * (sumX * sumX3 - sumX2 * sumX2);

      double a0 = detA0 / det;
      double a1 = detA1 / det;
      double a2 = detA2 / det;

      double r2 = CalculateR2(data, x => a0 + a1 * x + a2 * x * x, sumY, sumY2, n);

      return new RegressionResult {
        Type = RegressionType.Quadratic,
        Coefficients = new[] { a0, a1, a2 },
        R2 = r2
      };
    }

    // Коэффициент детерминации R^2 = 1 - (SS_res / SS_tot)
    private double CalculateR2(List<PointData> data, Func<double, double> predict, double sumY, double sumY2, int n) {
      double meanY = sumY / n;
      double ssTot = sumY2 - n * meanY * meanY; // Сумма квадратов отклонений от среднего

      if (Math.Abs(ssTot) < 1e-12) return 1.0; // Если все Y одинаковы

      double ssRes = 0; // Остаточная сумма квадратов
      foreach (var p in data) {
        double error = p.Y - predict(p.X);
        ssRes += error * error;
      }

      return 1.0 - (ssRes / ssTot);
    }
  }
}