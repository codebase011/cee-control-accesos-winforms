using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace CAPORTMSQL_v2_prueba
{
    public class FormBuscarSocio : Form
    {
        private readonly TextBox _txtBuscar = new TextBox();
        private readonly Button _btnBuscar = new Button();
        private readonly DataGridView _gridSocios = new DataGridView();
        private readonly PictureBox _picFoto = new PictureBox();
        private readonly Label _lblInfo = new Label();
        
        private string _server;
        private uint _port;
        private string _user;
        private string _password;
        private string _database;
        private string _rutaFotos;

        public FormBuscarSocio(string server, uint port, string user, string password, string database, string rutaFotos)
        {
            _server = server;
            _port = port;
            _user = user;
            _password = password;
            _database = database;
            _rutaFotos = rutaFotos;
            
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Buscar Socio por Nombre/Apellidos";
            ClientSize = new Size(1100, 600);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 500);

            var lblBuscar = new Label 
            { 
                Text = "Buscar por Nombre/Apellidos:", 
                AutoSize = true, 
                Location = new Point(16, 20) 
            };

            _txtBuscar.Location = new Point(200, 16);
            _txtBuscar.Width = 300;
            _txtBuscar.PlaceholderText = "Ingresa nombre o apellidos...";
            _txtBuscar.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    e.Handled = true;
                    _ = BuscarSociosAsync();
                }
            };

            _btnBuscar.Text = "Buscar";
            _btnBuscar.Location = new Point(510, 14);
            _btnBuscar.Size = new Size(80, 28);
            _btnBuscar.Click += async (_, _) => await BuscarSociosAsync();

            // DataGridView
            _gridSocios.Location = new Point(16, 55);
            _gridSocios.Size = new Size(880, ClientSize.Height - 75);
            _gridSocios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _gridSocios.AllowUserToAddRows = false;
            _gridSocios.AllowUserToDeleteRows = false;
            _gridSocios.ReadOnly = true;
            _gridSocios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridSocios.MultiSelect = false;
            _gridSocios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridSocios.RowHeadersVisible = false;
            _gridSocios.SelectionChanged += async (_, _) => await OnSelectionChanged();

            // PictureBox para foto
            _picFoto.Location = new Point(910, 55);
            _picFoto.Size = new Size(170, 200);
            _picFoto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _picFoto.SizeMode = PictureBoxSizeMode.Zoom;
            _picFoto.BorderStyle = BorderStyle.FixedSingle;
            _picFoto.BackColor = Color.LightGray;

            // Label info
            _lblInfo.Location = new Point(910, 265);
            _lblInfo.Size = new Size(170, ClientSize.Height - 285);
            _lblInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            _lblInfo.Font = new Font("Segoe UI", 9);
            _lblInfo.Text = "Selecciona un socio\npara ver su foto";

            Controls.AddRange(new Control[] 
            { 
                lblBuscar, _txtBuscar, _btnBuscar, _gridSocios, _picFoto, _lblInfo 
            });
        }

        private async Task BuscarSociosAsync()
        {
            if (string.IsNullOrWhiteSpace(_txtBuscar.Text))
            {
                MessageBox.Show("Ingresa al menos 3 caracteres para buscar", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_txtBuscar.Text.Trim().Length < 3)
            {
                MessageBox.Show("Ingresa al menos 3 caracteres", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _btnBuscar.Enabled = false;
            _btnBuscar.Text = "Buscando...";
            _lblInfo.Text = "Buscando...";

            try
            {
                var resultado = await Task.Run(() => BuscarEnBD(_txtBuscar.Text.Trim()));
                
                _gridSocios.DataSource = resultado;
                
                // Configurar columnas
                if (_gridSocios.Columns.Count > 0)
                {
                    _gridSocios.Columns["torn_codi"].HeaderText = "Código";
                    _gridSocios.Columns["torn_codi"].Width = 80;
                    _gridSocios.Columns["torn_chip"].HeaderText = "Chip";
                    _gridSocios.Columns["torn_chip"].Width = 80;
                    _gridSocios.Columns["torn_nomb"].HeaderText = "Nombre";
                    _gridSocios.Columns["torn_nomb"].Width = 200;
                    _gridSocios.Columns["torn_apel"].HeaderText = "Apellidos";
                    _gridSocios.Columns["torn_apel"].Width = 200;
                    _gridSocios.Columns["torn_acci"].HeaderText = "Acción";
                    _gridSocios.Columns["torn_acci"].Width = 150;
                    _gridSocios.Columns["torn_alia"].HeaderText = "Alias";
                    _gridSocios.Columns["torn_alia"].Width = 100;
                    _gridSocios.Columns["torn_foto"].Visible = false; // Ocultar columna foto
                }

                _lblInfo.Text = $"Encontrados:\n{resultado.Rows.Count} socios";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                _lblInfo.Text = "Error en búsqueda";
            }
            finally
            {
                _btnBuscar.Enabled = true;
                _btnBuscar.Text = "Buscar";
            }
        }

        private DataTable BuscarEnBD(string textoBuscar)
        {
            var dt = new DataTable();

            try
            {
                var builder = new MySqlConnectionStringBuilder
                {
                    Server = _server,
                    Port = _port,
                    UserID = _user,
                    Password = _password,
                    Database = _database,
                    ConnectionTimeout = 10
                };

                bool esChip = EsNumero(textoBuscar);
                string chipNormalizado = esChip ? NormalizarChip(textoBuscar) : "";

                string query = @"
                    SELECT 
                        torn_codi, torn_chip, torn_nomb, torn_apel, 
                        torn_acci, torn_alia, torn_foto
                    FROM g_torn01 
                    WHERE torn_nomb LIKE @buscar 
                       OR torn_apel LIKE @buscar
                       OR (@chip <> '' AND Right(CONCAT('000000',CAST(torn_chip AS CHAR)),6) = @chip)
                    ORDER BY torn_apel, torn_nomb
                    LIMIT 100";

                using var connection = new MySqlConnection(builder.ConnectionString);
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@buscar", $"%{textoBuscar}%");
                command.Parameters.AddWithValue("@chip", chipNormalizado);

                connection.Open();
                using var adapter = new MySqlDataAdapter(command);
                adapter.Fill(dt);
            }
            catch (Exception)
            {
                throw;
            }

            return dt;
        }

        private static bool EsNumero(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return false;
            }

            foreach (char c in texto.Trim())
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }

            return true;
        }

        private static string NormalizarChip(string chip)
        {
            if (string.IsNullOrWhiteSpace(chip))
            {
                return "";
            }

            chip = chip.Trim();
            if (chip.Length > 6)
            {
                return chip.Substring(chip.Length - 6, 6);
            }

            return chip.PadLeft(6, '0');
        }

        private async Task OnSelectionChanged()
        {
            if (_gridSocios.SelectedRows.Count == 0)
                return;

            var row = _gridSocios.SelectedRows[0];
            var nombreFoto = row.Cells["torn_foto"].Value?.ToString();
            var nombre = row.Cells["torn_nomb"].Value?.ToString();
            var apellidos = row.Cells["torn_apel"].Value?.ToString();
            var chip = row.Cells["torn_chip"].Value?.ToString();
            var accion = row.Cells["torn_acci"].Value?.ToString();

            _lblInfo.Text = $"Nombre:\n{nombre}\n\n" +
                           $"Apellidos:\n{apellidos}\n\n" +
                           $"Chip:\n{chip}\n\n" +
                           $"Acción:\n{accion}";

            // Cargar foto
            _picFoto.Image?.Dispose();
            _picFoto.Image = null;

            if (!string.IsNullOrEmpty(nombreFoto) && nombreFoto != "0")
            {
                await CargarFotoAsync(nombreFoto);
            }
        }

        private async Task CargarFotoAsync(string nombreFoto)
        {
            try
            {
                string urlFoto = _rutaFotos + nombreFoto;
                
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    var imageBytes = await client.GetByteArrayAsync(urlFoto);
                    
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        _picFoto.Image = Image.FromStream(ms);
                    }
                }
            }
            catch
            {
                _picFoto.Image = null;
            }
        }
    }
}
