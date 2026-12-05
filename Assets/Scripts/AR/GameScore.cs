namespace ARQuest
{
    public static class GameScore
    {
        public static int Points { get; private set; }

        public static void AddPoint()
        {
            Points++;
        }
    }
}