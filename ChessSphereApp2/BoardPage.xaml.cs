namespace ChessSphereApp2;

public partial class BoardPage : ContentPage
{
    public BoardPage()
    {
        InitializeComponent();
        DrawBoard();
    }

    private void DrawBoard()
    {
        Color lightSquare = Color.FromArgb("#D8B4FE");
        Color darkSquare = Color.FromArgb("#7E22CE");

        for (int row = 0; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                var square = new BoxView();
                square.Color = (row + col) % 2 == 0 ? lightSquare : darkSquare;
                ChessBoardGrid.Add(square, col, row);
            }
        }
    }

    public void SetPosition(string title)
    {
        PositionTitle.Text = title;
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}