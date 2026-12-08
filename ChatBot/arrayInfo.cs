using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.Text;

namespace ChatBot
{
    internal class arrayInfo
    {
        public readonly string[,] phishing = new string[5, 4];
        public readonly string[,] scam = new string[3, 4];
        public readonly string[,] privacy = new string[3, 4];
        public readonly string[,] malware = new string[4, 4];
        public readonly string[,] socialSecurity = new string[4, 4];
        public readonly string[,] passwordSafety = new string[4, 4];
        public string message;
        public string tip;

        public arrayInfo()
        {
            
            /*I am building the arrays for storing information on topics related to cyber crime in the following format:
                                Definitions             Tips             Tips(Worried)                 Tips(Curious)
             First response
             Second response
             Third Response
             */

            //First Row
            phishing[0, 0] = "Phishing is a cyber scam where attackers send fake emails or messages to trick people into giving away sensitive information like passwords or bank details.";
            phishing[0, 1] = $"Heads Up {messageInterface.userName}: Always double‑check the sender’s email address before clicking links.";
            phishing[0, 2] = $"If you’re worried about a strange email {messageInterface.userName}, always double‑check the sender’s address before clicking anything.";
            phishing[0, 3] = $"If you’re curious about a strange email, double‑check the sender’s address before clicking anything {messageInterface.userName}.";

            //Second Row
            phishing[1, 0] = "Phishing is digital impersonation — criminals pretend to be trusted companies or contacts to steal login credentials or personal data.";
            phishing[1, 1] = $"Don’t trust urgent requests for login details {messageInterface.userName}- verify with the company directly";
            phishing[1, 2] = "Worried that a company is asking for your login? Don’t trust urgent requests — confirm with them directly.";
            phishing[1, 3] = " Curious why a company wants your login? Don’t trust urgent requests — confirm with them directly.";

            //Third Row
            phishing[2, 0] = "Phishing is online baiting — attackers lure victims with convincing messages or links that lead to fake websites designed to capture private info.";
            phishing[2, 1] = "Hover over links to see the real URL before visiting.";
            phishing[2, 2] = "If you’re worried a link looks suspicious, hover over it first to see the real URL.";
            phishing[2, 3] = "If you’re curious about where a link leads, hover over it first to see the real URL.";

            //Fourth Row
            phishing[3, 0] = $"Phishing is a social engineering attack that relies on deception {messageInterface.userName}, making users believe they’re interacting with a legitimate source when they’re not.";
            phishing[3, 1] = "Be cautious of messages that play on fear or urgency.";
            phishing[3, 2] = "Worried messages that push fear or urgency are classic tricks — slow down before reacting.";
            phishing[3, 3] = "Curious messages that push fear or urgency are often tricks — pause before reacting.";

            //Fifth Row
            phishing[4, 0] = $"{messageInterface.userName}, phishing is fraudulent communication — emails, texts, or calls crafted to trick people into revealing confidential information or installing malware.";
            phishing[4, 1] = "Never share personal info over email or text unless you’re 100% sure it’s legit.";
            phishing[4, 2] = "If you’re worried about sharing info, never send personal details over email or text unless you’re certain it’s legit.";
            phishing[4, 3] = "If you’re curious about sharing info, never send personal details over email or text unless you’re certain it’s legit.";

            // --- Scam ---
            // Row 0:
            scam[0, 0] = $"A scam is a dishonest scheme designed to cheat people out of money or personal information {messageInterface.userName}.";
            scam[0, 1] = $"Heads Up {messageInterface.userName}: Always research offers before paying or sharing details.";
            scam[0, 2] = "If you’re worried about a deal that looks too good, double‑check before committing.";
            scam[0, 3] = "If you’re curious about a deal that looks too good, investigate carefully before committing.";

            // Row 1:
            scam[1, 0] = "Online shopping scams trick victims with fake websites or products.";
            scam[1, 1] = $"And {messageInterface.userName}, always check reviews and site security before buying.";
            scam[1, 2] = $"Worried about a product {messageInterface.userName}? Verify the seller before purchasing.";
            scam[1, 3] = "Curious about a product? Research the seller before purchasing.";

            // Row 2:
            scam[2, 0] = "Lottery or prize scams claim you’ve won something but demand payment first.";
            scam[2, 1] = $"Remember {messageInterface.userName}: real prizes don’t ask for upfront fees.";
            scam[2, 2] = $"You worried about a prize email {messageInterface.userName}? Ignore it if it asks for money.";
            scam[2, 3] = $" Remember {messageInterface.userName}, opening that prize link might not be worth it? Be skeptical if it asks for payment.";


            // --- Privacy ---
            // Row 0:
            privacy[0, 0] = $"Privacy means protecting your personal information, {messageInterface.userName}, from misuse or unauthorized access.";
            privacy[0, 1] = "Heads Up: Use strong, unique passwords for each account.";
            privacy[0, 2] = $"If you’re worried about account safety {messageInterface.userName}, enable two‑factor authentication.";
            privacy[0, 3] = $"If you’re curious about account safety, explore password managers and 2FA {messageInterface.userName}.";

            // Row 1:
            privacy[1, 0] = "Data privacy ensures companies handle your information responsibly.";
            privacy[1, 1] = "Always read privacy policies before sharing data.";
            privacy[1, 2] = $"Worried about how your data is used{messageInterface.userName}? Check the company’s privacy statement.";
            privacy[1, 3] = $"Curious about how your data is used{messageInterface.userName}? Review the company’s privacy policy.";

            // Row 2:
            privacy[2, 0] = "Social media privacy protects what you share online from strangers or misuse.";
            privacy[2, 1] = "Review your privacy settings regularly.";
            privacy[2, 2] = $"Worried about oversharing{messageInterface.userName}? Limit what you post publicly.";
            privacy[2, 3] = $"Curious about oversharing{messageInterface.userName}? Explore your privacy settings to control visibility.";

            // --- Malware ---
            // Row 0:
            malware[0, 0] = "Malware is malicious software designed to harm devices, steal data, or provide unauthorized access.";
            malware[0, 1] = $"Heads Up {messageInterface.userName}: Keep your system and apps updated to reduce malware risk.";
            malware[0, 2] = $"If you’re worried your device has malware {messageInterface.userName}, disconnect from the network and run a full antivirus scan.";
            malware[0, 3] = $"If you’re curious about malware, research common signs like slow performance, unexpected popups, or unknown programs {messageInterface.userName}.";

            // Row 1:
            malware[1, 0] = "Ransomware is a type of malware that encrypts files and demands payment for their release.";
            malware[1, 1] = "Back up important files regularly and keep backups off the main system.";
            malware[1, 2] = "Worried about ransomware? Don’t pay; isolate the device and seek professional help.";
            malware[1, 3] = "Curious how ransomware spreads? It often arrives via attachments or compromised links.";

            // Row 2:
            malware[2, 0] = "Trojans and viruses hide in seemingly legitimate programs to carry out harmful actions.";
            malware[2, 1] = "Only install software from trusted sources and use reputable antivirus protection.";
            malware[2, 2] = "If you’re worried a program is malicious, uninstall it and run security scans immediately.";
            malware[2, 3] = "If you’re curious about a program’s behavior, check its publisher, reviews, and digital signature first.";

            // Row 3:
            malware[3, 0] = "Drive‑by downloads occur when visiting compromised websites that install malware without explicit consent.";
            malware[3, 1] = "Keep your browser and plugins updated and avoid unfamiliar sites or downloads.";
            malware[3, 2] = "Worried you’ve been infected from a website? Clear your browser, run scans, and consider restoring from backup.";
            malware[3, 3] = "Curious how drive‑by attacks work? They exploit browser/plugin vulnerabilities to install malware silently.";

            // --- Social Security ---
            // Row 0:
            socialSecurity[0, 0] = "Your Social Security Number (SSN) is a unique identifier used for taxes, employment, and benefits; it’s highly sensitive.";
            socialSecurity[0, 1] = $"Heads Up {messageInterface.userName}: Never share your SSN unless it’s legally required and you trust the recipient.";
            socialSecurity[0, 2] = $"If you’re worried your SSN was exposed {messageInterface.userName}, check your credit report and consider a fraud alert.";
            socialSecurity[0, 3] = $"If you’re curious why SSNs are sensitive, they can be used to open accounts or file fraudulent taxes in your name.";

            // Row 1:
            socialSecurity[1, 0] = "SSN theft can lead to identity theft where attackers open accounts or steal benefits in your name.";
            socialSecurity[1, 1] = "Shred documents containing your SSN and limit where you store it digitally.";
            socialSecurity[1, 2] = "Worried someone used your SSN? File a report with authorities and freeze your credit if needed.";
            socialSecurity[1, 3] = "Curious how to protect your identity? Use credit freezes and monitor statements regularly.";

            // Row 2:
            socialSecurity[2, 0] = "Legitimate agencies rarely request your SSN via email or unsolicited calls.";
            socialSecurity[2, 1] = "Verify requests by contacting agencies using official channels before sharing any SSN information.";
            socialSecurity[2, 2] = "If you’re worried about a request for your SSN, don’t respond — verify via the organization’s official website or phone number.";
            socialSecurity[2, 3] = "If you’re curious about a request’s legitimacy, look up the agency’s official contact info and confirm directly.";

            // Row 3:
            socialSecurity[3, 0] = "Monitoring services and credit freezes can limit misuse of your SSN by preventing new accounts being opened.";
            socialSecurity[3, 1] = "Consider placing a credit freeze or fraud alert if you suspect your SSN has been compromised.";
            socialSecurity[3, 2] = "Worried about identity theft? Report it early and use official recovery steps from credit bureaus.";
            socialSecurity[3, 3] = "Curious about freezing credit? Contact major bureaus to learn how freezes and alerts work.";

            // --- Password Safety ---
            // Row 0:
            passwordSafety[0, 0] = "Strong passwords are long, unique, and hard to guess — they’re a first line of defense for your accounts.";
            passwordSafety[0, 1] = $"Heads Up {messageInterface.userName}: Use a password manager to generate and store unique passwords safely.";
            passwordSafety[0, 2] = $"If you’re worried your password was exposed {messageInterface.userName}, change it immediately and check for other affected accounts.";
            passwordSafety[0, 3] = $"If you’re curious about creating strong passwords, use passphrases (multiple random words) for better security.";

            // Row 1:
            passwordSafety[1, 0] = "Reusing passwords across sites increases risk — a breach on one site can expose many accounts.";
            passwordSafety[1, 1] = "Enable two‑factor authentication (2FA) wherever possible to add an extra security layer.";
            passwordSafety[1, 2] = "Worried about reused passwords? Start by changing the most critical accounts (email, banking) first.";
            passwordSafety[1, 3] = "Curious about 2FA? It typically uses a code or app to confirm it’s you when logging in.";

            // Row 2:
            passwordSafety[2, 0] = "Passphrases (long, memorable phrases) are often stronger and easier to remember than complex short passwords.";
            passwordSafety[2, 1] = "Combine length with variety (letters, numbers, symbols) and avoid predictable substitutions.";
            passwordSafety[2, 2] = "If you’re worried about remembering many passwords, use a reputable password manager to store them securely.";
            passwordSafety[2, 3] = "If you’re curious about passphrase examples, use unrelated words and add uniqueness per account.";

            // Row 3:
            passwordSafety[3, 0] = "Check whether your email appears in known breach databases and rotate passwords if it does.";
            passwordSafety[3, 1] = "Regularly review account activity, and change passwords after suspected breaches.";
            passwordSafety[3, 2] = "Worried about a breach? Immediately change the password and enable 2FA on that account.";
            passwordSafety[3, 3] = "Curious how to check breaches? Use reputable breach-checking services and official notifications from providers.";


        }
        public static string arrayIntro()
        {
            return "I can tell you some things about Cyber Security. It's my strong suite. Go ahead ask me anything.";
        }
        public int arrayShuffler(string[,] arr)
        {
            Random random = new Random();
            int row = random.Next(0, arr.GetLength(0));
            
            return row;
        }
        public bool notContain(string msg, string word)
        {
            return !msg.Contains(word, StringComparison.OrdinalIgnoreCase);
        }

