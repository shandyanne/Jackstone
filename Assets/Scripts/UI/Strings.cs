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
                case "hintFlick": return "Flick the ball into the pile";
                case "hintGrab": return "Pick up the jacks - drag across them";
                case "hintCatch": return "Now tap anywhere to catch the ball";
                case "clear": return "CLEAN!";
                case "fail": return "MISSED";
                case "bounced": return "The ball bounced twice";
                case "timeout": return "The ball got away";
                case "complete": return "ALL TEN ROUNDS CLEARED!";
                case "next": return "NEXT";
                case "retry": return "RETRY";
                case "playAgain": return "PLAY AGAIN";
                case "profile": return "PROFILE";
                case "nameLabel": return "Your name";
                case "save": return "SAVE";
                case "reset": return "RESET";
                case "pressAgain": return "PRESS AGAIN";
                case "back": return "BACK";
                case "bestRuns": return "BEST RUNS";
                case "noRuns": return "No finished runs yet";
                case "runs": return "Runs:";
                case "clears": return "Clears:";
                case "misses": return "Misses:";
                case "lastPlayed": return "Last:";
                case "neverPlayed": return "Not played yet";
                case "profileHint": return "Your profile stays on this phone. Nothing is uploaded.";
                case "profileTip": return "Type a name, then SAVE.";
                case "resetConfirm": return "Press again to erase your name, record and best runs.";
                case "resetExpired": return "Reset cancelled - nothing was erased.";
                case "savedAs": return "Saved as";
                case "saveFailed": return "Could not save - ";
                case "resetDone": return "Profile erased.";
                case "ratingWeak": return "Mahina";
                case "ratingGood": return "Ayos";
                case "ratingGreat": return "Mahusay!";
                case "touch": return "Touch fault - two jacks were touching";
                default: return key;
            }
        }
    }
}
