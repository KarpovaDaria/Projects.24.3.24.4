using FifteenGame.Business.Models;
using FifteenGame.Business.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FifteenGame.Wpf.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private GameService _service = new GameService();

        private GameModel _model = new GameModel();

        public ObservableCollection<CellViewModel> Cells { get; } = new ObservableCollection<CellViewModel>();

        public const int MoveLimit = 250;
        public int MoveCount { get; private set; }
        public bool Won => _service.IsGameOver(_model);
        public bool Finished => Won || MoveCount >= MoveLimit;
        public string Status => (Won ? "Победа!" : Finished ? "Поражение: лимит ходов исчерпан." : "Соберите числа от 1 до 15.")
            + $"  Ходы: {MoveCount}/{MoveLimit}";

        public MainWindowViewModel()
        {
            Initialize();
        }

        public void Initialize()
        {
            do { _service.Shuffle(_model); } while (Won);
            MoveCount = 0;
            OnPropertyChanged(nameof(Status));
            LoadViewModel(_model);
        }

        public void MakeMove(MoveDirection direction, Action gameFinishedAction)
        {
            if (Finished || !_service.MakeMove(_model, direction)) return;
            MoveCount++;
            OnPropertyChanged(nameof(Status));
            LoadViewModel(_model);
            if (Finished)
            {
                gameFinishedAction?.Invoke();
            }
        }

        private void LoadViewModel(GameModel model)
        {
            Cells.Clear();
            for (int row = 0; row < GameModel.RowCount; row++)
            {
                for (int column = 0; column < GameModel.ColumnCount; column++)
                {
                    if (model[row, column] == GameModel.FreeCellValue)
                    {
                        continue;
                    }

                    var direction = MoveDirection.None;

                    if (row == model.FreeCellRow)
                    {
                        if (column == model.FreeCellColumn - 1)
                        {
                            direction = MoveDirection.Right;
                        }
                        else if (column == model.FreeCellColumn + 1)
                        {
                            direction = MoveDirection.Left;
                        }
                    }
                    else if (column == model.FreeCellColumn)
                    {
                        if (row == model.FreeCellRow - 1)
                        {
                            direction = MoveDirection.Down;
                        }
                        else if (row == model.FreeCellRow + 1)
                        {
                            direction = MoveDirection.Up;
                        }
                    }

                    Cells.Add(new CellViewModel
                    {
                        Row = row,
                        Column = column,
                        Value = model[row, column],
                        Direction = direction,
                    });
                }
            }
        }
    }
}
