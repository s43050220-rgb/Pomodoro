namespace Pomodoro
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
            btnStart = new Button();
            btnPause = new Button();
            btnReset = new Button();
            lblTime = new Label();
            lblMsg = new Label();
            tmrCount = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new Point(301, 235);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(75, 23);
            btnStart.TabIndex = 0;
            btnStart.Text = "開始";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += button1_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(429, 235);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(75, 23);
            btnPause.TabIndex = 1;
            btnPause.Text = "暫停";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += button1_Click_1;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(547, 235);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(75, 23);
            btnReset.TabIndex = 2;
            btnReset.Text = "重設";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += button1_Click_2;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Microsoft JhengHei UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            lblTime.Location = new Point(412, 107);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(107, 44);
            lblTime.TabIndex = 3;
            lblTime.Text = "30:00";
            lblTime.Click += label1_Click;
            // 
            // lblMsg
            // 
            lblMsg.AutoSize = true;
            lblMsg.Location = new Point(440, 344);
            lblMsg.Name = "lblMsg";
            lblMsg.Size = new Size(55, 15);
            lblMsg.TabIndex = 4;
            lblMsg.Text = "提醒文字";
            lblMsg.Click += label2_Click;
            // 
            // tmrCount
            // 
            tmrCount.Interval = 1000;
            tmrCount.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1089, 450);
            Controls.Add(lblMsg);
            Controls.Add(lblTime);
            Controls.Add(btnReset);
            Controls.Add(btnPause);
            Controls.Add(btnStart);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStart;
        private Button btnPause;
        private Button btnReset;
        private Label lblTime;
        private Label lblMsg;
        private System.Windows.Forms.Timer tmrCount;
    }
}
