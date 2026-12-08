using System;
using System.Collections.Generic;
using System.Text;

namespace ChatBot
{
    internal class Greeting
    {
        
        public string getGreeting()
        {
            return "Whoah! Didn't see you there. What may I address you by? Like your name or alias.";
        }

        public string getNameGreeting()
        {
            return $"Good day, {messageInterface.userName}, pleasure to meet you.";
        }

        public String invalidUserName(string txt)
        {
            return $"Sorry, {txt}, but I find it hard to believe that that is a valid alias or name.";
        }

        public string nameQuery(string txt)
        {
            return $"Are you sure your name is {txt}?";
        }

        public string nameChange()
        {
            return "Name change Granted. You may change your name.";
        }

        public String yesOrNo()
        {
            return "Pls answer with a yes or a no.";
        }
    }
}
