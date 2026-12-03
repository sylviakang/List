namespace List
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<int>  price = new List<int> { 50, 30, 25, 100, 80, 15 };

        int total = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
            string[] list1 = new string[] { "沙拉油", "肥皂", "果汁", "酒精", "輕便雨衣", "茶葉蛋" };
          
            CboItem.Items.AddRange(list1);
            for (int i = 1; i <= 10; i++)
                CboNum.Items.Add($"{i}");
            CboNum.DropDownStyle = ComboBoxStyle.DropDownList;
            CboItem.SelectedIndex = 1;
            CboNum.SelectedIndex = 1;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            LstList.Items.Add($" {CboItem.Text} 單價{textBox1.Text} 數量 {CboNum.Text} ");
            if (CboItem.FindString(CboItem.Text) == -1)
            {
                CboItem.Items.Add(CboItem.Text);
                price.Add(Convert.ToInt32(textBox1.Text));
            }
                
            total += Convert.ToInt32(textBox1.Text) * Convert.ToInt32(CboNum.Text);
        }

        private void BtnCls_Click(object sender, EventArgs e)
        {
            LstList.Items.Clear();
            total=0;
        }

        private void CboItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Text = price[CboItem.SelectedIndex].ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label4.Text = $"應付：{total} 元";
        }
    }
}