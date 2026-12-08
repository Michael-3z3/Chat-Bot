using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;

namespace ChatBot
{
    internal class Quiz
    {
        public static int questionCount;
        public List<questionModel> snippet = new List<questionModel>();

        // Increase sizes to safely include indices up to 25 (0..25)
        public readonly string[,] quizMultipleChoice = new string[4, 26];
        public readonly string[,] quizTrueFalse = new string[3, 26];

        public readonly char[] quizAnswers = new char[26];

        public readonly string[,] quizResponse = new string[2, 26];

        public Quiz()
        {
            quizMultipleChoice[0, 0] = $"-What is the main goal of a phishing email {messageInterface.userName}?";
            quizMultipleChoice[1, 0] = "a) To entertain the reader";
            quizMultipleChoice[2, 0] = "b) To trick users into revealing sensitive information";
            quizMultipleChoice[3, 0] = "c) To advertise legitimate products";

            quizAnswers[0] = 'b';

            quizResponse[0, 0] = $"Correct {messageInterface.userName}! The main goal of a phishing email is to trick users into revealing sensitive information.";
            quizResponse[1, 0] = $"Incorrect {messageInterface.userName}. The correct answer is b) To trick users into revealing sensitive information.";
            //---------------------Question 1---------------------(Phishing)
            quizMultipleChoice[0, 1] = $"-Which of these is a common sign of phishing {messageInterface.userName}?";
            quizMultipleChoice[1, 1] = "a)Personalized greetings with your full name";
            quizMultipleChoice[2, 1] = "b) Poor grammar and suspicious links";
            quizMultipleChoice[3, 1] = "c) Official company logos only";

            quizAnswers[1] = 'b';

            quizResponse[0, 1] = "Sloppy writing and odd URLs are classic red flags.";
            quizResponse[1, 1] = $"Not Quite {messageInterface.userName}. The correct answer is b) Poor grammar and suspicious links.";
            //---------------------Question 2---------------------
            quizMultipleChoice[0, 2] = $"-What should you do if you receive a suspicious email {messageInterface.userName}?";
            quizMultipleChoice[1, 2] = "a) Click on any links to verify the sender";
            quizMultipleChoice[2, 2] = "b) Report it to your IT department";
            quizMultipleChoice[3, 2] = "c) Reply to the email to ask for clarification";

            quizAnswers[2] = 'b';

            quizResponse[0, 2] = "Reporting suspicious emails to your IT department is the best course of action.";
            quizResponse[1, 2] = $"Incorrect {messageInterface.userName}. The correct answer is b) Report it to your IT department.";
            //---------------------Question 3---------------------
            quizMultipleChoice[0, 3] = "-Which of these is a good practice for email security?";
            quizMultipleChoice[1, 3] = "a) Share your password with colleagues";
            quizMultipleChoice[2, 3] = "b) Use strong, unique passwords for each account";
            quizMultipleChoice[3, 3] = "c) Click on links in emails from unknown senders";

            quizAnswers[3] = 'b';

            quizResponse[0, 3] = "Using strong, unique passwords for each account is a fundamental aspect of email security.";
            quizResponse[1, 3] = "Incorrect. The correct answer is b) Use strong, unique passwords for each account.";
            //---------------------Question 4---------------------
            quizMultipleChoice[0, 4] = "-What is a common tactic used in phishing emails?";
            quizMultipleChoice[1, 4] = "a) Sending attachments with virus-infected files";
            quizMultipleChoice[2, 4] = "b) Creating a sense of urgency or fear";
            quizMultipleChoice[3, 4] = "c) Offering unrealistic deals or prizes";

            quizAnswers[4] = 'b';

            quizResponse[0, 4] = "Creating a sense of urgency or fear is a common tactic used in phishing emails.";
            quizResponse[1, 4] = $"Incorrect {messageInterface.userName}. The correct answer is b) Creating a sense of urgency or fear.";
            //---------------------Question 5---------------------
            quizMultipleChoice[0, 5] = "-How can you verify the legitimacy of an email?";
            quizMultipleChoice[1, 5] = "a) Check the sender's email address for misspellings";
            quizMultipleChoice[2, 5] = "b) Click on links to see if they lead to legitimate websites";
            quizMultipleChoice[3, 5] = "c) Ignore any attachments from unknown senders";

            quizAnswers[5] = 'a';

            quizResponse[0, 5] = "Checking the sender's email address for misspellings is a good way to verify the legitimacy of an email.";
            quizResponse[1, 5] = $"Incorrect {messageInterface.userName}. The correct answer is a) Check the sender's email address for misspellings.";
            //---------------------Question 6---------------------(Scams)
            quizMultipleChoice[0, 6] = "-A “too good to be true” online offer is usually:";
            quizMultipleChoice[1, 6] = "a) A scam";
            quizMultipleChoice[2, 6] = "b) A legitimate deal";
            quizMultipleChoice[3, 6] = "c) A mistake";

            quizAnswers[6] = 'a';

            quizResponse[0, 6] = $" Beautiful Response {messageInterface.userName}. “Too good to be true” almost always is.";
            quizResponse[1, 6] = $"Sorry {messageInterface.userName}, That's incorrect. The correct answer is a) A scam.";
            //---------------------Question 7---------------------
            quizMultipleChoice[0, 7] = "-Lottery scams often ask victims to:";
            quizMultipleChoice[1, 7] = "a) Pay a fee to claim their winnings";
            quizMultipleChoice[2, 7] = "b) Collect prizes directly from a store";
            quizMultipleChoice[3, 7] = "c) Verify identity with a passport";

            quizAnswers[7] = 'a';

            quizResponse[0, 7] = $"Great job {messageInterface.userName}! Legitimate lotteries never ask for upfront payment.";
            quizResponse[1, 7] = $"Sorry {messageInterface.userName}, That's incorrect. The correct answer is a) Pay a fee to claim their winnings.";
            //---------------------Question 8---------------------
            quizMultipleChoice[0, 8] = "-What should you do if you receive an unexpected email claiming you've won a prize?";
            quizMultipleChoice[1, 8] = "a) Click on the link to claim your prize";
            quizMultipleChoice[2, 8] = "b) Ignore the email";
            quizMultipleChoice[3, 8] = "c) Provide your personal information";

            quizAnswers[8] = 'b';

            quizResponse[0, 8] = $"Great job {messageInterface.userName}! The best course of action is to ignore suspicious emails.";
            quizResponse[1, 8] = $"Sorry {messageInterface.userName}, That's incorrect. The correct answer is b) Ignore the email.";
            //---------------------Question 9---------------------
            quizMultipleChoice[0, 9] = "-Which of these is a common sign of a scam email?";
            quizMultipleChoice[1, 9] = "a) A professional tone and clear information";
            quizMultipleChoice[2, 9] = "b) Urgent language and threats";
            quizMultipleChoice[3, 9] = "c) Personalized greeting and signature";

            quizAnswers[9] = 'b';

            quizResponse[0, 9] = $"Great job {messageInterface.userName}! Urgent language and threats are common signs of scam emails.";
            quizResponse[1, 9] = $"Sorry {messageInterface.userName}, That's incorrect. The correct answer is b) Urgent language and threats.";
            //---------------------Question 10--------------------)
            quizMultipleChoice[0, 10] = "-What is the best way to protect yourself from email scams?";
            quizMultipleChoice[1, 10] = "a) Only open emails from known contacts";
            quizMultipleChoice[2, 10] = "b) Report suspicious emails to your IT department";
            quizMultipleChoice[3, 10] = "c) All of the above";

            quizAnswers[10] = 'c';

            quizResponse[0, 10] = $"Great job {messageInterface.userName}! The best way to protect yourself is to use a combination of these strategies.";
            quizResponse[1, 10] = $"Sorry, That's incorrect {messageInterface.userName}. The correct answer is c) All of the above.";
            //----------------------Question 11---------------------(Password Safety)
            quizMultipleChoice[0, 11] = "-Which of these is the most secure password?";
            quizMultipleChoice[1, 11] = "a) Password123";
            quizMultipleChoice[2, 11] = "b) MyPassword123!";
            quizMultipleChoice[3, 11] = "c) 9fK#mP2$xQ8@nR4";

            quizAnswers[11] = 'c';

            quizResponse[0, 11] = $"Great job! A strong password includes a mix of uppercase and lowercase letters, numbers, and special characters. Just don't forget it {messageInterface.userName} lol!";
            quizResponse[1, 11] = $"Sorry, That's incorrect {messageInterface.userName}. The correct answer is c) 9fK#mP2$xQ8@nR4.";
            //----------------------Question 12---------------------
            quizMultipleChoice[0, 12] = "-What is the best way to manage your passwords?";
            quizMultipleChoice[1, 12] = "a) Write them down in a notebook";
            quizMultipleChoice[2, 12] = "b) Use the same password for all accounts";
            quizMultipleChoice[3, 12] = "c) Use a password manager";

            quizAnswers[12] = 'c';

            quizResponse[0, 12] = $"Great job {messageInterface.userName}! Using a password manager is the best way to manage your passwords.";
            quizResponse[1, 12] = $"Sorry, That's incorrect {messageInterface.userName}. The correct answer is c) Use a password manager. A notebook has no security features.";
            //----------------------Question 13---------------------
            quizMultipleChoice[0, 13] = "-How often should you change your passwords?";
            quizMultipleChoice[1, 13] = "a) Every month";
            quizMultipleChoice[2, 13] = "b) Every six months";
            quizMultipleChoice[3, 13] = "c) Only when you suspect they've been compromised";

            quizAnswers[13] = 'c';

            quizResponse[0, 13] = $"Nicely Done! It's recommended to change your passwords only when you suspect they've been compromised.";
            quizResponse[1, 13] = $"Sorry, That's incorrect {messageInterface.userName}. The correct answer is c) Only when you suspect they've been compromised.";
            //----------------------Question 14---------------------
            quizMultipleChoice[0, 14] = "-What is two-factor authentication (2FA)?";
            quizMultipleChoice[1, 14] = "a) A type of antivirus software";
            quizMultipleChoice[2, 14] = "b) A method of verifying your identity using two different forms of identification";
            quizMultipleChoice[3, 14] = "c) A technique for encrypting emails";

            quizAnswers[14] = 'b';

            quizResponse[0, 14] = $"Great job {messageInterface.userName}! Two-factor authentication (2FA) is a method of verifying your identity using two different forms of identification.";
            quizResponse[1, 14] = $"Come on {messageInterface.userName}, It's even in the question XD! The correct answer is b) A method of verifying your identity using two different forms of identification.";
            //----------------------Question 15---------------------
            quizMultipleChoice[0, 15] = "-Which of the following is a good practice for online security?";
            quizMultipleChoice[1, 15] = "a) Click on all links in emails";
            quizMultipleChoice[2, 15] = "b) Use public Wi-Fi for sensitive transactions";
            quizMultipleChoice[3, 15] = "c) Keep your software up to date";

            quizAnswers[15] = 'c';

            quizResponse[0, 15] = $"Great job {messageInterface.userName}! Keeping your software up to date is a good practice for online security.";
            quizResponse[1, 15] = $"Bro, You didn't even try for that one LMAO. The correct answer is c) Keep your software up to date.";
            //-----------------------Question 16---------------------(Malware)
            quizMultipleChoice[0, 16] = "-What is malware?";
            quizMultipleChoice[1, 16] = "a) Legitimate software";
            quizMultipleChoice[2, 16] = "b) Software that is designed to harm or exploit any programmable device or network";
            quizMultipleChoice[3, 16] = "c) A type of antivirus software";

            quizAnswers[16] = 'b';

            quizResponse[0, 16] = $"Yes {messageInterface.userName}! Malware is software that is designed to harm or exploit any programmable device or network.";
            quizResponse[1, 16] = $"Sorry, That's incorrect {messageInterface.userName}. The correct answer is b) Software that is designed to harm or exploit any programmable device or network.";
            //-----------------------Question 17---------------------
            quizMultipleChoice[0, 17] = "-Which of the following is a common type of malware?";
            quizMultipleChoice[1, 17] = "a) Viruses";
            quizMultipleChoice[2, 17] = "b) Trojans";
            quizMultipleChoice[3, 17] = "c) Both a) and b)";

            quizAnswers[17] = 'c';

            quizResponse[0, 17] = $"Great job {messageInterface.userName}! Both viruses and trojans are common types of malware.";
            quizResponse[1, 17] = $"Sorry, That's incorrect {messageInterface.userName}. The correct answer is c) Both a) and b).";
            //-----------------------Question 18---------------------
            quizMultipleChoice[0, 18] = "-What should you do if you think your computer is infected with malware?";
            quizMultipleChoice[1, 18] = "a) Ignore it and hope it goes away";
            quizMultipleChoice[2, 18] = "b) Run a full system scan with updated antivirus software";
            quizMultipleChoice[3, 18] = "c) Format your hard drive and reinstall the operating system";

            quizAnswers[18] = 'b';

            quizResponse[0, 18] = $"Great job {messageInterface.userName}! Running a full system scan with updated antivirus software is the recommended approach.";
            quizResponse[1, 18] = $"Sorry, That's incorrect {messageInterface.userName}. The correct answer is b) Run a full system scan with updated antivirus software.";
            //-----------------------Question 19---------------------
            quizMultipleChoice[0, 19] = "-How can you prevent malware infections?";
            quizMultipleChoice[1, 19] = "a) Keep your software up to date";
            quizMultipleChoice[2, 19] = "b) Avoid downloading software from unknown sources";
            quizMultipleChoice[3, 19] = "c) Both a) and b)";

            quizAnswers[19] = 'c';

            quizResponse[0, 19] = $"Yup! Both keeping your software up to date and avoiding downloading software from unknown sources are effective ways to prevent malware infections.";
            quizResponse[1, 19] = $"Sorry, That's incorrect {messageInterface.userName}. The correct answer is c) Both a) and b).";
            //-----------------------Question 20---------------------
            quizMultipleChoice[0, 20] = "-What is ransomware?";
            quizMultipleChoice[1, 20] = "a) Software that encrypts your files and demands a ransom for decryption";
            quizMultipleChoice[2, 20] = "b) A type of antivirus software";
            quizMultipleChoice[3, 20] = "c) A malicious hacker";

            quizAnswers[20] = 'a';

            quizResponse[0, 20] = $"Beautiful {messageInterface.userName}! Ransomware is software that encrypts your files and demands a ransom for decryption.";
            quizResponse[1, 20] = $"Sorry, That's incorrect {messageInterface.userName}. The correct answer is a) Software that encrypts your files and demands a ransom for decryption.";

            //----------------------True or False Questions----------------------
            //----------------------Question 21-----------------------
            quizTrueFalse[0, 0] = "-True or False: It's safe to use public Wi-Fi for online banking.";
            quizTrueFalse[1, 0] = "a) True";
            quizTrueFalse[2, 0] = "b) False";

            quizAnswers[21] = 'b';

            quizResponse[0, 21] = $"Great job {messageInterface.userName}! It's not safe to use public Wi-Fi for online banking.";
            quizResponse[1, 21] = $"Sorry, That's incorrect {messageInterface.userName}. The correct answer is b) False.";
            //----------------------Question 22-----------------------
            quizTrueFalse[0, 1] = "-True or False: You should never share your passwords with anyone.";
            quizTrueFalse[1, 1] = "a) True";
            quizTrueFalse[2, 1] = "b) False";

            quizAnswers[22] = 'a';

            quizResponse[0, 22] = $"Correct! You should never share your passwords with anyone.";
            quizResponse[1, 22] = $"That's incorrect. The correct answer is a) True.";
            //----------------------Question 23-----------------------
            quizTrueFalse[0, 2] = "-True or False: It's important to keep your software up to date.";
            quizTrueFalse[1, 2] = "a) True";
            quizTrueFalse[2, 2] = "b) False";

            quizAnswers[23] = 'a';

            quizResponse[0, 23] = $"Brilliant! It's important to keep your software up to date {messageInterface.userName}.";
            quizResponse[1, 23] = $"That's incorrect. The correct answer is a) True  {messageInterface.userName}.";
            //----------------------Question 24-----------------------
            // Place True/False questions for TF set into columns 0..4 (we already used 0,1,2 earlier)
            quizTrueFalse[0, 3] = "-True or False: Two-factor authentication (2FA) provides an extra layer of security.";
            quizTrueFalse[1, 3] = "a) True";
            quizTrueFalse[2, 3] = "b) False";

            quizAnswers[24] = 'a';

            quizResponse[0, 24] = $"Correct! Two-factor authentication (2FA) provides an extra layer of security {messageInterface.userName}.";
            quizResponse[1, 24] = $"That's incorrect. The correct answer is a) True  {messageInterface.userName}.";
            //----------------------Question 25-----------------------
            quizTrueFalse[0, 4] = "-True or False: It's safe to click on links in emails from unknown senders.";
            quizTrueFalse[1, 4] = "a) True";
            quizTrueFalse[2, 4] = "b) False";

            quizAnswers[25] = 'b';

            quizResponse[0, 25] = $"Great job {messageInterface.userName}! It's not safe to click on links in emails from unknown senders.";
            quizResponse[1, 25] = $"Sorry, That's incorrect {messageInterface.userName}. The correct answer is b) False.";

        }

