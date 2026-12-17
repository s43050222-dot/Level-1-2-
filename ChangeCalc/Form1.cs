namespace ChangeCalc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPrice.Text, out int price) ||!int.TryParse(txtPaid.Text, out int paid))
            {
                MessageBox.Show("請輸入數字");
                if (!int.TryParse(txtPrice.Text, out _))
                {
                    txtPrice.Clear();
                }//商品金額，是不是數字，不是->清空輸入
                if (!int.TryParse(txtPaid.Text, out _))
                {
                    txtPaid.Clear();
                }// 客人付款，是不是數字，不是->清空輸入
                return;
            }//商品金額和客人付款，是不是數字，是->轉整數，不是->"請輸入數字"
            int change = paid - price; // 計算找多少錢
            if (change >= 0) // 確認給的錢夠不夠
            {
                lblChange.Text = "應找：" + change + " 元"; // 顯示找多少錢
            } // 結束判斷
            if (change < 0) // 給的錢不夠
            {
                lblChange.Text = "付款不足，還差：" + (-change) + " 元"; // 還差多少錢
            } // 結束判斷
            lstDetail.Items.Clear(); //清空客人點單

            if (change >= 0) //付款夠了才算錢
            {
                int[] denominations = {2000, 1000,500, 100, 50, 10, 5, 1 }; // 有什麼錢，大->小
                int remaining = change; // 還沒找的錢

                for (int i = 0; i < denominations.Length; i++) //算錢，面額大->小
                {
                    int count = remaining / denominations[i]; // 每種面額要幾張
                    remaining = remaining % denominations[i]; // 還剩多少錢要換更小的面額

                    if (count > 0) //面額有再顯示
                    {
                        lstDetail.Items.Add(denominations[i] + " 元 × " + count); //面額和張數加到listbox
                    } //算張數結束
                } //算錢結束
            } //付款判斷結束
        }

        private void btnClr_Click(object sender, EventArgs e)
        {
            lstDetail.Items.Clear(); // 清除找零明細
            txtPrice.Clear(); // 清空商品金額
            lblChange.Text = "應找：0 元"; // 將應找金額歸零
            txtPaid.Clear(); // 將客人付款清空
        }
    }
}
