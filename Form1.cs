namespace Pomodoro
{
    public partial class Form1 : Form
    {

        int seconds = 1500;// 宣告整數變數，初始為25分鐘
        int mode = 0;
        public Form1()
        {
            InitializeComponent();
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblMsg.Text = ""; // 清空提醒文字
            btnPause.Text = "暫停"; // 按鈕顯示暫停
            tmrCount.Start(); // 開始計時
            lblMsg.Text = ""; // 清空提醒文字
            btnPause.Text = "暫停"; // 按鈕顯示暫停
            seconds--; // 立刻減少1秒
            lblTime.Text = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00"); // 更新時間
            tmrCount.Start(); // 開始計時

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (tmrCount.Enabled == true) // 如果正在計時
            {
                tmrCount.Stop(); // 停止計時
                btnPause.Text = "繼續"; // 按鈕改成繼續
            }
            else // 如果目前沒有計時
            {
                if (seconds > 0) // 如果剩餘秒數大於0
                {
                    seconds--; // 立刻減少1秒
                    lblTime.Text = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00"); // 更新時間
                    tmrCount.Start(); // 繼續計時
                    btnPause.Text = "暫停"; // 按鈕改回暫停
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            lblTime.Text = "25:00";
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            tmrCount.Stop(); // 停止計時
            seconds = 1500; // 恢復30分鐘
            mode = 0; // 回到讀書模式
            lblTime.Text = "25:00"; // 顯示25分鐘
            lblMsg.Text = ""; // 清空提醒
            btnPause.Text = "暫停"; // 按鈕恢復成暫停
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (seconds > 0) // 如果秒數大於0
            {
                seconds--; // 每秒減少1秒
                lblTime.Text = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00"); // 顯示時間
            }

            if (seconds == 0 && mode == 0) // 如果讀書時間結束
            {
                mode = 1; // 切換成休息模式
                seconds = 300; // 設定5分鐘休息時間
                lblMsg.Text = "讀書時間到！休息一下！"; // 顯示提醒
                lblTime.Text = "05:00"; // 顯示5分鐘
            }

            if (seconds == 0 && mode == 1) // 如果休息時間結束
            {
                tmrCount.Stop(); // 停止計時
                lblMsg.Text = "休息結束，繼續讀書！"; // 顯示提醒
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            seconds = 1500; // 設定25分鐘
            lblTime.Text = "25:00"; // 一開始顯示25:00
        }
    }
}
