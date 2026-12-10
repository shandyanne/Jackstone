namespace Jackstone
{
    public static class Strings
    {
        public static string Get(string key)
        {
            switch (key)
            {
                case "title": return "JACKS";
                case "subtitle": return "The classic game of jacks";
                case "play": return "PLAY";
                case "best": return "Best:";
                case "score": return "Score:";
                case "grab": return "Jacks";
                case "hintReady": return "Swipe up or tap to toss the ball";
                case "hintGrab": return "Pick up the jacks - drag across them";
                case "hintCatch": return "Now tap anywhere to catch the ball";
                case "clear": return "CLEAN!";
                case "fail": return "MISSED";
                case "bounced": return "The ball hit the ground";
                case "timeout": return "The ball got away";
                case "complete": return "ALL TEN ROUNDS CLEARED!";
                case "next": return "NEXT";
                case "retry": return "RETRY";
                case "playAgain": return "PLAY AGAIN";
                default: return key;
            }
        }
    }
}
