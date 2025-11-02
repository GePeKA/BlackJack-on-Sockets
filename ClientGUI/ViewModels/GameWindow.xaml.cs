using Client;
using Server.GameLogic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ClientGUI.ViewModels
{
	/// <summary>
	/// Логика взаимодействия для GameWindow.xaml
	/// </summary>
	public partial class GameWindow : Window
	{
		public PlayerClient Client { get; set; }

		public GameWindow(PlayerClient client)
		{
			InitializeComponent();
			Client = client;
			Client.MessageReceived += message => MessageBox.Show(message);
			Client.GameOver += gameInfo => UpdateTable(gameInfo);
			Client.OnTurn += gameInfo => HandleGameInfo(gameInfo);
			Closing += Window_Closing;
		}

		private async void MakeBet(object sender, RoutedEventArgs e)
		{
			var betText = BetAmount.Text;
			if (int.TryParse(betText, out var betAmount))
			{
				var balanceAmount = int.Parse(BalanceField.Text);
				if (betAmount > balanceAmount || betAmount <= 0)
				{
					MessageBox.Show("Недостаточно денег на балансе");
					return;
				}
				await Client.ReportMakeBet(betAmount);
				BetButton.IsEnabled = false;
				TakeButton.IsEnabled = true;
				StandButton.IsEnabled = true;
				BalanceField.Text = (balanceAmount - betAmount).ToString();
			}
			
		}

		private async void TakeCard(object sender, RoutedEventArgs e)
		{
			await Client.ReportTakeCard();
		}

		private async void KeepCards(object sender, RoutedEventArgs e)
		{
			await Client.ReportKeepingCards();
		}

		private void UpdateTable(GameInfo gameInfo)
		{
			Application.Current.Dispatcher.Invoke(async () =>
			{
				BalanceField.Text = Client.Player.Balance.ToString();
				TakeButton.IsEnabled = false;
				StandButton.IsEnabled = false;
				BetButton.IsEnabled = true;
				AddCards(gameInfo);

				await Task.Delay(3000);

				if (Client.Player.Balance == 0)
				{
					var resWindow = new ResultWindow(0 - 100);
					resWindow.Show();
					Close();
				}
			});
		}

		private void HandleGameInfo(GameInfo gameInfo)
		{
			Application.Current.Dispatcher.Invoke(() =>
			{
				AddCards(gameInfo);
				if (!gameInfo.CanMove)
				{
					TakeButton.IsEnabled = false;
					StandButton.IsEnabled = false;
				}
			});
		}

		private void AddCards(GameInfo gameInfo)
		{
			RemoveCards();

			var dealerCardsImageUris = gameInfo.DealerCards.Select(card => $"../Images/Cards/{card.Rank}{card.Suit}.bmp").ToList();

			for (int i = 0; i < 6; i++)
			{
				if (i < dealerCardsImageUris.Count)
				{
					string imagePath = dealerCardsImageUris[i];
					Image image = FindName("dcard" + (i + 1)) as Image;
					if (image != null)
					{
						image.Source = new BitmapImage(new Uri(imagePath, UriKind.Relative));
					}
				}
			}


			var playerCardsImageUris = gameInfo.PlayerCards.Select(card => $"../Images/Cards/{card.Rank}{card.Suit}.bmp").ToList();
			for (int i = 0; i < 6; i++)
			{
				if (i < playerCardsImageUris.Count)
				{
					string imagePath = playerCardsImageUris[i];
					Image image = FindName("pcard" + (i + 1)) as Image;
					if (image != null)
					{
						image.Source = new BitmapImage(new Uri(imagePath, UriKind.Relative));
					}
				}
			}

			PlayerScore.Text = gameInfo.PlayerScore.ToString();
			DealerScore.Text = gameInfo.DealerScore.ToString();
		}

		private void RemoveCards() 
		{
			for (int i = 0; i < 6; i++)
			{
				Image pImage = FindName("pcard" + (i + 1)) as Image;
				Image dImage = FindName("dcard" + (i + 1)) as Image;

				pImage.Source = null;
				dImage.Source = null;
			}
		}

		private async void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
		{
			await Client.Exit();
			await Task.Delay(600);
		}

		private void ExitGame(object sender, RoutedEventArgs e)
		{
			var resultWindow = new ResultWindow(Client.Player.Balance - 100);
			resultWindow.Show();
			Close();
		}
	}
}
