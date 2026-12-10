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
                case "howTo": return "HOW TO PLAY";
                case "credits": return "CREDITS";
                case "exit": return "EXIT";
                case "pause": return "PAUSE";
                case "paused": return "PAUSED";
                case "resume": return "RESUME";
                case "restartRun": return "RESTART RUN";
                case "quitToTitle": return "QUIT TO TITLE";
                case "pauseBody": return "The ball is frozen where it stopped and the clock is held. RESUME carries on from here, RESTART RUN records the run you are leaving and scatters the jacks again.";
                case "howToBody":
                    return "1. FLICK THE BALL INTO THE PILE\n" +
                           "The ten jacks land where the ball hits them. One flick decides the ground for the whole run.\n\n" +
                           "2. TOSS\n" +
                           "Swipe up, or tap, to throw the ball in the air.\n\n" +
                           "3. PICK UP\n" +
                           "While the ball is up, drag across the jacks. ONES asks for one, TWOS for two, and TENS for all ten.\n\n" +
                           "4. CATCH\n" +
                           "Tap anywhere to catch the ball after one bounce. A second bounce ends the round.\n\n" +
                           "5. CAREFUL\n" +
                           "Two jacks touching each other is a touch fault. Take a different one.\n\n" +
                           "6. WHEN A ROUND FAILS\n" +
                           "A wrong count, a dropped ball or a touch fault ends the round. RETRY keeps the same ground.\n\n" +
                           "7. TO WIN\n" +
                           "Clear all ten rounds, ONES to TENS, in one run.";
                case "creditsBody":
                    return "JACKS - a Jackstone game\n\n" +
                           "DESIGN, CODE AND ART\n" +
                           "Shandy Anne Mauricio\n\n" +
                           "COURSE\n" +
                           "MOBILE DEV 002 - Advanced Mobile Application Development\n" +
                           "Module 5, Activity 3 - release candidate\n\n" +
                           "THEME\n" +
                           "Philippine Games and Sports\n\n" +
                           "ENGINE\n" +
                           "Unity 6000.6.0f1, Universal Render Pipeline 17.6.0\n" +
                           "Input System 1.20.0, uGUI 2.6.0\n\n" +
                           "SOUND\n" +
                           "Synthesised in the project at runtime - no third-party audio.\n\n" +
                           "ART\n" +
                           "All meshes and colours are generated in the project. No external art, fonts or textures.";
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
