using LeastSquaresApp.Models;

namespace LeastSquaresApp.Views {
  public interface IMainView {
    string PredictionXText { get; }
    
    IEnumerable<(string xText, string yText)> GetRawPoints();
    
    void ShowResults(RegressionResult result, PointData predictedPoint);
    void ShowError(string message);
    void ShowInfo(string message);
    
    void AddPointToGrid(string x, string y);
    void ClearGrid();

    event EventHandler CalculateRequested;
    event EventHandler GenerateDataRequested;
    event EventHandler ClearRequested;
  }
}