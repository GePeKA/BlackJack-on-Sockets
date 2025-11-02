using Client;
using ClientGUI.ViewModels;
using System.Windows;

namespace ClientGUI
{
	public partial class MainWindow : Window
	{
		private PlayerClient _client;

		public MainWindow()
		{
			InitializeComponent();
			_client = new PlayerClient();
		}

		private async void ConnectToGame(object sender, RoutedEventArgs e)
		{
			var name = textBox.Text;
			if (string.IsNullOrEmpty(name)) 
			{
				MessageBox.Show("Введите корректное имя");
				return;
			}

			var isJoined = await _client.JoinGame(name);

			if (isJoined) 
			{
				MessageBox.Show("Удачное подключение");

				var gameWindow = new GameWindow(_client);
				gameWindow.Show();
				Close();
			}
			else
			{
				MessageBox.Show("Не удалось подключиться к серверу");
			}
		}
	}
}