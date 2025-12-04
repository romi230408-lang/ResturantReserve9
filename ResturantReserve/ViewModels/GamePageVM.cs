using CommunityToolkit.Maui.Alerts;
using ResturantReserve.Models;
using ResturantReserve.ModelsLogic;
using System.Windows.Input;

namespace ResturantReserve.ViewModels
{
    public partial class GamePageVM : ObservableObject
    {
        private readonly Game game;
        public string MyName => game.MyName;
        public string OpponentName => game.OpponentName;
        public int TopRowCardCount { get; set; }      
        public int MiddleRowCardCount { get; set; }  
        public int BottomRowCardCount { get; set; }
        public bool TopRowCardsAreClickable { get; set; }
        public bool DeckCardIsClickable { get; set; }
        public bool BottomRowCardsAreClickable { get; set; }
        public GamePageVM(Game game)
        {
            game.OnGameChanged += OnGameChanged;
            this.game = game;
            if (!game.IsHostUser)
                game.UpdateGuestUser(OnComplete);
        }

        private void OnGameChanged(object? sender, EventArgs e)
        {
            OnPropertyChanged(nameof(OpponentName));
        }

        private void OnComplete(Task task)
        {
            if (!task.IsCompletedSuccessfully)
                Toast.Make(Strings.JoinGameErr, CommunityToolkit.Maui.Core.ToastDuration.Long, 14);

        }

        public void AddSnapshotListener()
        {
            game.AddSnapshotListener();
        }

        public void RemoveSnapshotListener()
        {
            game.RemoveSnapshotListener();
        }
    }
}
