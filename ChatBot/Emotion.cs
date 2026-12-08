using System;
using System.Collections.Generic;
using System.Text;

namespace ChatBot
{
    
    internal class Emotion
    {
        public delegate string emotionDelegate(string input);
        public static String professionalResponse(string input)
        {
            if (input.Contains("worried", StringComparison.OrdinalIgnoreCase))
            {
                return "You are worried? I am sorry for that.";
            }
            else if(input.Contains("sad", StringComparison.OrdinalIgnoreCase)){
                return "Don't be sad... I hope you feel better soon.";
            }
            else if (input.Contains("happy", StringComparison.OrdinalIgnoreCase))
            {
                return "I am glad that you feel happy. Share the news with more people.";
            }
            else
            {
                return "I dont understand such complex emotions.";
            }
        }

        public static String friendlylResponse(string input)
        {
            if (input.Contains("worried", StringComparison.OrdinalIgnoreCase))
            {
                return "Take a chill pill bro.. relax.";
            }
            else if (input.Contains("sad", StringComparison.OrdinalIgnoreCase))
            {
                return "get ur money up, then u can be sad.";
            }
            else if (input.Contains("happy", StringComparison.OrdinalIgnoreCase))
            {
                return "If you're happy, then that makes me happy as well bro!";
            }
            else
            {
                return "I love u too bro lol.";
            }
        }
        public static string handleEmotion(string input)
        {
            emotionDelegate response;
            if(input.Contains("bro") || input.Contains("dude") || input.Contains("chill") || input.Contains(" u "))
            {
                response = Emotion.friendlylResponse;
            }else response = Emotion.professionalResponse;

            return response(input);
        }
    }
}
