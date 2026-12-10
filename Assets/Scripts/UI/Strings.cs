namespace Jackstone
{
    public enum Language
    {
        Filipino = 0,
        English = 1
    }

    public static class Strings
    {
        public static string Get(string key, Language language)
        {
            if (language == Language.English)
            {
                switch (key)
                {
                    case "title": return "JACKSTONE";
                    case "subtitle": return "A Filipino street game";
                    case "play": return "PLAY";
                    case "best": return "Best:";
                    case "score": return "Score:";
                    case "grab": return "Stones";
                    case "stage": return "Stage";
                    case "hintReady": return "Swipe up or tap to toss";
                    case "hintGrab": return "Quick! Tap the stones";
                    case "hintHold": return "Good! Catch it!";
                    case "hintShort": return "Not enough stones!";
                    case "clear": return "CLEAN!";
                    case "fail": return "MISSED";
                    case "wrongCount": return "You grabbed the wrong number";
                    case "timeout": return "The ball got away";
                    case "complete": return "ALL STAGES CLEARED!";
                    case "next": return "NEXT";
                    case "retry": return "RETRY";
                    case "playAgain": return "PLAY AGAIN";
                    case "lang": return "FILIPINO";
                    default: return key;
                }
            }

            switch (key)
            {
                case "title": return "JACKSTONE";
                case "subtitle": return "Larong kalsada ng Pilipinas";
                case "play": return "LARO";
                case "best": return "Pinakamataas:";
                case "score": return "Puntos:";
                case "grab": return "Bato";
                case "stage": return "Antas";
                case "hintReady": return "I-swipe pataas o i-tap para ihulog";
                case "hintGrab": return "Bilis! Tapikin ang mga bato";
                case "hintHold": return "Ayos! Hawakan ang bola";
                case "hintShort": return "Kulang pa ang bato!";
                case "clear": return "LINIS!";
                case "fail": return "BAGSAK";
                case "wrongCount": return "Kulang ang nakuha mo";
                case "timeout": return "Nawala ang bola";
                case "complete": return "TAPOS ANG LAHAT!";
                case "next": return "SUSUNOD";
                case "retry": return "ULITIN";
                case "playAgain": return "ULITIN";
                case "lang": return "ENGLISH";
                default: return key;
            }
        }
    }
}
