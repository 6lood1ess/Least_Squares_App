using LeastSquaresApp.Infrastructure;
using LeastSquaresApp.Models;
using LeastSquaresApp.Services;
using LeastSquaresApp.Validators;
using LeastSquaresApp.Views;

namespace LeastSquaresApp.Presenters {
  public class MainPresenter {
    private readonly IMainView _view;
    private readonly IRegressionSolver _solver;
    private readonly MainValidator _validator;

    public MainPresenter(IMainView view, IRegressionSolver solver) {
      _view = view;
      _solver = solver;
      _validator = new MainValidator();

      _view.CalculateRequested += OnCalculateRequested;
      _view.ClearRequested += (s, e) => _view.ClearGrid();
    }

    private void OnCalculateRequested(object sender, EventArgs e) {
      var rawPoints = _view.GetRawPoints().ToList();
      var validation = _validator.ValidatePoints(rawPoints);

      if (!validation.IsValid) {
        _view.ShowError(validation.ErrorMessage);
        return;
      }

      // Проверяем корректность ввода X для предсказания
      if (!NumberParser.TryParse(_view.PredictionXText, out double predictedX)) {
        _view.ShowError("Введите корректное значение X для предсказания");
        return;
      }

      try {
        var points = rawPoints.Select(p => {
          NumberParser.TryParse(p.xText, out double x);
          NumberParser.TryParse(p.yText, out double y);
          return new PointData(x, y);
        }).ToList();

        var result = _solver.Solve(points);

        var predictedY = result.Predict(predictedX);
        var predictedPoint = new PointData(predictedX, predictedY);

        _view.ShowResults(result, predictedPoint);

      } catch (Exception ex) {
        _view.ShowError(ex.Message);
      }
    }
  }
}