namespace Server.GameLogic
{
	public class Player
	{
		public string Name { get; set; }
		public Guid Id { get; set; }
		public int Balance { get; set; } = 100;
	}
}
