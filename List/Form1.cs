namespace List
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int[] price = new int[] { 100, 75, 25, 200, 150, 15 };
        int sum = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] list1 = new string[] { "沙拉油", "肥皂", "果汁", "酒精", "輕便雨衣", "茶葉蛋" };
            CboItem.Items.AddRange(list1);
            for (int i = 1; i <= 10; i++)
                CboNum.Items.Add($"{i}");
            CboNum.DropDownStyle = ComboBoxStyle.DropDownList;
            CboItem.SelectedIndex = 0;
            CboNum.SelectedIndex = 0;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            LstList.Items.Add($" {CboItem.Text} 單價 {priceBox1.Text} 數量 {CboNum.Text} ");
            if (CboItem.FindString(CboItem.Text) == -1)
                CboItem.Items.Add(CboItem.Text);
            sum += price[CboItem.SelectedIndex] * Convert.ToInt32(CboNum.Text);
        }

        private void BtnCls_Click(object sender, EventArgs e)
        {
            LstList.Items.Clear();
            sum = 0;
        }
         
        private void CboItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CboItem.SelectedIndex == 0)
            {
                priceBox1.Text = $"{price[0]}";
            }
            else if (CboItem.SelectedIndex == 1)
            {
                priceBox1.Text = $"{price[1]}";
            }
            else if (CboItem.SelectedIndex == 2)
            {
                priceBox1.Text = $"{price[2]}";
            }
            else if (CboItem.SelectedIndex == 3)
            {
                priceBox1.Text = $"{price[3]}";
            }
            else if (CboItem.SelectedIndex == 4)
            {
                priceBox1.Text = $"{price[4]}";
            }
            else if (CboItem.SelectedIndex == 5)
            {
                priceBox1.Text = $"{price[5]}";
            }
            else if (CboItem.SelectedIndex == 6)
            {
                priceBox1.Text = $"{price[6]}";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label4.Text = $"{sum}";
        }
    }
}