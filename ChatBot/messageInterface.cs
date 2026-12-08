using ChatBot.Validators;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatBot
{
    public partial class messageInterface : Form
    {
        private string userInput;
        public static string userName;
        private string response;
        private bool userGreeted = false;
        private bool nameSaved = false;
        private bool metUser = false;
        private bool conversationStarted = false;

        //For random output on empty strings.
        private bool firstNullMessage = false;
        private bool anotherEmptyString = true;


        private bool communicating = false;
        private bool awaitingTaskConfirmation = false;
        private bool awaitingTaskDetails = false;
        // Fade animation for messages
        private System.Windows.Forms.Timer messageFadeTimer;
        private Dictionary<Label, (Color baseBack, Color baseFore, int alpha)> fadingLabels;
        private bool wantsReminder = false;

        //Getting Task details.
        private bool awaitingTaskTitle = false;
        private bool awaitingTaskDescription = false;
        private bool awaitingTaskReminder = false;
        private bool awaitingTaskDelete = false;

        //Getting Quiz details.
        private bool awaitingQuizPrompt = false;
        private bool awaitingQuestionCount = false;
        private bool awaitingQuizAnswers = false;

        // Quiz runtime state
        private List<questionModel>? currentQuizQuestions = null;
        private int currentQuizIndex = 0;
        private int quizScore = 0;

        private UserTask currentUserTask; // Persist the same UserTask through the dialog flow

        public messageInterface()
        {
            InitializeComponent();

            // Ensure the slide logic expands on first click
            expanding = true;

            // Keep message bubbles responsive when the chatPanel is resized
            chatPanel.SizeChanged += ChatPanel_SizeChanged;
            // Enable double buffering for smoother drawing
            typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(chatPanel, true);

            // Initialize fade-in animation structures
            fadingLabels = new Dictionary<Label, (Color, Color, int)>();
            messageFadeTimer = new System.Windows.Forms.Timer();
            messageFadeTimer.Interval = 30; // ~33 FPS
            messageFadeTimer.Tick += MessageFadeTimer_Tick;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // Ensure layout is correct once the form is shown
            this.BeginInvoke((Action)(() => ChatPanel_SizeChanged(null, EventArgs.Empty)));
        }

        private void StartFadeIn(Label lbl, Color targetBack, Color targetFore)
        {
            if (lbl == null) return;
            // Set fully transparent initial colors
            try
            {
                lbl.BackColor = Color.FromArgb(0, targetBack);
            }
            catch
            {
                lbl.BackColor = Color.Transparent;
            }
            lbl.ForeColor = Color.FromArgb(0, targetFore);

            // Register for animation
            fadingLabels[lbl] = (targetBack, targetFore, 0);
            if (!messageFadeTimer.Enabled) messageFadeTimer.Start();
        }

        private void MessageFadeTimer_Tick(object? sender, EventArgs e)
        {
            const int step = 32; // increment per tick
            // Iterate over a snapshot because we modify the collection
            foreach (var kv in fadingLabels.ToList())
            {
                var lbl = kv.Key;
                var info = kv.Value;
                int next = Math.Min(255, info.alpha + step);
                Color newBack = Color.FromArgb(next, info.baseBack);
                Color newFore = Color.FromArgb(next, info.baseFore);
                lbl.BackColor = newBack;
                lbl.ForeColor = newFore;
                fadingLabels[lbl] = (info.baseBack, info.baseFore, next);
                lbl.Invalidate();
                if (next >= 255)
                {
                    fadingLabels.Remove(lbl);
                }
            }

            if (fadingLabels.Count == 0 && messageFadeTimer.Enabled)
            {
                messageFadeTimer.Stop();
            }
        }

        private void addUserMessage(string txt)
        {
            // Build a visually distinct user message bubble
            Label usermsg = new Label();
            usermsg.Text = txt;
            usermsg.AutoSize = true;
            usermsg.Padding = new Padding(10);
            usermsg.Margin = new Padding(5, 6, 5, 6);
            // Colors will be applied via fade-in animation
            usermsg.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Regular);
            usermsg.MaximumSize = new Size(380, 0);
            usermsg.BorderStyle = BorderStyle.None;
            usermsg.Tag = "user"; // mark as user so layout can right-align

            Panel wrapper = new Panel(); // use plain Panel to allow manual positioning
            wrapper.AutoSize = true;
            wrapper.Dock = DockStyle.Top;
            wrapper.Padding = new Padding(8, 0, 8, 0);
            wrapper.Margin = new Padding(0);
            wrapper.BackColor = Color.Transparent;

            chatPanel.SuspendLayout();
            wrapper.Controls.Add(usermsg);
            chatPanel.Controls.Add(wrapper);
            chatPanel.ResumeLayout(true);
            // Start fade-in for the new user message
            StartFadeIn(usermsg, Color.FromArgb(0, 120, 215), Color.White);
            // Scroll to the newly added message after layout completes
            this.BeginInvoke((Action)(() =>
            {
                chatPanel.ScrollControlIntoView(wrapper);
                try
                {
                    chatPanel.VerticalScroll.Value = Math.Max(0, chatPanel.VerticalScroll.Maximum - chatPanel.VerticalScroll.LargeChange + 1);
                }
                catch { }
            }));
            // Ensure newly added message is laid out correctly after layout completes
            this.BeginInvoke((Action)(() => ChatPanel_SizeChanged(null, EventArgs.Empty)));
        }

        private void addBotMessage(string txt)
        {
            // Build a visually distinct bot message bubble
            Label msg = new Label();
            msg.Text = txt;
            msg.AutoSize = true;
            msg.Padding = new Padding(10);
            msg.Margin = new Padding(5, 6, 5, 6);
            // Colors will be applied via fade-in animation
            msg.Font = new System.Drawing.Font("Segoe UI", 9F, FontStyle.Regular);
            msg.MaximumSize = new Size(380, 0);
            msg.BorderStyle = BorderStyle.None;
            msg.Tag = "bot";

            Panel wrapper = new Panel(); // plain Panel for consistent manual layout
            wrapper.AutoSize = true;
            wrapper.Dock = DockStyle.Top;
            wrapper.Padding = new Padding(8, 0, 8, 0);
            wrapper.Margin = new Padding(0);
            wrapper.BackColor = Color.Transparent;

            chatPanel.SuspendLayout();
            wrapper.Controls.Add(msg);
            chatPanel.Controls.Add(wrapper);
            chatPanel.ResumeLayout(true);
            // Start fade-in for the new bot message
            StartFadeIn(msg, Color.FromArgb(60, 60, 60), Color.White);
            // Scroll to the newly added message after layout completes
            this.BeginInvoke((Action)(() =>
            {
                chatPanel.ScrollControlIntoView(wrapper);
                try
                {
                    chatPanel.VerticalScroll.Value = Math.Max(0, chatPanel.VerticalScroll.Maximum - chatPanel.VerticalScroll.LargeChange + 1);
                }
                catch { }
            }));
            // Ensure newly added message is laid out correctly after layout completes
            this.BeginInvoke((Action)(() => ChatPanel_SizeChanged(null, EventArgs.Empty)));
        }

        public void addActivity(string txt)
        {
            // Create label matching userStatus appearance but with predictable sizing
            Label lbl = new Label();
            lbl.BackColor = userStatus.BackColor;
            lbl.Cursor = userStatus.Cursor;
            lbl.ForeColor = userStatus.ForeColor;
            lbl.Name = "userStatus";
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Text = txt;
            lbl.Margin = userStatus.Margin;
            lbl.Padding = userStatus.Padding;
            lbl.Font = userStatus.Font;

            // Make predictable size so UI looks consistent and text wraps
            lbl.AutoSize = false;
            lbl.Height = userStatus.Height;
            // leave a small inset so the label doesn't touch the panel edge
            lbl.Width = Math.Max(80, activityPanel.ClientSize.Width - 16);
            lbl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            activityPanel.SuspendLayout();
            // Newest activity on top
            activityPanel.Controls.Add(lbl);
            activityPanel.Controls.SetChildIndex(lbl, 0);

            // Keep only the most recent 10 logs
            while (activityPanel.Controls.Count > 10)
            {
                // remove the last (oldest) control
                activityPanel.Controls.RemoveAt(activityPanel.Controls.Count - 1);
            }
            activityPanel.ResumeLayout();
        }

        private void ChatPanel_SizeChanged(object? sender, EventArgs e)
        {
            int wrapperWidth = Math.Max(200, chatPanel.ClientSize.Width - 16);
            int maxWidth = Math.Max(100, (int)(chatPanel.ClientSize.Width * 0.7));

            foreach (Control ctrl in chatPanel.Controls)
            {
                if (ctrl is Panel pnl && pnl.Controls.Count > 0 && pnl.Controls[0] is Label lbl)
                {
                    // Constrain label width so text wraps at maxWidth and measure wrapped size
                    lbl.MaximumSize = new Size(maxWidth, 0);
                    Size preferred = lbl.GetPreferredSize(new Size(maxWidth, 0));

                    // Set wrapper size and add a small vertical padding
                    pnl.Width = wrapperWidth;
                    pnl.Height = preferred.Height + 12;

                    // Turn off AutoSize and set explicit measured size so manual Location works
                    lbl.AutoSize = false;
                    lbl.Size = new Size(preferred.Width, preferred.Height);

                    // If label is tagged as user, position flush-right; otherwise flush-left
                    if (lbl.Tag is string tag && tag == "user")
                    {
                        lbl.Location = new Point(pnl.Width - lbl.Width - 2, 6);
                    }
                    else
                    {
                        lbl.Location = new Point(8, 6);
                    }
                }
            }

            // Keep activityPanel positioned over chatPanel
            // Only reposition overlaying activityPanel when it is not docked
            if (activityPanel != null && activityPanel.Dock == DockStyle.None)
            {
                activityPanel.Height = Math.Max(0, chatPanel.ClientSize.Height - 4);
                activityPanel.Location = new Point(chatPanel.Left + 8, chatPanel.Top + 8);
            }
        }

        private void userType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && nameSaved == false)
            {
                String input = userType.Text;
                addUserMessage(input);
                userGreeting(input);

                userType.Clear();

            }

            else if (e.KeyCode == Keys.Enter && nameSaved == true && userGreeted == true && userName != null && conversationStarted == false)
            {
                addUserMessage(userType.Text);
                addBotMessage($"Welcome, {userName}. {arrayInfo.arrayIntro()}");
                conversationStarted = true;
                userType.Clear();
            }
            else if (e.KeyCode == Keys.Enter && nameSaved == true && userGreeted == true && userName != null && conversationStarted == true)
            {
                string input2 = userType.Text;
                botResponse(input2);
            }
        }

        private void userGreeting(string txt)
        {

            Greeting person = new Greeting();
            if (this.metUser == false)
            {
                addBotMessage(person.getGreeting());
                metUser = true;
            }
            else if (userGreeted == false)
            {

                this.userInput = txt;
                if (!TaskValidator.ValidateUserName(this.userInput, out string nameErr))
                {
                    addBotMessage(person.invalidUserName(" " + userInput + " "));
                }
                else
                {
                    this.userInput = txt;
                    userName = userInput.Trim();
                    addBotMessage(person.nameQuery(userName));
                    userGreeted = true;

                }
            }
            else
            {
                if (txt.Equals("yes", StringComparison.OrdinalIgnoreCase))
                {
                    addBotMessage($"Great, I will remember your name as {userName}.");
                    this.nameSaved = true;
                }
                else if (txt.Equals("No", StringComparison.OrdinalIgnoreCase))
                {
                    addBotMessage(person.nameChange());
                    userGreeted = false;
                }
                else addBotMessage(person.yesOrNo());
            }
        }