        public string quizPrompt()
        {
            return "Would you like to take a cybersecurity quiz?";
        }

        public static bool countIsNumber(string input)
        {
            return (int.TryParse(input, out int count) && (count > 0 && count <= 25));
        }

        public static string answerFormat()
        {
            return "Pls put in single characters only. And pls, one at a time.";
        }

        public static bool isCharacter(string input)
        {
            return (input.Length == 1 && char.IsLetter(input[0]));
        }

        //a method that gets me a random number between 0 and the number of total questions.
        public int arrayShuffler(string[,] arr)
        {
            Random random = new Random();
            int column = random.Next(0, arr.GetLength(1));

            return column;
        }
        
        public int questionType()
        {
            // Return either 1 (multiple choice) or 2 (true/false)
            Random random = new Random();
            int arrayValue = random.Next(1, 3); // upper bound exclusive; returns 1 or 2
            return arrayValue;
        }

        public bool validateAnswer(char answer, int questionNumber)
        {
            return (answer == quizAnswers[questionNumber]);
        }

        public List<questionModel> getquizQuestions(int arrayValue)
        {
            var questions = new List<questionModel>();

            // Known populated sizes in the constructor:
            // Multiple-choice questions populate columns 0..20 (21 items)
            // True/False questions populate quizTrueFalse columns 0..4 and map to answer indices 21..25
            int mcCount = 21;
            int tfCount = 5;

            int maxAvailable = (arrayValue == 1) ? mcCount : tfCount;
            int desired = questionCount > 0 ? Math.Min(questionCount, maxAvailable) : maxAvailable;

            var rnd = new Random();
            var used = new HashSet<int>();

            while (questions.Count < desired && used.Count < maxAvailable)
            {
                int col = rnd.Next(0, maxAvailable);
                if (used.Contains(col)) continue;
                used.Add(col);

                var qm = new questionModel();
                if (arrayValue == 1)
                {
                    qm.question = $"{quizMultipleChoice[0, col]}\n{quizMultipleChoice[1, col]}\n{quizMultipleChoice[2, col]}\n{quizMultipleChoice[3, col]}";
                    qm.answer = quizAnswers[col];
                    qm.response = quizResponse[0, col];
                }
                else
                {
                    // True/False stored in quizTrueFalse columns 0..(tfCount-1)
                    qm.question = $"{quizTrueFalse[0, col]}\n{quizTrueFalse[1, col]}\n{quizTrueFalse[2, col]}";
                    int answerIndex = 21 + col; // answers for TF are stored at indices 21..25
                    qm.answer = quizAnswers[answerIndex];
                    qm.response = quizResponse[0, answerIndex];
                }

                questions.Add(qm);
            }

            return questions;
        }

        public List<string> showQuestions(List<questionModel> questions)
        {
            var totalQuestions = new List<string>();
            if (questions == null || questions.Count == 0) return totalQuestions;

            int count = questionCount > 0 ? Math.Min(questionCount, questions.Count) : questions.Count;
            for (int i = 0; i < count; i++)
            {
                totalQuestions.Add($"\nQuestion {i + 1}\n{questions[i].question}");
            }
            return totalQuestions;
        }


        public static bool seperateCharacters(string txt)
        {
            if (string.IsNullOrWhiteSpace(txt)) return false;
            var tokens = txt.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var t in tokens)
            {
                if (t.Length != 1 || !char.IsLetter(t[0])) return false;
            }
            return tokens.Length > 0;
        }
    }

    //Model for snippets.
    public class questionModel
    {
        public string question { get; set; }
        public char answer { get; set; }
        public string response { get; set; }

    }
}
