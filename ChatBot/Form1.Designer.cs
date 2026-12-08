namespace ChatBot
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            logoArt = new RichTextBox();
            labelIntro = new Label();
            next = new Button();
            exit = new Button();
            SuspendLayout();
            // 
            // logoArt
            // 
            logoArt.BackColor = Color.White;
            logoArt.BorderStyle = BorderStyle.None;
            logoArt.Font = new Font("Consolas", 7F);
            logoArt.Location = new Point(229, 12);
            logoArt.Name = "logoArt";
            logoArt.ReadOnly = true;
            logoArt.ScrollBars = RichTextBoxScrollBars.None;
            logoArt.Size = new Size(350, 140);
            logoArt.TabIndex = 0;
            logoArt.Text = "";
            logoArt.WordWrap = false;
            logoArt.TextChanged += richTextBox1_TextChanged;
            // 
            // labelIntro
            // 
            labelIntro.AutoSize = true;
            labelIntro.BackColor = SystemColors.Control;
            labelIntro.BorderStyle = BorderStyle.Fixed3D;
            labelIntro.Font = new Font("Arial Narrow", 49.8000031F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelIntro.Location = new Point(231, 223);
            labelIntro.Name = "labelIntro";
            labelIntro.Size = new Size(348, 100);
            labelIntro.TabIndex = 1;
            labelIntro.Text = "Welcome.";
            labelIntro.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // next
            // 
            next.BackColor = Color.FromArgb(192, 192, 255);
            next.Location = new Point(584, 366);
            next.Name = "next";
            next.Size = new Size(94, 29);
            next.TabIndex = 2;
            next.Text = "NEXT";
            next.UseVisualStyleBackColor = false;
            next.Click += button1_Click;
            // 
            // exit
            // 
            exit.BackColor = Color.Red;
            exit.ForeColor = SystemColors.ButtonHighlight;
            exit.Location = new Point(100, 366);
            exit.Name = "exit";
            exit.Size = new Size(94, 29);
            exit.TabIndex = 3;
            exit.Text = "EXIT";
            exit.UseVisualStyleBackColor = false;
            exit.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(exit);
            Controls.Add(next);
            Controls.Add(labelIntro);
            Controls.Add(logoArt);
            Name = "Form1";
            Text = "Cyber Security Bot";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox logoArt;
        private Label labelIntro;
        private Button next;
        private Button exit;
    }
}
