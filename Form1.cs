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
            // 【新加】每次計算前先清空 listBox1
            listBox1.Items.Clear();

            // 將商品金額文字轉成整數
            int price = int.Parse(textBox1.Text);

            // 將客人付款文字轉成整數
            int paid = int.Parse(textBox2.Text);

            // 計算找零金額
            int change = paid - price;

            // 判斷付款是否足夠
            if (change >= 0)
            {
                // 顯示應找零的金額
                label1.Text = "應找：" + change + " 元";

                // 【新加】宣告整數陣列，由大到小存放面額
                int[] money = { 1000, 500, 100, 50, 10 };

                // 【新加】用 for 迴圈依序檢查陣列裡的每一種面額
                for (int i = 0; i < money.Length; i++)
                {
                    // 【新加】用除法算出該面額需要幾張（或幾個）
                    int count = change / money[i];

                    // 【新加】用餘數算出找完該面額後剩下的錢
                    change = change % money[i];

                    // 【新加】判斷張數大於 0 才加到清單裡
                    if (count > 0)
                    {
                        // 【新加】將結果加入 listBox1，格式為「面額 元 × 張數」
                        listBox1.Items.Add(money[i] + " 元 × " + count);
                    }
                }
            }
            else
            {
                // 若付款不足，顯示提示訊息
                label1.Text = "付款金額不足！";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 清空商品金額輸入框
            textBox1.Clear();

            // 清空客人付款輸入框
            textBox2.Clear();

            // 清空面額張數清單
            listBox1.Items.Clear();

            // 將找零金額文字歸零
            label1.Text = "應找：0 元";

            // 將輸入游標移回商品金額輸入框，方便下一筆結帳
            textBox1.Focus();
        }
    }
}
