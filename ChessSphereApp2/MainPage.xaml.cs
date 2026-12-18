using System.Collections.ObjectModel;

namespace ChessSphereApp2;

public partial class MainPage : ContentPage
{
    public ObservableCollection<ChessPosition> Positions { get; set; }

    public MainPage()
    {
        InitializeComponent();

        Positions = new ObservableCollection<ChessPosition>
        {
            new ChessPosition { Name = "Мат в 1 ход", Category = "Для новичков", FenString = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1" },
            new ChessPosition { Name = "Вилка конем", Category = "Тактика", FenString = "8/8/8/8/8/8/8/8 w - - 0 1" },
            new ChessPosition { Name = "Дебют: Итальянская партия", Category = "Стратегия", FenString = "r1bqkbnr/pppp1ppp/2n5/4p3/2B1P3/5N2/PPPP1PPP/RNBQK2R b KQkq - 0 1" }
        };

        PositionsList.ItemsSource = Positions;
    }

    private async void OnPositionClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var position = (ChessPosition)button.CommandParameter;

        var boardPage = new BoardPage();
        boardPage.SetPosition(position.Name);
        await Navigation.PushAsync(boardPage);
    }

    private async void OnFenButtonClicked(object sender, EventArgs e)
    {
        string fen = await DisplayPromptAsync("Ввод FEN", "Введите FEN-строку:", "OK", "Отмена", "rnbqkbnr/...");

        if (!string.IsNullOrEmpty(fen))
        {
            var boardPage = new BoardPage();
            boardPage.SetPosition("Пользовательская позиция (FEN)");
            await Navigation.PushAsync(boardPage);
        }
    }
}