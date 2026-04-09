using JSONForm;
using XMLForm;

namespace MajorForm
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnForJson_Click(object sender, EventArgs e)
        {
            this.Hide();
            var form = new FormForJSON();
            form.ShowDialog();
        }

        private void btnForXml_Click(object sender, EventArgs e)
        {
            this.Hide();
            var form = new FormForXML();
            form.ShowDialog();
        }
    }
}