//---------------------------------------------------------------------------------------------------------------------------
        private void botResponse(string txt)
        {
            // Handle pending dialog states first -- 2nd step of the task conversation
            if (awaitingTaskConfirmation)
            {
                awaitingTaskConfirmation = false;
                awaitingTaskDetails = false;

                Activity activityBot = new Activity();
                UserTask taskBot = currentUserTask ?? (currentUserTask = new UserTask());
                string text = txt;
                addUserMessage(text);

                if (TaskValidator.IsYes(txt))
                {
                    addBotMessage(taskBot.listToString(taskBot.getTaskDetails()));
                    addBotMessage(taskBot.taskRequest());
                    addActivity(activityBot.getActivityDialogue(txt));
                    userType.Clear();
                    awaitingTaskDetails = true;
                    //awaitingTaskTitle = true;
                    return;
                }
                else if (TaskValidator.IsNo(txt))
                {
                    addBotMessage(taskBot.taskDecline());
                    addActivity(activityBot.getActivityDialogue(txt));

                    userType.Clear();
                    return;
                }
                else
                {
                    addBotMessage("Please answer 'yes' or 'no'.");
                    userType.Clear();
                    addActivity(activityBot.getActivityDialogue(txt));
                    awaitingTaskConfirmation = true;
                }

                return;
            }
            // Hadnle task details input -- 4th step of the task conversation
            if (awaitingTaskTitle)
            {
                if (TaskValidator.ValidateTaskTitle(txt, out string titleErr))
                {
                    // Valid title
                    awaitingTaskTitle = false;
                    //UserTask taskHandler = new UserTask();
                    UserTask taskHandler = currentUserTask ?? (currentUserTask = new UserTask());
                    Activity bot = new Activity();
                    addUserMessage(txt);
                    taskHandler.setUserTaskTitle(txt);
                    addBotMessage(taskHandler.userTaskDescription());
                    addActivity(bot.getActivityDialogue(txt));

                    userType.Clear();
                    awaitingTaskDescription = true;
                }
                else
                {
                    // Invalid title - show error
                    addBotMessage(titleErr);
                    userType.Clear();
                }
                return;
            }

            if (awaitingTaskDescription)
            {
                if (TaskValidator.ValidateTaskDescription(txt, out string descriptionErr))
                {
                    // Valid description
                    awaitingTaskDescription = false;
                    //UserTask taskHandler = new UserTask();
                    UserTask taskHandler = currentUserTask ?? (currentUserTask = new UserTask());
                    Activity bot = new Activity();
                    addUserMessage(txt);
                    taskHandler.setUserTaskDescription(txt);
                    addBotMessage(taskHandler.userReminderPrompt());
                    addActivity(bot.getActivityDialogue(txt));

                    userType.Clear();
                    wantsReminder = true;
                }
                else
                {
                    // Invalid description - show error
                    addBotMessage(descriptionErr);
                    userType.Clear();
                }
                return;
            }
            // A user can choose to either receive or not receive a reminder -- 5th step of the task conversation.
            if (wantsReminder)
            {
                addUserMessage(txt);
                if (TaskValidator.IsYes(txt))
                {
                    UserTask taskBot = currentUserTask ?? (currentUserTask = new UserTask());
                    Activity bot = new Activity();
                    addBotMessage(taskBot.userTaskReminder());
                    addActivity(bot.getActivityDialogue(txt));

                    // Clear the yes/no prompt flag so the next input is treated as the date
                    wantsReminder = false;
                    awaitingTaskReminder = true;
                    userType.Clear();

                }
                else if(TaskValidator.IsNo(txt))
                {
                    Activity bot = new Activity();
                    UserTask taskBot = currentUserTask ?? (currentUserTask = new UserTask());
                    addBotMessage(taskBot.userReminderDecline());
                    taskBot.setUserTaskReminder(null); // No reminder requested
                    taskBot.addTask();
                    // Clear the persisted task so the next add-flow starts fresh
                    currentUserTask = null;
                    addBotMessage(taskBot.taskSaved());
                    addBotMessage(taskBot.listToString(taskBot.getTaskDetails()));
                    addActivity(bot.getActivityDialogue(txt));

                    userType.Clear();
                    wantsReminder = false;
                }
                else
                {
                    addBotMessage("Pls reply with a yes or a no.");
                    wantsReminder = true;
                    userType.Clear();
                }
                return;
            }

            // Parse the user-provided reminder when we're awaiting the reminder input.
            // Only awaitingTaskReminder is required here (wantsReminder was used to prompt).
            if (awaitingTaskReminder)
            {
                if (TaskValidator.ValidateTaskReminder(txt, out string reminderErr))
                {
                    // Valid reminder according to validator
                    awaitingTaskReminder = false;
                    wantsReminder = false;
                    UserTask taskHandler = currentUserTask ?? (currentUserTask = new UserTask());
                    Activity bot = new Activity();
                    addUserMessage(txt);

                    // First try the validator's parser, then fall back to DateTime.TryParse for common formats
                    if (TaskValidator.TryParseTaskReminder(txt, out DateTime parsedReminder, out string parseErr))
                    {
                        taskHandler.setUserTaskReminder(parsedReminder);
                        taskHandler.addTask(); // add all task details to the list of tasks
                        // Clear the persisted task so the next add-flow starts fresh
                        currentUserTask = null;
                    }
                    else if (DateTime.TryParse(txt, out parsedReminder))
                    {
                        // Accept date-only or other common formats as a fallback
                        taskHandler.setUserTaskReminder(parsedReminder);
                        taskHandler.addTask();
                        currentUserTask = null;
                    }
                    else
                    {
                        // Both parsers failed: report the validator's parse error and ask again
                        addBotMessage(parseErr);
                        awaitingTaskReminder = true;
                        userType.Clear();
                        return;
                    }

                    addBotMessage(taskHandler.taskSaved());
                    addBotMessage(taskHandler.listToString(taskHandler.getTaskDetails()));
                    addActivity(bot.getActivityDialogue(txt));

                    userType.Clear();
                    return;
                }
                else
                {
                    // Invalid reminder - show error and keep flags so user can try again
                    wantsReminder = true;
                    awaitingTaskReminder = true;
                    addBotMessage(reminderErr);
                    userType.Clear();
                }
                return;
            }

            //For task deletion
            // Ensure (delete OR remove) AND task are present
            if (((txt.Contains("delete", StringComparison.OrdinalIgnoreCase) || txt.Contains("remove", StringComparison.OrdinalIgnoreCase))
                && txt.Contains("task", StringComparison.OrdinalIgnoreCase)))
            {
                awaitingTaskDelete = true;
                
                addUserMessage(txt);
                addBotMessage("Please provide the ID of the task you want to delete.");

                userType.Clear();
                return;
            }

            if (awaitingTaskDelete)
            {
                if (TaskValidator.ValidateTaskDeletion(txt, out string deleteErr))
                {
                    awaitingTaskDelete = false;
                    UserTask taskHandler = currentUserTask ?? (currentUserTask = new UserTask());
                    Activity bot = new Activity();
                    addUserMessage(txt);
                    int taskId = int.Parse(txt);

                    if (taskHandler.deleteTask(taskId))
                    {
                        addBotMessage($"Task with ID {taskId} has been deleted.");
                    }
                    else
                    {
                        addBotMessage($"No task found with ID {taskId}. Please check the ID and try again.");
                    }
                    addActivity(bot.getActivityDialogue(txt));

                    userType.Clear();
                }
                else
                {

                    awaitingTaskDelete = true;
                    addBotMessage(deleteErr);
                    userType.Clear();
                }
                return;
            }

            // 3rd step in the task conversation Dialog.
            if (awaitingTaskDetails)
            {
                awaitingTaskDetails = false;
                UserTask taskBot = currentUserTask ?? (currentUserTask = new UserTask());
                Activity activityBot = new Activity();
                addUserMessage(txt);

                if (TaskValidator.IsYes(txt))
                {

                    addBotMessage(taskBot.userTaskTitle());
                    addActivity(activityBot.getActivityDialogue(txt));
                    userType.Clear();

                    awaitingTaskTitle = true;
                    return;
                }
                else if (TaskValidator.IsNo(txt))
                {
                    addBotMessage(taskBot.taskDecline());
                    addActivity(activityBot.getActivityDialogue(txt));
                    userType.Clear();
                    return;
                }
                else
                {
                    addBotMessage("Please answer 'yes' or 'no'.");
                    userType.Clear();
                    addActivity(activityBot.getActivityDialogue(txt));
                    awaitingTaskDetails = true;
                }
            }

            //1st step in the quiz functionality
            if (awaitingQuizPrompt)
            {
                Activity bot = new Activity();
                awaitingQuizPrompt = false;
                string text = txt;
                addUserMessage(text);

                if (TaskValidator.IsYes(txt))
                {
                    
                    Quiz quizBot = new Quiz();
                    addBotMessage("How many questions would you like? I only have 25 in my storage.");

                    addActivity(bot.getActivityDialogue(txt));
                    awaitingQuestionCount = true;
                    userType.Clear();
                    return;
                }
                else if (TaskValidator.IsNo(txt))
                {
                    
                    addBotMessage("Bummer. Maybe next time!");
                    addActivity(bot.getActivityDialogue(txt));
                    userType.Clear();
                    return;
                }
                else
                {
                    awaitingQuizPrompt = true;
                    addActivity(bot.getActivityDialogue(txt));
                    addBotMessage("Please answer 'yes' or 'no'.");
                    userType.Clear();
                    return;
                }
            }
            //2nd step in the quiz functionality
            if (awaitingQuestionCount)
            {
                awaitingQuestionCount = false;
                Quiz quizBot = new Quiz();
                Activity bot = new Activity();

                string text = txt;
                addUserMessage(text);

                if (Quiz.countIsNumber(txt))
                {
                    addBotMessage($"Great! I'll prepare a quiz with {txt} questions for you.");
                    addActivity(bot.getActivityDialogue(txt));
                    Quiz.questionCount = int.Parse(txt);
                    addBotMessage(Quiz.answerFormat());

                    // Choose a question type (1 = multiple choice, 2 = true/false)
                    int qType = quizBot.questionType();
                    currentQuizQuestions = quizBot.getquizQuestions(qType);
                    if (currentQuizQuestions == null || currentQuizQuestions.Count == 0)
                    {
                        addBotMessage("Sorry, I couldn't prepare the quiz. Try again later.");
                        userType.Clear();
                        return;
                    }

                    // Initialize runtime counters and ask the first question
                    currentQuizIndex = 0;
                    quizScore = 0;
                    addBotMessage(currentQuizQuestions[currentQuizIndex].question);
                    awaitingQuizAnswers = true;
                    userType.Clear();
                    return;
                }
                else if (!Quiz.countIsNumber(txt))
                {
                    addBotMessage("Pls put in only digits between 1 and 25.");
                    addActivity(bot.getActivityDialogue(txt));

                    awaitingQuestionCount = true;
                    userType.Clear();
                    return;
                }
            }
                //3rd Step in the quiz functionality
            if (awaitingQuizAnswers)
            {
                Quiz quizBot = new Quiz();
                Activity bot = new Activity();

                string text = txt;
                addUserMessage(text);

                // Expect a single character answer
                if (Quiz.isCharacter(txt) && currentQuizQuestions != null && currentQuizIndex < currentQuizQuestions.Count)
                {
                    char userAns = char.ToLower(txt.Trim()[0]);
                    var current = currentQuizQuestions[currentQuizIndex];
                    char correct = char.ToLower(current.answer);

                    if (userAns == correct)
                    {
                        quizScore++;
                        addBotMessage(current.response); // response stored as correct response
                    }
                    else
                    {
                        addBotMessage($"Incorrect. The correct answer is {current.answer}.");
                    }
                    addActivity(bot.getActivityDialogue(txt));

                    // Move to next question or finish
                    currentQuizIndex++;
                    if (currentQuizIndex < currentQuizQuestions.Count)
                    {
                        addBotMessage(currentQuizQuestions[currentQuizIndex].question);
                        awaitingQuizAnswers = true;
                        userType.Clear();
                        return;
                    }
                    else
                    {
                        // Quiz complete
                        addBotMessage($"Quiz complete. You scored {quizScore} out of {currentQuizQuestions.Count}.");
                        addActivity(bot.getActivityDialogue(txt));
                        // Reset quiz state
                        currentQuizQuestions = null;
                        currentQuizIndex = 0;
                        quizScore = 0;
                        awaitingQuizAnswers = false;
                        userType.Clear();
                        return;
                    }
                }
                else
                {
                    addBotMessage("Please answer with a single letter (A, B, C, or D).");
                    addActivity(bot.getActivityDialogue(txt));
                    awaitingQuizAnswers = true;
                    userType.Clear();
                    return;
                }

            }

            if ((txt.Contains("worried", StringComparison.OrdinalIgnoreCase) || txt.Contains("sad", StringComparison.OrdinalIgnoreCase) || txt.Contains("happy", StringComparison.OrdinalIgnoreCase)) &&
                !(txt.Contains("scam", StringComparison.OrdinalIgnoreCase) || txt.Contains("privacy", StringComparison.OrdinalIgnoreCase) || txt.Contains("phishing", StringComparison.OrdinalIgnoreCase)))
            {
                Activity bot = new Activity();
                string text = txt;
                addUserMessage(text);
                addBotMessage(handleFeelings(txt));

                addActivity(bot.getActivityDialogue(txt));
                userType.Clear();
            }
            else if (txt.Contains("scam", StringComparison.OrdinalIgnoreCase) || txt.Contains("cyber", StringComparison.OrdinalIgnoreCase) || txt.Contains("privacy", StringComparison.OrdinalIgnoreCase)
                  || txt.Contains("more", StringComparison.OrdinalIgnoreCase) || txt.Contains("phishing", StringComparison.OrdinalIgnoreCase) || txt.Contains("ok", StringComparison.OrdinalIgnoreCase)
                  || txt.Contains("malware", StringComparison.OrdinalIgnoreCase) || txt.Contains("social security", StringComparison.OrdinalIgnoreCase) || txt.Contains("password", StringComparison.OrdinalIgnoreCase)
                  || txt.Contains("thank", StringComparison.OrdinalIgnoreCase))
            {

                arrayInfo bot = new arrayInfo();
                Activity activityBot = new Activity();
                string text = txt;
                addUserMessage(text);
                addBotMessage(bot.messageAndTip(txt));

                addActivity(activityBot.getActivityDialogue(txt));
                userType.Clear();
            }

            else if (txt.Contains("quiz", StringComparison.OrdinalIgnoreCase) || txt.Contains("test", StringComparison.OrdinalIgnoreCase))
            {
                Quiz quizBot = new Quiz();
                Activity activityBot = new Activity();
                string text = txt;
                addUserMessage(text);
                addBotMessage(quizBot.quizPrompt());

                addActivity(activityBot.getActivityDialogue(txt));
                awaitingQuizPrompt = true;
                userType.Clear();

            }

            else if ((txt.Contains("task", StringComparison.OrdinalIgnoreCase) || txt.Contains("job", StringComparison.OrdinalIgnoreCase))
                && !((txt.Contains("scam", StringComparison.OrdinalIgnoreCase) || txt.Contains("cyber", StringComparison.OrdinalIgnoreCase) || txt.Contains("privacy", StringComparison.OrdinalIgnoreCase)
                  || txt.Contains("more", StringComparison.OrdinalIgnoreCase) || txt.Contains("phishing", StringComparison.OrdinalIgnoreCase) || txt.Contains("ok", StringComparison.OrdinalIgnoreCase)
                  || txt.Contains("malware", StringComparison.OrdinalIgnoreCase) || txt.Contains("social security", StringComparison.OrdinalIgnoreCase) || txt.Contains("password", StringComparison.OrdinalIgnoreCase)
                  || txt.Contains("thank", StringComparison.OrdinalIgnoreCase))))
            {
                string msg = txt;
                addUserMessage(msg);
                addBotMessage(taskIntro());
                userType.Clear();

                awaitingTaskConfirmation = true; // wait for user's yes/no in the next input---1st step for takss.
                return;

            }
            else if ((txt.Equals("") || txt.Equals(null)) && firstNullMessage == false)
            {
                Activity bot = new Activity();
                firstNullMessage = true;
                anotherEmptyString = false;
                string text = txt;
                addUserMessage(text);
                addActivity(bot.getActivityDialogue(txt));
                addBotMessage(taskIntro());

                userType.Clear();
            }
            else if ((txt.Equals("") || txt.Equals(null)) && (!anotherEmptyString))
            {
                anotherEmptyString = true;
                arrayInfo bot = new arrayInfo();
                Activity activityBot = new Activity();
                string text = txt;
                addUserMessage(text);
                addBotMessage(bot.messageAndTip(txt));

                addActivity(activityBot.getActivityDialogue(txt));
                userType.Clear();
            }
            else
            {
                Activity activityBot = new Activity();
                string text = txt;
                addUserMessage(text);
                addBotMessage("A typo? I would appreciate it if you keep it Cyber Security related. Thank you.");
                addActivity(activityBot.getActivityDialogue(txt));

                userType.Clear();
            }
        }
        private string handleFeelings(string msg)
        {
            return Emotion.handleEmotion(msg);
        }

        // Part 3 changes to the form layout.
        bool expanding = true; // track state

        private void activityButton_Click(object sender, EventArgs e)
        {
            slideTimer.Start(); // start animation
        }

        //For a better Animation.
        private void slideTimer_Tick(object sender, EventArgs e)
        {
            if (expanding)
            {
                activityPanel.Width += 10; // grow step
                if (activityPanel.Width >= 150) // target width
                {
                    slideTimer.Stop();
                    expanding = false; // next time collapse
                }
            }
            else
            {
                activityPanel.Width -= 10; // shrink step
                if (activityPanel.Width <= 0)
                {
                    slideTimer.Stop();
                    expanding = true; // next time expand
                }
            }
        }
        public string taskIntro()
        {
            return "Wanna see what I can do? I can set task reminders. Do you want to proceed?";
        }
        
    }
}