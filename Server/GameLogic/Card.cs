namespace Server.GameLogic
{
	public class Card
	{
		public string Rank { get; set; } // Ранг карты (например, "A", "2", "K", "9")
		public string Suit { get; set; } // Масть карты (например, "Hearts", "Diamonds", "Spades", "Clubs")

		public Card(string rank, string suit)
		{
			Rank = rank;
			Suit = suit;
		}

		public static int CalculateTotalScore(List<Card> cards)
		{
			int totalScore = 0;
			int aceCount = 0;

			foreach (Card card in cards)
			{
				if (card.Rank == "A")
				{
					aceCount++;
				}
				else if (card.Rank == "K" || card.Rank == "Q" || card.Rank == "J")
				{
					totalScore += 10; // Значение валета, дамы и короля равно 10
				}
				else
				{
					int rankValue;
					if (int.TryParse(card.Rank, out rankValue))
					{
						totalScore += rankValue; // Значение карты равно ее номиналу
					}
				}
			}

			// Учитываем тузы, если они есть
			for (int i = 0; i < aceCount; i++)
			{
				if (totalScore + 11 <= 21)
				{
					totalScore += 11; // Если добавление 11 не приводит к перебору (больше 21), то туз считается 11
				}
				else
				{
					totalScore += 1; // Иначе туз считается 1
				}
			}

			if (cards.Count == 2 && aceCount == 2)
			{
				totalScore = 21; // Если есть два туза, общая сумма очков равна 21 - Блэк-джек
			}

			return totalScore;
		}
	}
}
