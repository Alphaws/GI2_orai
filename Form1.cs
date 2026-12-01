namespace GI2_orai
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtNev.Text = "Szeness Imre";
        }

        private void btnEllenoriz_Click(object sender, EventArgs e)
        {
            bool isNevKitoltve = !string.IsNullOrWhiteSpace(txtNev.Text);
            bool isSzabalyzatElfogadva = checkBox1.Checked;

            string hibaUzenet = "Minden rendben !";
            if (!isNevKitoltve && !isSzabalyzatElfogadva)
            {
                hibaUzenet = "A név mező kitöltése és a szabályzat elfogadása kötelező!";
            }
            else if (!isNevKitoltve)
            {
                hibaUzenet = "A név mező kitöltése kötelező!";
            }
            else if (!isSzabalyzatElfogadva)
            {
                hibaUzenet = "A szabályzat elfogadása kötelező!";
            }

            string boxTitle = "Ellenőrzés eredménye";
            MessageBox.Show(hibaUzenet, boxTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
