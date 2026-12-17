namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 每次計算前先清空 listBox1
            listBox1.Items.Clear();

            // 將商品金額文字轉成整數
            int price;

            // 將客人付款文字轉成整數
            int paid;

            // 用 int.TryParse 檢查兩個輸入框是否都是整數
            if (!int.TryParse(textBox1.Text, out price) || !int.TryParse(textBox2.Text, out paid))
            {
                // 若輸入不是數字，顯示提示訊息並結束計算
                label1.Text = "請輸入數字";
                return;
            }

            // 計算找零金額
            int change = paid - price;

            // 判斷付款是否足夠
            if (change >= 0)
            {
                // 顯示應找零的金額
                label1.Text = "應找：" + change + " 元";

                // 宣告整數陣列，由大到小存放面額
                int[] money = { 2000,1000,500,100, 50, 10,5,1 };

                // 用 for 迴圈依序檢查陣列裡的每一種面額
                for (int i = 0; i < money.Length; i++)
                {
                    // 用除法算出該面額需要幾張（或幾個）
                    int count = change / money[i];

                    // 用餘數算出找完該面額後剩下的錢
                    change = change % money[i];

                    // 判斷張數大於 0 才加到清單裡
                    if (count > 0)
                    {
                        // 將結果加入 listBox1，格式為「面額 元 × 張數」
                        listBox1.Items.Add(money[i] + " 元 × " + count);
                    }
                }
            }
            else
            {
                // 計算還缺多少錢（把負數變回正數）
                int lack = price - paid;

                // 在 label1 顯示缺多少元
                label1.Text = "付款金額不足，還差 " + lack + " 元！";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {          
            textBox1.Clear();
            
            textBox2.Clear();
            
            listBox1.Items.Clear();
            
            label1.Text = "應找：";
           
            textBox1.Focus();
        }
    }
}
