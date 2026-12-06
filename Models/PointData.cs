namespace LeastSquaresApp.Models {
  // Точка на графике
  public class PointData {
    public double X { get; set; }
    public double Y { get; set; }
    
    public PointData(double x, double y) {
      X = x;
      Y = y;
    }
  }
}