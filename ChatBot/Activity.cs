using System;
using System.Collections.Generic;
using System.Text;

namespace ChatBot
{
    internal class Activity
    {
        private readonly string[,] activityDialogue = new string[9, 3];
        private string activityResponse;
        public Activity()
        {
            activityDialogue[0, 0] = "User asked about phishing";
            activityDialogue[0, 1] = "Phishing enlightenment";
            activityDialogue[0, 2] = "Message and Tip on Phishing";

            activityDialogue[1, 0] = "User asked about scam";
            activityDialogue[1, 1] = "Scam enlightenment";
            activityDialogue[1, 2] = "Message and Tip on Scam";

            activityDialogue[2, 0] = "User asked about privacy";
            activityDialogue[2, 1] = "Privacy enlightenment";
            activityDialogue[2, 2] = "Message and Tip on Privacy";

            activityDialogue[3, 0] = "User asked about password security";
            activityDialogue[3, 1] = "Password Security enlightenment";
            activityDialogue[3, 2] = "Message and Tip on Password Security";

            activityDialogue[4, 0] = "User asked about social engineering";
            activityDialogue[4, 1] = "Social Engineering enlightenment";
            activityDialogue[4, 2] = "Message and Tip on Social Engineering";

            activityDialogue[5, 0] = "User asked about cyber Security";
            activityDialogue[5, 1] = "Cyber Security enlightenment";
            activityDialogue[5, 2] = "Message and Tips on Cyber Security";

            activityDialogue[6, 0] = "User expresses emotion";
            activityDialogue[6, 1] = "Emotion handling";
            activityDialogue[6, 2] = "Chit chat";

            activityDialogue[7, 0] = "User Tasks";
            activityDialogue[7, 1] = "Task reminders and updating";
            activityDialogue[7, 2] = "Tasks";

            activityDialogue[8, 0] = "Quizzing user";
            activityDialogue[8, 1] = "User quizzes and answers";
            activityDialogue[8, 2] = "Quiz Start";

        }

        public int arrayShuffler(string[,] arr)
        {
            Random random = new Random();
            int column = random.Next(0, arr.GetLength(1));

            return column;
        }
        public bool doesContain(string msg, string word)
        {
            return msg.Contains(word, StringComparison.OrdinalIgnoreCase);
        }
        public bool notContain(string msg, string word)
        {
            return !msg.Contains(word, StringComparison.OrdinalIgnoreCase);
        }
        public string getActivityDialogue(string txt)
        {
            if (doesContain(txt, "phishing") && notContain(txt, "scam") && notContain(txt, "privacy") && notContain(txt, "password") && notContain(txt, "social") && notContain(txt, "cyber"))
            {
                /*
                 int columnNumber = arrayShuffler(activityDialogue);
                 activityResponse = activityDialogue[0, columnNumber];
                 return activityResponse;
                 */
                return activityDialogue[0, arrayShuffler(activityDialogue)];
            }
            else if (doesContain(txt, "scam") && notContain(txt, "phishing") && notContain(txt, "privacy") && notContain(txt, "password") && notContain(txt, "social") && notContain(txt, "cyber"))
            {
                return activityDialogue[1, arrayShuffler(activityDialogue)];
            }
            else if (doesContain(txt, "privacy") && notContain(txt, "phishing") && notContain(txt, "scam") && notContain(txt, "password") && notContain(txt, "social") && notContain(txt, "cyber"))
            {
                return activityDialogue[2, arrayShuffler(activityDialogue)];
            }
            else if (doesContain(txt, "password") && notContain(txt, "phishing") && notContain(txt, "scam") && notContain(txt, "privacy") && notContain(txt, "social") && notContain(txt, "cyber"))
            {
                return activityDialogue[3, arrayShuffler(activityDialogue)];
            }
            else if (doesContain(txt, "social") && notContain(txt, "phishing") && notContain(txt, "scam") && notContain(txt, "privacy") && notContain(txt, "password") && notContain(txt, "cyber"))
            {
                return activityDialogue[4, arrayShuffler(activityDialogue)];
            }
            else if (doesContain(txt, "cyber") && notContain(txt, "phishing") && notContain(txt, "scam") && notContain(txt, "privacy") && notContain(txt, "password") && notContain(txt, "social"))
            {
                return activityDialogue[5, arrayShuffler(activityDialogue)];

            }
            else if (doesContain(txt, "sad") || doesContain(txt, "happy") || doesContain(txt, "angry") || doesContain(txt, "depressed") || doesContain(txt, "anxious") || doesContain(txt, "stressed"))
            {
                return activityDialogue[6, arrayShuffler(activityDialogue)];
            }
            else if (doesContain(txt, "task") || doesContain(txt, "task") || doesContain(txt, "remind") || doesContain(txt, "job"))
            {
                return activityDialogue[7, arrayShuffler(activityDialogue)];
            }
            else if (doesContain(txt, "quiz") || doesContain(txt, "quizzes"))
            {
                return activityDialogue[8, arrayShuffler(activityDialogue)];
            }
            else if (txt.Equals(null))
            {
                return "Invalid type";
            }
            else
            {
                return "Idle chatting";
            }
            
    }
}
}
