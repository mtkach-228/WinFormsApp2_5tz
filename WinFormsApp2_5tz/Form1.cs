namespace WinFormsApp2_5tz
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close(); this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            numericUpDown3.Value = 0;
            numericUpDown4.Value = 0;
            numericUpDown5.Value = 0;
            numericUpDown6.Value = 0;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Розрахунок суми (перевір назви своїх NumericUpDown, зазвичай це numericUpDown1, 2 і т.д.)
            decimal total = (numericUpDown1.Value * 120) + (numericUpDown2.Value * 100) + (numericUpDown3.Value * 60) +
                           (numericUpDown4.Value * 40) + (numericUpDown5.Value * 50) + (numericUpDown6.Value * 60);

            MessageBox.Show("Загальна вартість замовлення: " + total.ToString() + " грн"); decimal suma = (numericUpDown1.Value * 120) + (numericUpDown2.Value * 100) + (numericUpDown3.Value * 60) +
               (numericUpDown4.Value * 40) + (numericUpDown5.Value * 50) + (numericUpDown6.Value * 60);

            MessageBox.Show("Загальна вартість замовлення: " + suma.ToString() + " грн");
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
