using System.Text.RegularExpressions;
using Lendei_Inmobiliaria.Api;
using Lendei_Inmobiliaria.Tools;

namespace Lendei_Inmobiliaria
{
    public partial class Login : Form
    {
        private Panel _overlay;
        private Label _overlayText;
        private ProgressBar _overlayBar;

        public Login()
        {
            InitializeComponent();
            Txt_password.UseSystemPasswordChar = true;
            Txt_password.PasswordChar = '•';
            CrearOverlayLoader();
        }

        private async void Btn_login_Click(object sender, EventArgs e)
        {
            try
            {
                Btn_login.Enabled = false;
                string email = Txt_user.Text.Trim();
                string password = Txt_password.Text.Trim();

                // Verificar correo válido 
                if (!IsMailValid(email))
                {
                    MessageBox.Show(
                        "Por favor, ingrese un correo electrónico válido.",
                        "Correo inválido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    Txt_user.Focus();
                    return;
                }

                // Verificar campos vacíos
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Ingresa correo y contraseña.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ShowLoader("Iniciando sesíón...");
                // Enviar datos al Api
                string jwt = await ApiClient.LoginAsync(email, password);
                if (jwt != null)
                {
                    this.Hide();
                    IU.Index index = new IU.Index(jwt);
                    index.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo iniciar sesión.\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Btn_login.Enabled = true;
                HideLoader();
            }
        }

        private static bool IsMailValid(string email)
        {
            string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, patron, RegexOptions.IgnoreCase);
        }

        private void CrearOverlayLoader()
        {
            _overlay = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(120, 0, 0, 0),
                Visible = false
            };

            var caja = new Panel
            {
                BackColor = Color.White,
                Padding = new Padding(16),
                Width = 280,
                Height = 110
            };

            _overlayText = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 36,
                Text = "Procesando...",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(Font.FontFamily, 10, FontStyle.Bold)
            };

            _overlayBar = new ProgressBar
            {
                Dock = DockStyle.Bottom,
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 35
            };

            caja.Controls.Add(_overlayBar);
            caja.Controls.Add(_overlayText);

            _overlay.Controls.Add(caja);
            _overlay.Resize += (_, __) =>
            {
                caja.Left = (_overlay.Width - caja.Width) / 2;
                caja.Top = (_overlay.Height - caja.Height) / 2;
            };

            this.Controls.Add(_overlay);
            _overlay.BringToFront();
        }

        private void ShowLoader(string mensaje = "Procesando...")
        {
            _overlayText.Text = mensaje;
            _overlay.Visible = true;
            this.UseWaitCursor = true;
            Application.DoEvents();
        }

        private void HideLoader()
        {
            _overlay.Visible = false;
            this.UseWaitCursor = false;
        }

        private void Lb_cerrar_Click(object sender, EventArgs e)
        {
            using (ModalDialog frm = new ModalDialog())
            {
                DialogResult result = frm.ShowDialog();
                if (result == DialogResult.Yes)
                {
                    Application.Exit();
                }
            }
        }
    }
}
