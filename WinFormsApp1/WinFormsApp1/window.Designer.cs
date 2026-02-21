namespace WinFormsApp1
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
            components = new System.ComponentModel.Container();
            button1 = new Button();
            button2 = new Button();
            timer = new System.Windows.Forms.Timer(components);
            label = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Silver;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.White;
            button1.FlatAppearance.MouseDownBackColor = Color.Gray;
            button1.FlatAppearance.MouseOverBackColor = Color.LightGray;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("IBM Plex Mono", 15F);
            button1.Location = new Point(100, 125);
            button1.Name = "button1";
            button1.Size = new Size(425, 225);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = false;
            button1.Click += LeftButtonClick;
            button1.MouseEnter += LeftButtonEnter;
            button1.MouseLeave += LeftButtonLeave;
            // 
            // button2
            // 
            button2.BackColor = Color.Silver;
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderColor = Color.White;
            button2.FlatAppearance.MouseDownBackColor = Color.Gray;
            button2.FlatAppearance.MouseOverBackColor = Color.LightGray;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("IBM Plex Mono", 15F);
            button2.Location = new Point(700, 125);
            button2.Name = "button2";
            button2.Size = new Size(425, 225);
            button2.TabIndex = 1;
            button2.UseVisualStyleBackColor = false;
            button2.Click += RightButtonClick;
            button2.MouseEnter += RightButtonEnter;
            button2.MouseLeave += RightButtonLeave;
            // 
            // timer
            // 
            timer.Enabled = true;
            timer.Interval = 700;
            timer.Tick += timer_Tick;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("IBM Plex Mono", 10F);
            label.ForeColor = SystemColors.ControlDarkDark;
            label.Location = new Point(475, 425);
            label.Name = "label";
            label.Size = new Size(275, 100);
            label.TabIndex = 2;
            label.Text = "Press any button\r\n\r\n\r\n";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1225, 600);
            Controls.Add(label);
            Controls.Add(button2);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            Text = "Кнопки";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private System.Windows.Forms.Timer timer;
        private Label label;
    }
}
