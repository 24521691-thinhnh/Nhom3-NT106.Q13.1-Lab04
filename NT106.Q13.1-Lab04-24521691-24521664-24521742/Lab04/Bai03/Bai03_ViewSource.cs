using System.Windows.Forms;

namespace Lab04.Bai03
{
    public partial class Bai03_ViewSource : Form
    {
        public Bai03_ViewSource(string htmlSource)
        {
            InitializeComponent();
            richTextBox1.Text = htmlSource;
        }
    }
}
