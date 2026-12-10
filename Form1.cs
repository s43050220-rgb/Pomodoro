namespace Pomodoro
{
    public partial class Form1 : Form
    {
        int seconds = 1800; // 宣告整數變數，初始為25分鐘
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tmrCount.Start(); // 開始計時
            lblMsg.Text = ""; // 清空提醒文字
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            tmrCount.Stop(); // 暫停計時
        }

        private void label1_Click(object sender, EventArgs e)
        {
            lblTime.Text = "30:00"; 
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            tmrCount.Stop(); // 停止計時
            seconds = 1800; // 恢復25分鐘
            lblTime.Text = "30:00"; // 顯示初始時間
            lblMsg.Text = ""; // 清空提醒文字
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (seconds > 0) // 如果剩餘秒數大於0
            {
                seconds--; // 剩餘秒數減1

                lblTime.Text = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00"); // 顯示分:秒
            }

            if (seconds == 0) // 如果時間歸零
            {
                tmrCount.Stop(); // 停止計時
                lblMsg.Text = "時間到，休息一下！"; // 顯示提醒文字
            }
        }
    }
}
