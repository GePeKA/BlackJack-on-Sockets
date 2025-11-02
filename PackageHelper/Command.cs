namespace PackageHelper
{
	public static class Command
	{
		public static readonly byte[] Join = { 0x4A, 0x4F, 0x49, 0x4E };           //[JOIN] -- присоединиться к игре
		public static readonly byte[] Bye = { 0x42, 0x59, 0x45, 0x20 };            //[BYE ] -- клиент сам покидает игру
		public static readonly byte[] TakeCard = { 0x54, 0x41, 0x4B, 0x45 };	   //[TAKE] -- взять карту
		public static readonly byte[] KeepCards = { 0x4B, 0x45, 0x45, 0x50 };      //[KEEP] -- оставить карты
		public static readonly byte[] MakeBet = { 0x42, 0x45, 0x54, 0x20 };        //[BET ] -- для ставки
		public static readonly byte[] Score = { 0x53, 0x43, 0x4F, 0x52 };          //[SCOR] -- вроде не нужно
		public static readonly byte[] SendMessage = { 0x4D, 0x53, 0x47, 0x20 };    //[MSG ] -- отправить какую-то информацию
		public static readonly byte[] Post = { 0x50, 0x4F, 0x53, 0x54 };           //[POST] -- для отправки GameInfo

		public static bool IsExistedCommand(byte[] command)
		{
			if (command.Length != 4) return false;
			return command.SequenceEqual(Join)
				|| command.SequenceEqual(Bye)
				|| command.SequenceEqual(TakeCard)
				|| command.SequenceEqual(KeepCards)
				|| command.SequenceEqual(MakeBet)
				|| command.SequenceEqual(Score)
				|| command.SequenceEqual(SendMessage)
				|| command.SequenceEqual(Post);
		}
	}
}
