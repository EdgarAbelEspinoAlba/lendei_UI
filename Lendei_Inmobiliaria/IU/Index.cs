using Lendei_Inmobiliaria.Api;
using Lendei_Inmobiliaria.Model;

namespace Lendei_Inmobiliaria.IU
{
    public partial class Index : Form
    {
        private readonly string _jwt;
        private Panel _overlay;
        private Label _overlayText;
        private ProgressBar _overlayBar;
        private Client _client;
        private bool _IsUpdateClient;

        public Index(string jwt)
        {
            InitializeComponent();
            _jwt = jwt;
            this.Load += Index_LoadAsync;
            CrearOverlayLoader();
            HideMenuClient();
            TxtNss.MaxLength = 11;
            TxtInfonavit.MaxLength = 10;
            TxtRfc.MaxLength = 13;
            TxtCurp.MaxLength = 18;
        }

        private async void Index_LoadAsync(object sender, EventArgs e)
        {
            try
            {
                ShowLoader();
                var user = await ApiClient.GetUserAsync(_jwt);
                LbUser.Text = user.name;
                Txt_search.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error :.\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideLoader();
            }
        }

        private void Btn_Logout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            this.Hide();
            login.Show();
        }

        private async void BtnSearchClient_Click(object sender, EventArgs e)
        {
            try
            {
                ShowLoader("Buscando cliente...");
                _client = await ApiClient.SearchClientAsync(_jwt, Txt_search.Text);
                if (_client != null)
                {
                    PanelClient.Visible = true;
                    LbNameClient.Text = $"{_client.Nombre.ToUpper()} {_client.Paterno.ToUpper()} {_client.Materno.ToUpper()}";
                    LbInfonavit.Text = _client.Infonavit.ToString("N2");
                    LbDebts.Text = _client.Adeudo.ToString("N2");
                    _IsUpdateClient = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                HideLoader();
            }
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

        private async void BtnSaveClient_Click(object sender, EventArgs e)
        {
            try
            {
                var client = SetClient();
                if (client != null)
                {
                    if (_IsUpdateClient)
                    {
                        var responde = await ApiClient.UpdateClientAsync(_jwt, client);
                        if (responde != null)
                        {
                            MessageBox.Show(client.nombre + " ha sido modificado correctamente");
                        }
                        else
                        {
                            MessageBox.Show("Error");
                        }
                        HideMenuClient();
                        ClearData();
                    }
                    else
                    {
                        var responde = await ApiClient.CreateClientAsync(client);
                        if (responde)
                        {
                            MessageBox.Show(client.nombre + " agregado correctamente");
                            HideMenuClient();
                            ClearData();
                        }
                        else
                        {
                            MessageBox.Show("Ha ocurrido un error, contacte a soporte.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnAddClient_Click(object sender, EventArgs e)
        {
            ShowMenuClient();
            _IsUpdateClient = false;
        }

        private void BtnModifyClient_Click(object sender, EventArgs e)
        {
            ShowMenuClient();
            TxtNss.Text = _client?.Nss ?? string.Empty;
            TxtInfonavit.Text = _client?.Credito ?? string.Empty;
            TxtRfc.Text = _client?.Rfc ?? string.Empty;
            TxtCurp.Text = _client?.Curp ?? string.Empty;
            TxtName.Text = _client?.Nombre ?? string.Empty;
            TxtPaternal.Text = _client?.Paterno ?? string.Empty;
            TxtMaternal.Text = _client?.Materno ?? string.Empty;
            MskTxtBirth.Text = _client?.Nacimiento.ToString();
            TxtStreet.Text = _client?.Calle ?? string.Empty;
            TxtInt.Text = _client?.Interior ?? string.Empty;
            TxtExt.Text = _client?.Exterior ?? string.Empty;
            TxtColonia.Text = _client?.Colonia ?? string.Empty;
            TxtCity.Text = _client?.Ciudad ?? string.Empty;
            TxtState.Text = _client?.Estado ?? string.Empty;
            TxtCp.Text = _client?.Cp ?? string.Empty;
            TxtPhoneHome.Text = _client?.Telefono ?? string.Empty;
            TxtCellphone.Text = _client?.Celular ?? string.Empty;
            TxtEmail.Text = _client?.Email ?? string.Empty;
            TxtPassword.Text = _client?.Password ?? string.Empty;
            TxtInfonavitDebt.Text = _client?.Adeudo.ToString("N2");
            TxtDebtWater.Text = _client?.Agua.ToString("N2");
            TxtDebtLight.Text = _client?.Luz.ToString("N2");
            TxtDebtPredial.Text = _client?.Predial.ToString("N2");
            TxtCreditInfonavit.Text = _client?.Infonavit.ToString("N2");
            TxtOtherBill.Text = _client?.Gastos.ToString("N2");
        }

        private void ShowMenuClient()
        {
            PanelAddClient.Visible = true;
            PanelSearchClient.Visible = false;
            if (_IsUpdateClient)
            {
                BtnSaveClient.Text = "MODIFICAR CLIENTE";
            }
            else
            {
                BtnSaveClient.Text = "REGISTAR CLIENTE";
            }
        }

        private void HideMenuClient()
        {
            PanelAddClient.Visible = false;
            PanelSearchClient.Visible = true;
        }

        private ClientDto SetClient()
        {
            return new ClientDto
            {
                nss = TxtNss.Text.Trim(),
                credito = TxtInfonavit.Text.Trim(),
                rfc = TxtRfc.Text.Trim().ToUpper(),
                curp = TxtCurp.Text.Trim().ToUpper(),
                nombre = TxtName.Text.ToUpper(),
                paterno = TxtPaternal.Text.ToUpper(),
                materno = TxtMaternal.Text.ToUpper(),
                nacimiento = Convert.ToDateTime(MskTxtBirth.Text),
                calle = TxtStreet.Text.ToUpper(),
                interior = TxtInt.Text.Trim(),
                exterior = TxtExt.Text.Trim(),
                colonia = TxtColonia.Text.ToUpper(),
                ciudad = TxtCity.Text.ToUpper(),
                estado = TxtState.Text.ToUpper(),
                cp = TxtCp.Text,
                telefono = TxtPhoneHome.Text,
                celular = TxtCellphone.Text,
                email = TxtEmail.Text.Trim(),
                password = TxtPassword.Text,
                adeudo = TxtInfonavitDebt.Text.Replace(",", ""),
                agua = TxtDebtWater.Text.Replace(",", ""),
                luz = TxtDebtLight.Text.Replace(",", ""),
                predial = TxtDebtPredial.Text.Replace(",", ""),
                infonavit = TxtCreditInfonavit.Text.Replace(",", ""),
                gastos = TxtOtherBill.Text.Replace(",", ""),
            };
        }

        private void ClearClient()
        {
            TxtNss.Text = string.Empty;
            TxtInfonavit.Text = string.Empty;
            TxtRfc.Text = string.Empty;
            TxtCurp.Text = string.Empty;
            TxtName.Text = string.Empty;
            TxtPaternal.Text = string.Empty;
            TxtMaternal.Text = string.Empty;
            MskTxtBirth.Text = string.Empty;
            TxtStreet.Text = string.Empty;
            TxtInt.Text = string.Empty;
            TxtExt.Text = string.Empty;
            TxtColonia.Text = string.Empty;
            TxtCity.Text = string.Empty;
            TxtState.Text = string.Empty;
            TxtCp.Text = string.Empty;
            TxtPhoneHome.Text = string.Empty;
            TxtCreditInfonavit.Text = string.Empty;
            TxtEmail.Text = string.Empty;
            TxtPassword.Text = string.Empty;
            TxtInfonavitDebt.Text = "$0.00";
            TxtDebtWater.Text = "$0.00";
            TxtDebtLight.Text = "$0.00";
            TxtDebtPredial.Text = "$0.00";
            TxtCreditInfonavit.Text = "$0.00";
            TxtOtherBill.Text = "$0.00";
        }

        private void MskTxtBirth_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
        {
            if (!e.IsValidInput)
            {
                MessageBox.Show("La fecha ingresada no es válida. Formato requerido: DD-MM-YYYY");
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        private void ClearData()
        {
            Txt_search.Text = string.Empty;
            Txt_search.Focus();
            PanelClient.Visible = false;
            _client = new Client();
            ClearClient();
            HideMenuClient();
        }

        private void TxtNss_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtInfonavit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void MskTxtBirth_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtInt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtExt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtCp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtPhoneHome_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtCellphone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtInfonavitDebt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtDebtWater_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtDebtLight_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtDebtPredial_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtCreditInfonavit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtOtherBill_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
