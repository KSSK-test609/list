namespace List
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] list1 = new string[] { "¨F©Ôªo", "ªÎ¨m", "ªG¥Ä", "°sºë", "»´«K«B¦ç" , "¯ù¸­³J"};
            CboItem.Items.AddRange(list1);
            for (int i = 1; i <= 10; i++)
                CboNum.Items.Add($"{i}");
            CboNum.DropDownStyle = ComboBoxStyle.DropDownList;
            CboItem.SelectedIndex = 1;
            CboNum.SelectedIndex = 1;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            LstList.Items.Add($" {CboItem.Text} ¼Æ¶q {CboNum.Text} ");
            if (CboItem.FindString(CboItem.Text) == -1)
                CboItem.Items.Add(CboItem.Text);
        }

        private void BtnCls_Click(object sender, EventArgs e)
        {
            LstList.Items.Clear();
        }


    }
}