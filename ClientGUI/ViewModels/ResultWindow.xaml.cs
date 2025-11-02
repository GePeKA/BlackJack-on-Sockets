using System.Windows;
using System.Windows.Media;

namespace ClientGUI.ViewModels
{
	/// <summary>
	/// Логика взаимодействия для ResultWindow.xaml
	/// </summary>
	public partial class ResultWindow : Window
	{
		public int Result { get ; set; }

		public ResultWindow(int result)
		{
			InitializeComponent();
			Result = result;
			if (Result < 0)
			{
				Background = Brushes.Red;
				ResultText.Text = $"Вы потеряли: {-result}";
			}
			else
			{
				Background = Brushes.Green;
				ResultText.Text = $"Вы заработали: {result}";
			}
		}
	}
}
