using Lab04.Bai03;

namespace Lab04
{
    public partial class Lab04_Dashboard : Form
    {
        public Lab04_Dashboard()
        {
            InitializeComponent();
        }

        private void Btn_Bai03_Click(object sender, EventArgs e)
        {
            Bai03_Browser bai03 = new Bai03_Browser();
            bai03.Show();
        }
    }
}