        public string messageAndTip(string txt)
        {
            //Gets the normal messages and tips from the array
            if ((txt.Contains("Phishing", StringComparison.OrdinalIgnoreCase)) && (notContain(txt, "worried")
                && notContain(txt, "curious")))
            {
                int rowNumber = arrayShuffler(phishing);
                message = phishing[rowNumber, 0];
                tip = phishing[rowNumber, 1];
                return message + "\n" + tip;
                
            }

            else if ((txt.Contains("Scam", StringComparison.OrdinalIgnoreCase)) && (notContain(txt, "worried") &&
                notContain(txt, "worried")))
            {
                int rowNumber = arrayShuffler(scam);
                message = scam[rowNumber, 0];
                tip = scam[rowNumber, 1];
                return message + "\n" + tip;
            }

            else if ((txt.Contains("Privacy", StringComparison.OrdinalIgnoreCase)) && (notContain(txt, "worried") &&
                notContain(txt, "worried")))
            {
                int rowNumber = arrayShuffler(privacy);
                message = privacy[rowNumber, 0];
                tip = privacy[rowNumber, 1];
                return message + "\n" + tip;
            }

            // --- Malware (general)
            else if ((txt.Contains("Malware", StringComparison.OrdinalIgnoreCase)) && (notContain(txt, "worried") && notContain(txt, "curious")))
            {
                int rowNumber = arrayShuffler(malware);
                message = malware[rowNumber, 0];
                tip = malware[rowNumber, 1];
                return message + "\n" + tip;
            }

            // --- Social Security (general)
            else if ((txt.Contains("Social Security", StringComparison.OrdinalIgnoreCase) || txt.Contains("SSN", StringComparison.OrdinalIgnoreCase)) && (notContain(txt, "worried") && notContain(txt, "curious")))
            {
                int rowNumber = arrayShuffler(socialSecurity);
                message = socialSecurity[rowNumber, 0];
                tip = socialSecurity[rowNumber, 1];
                return message + "\n" + tip;
            }

            // --- Password Safety (general)
            else if ((txt.Contains("Password", StringComparison.OrdinalIgnoreCase) || txt.Contains("Password Safety", StringComparison.OrdinalIgnoreCase)) && (notContain(txt, "worried") && notContain(txt, "curious")))
            {
                int rowNumber = arrayShuffler(passwordSafety);
                message = passwordSafety[rowNumber, 0];
                tip = passwordSafety[rowNumber, 1];
                return message + "\n" + tip;
            }

            //Gets tips from the "worried" column
            else if ((txt.Contains("Phishing", StringComparison.OrdinalIgnoreCase)) && txt.Contains("worried", StringComparison.OrdinalIgnoreCase))
            {
                int rowNumber = arrayShuffler(phishing);
                message = phishing[rowNumber, 0];
                tip = phishing[rowNumber, 2];
                return message + "\n" + tip;
            }
            else if (txt.Contains("Scam", StringComparison.OrdinalIgnoreCase) && txt.Contains("worried", StringComparison.OrdinalIgnoreCase))
            {
                int rowNumber = arrayShuffler(scam);
                message = scam[rowNumber, 0];
                tip = scam[rowNumber, 2];
                return message + "\n" + tip;
            }
            else if (txt.Contains("Privacy", StringComparison.OrdinalIgnoreCase) && txt.Contains("worried", StringComparison.OrdinalIgnoreCase))
            {
                int rowNumber = arrayShuffler(privacy);
                message = privacy[rowNumber, 0];
                tip = privacy[rowNumber, 2];
                return message + "\n" + tip;
            }

            // Malware worried
            else if (txt.Contains("Malware", StringComparison.OrdinalIgnoreCase) && txt.Contains("worried", StringComparison.OrdinalIgnoreCase))
            {
                int rowNumber = arrayShuffler(malware);
                message = malware[rowNumber, 0];
                tip = malware[rowNumber, 2];
                return message + "\n" + tip;
            }
            // Social Security worried
            else if ((txt.Contains("Social Security", StringComparison.OrdinalIgnoreCase) || txt.Contains("SSN", StringComparison.OrdinalIgnoreCase)) && txt.Contains("worried", StringComparison.OrdinalIgnoreCase))
            {
                int rowNumber = arrayShuffler(socialSecurity);
                message = socialSecurity[rowNumber, 0];
                tip = socialSecurity[rowNumber, 2];
                return message + "\n" + tip;
            }
            // Password Safety worried
            else if ((txt.Contains("Password", StringComparison.OrdinalIgnoreCase) || txt.Contains("Password Safety", StringComparison.OrdinalIgnoreCase)) && txt.Contains("worried", StringComparison.OrdinalIgnoreCase))
            {
                int rowNumber = arrayShuffler(passwordSafety);
                message = passwordSafety[rowNumber, 0];
                tip = passwordSafety[rowNumber, 2];
                return message + "\n" + tip;
            }


            //Gets tips from the "curious" column
            else if (txt.Contains("Phishing", StringComparison.OrdinalIgnoreCase) && txt.Contains("curious", StringComparison.OrdinalIgnoreCase))
            {
                int rowNumber = arrayShuffler(phishing);
                message = phishing[rowNumber, 0];
                tip = phishing[rowNumber, 3];
                return message + "\n" + tip;
            }
            else if (txt.Contains("Scam", StringComparison.OrdinalIgnoreCase) && txt.Contains("curious", StringComparison.OrdinalIgnoreCase))
            {
                int rowNumber = arrayShuffler(scam);
                message = scam[rowNumber, 0];
                tip = scam[rowNumber, 3];
                return message + "\n" + tip;
            }
            else if (txt.Contains("Privacy", StringComparison.OrdinalIgnoreCase) && txt.Contains("curious", StringComparison.OrdinalIgnoreCase))
            {
                int rowNumber = arrayShuffler(privacy);
                message = privacy[rowNumber, 0];
                tip = privacy[rowNumber, 3];
                return message + "\n" + tip;
            }
            // Malware curious
            else if (txt.Contains("Malware", StringComparison.OrdinalIgnoreCase) && txt.Contains("curious", StringComparison.OrdinalIgnoreCase))
            {
                int rowNumber = arrayShuffler(malware);
                message = malware[rowNumber, 0];
                tip = malware[rowNumber, 3];
                return message + "\n" + tip;
            }
            // Social Security curious
            else if ((txt.Contains("Social Security", StringComparison.OrdinalIgnoreCase) || txt.Contains("SSN", StringComparison.OrdinalIgnoreCase)) && txt.Contains("curious", StringComparison.OrdinalIgnoreCase))
            {
                int rowNumber = arrayShuffler(socialSecurity);
                message = socialSecurity[rowNumber, 0];
                tip = socialSecurity[rowNumber, 3];
                return message + "\n" + tip;
            }
            // Password Safety curious
            else if ((txt.Contains("Password", StringComparison.OrdinalIgnoreCase) || txt.Contains("Password Safety", StringComparison.OrdinalIgnoreCase)) && txt.Contains("curious", StringComparison.OrdinalIgnoreCase))
            {
                int rowNumber = arrayShuffler(passwordSafety);
                message = passwordSafety[rowNumber, 0];
                tip = passwordSafety[rowNumber, 3];
                return message + "\n" + tip;
            }
            else if (txt.Contains ("Cyber", StringComparison.OrdinalIgnoreCase))
            {
                return " Cyber - means relating to or characteristic of the culture of computers, the internet, and virtual reality, " +
                    "Cybersecurity is the practice of protecting computer systems, networks, and data from unauthorized access, cyberattacks, and digital threats." +
                    " Would you like to know anything regarding any of the following topics: Phishing, scams, or privacy?";
            }
            else if (txt.Contains("thank", StringComparison.OrdinalIgnoreCase))
            {
                return "Glad I could help you bro.";
            }
            else if (txt.Contains("ok", StringComparison.OrdinalIgnoreCase))
            {
                return "Yeah...";
            }
            else if (txt.Contains("more", StringComparison.OrdinalIgnoreCase))
            {
                return "About what exactly? Whichever one, I am all ears.";
            }
            else return "Well, we could do some quizzes if You are down?";
        }
    }
}
