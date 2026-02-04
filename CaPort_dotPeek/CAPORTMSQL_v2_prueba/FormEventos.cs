using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace CAPORTMSQL_v2_prueba
{
    public class FormEventos : Form
    {
        private readonly DateTimePicker _dtpFecha = new DateTimePicker();
        private readonly TextBox _txtFiltroNombre = new TextBox();
        private readonly Button _btnBuscar = new Button();
        private readonly Button _btnHoy = new Button();
        private readonly DataGridView _gridEventos = new DataGridView();
        private readonly Panel _panelDetalle = new Panel();
        private readonly PictureBox _picFoto = new PictureBox();
        private readonly Label _lblNombre = new Label();
        private readonly Label _lblAccion = new Label();
        private readonly Label _lblChip = new Label();
        private readonly Button _btnCopiarChip = new Button();
        private readonly Label _lblCuota = new Label();
        private readonly Label _lblCuotaEntrada = new Label();
        private readonly Label _lblAvisos = new Label();
        private readonly Label _lblAccesoGym = new Label();
        private readonly Button _btnIrFicha = new Button();
        private readonly Label _lblTotal = new Label();
        
        private string _chipActual = "";
        private string _accionActual = "";
        
        // Conexión LOCAL (eventos)
        private string _serverLocal;
        private uint _portLocal;
        private string _userLocal;
        private string _passwordLocal;
        private string _databaseLocal;
        
        // Conexión REMOTA (socios)
        private string _serverRemoto;
        private uint _portRemoto;
        private string _userRemoto;
        private string _passwordRemoto;
        private string _databaseRemoto;
        
        private string _rutaFotos;

        public FormEventos(
            string serverLocal, uint portLocal, string userLocal, string passwordLocal, string databaseLocal,
            string serverRemoto, uint portRemoto, string userRemoto, string passwordRemoto, string databaseRemoto,
            string rutaFotos)
        {
            _serverLocal = serverLocal;
            _portLocal = portLocal;
            _userLocal = userLocal;
            _passwordLocal = passwordLocal;
            _databaseLocal = databaseLocal;
            
            _serverRemoto = serverRemoto;
            _portRemoto = portRemoto;
            _userRemoto = userRemoto;
            _passwordRemoto = passwordRemoto;
            _databaseRemoto = databaseRemoto;
            
            _rutaFotos = rutaFotos;
            
            InitializeComponent();
            
            // Cargar eventos de hoy al abrir
            _ = CargarEventosAsync();
        }

        private void InitializeComponent()
        {
            Text = "Eventos de Control de Acceso";
            ClientSize = new Size(1400, 650);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1200, 500);

            var lblFecha = new Label 
            { 
                Text = "Fecha:", 
                AutoSize = true, 
                Location = new Point(16, 20) 
            };

            _dtpFecha.Location = new Point(70, 16);
            _dtpFecha.Width = 150;
            _dtpFecha.Format = DateTimePickerFormat.Short;
            _dtpFecha.Value = DateTime.Today;

            _btnBuscar.Text = "Buscar";
            _btnBuscar.Location = new Point(230, 14);
            _btnBuscar.Size = new Size(80, 28);
            _btnBuscar.Click += async (_, _) => await CargarEventosAsync();

            _btnHoy.Text = "Hoy";
            _btnHoy.Location = new Point(320, 14);
            _btnHoy.Size = new Size(60, 28);
            _btnHoy.Click += (_, _) => 
            { 
                _dtpFecha.Value = DateTime.Today; 
                _ = CargarEventosAsync(); 
            };

            var lblFiltro = new Label 
            { 
                Text = "Filtrar nombre:", 
                AutoSize = true, 
                Location = new Point(400, 20) 
            };

            _txtFiltroNombre.Location = new Point(510, 16);
            _txtFiltroNombre.Width = 200;
            _txtFiltroNombre.PlaceholderText = "Buscar por nombre...";

            var btnFiltrar = new Button
            {
                Text = "Filtrar",
                Location = new Point(720, 14),
                Size = new Size(70, 28)
            };
            btnFiltrar.Click += async (_, _) => await CargarEventosAsync();

            _lblTotal.Location = new Point(810, 20);
            _lblTotal.AutoSize = true;
            _lblTotal.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            _lblTotal.Text = "Total: 0 eventos";

            // Panel lateral para detalles del socio
            _panelDetalle.Location = new Point(ClientSize.Width - 316, 55);
            _panelDetalle.Size = new Size(300, ClientSize.Height - 75);
            _panelDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            _panelDetalle.BorderStyle = BorderStyle.FixedSingle;
            _panelDetalle.BackColor = Color.WhiteSmoke;

            var lblTitulo = new Label
            {
                Text = "Datos del Socio",
                Location = new Point(10, 10),
                AutoSize = false,
                Width = 280,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            _picFoto.Location = new Point(65, 40);
            _picFoto.Size = new Size(170, 200);
            _picFoto.SizeMode = PictureBoxSizeMode.Zoom;
            _picFoto.BorderStyle = BorderStyle.FixedSingle;

            _lblNombre.Location = new Point(10, 250);
            _lblNombre.AutoSize = false;
            _lblNombre.Width = 280;
            _lblNombre.Height = 40;
            _lblNombre.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            _lblAccion.Location = new Point(10, 295);
            _lblAccion.AutoSize = false;
            _lblAccion.Width = 240;
            _lblAccion.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            _lblAccion.ForeColor = Color.DarkBlue;

            var btnCopiarAccion = new Button
            {
                Location = new Point(255, 293),
                Size = new Size(25, 25),
                Text = "📋",
                Font = new Font("Segoe UI", 10),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCopiarAccion.FlatAppearance.BorderSize = 1;
            btnCopiarAccion.Click += (_, _) => 
            {
                if (!string.IsNullOrEmpty(_accionActual))
                {
                    Clipboard.SetText(_accionActual);
                    MessageBox.Show("Acción copiada al portapapeles", "Copiado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            _lblChip.Location = new Point(10, 325);
            _lblChip.AutoSize = false;
            _lblChip.Width = 240;

            _btnCopiarChip.Location = new Point(255, 323);
            _btnCopiarChip.Size = new Size(25, 25);
            _btnCopiarChip.Text = "📋";
            _btnCopiarChip.Font = new Font("Segoe UI", 10);
            _btnCopiarChip.FlatStyle = FlatStyle.Flat;
            _btnCopiarChip.Cursor = Cursors.Hand;
            _btnCopiarChip.FlatAppearance.BorderSize = 1;
            _btnCopiarChip.Click += (_, _) => 
            {
                if (!string.IsNullOrEmpty(_chipActual))
                {
                    Clipboard.SetText(_chipActual);
                    MessageBox.Show("Chip copiado al portapapeles", "Copiado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            _lblCuota.Location = new Point(10, 355);
            _lblCuota.AutoSize = false;
            _lblCuota.Width = 280;

            _lblCuotaEntrada.Location = new Point(10, 380);
            _lblCuotaEntrada.AutoSize = false;
            _lblCuotaEntrada.Width = 280;

            _lblAvisos.Location = new Point(10, 405);
            _lblAvisos.AutoSize = false;
            _lblAvisos.Width = 280;

            _lblAccesoGym.Location = new Point(10, 430);
            _lblAccesoGym.AutoSize = false;
            _lblAccesoGym.Width = 280;
            _lblAccesoGym.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            _btnIrFicha.Text = "Ir a ficha";
            _btnIrFicha.Location = new Point(10, 460);
            _btnIrFicha.Size = new Size(120, 30);
            _btnIrFicha.Click += (_, _) => AbrirFichaSocio();

            _panelDetalle.Controls.AddRange(new Control[] 
            { 
                lblTitulo, _picFoto, _lblNombre, _lblAccion, btnCopiarAccion,
                _lblChip, _btnCopiarChip, _lblCuota, _lblCuotaEntrada, _lblAvisos, _lblAccesoGym,
                _btnIrFicha
            });

            // DataGridView
            _gridEventos.Location = new Point(16, 55);
            _gridEventos.Size = new Size(ClientSize.Width - 348, ClientSize.Height - 75);
            _gridEventos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _gridEventos.AllowUserToAddRows = false;
            _gridEventos.AllowUserToDeleteRows = false;
            _gridEventos.ReadOnly = true;
            _gridEventos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridEventos.MultiSelect = false;
            _gridEventos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            _gridEventos.RowHeadersVisible = false;
            _gridEventos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            _gridEventos.Font = new Font("Consolas", 9);
            _gridEventos.SelectionChanged += OnSelectionChanged;
            _gridEventos.RowTemplate.Height = 22;
            _gridEventos.AutoGenerateColumns = true;

            HabilitarDoubleBuffer(_gridEventos);

            Controls.AddRange(new Control[] 
            { 
                lblFecha, _dtpFecha, _btnBuscar, _btnHoy, 
                lblFiltro, _txtFiltroNombre, btnFiltrar,
                _lblTotal, _gridEventos, _panelDetalle
            });
        }

        private async void OnSelectionChanged(object sender, EventArgs e)
        {
            if (_gridEventos.SelectedRows.Count == 0)
                return;

            var row = _gridEventos.SelectedRows[0];
            var chip = row.Cells["even_chip"].Value?.ToString();
            var accion = row.Cells["even_accion"].Value?.ToString();

            _chipActual = chip ?? "";
            _accionActual = accion ?? "";

            if (string.IsNullOrEmpty(chip))
            {
                LimpiarDetalle();
                return;
            }

            await CargarDatosSocioAsync(chip, accion);
        }

        private async Task CargarDatosSocioAsync(string chip, string accion)
        {
            try
            {
                var chipNormalizado = NormalizarChip(chip);
                var datos = await Task.Run(() => BuscarSocioEnRemoto(chipNormalizado));

                if (datos == null)
                {
                    LimpiarDetalle();
                    _lblNombre.Text = $"Chip {chip}\nNo encontrado";
                    _lblNombre.ForeColor = Color.Red;
                    return;
                }

                // Mostrar datos
                _lblNombre.Text = $"{datos["nombre"]}\n{datos["apellidos"]}";
                _lblNombre.ForeColor = Color.Black;
                
                // Mostrar acción del socio desde la BD, no del evento
                string accionSocio = datos["accion"]?.ToString() ?? "";
                _lblAccion.Text = $"Acción: {accionSocio}";
                _accionActual = accionSocio;
                
                _lblChip.Text = $"Chip: {chipNormalizado}";
                _lblAvisos.Text = $"Avisos: {datos["avisos"]}";

                int? pu01 = ConvertirANullableInt(datos["pu01"]);
                int? pu02 = ConvertirANullableInt(datos["pu02"]);
                int avisos = ConvertirAInt(datos["avisos"]);

                string estadoGym = ObtenerEstadoPuerta(pu02, avisos);
                _lblCuota.Text = $"Cuota Gym: {estadoGym}";
                _lblCuota.ForeColor = estadoGym.Contains("AL DÍA") ? Color.Green : Color.Red;

                string estadoEntrada = ObtenerEstadoPuerta(pu01, avisos);
                _lblCuotaEntrada.Text = $"Cuota Entrada: {estadoEntrada}";
                _lblCuotaEntrada.ForeColor = estadoEntrada.Contains("AL DÍA") ? Color.Green : Color.Red;

                bool accesoGym = pu02 == 11 || pu02 == 12;
                _lblAccesoGym.Text = pu02.HasValue
                    ? $"Gimnasio: {(accesoGym ? "SI" : "NO")} (pu02={pu02})"
                    : "Gimnasio: N/D";
                _lblAccesoGym.ForeColor = pu02.HasValue
                    ? (accesoGym ? Color.Green : Color.Red)
                    : Color.Gray;

                // Cargar foto
                if (!string.IsNullOrEmpty(datos["foto"]?.ToString()))
                {
                    await CargarFotoAsync(datos["foto"].ToString());
                }
                else
                {
                    _picFoto.Image = null;
                }
            }
            catch (Exception ex)
            {
                _lblNombre.Text = $"Error:\n{ex.Message}";
                _lblNombre.ForeColor = Color.Red;
            }
        }

        private Dictionary<string, object> BuscarSocioEnRemoto(string chip)
        {
            try
            {
                var builder = new MySqlConnectionStringBuilder
                {
                    Server = _serverRemoto,
                    Port = _portRemoto,
                    UserID = _userRemoto,
                    Password = _passwordRemoto,
                    Database = _databaseRemoto,
                    ConnectionTimeout = 10
                };

                string query = @"
                    SELECT 
                        torn_nomb, torn_apel, torn_foto, torn_acci, torn_pu01, 
                        torn_pu02, torn_chip,
                        torn_pu03, torn_pu04, torn_pu05,
                        torn_pu06, torn_pu07, torn_pu08, torn_pu09, torn_pu10
                    FROM g_torn01 
                    WHERE Right(CONCAT('000000', CAST(torn_chip AS CHAR)), 6) = @chip
                    LIMIT 1";

                using var connection = new MySqlConnection(builder.ConnectionString);
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@chip", chip);

                connection.Open();
                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // Obtener el chip (índice 6) para consultar avisos desde la tabla controlaccesos.avisos
                    string chipFormato = reader.IsDBNull(6) ? "" : Convert.ToString(reader.GetValue(6));
                    int avisos = ObtenerNumAvisos(NormalizarChip(chipFormato));

                    return new Dictionary<string, object>
                    {
                        ["nombre"] = reader.IsDBNull(0) ? "" : Convert.ToString(reader.GetValue(0)),
                        ["apellidos"] = reader.IsDBNull(1) ? "" : Convert.ToString(reader.GetValue(1)),
                        ["foto"] = reader.IsDBNull(2) ? "" : Convert.ToString(reader.GetValue(2)),
                        ["accion"] = reader.IsDBNull(3) ? "" : Convert.ToString(reader.GetValue(3)),
                        ["pu01"] = reader.IsDBNull(4) ? (int?)null : ConvertirANullableInt(reader.GetValue(4)),
                        ["pu02"] = reader.IsDBNull(5) ? (int?)null : ConvertirANullableInt(reader.GetValue(5)),
                        ["avisos"] = avisos
                    };
                }

                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private async Task CargarFotoAsync(string nombreFoto)
        {
            try
            {
                string url = _rutaFotos + nombreFoto;
                
                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(5);
                
                var imageBytes = await client.GetByteArrayAsync(url);
                
                using var ms = new System.IO.MemoryStream(imageBytes);
                _picFoto.Image = Image.FromStream(ms);
            }
            catch
            {
                _picFoto.Image = null;
            }
        }

        private void LimpiarDetalle()
        {
            _lblNombre.Text = "";
            _lblAccion.Text = "";
            _lblChip.Text = "";
            _lblCuota.Text = "";
            _lblCuotaEntrada.Text = "";
            _lblAvisos.Text = "";
            _lblAccesoGym.Text = "";
            _picFoto.Image = null;
            _chipActual = "";
            _accionActual = "";
        }

        private void AbrirFichaSocio()
        {
            if (string.IsNullOrWhiteSpace(_chipActual))
            {
                MessageBox.Show("No hay chip seleccionado", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string chipNormalizado = NormalizarChip(_chipActual);
            string url = $"https://www.ceeldense.es/gestion/porteria.php?p=1&c={chipNormalizado}";

            try
            {
                string chromePath = GetChromePath();
                Process.Start(new ProcessStartInfo
                {
                    FileName = chromePath,
                    Arguments = $"--new-tab \"{url}\"",
                    UseShellExecute = false
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo abrir la ficha: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string GetChromePath()
        {
            string[] candidates =
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Google", "Chrome", "Application", "chrome.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Google", "Chrome", "Application", "chrome.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Google", "Chrome", "Application", "chrome.exe")
            };

            foreach (var path in candidates)
            {
                if (File.Exists(path))
                {
                    return path;
                }
            }

            return "chrome";
        }

        private string NormalizarChip(string chip)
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

        private string ObtenerEstadoPuerta(int? pu, int avisos)
        {
            if (!pu.HasValue)
            {
                return "N/D";
            }

            // Lógica exacta del original ClSocio.cs
            if (pu == 11)
            {
                return "AL DÍA";
            }

            if (pu == 12)
            {
                return "REVISAR ESTADO CUOTA";
            }

            if (pu == 0 || pu == 10)
            {
                return "NO ESTA DADO DE ALTA EN ESTE ACCESO";
            }

            // Para cualquier otro valor, revisar avisos
            int numAvisos = avisos + 1; // El original suma 1
            
            if (numAvisos > 3)
            {
                return "BLOQUEO: ATRASO EN CUOTAS";
            }

            if (numAvisos > 0)
            {
                return $"AVISO Nº:{numAvisos} PROXIMO BLOQUEO, ATRASO EN CUOTAS";
            }

            return "POR FAVOR CONSULTE EN PORTERIA";
        }

        private int ObtenerNumAvisos(string chipNormalizado)
        {
            try
            {
                // Consulta la tabla controlaccesos.avisos y cuenta DISTINCT fechas
                // Exactamente como el original Funciones.NumAvisos()
                var builder = new MySqlConnectionStringBuilder
                {
                    Server = _serverLocal,
                    Port = _portLocal,
                    UserID = _userLocal,
                    Password = _passwordLocal,
                    Database = "controlaccesos", // tabla avisos está en controlaccesos
                    ConnectionTimeout = 10
                };

                string query = @"
                    SELECT COUNT(*) 
                    FROM (
                        SELECT DISTINCT DATE_FORMAT(aviso_fecha, '%d/%m/%Y') as FECHA 
                        FROM avisos 
                        WHERE aviso_chip = @chip AND aviso_canal = 'ENTRADA PORT'
                    ) as T1";

                using var connection = new MySqlConnection(builder.ConnectionString);
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@chip", chipNormalizado);

                connection.Open();
                object result = command.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception)
            {
                // Si hay error en avisos, retorna 0
                return 0;
            }
        }

        private static int ConvertirAInt(object valor)
        {
            if (valor == null || valor == DBNull.Value)
            {
                return 0;
            }

            try
            {
                return Convert.ToInt32(valor);
            }
            catch (InvalidCastException)
            {
                double numero = Convert.ToDouble(valor);
                return Convert.ToInt32(Math.Round(numero));
            }
        }

        private static int? ConvertirANullableInt(object valor)
        {
            if (valor == null || valor == DBNull.Value)
            {
                return null;
            }

            return ConvertirAInt(valor);
        }

        private static void HabilitarDoubleBuffer(DataGridView grid)
        {
            try
            {
                var prop = typeof(DataGridView).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                prop?.SetValue(grid, true, null);
            }
            catch
            {
            }
        }

        private async Task CargarEventosAsync()
        {
            _btnBuscar.Enabled = false;
            _btnBuscar.Text = "Cargando...";
            _lblTotal.Text = "Cargando...";

            try
            {
                var resultado = await Task.Run(() => ObtenerEventos(_dtpFecha.Value.Date));
                
                _gridEventos.SuspendLayout();
                _gridEventos.DataSource = resultado;
                
                // Configurar columnas
                if (_gridEventos.Columns.Count > 0)
                {
                    ConfigurarColumnas();
                }
                _gridEventos.ResumeLayout();

                _lblTotal.Text = $"Total: {resultado.Rows.Count} eventos";
                _lblTotal.ForeColor = resultado.Rows.Count > 0 ? Color.Green : Color.Gray;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar eventos: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                _lblTotal.Text = "Error al cargar";
                _lblTotal.ForeColor = Color.Red;
            }
            finally
            {
                _btnBuscar.Enabled = true;
                _btnBuscar.Text = "Buscar";
            }
        }

        private void ConfigurarColumnas()
        {
            // Configurar encabezados y anchos
            if (_gridEventos.Columns.Contains("even_id"))
            {
                _gridEventos.Columns["even_id"].HeaderText = "ID";
                _gridEventos.Columns["even_id"].Width = 60;
            }

            if (_gridEventos.Columns.Contains("even_fecha"))
            {
                _gridEventos.Columns["even_fecha"].HeaderText = "Fecha/Hora";
                _gridEventos.Columns["even_fecha"].Width = 150;
                _gridEventos.Columns["even_fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            }

            if (_gridEventos.Columns.Contains("even_sujeto"))
            {
                _gridEventos.Columns["even_sujeto"].HeaderText = "Sujeto";
                _gridEventos.Columns["even_sujeto"].Width = 100;
            }

            if (_gridEventos.Columns.Contains("even_identificador"))
            {
                _gridEventos.Columns["even_identificador"].HeaderText = "Identificador";
                _gridEventos.Columns["even_identificador"].Width = 120;
            }

            if (_gridEventos.Columns.Contains("even_chip"))
            {
                _gridEventos.Columns["even_chip"].HeaderText = "Chip";
                _gridEventos.Columns["even_chip"].Width = 80;
            }

            if (_gridEventos.Columns.Contains("even_accion"))
            {
                _gridEventos.Columns["even_accion"].HeaderText = "Acción";
                _gridEventos.Columns["even_accion"].Width = 120;
            }

            if (_gridEventos.Columns.Contains("even_datos"))
            {
                _gridEventos.Columns["even_datos"].HeaderText = "Datos";
                _gridEventos.Columns["even_datos"].Width = 200;
            }

            if (_gridEventos.Columns.Contains("even_resultado"))
            {
                _gridEventos.Columns["even_resultado"].HeaderText = "Resultado";
                _gridEventos.Columns["even_resultado"].Width = 250;
            }

            if (_gridEventos.Columns.Contains("even_activo"))
            {
                _gridEventos.Columns["even_activo"].HeaderText = "Activo";
                _gridEventos.Columns["even_activo"].Width = 60;
            }

            if (_gridEventos.Columns.Contains("even_nota"))
            {
                _gridEventos.Columns["even_nota"].HeaderText = "Nota";
                _gridEventos.Columns["even_nota"].Width = 150;
            }

            if (_gridEventos.Columns.Contains("even_respuesta"))
            {
                _gridEventos.Columns["even_respuesta"].HeaderText = "Respuesta";
                _gridEventos.Columns["even_respuesta"].Width = 100;
            }

            if (_gridEventos.Columns.Contains("even_contador"))
            {
                _gridEventos.Columns["even_contador"].HeaderText = "Contador";
                _gridEventos.Columns["even_contador"].Width = 80;
            }
        }

        private DataTable ObtenerEventos(DateTime fecha)
        {
            var dt = new DataTable();

            try
            {
                var builder = new MySqlConnectionStringBuilder
                {
                    Server = _serverLocal,
                    Port = _portLocal,
                    UserID = _userLocal,
                    Password = _passwordLocal,
                    Database = _databaseLocal,
                    ConnectionTimeout = 10
                };

                // Construir query con filtro opcional por nombre
                string whereClause = "WHERE DATE(even_fecha) = @fecha";
                if (!string.IsNullOrWhiteSpace(_txtFiltroNombre.Text))
                {
                    whereClause += " AND (even_resultado LIKE @nombre OR even_datos LIKE @nombre)";
                }

                string query = $@"
                    SELECT 
                        even_id,
                        even_fecha,
                        even_sujeto,
                        even_identificador,
                        even_chip,
                        even_accion,
                        even_datos,
                        even_resultado,
                        even_activo,
                        even_nota,
                        even_respuesta,
                        even_contador
                    FROM eventos 
                    {whereClause}
                    ORDER BY even_fecha DESC
                    LIMIT 1000";

                using var connection = new MySqlConnection(builder.ConnectionString);
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@fecha", fecha.ToString("yyyy-MM-dd"));
                
                if (!string.IsNullOrWhiteSpace(_txtFiltroNombre.Text))
                {
                    command.Parameters.AddWithValue("@nombre", "%" + _txtFiltroNombre.Text + "%");
                }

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
    }
}
