namespace ChatBot
{
    partial class messageInterface
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            userType = new TextBox();
            chatPanel = new FlowLayoutPanel();
            activityPanel = new FlowLayoutPanel();
            userStatus = new Label();
            activityButton = new Button();
            inputPanel = new Panel();
            slideTimer = new System.Windows.Forms.Timer(components);
            activityPanel.SuspendLayout();
            inputPanel.SuspendLayout();
            SuspendLayout();
            // 
            // userType
            // 
            userType.Cursor = Cursors.IBeam;
            userType.Dock = DockStyle.Fill;
            userType.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            userType.ForeColor = Color.Black;
            userType.Location = new Point(60, 0);
            userType.Name = "userType";
            userType.PlaceholderText = "Type Something. Press Enter to prompt the chat Bot.";
            userType.Size = new Size(450, 27);
            userType.TabIndex = 1;
            userType.TextAlign = HorizontalAlignment.Center;
            userType.KeyDown += userType_KeyDown;
            // 
            // chatPanel
            // 
            chatPanel.AutoScroll = true;
            chatPanel.BackColor = Color.FromArgb(30, 30, 30);
            chatPanel.BorderStyle = BorderStyle.Fixed3D;
            chatPanel.Dock = DockStyle.Fill;
            chatPanel.FlowDirection = FlowDirection.TopDown;
            chatPanel.Location = new Point(0, 0);
            chatPanel.Name = "chatPanel";
            chatPanel.Size = new Size(510, 463);
            chatPanel.TabIndex = 2;
            chatPanel.WrapContents = false;
            // 
            // activityPanel
            // 
            activityPanel.AutoScroll = true;
            activityPanel.BackColor = SystemColors.HotTrack;
            activityPanel.BorderStyle = BorderStyle.FixedSingle;
            activityPanel.Controls.Add(userStatus);
            activityPanel.Dock = DockStyle.Left;
            activityPanel.FlowDirection = FlowDirection.TopDown;
            activityPanel.Location = new Point(0, 0);
            activityPanel.MaximumSize = new Size(150, 1000);
            activityPanel.Name = "activityPanel";
            activityPanel.Padding = new Padding(10, 20, 10, 20);
            activityPanel.Size = new Size(0, 463);
            activityPanel.TabIndex = 0;
            // 
            // userStatus
            // 
            userStatus.BackColor = Color.AntiqueWhite;
            userStatus.Cursor = Cursors.No;
            userStatus.ForeColor = Color.Black;
            userStatus.Location = new Point(15, 25);
            userStatus.Margin = new Padding(5);
            userStatus.Name = "userStatus";
            userStatus.Size = new Size(120, 20);
            userStatus.TabIndex = 0;
            userStatus.Text = "User Name Info";
            userStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // activityButton
            // 
            activityButton.BackColor = SystemColors.Highlight;
            activityButton.Cursor = Cursors.Hand;
            activityButton.Dock = DockStyle.Left;
            activityButton.ForeColor = SystemColors.ControlText;
            activityButton.Location = new Point(0, 0);
            activityButton.Name = "activityButton";
            activityButton.Size = new Size(60, 60);
            activityButton.TabIndex = 2;
            activityButton.Text = "Logs";
            activityButton.UseVisualStyleBackColor = false;
            activityButton.Click += activityButton_Click;
            // 
            // inputPanel
            // 
            inputPanel.Controls.Add(userType);
            inputPanel.Controls.Add(activityButton);
            inputPanel.Dock = DockStyle.Bottom;
            inputPanel.Location = new Point(0, 463);
            inputPanel.Name = "inputPanel";
            inputPanel.Size = new Size(510, 60);
            inputPanel.TabIndex = 0;
            // 
            // slideTimer
            // 
            slideTimer.Interval = 10;
            slideTimer.Tick += slideTimer_Tick;
            // 
            // messageInterface
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(510, 523);
            Controls.Add(activityPanel);
            Controls.Add(chatPanel);
            Controls.Add(inputPanel);
            Name = "messageInterface";
            Text = "messageInterface";
            activityPanel.ResumeLayout(false);
            inputPanel.ResumeLayout(false);
            inputPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TextBox userType;
        private FlowLayoutPanel chatPanel;
        private Panel inputPanel;
        private Button activityButton;
        private System.Windows.Forms.Timer slideTimer;
        private Label userStatus;
        private FlowLayoutPanel activityPanel;
    }
}
