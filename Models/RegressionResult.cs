namespace LeastSquaresApp.Models {
  public enum RegressionType { Linear, Quadratic }
  
  // Результат подбора
  public class RegressionResult {
    public RegressionType Type { get; set; }
    public double R2 { get; set; } // Коэффициент детерминации победившей модели
    
    // Коэффициенты: для линейной y = a + bx, для квадратичной y = a0 + a1*x + a2*x^2
    public double[] Coefficients { get; set; }
    
    // Данные о второй (проигравшей) модели для сравнения
    public double AlternativeR2 { get; set; }
    public RegressionType AlternativeType { get; set; }
    
    // Функция для вычисления предсказанного Y по заданному X
    public double Predict(double x) {
      if (Type == RegressionType.Linear) {
        return Coefficients[0] + Coefficients[1] * x;
      } else {
        return Coefficients[0] + Coefficients[1] * x + Coefficients[2] * x * x;
      }
    }
  }
}