using MetroFramework.Forms;

namespace Lendei_Inmobiliaria.IU
{
    public partial class Splash : Form
    {
        public Splash()
        {
            InitializeComponent();
        }

        public void SetStatus(string text)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => SetStatus(text)));
                return;
            }
            LblLoading.Text = text;

            if (PbarSplash.Value + 25 <= PbarSplash.Maximum)
            {
                PbarSplash.Value += 25;
            }
            else
            {
                PbarSplash.Value = PbarSplash.Maximum; // no se pasa de 100
            }
        }
    }
}
