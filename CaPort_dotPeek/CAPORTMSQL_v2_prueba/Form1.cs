using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace CAPORTMSQL_v2_prueba
{
    public class Form1 : Form
    {
        private readonly ComboBox _cboConnection = new ComboBox();
        private readonly TextBox _txtServer = new TextBox();
        private readonly TextBox _txtPort = new TextBox();
        private readonly TextBox _txtUser = new TextBox();
        private readonly TextBox _txtPassword = new TextBox();
        private readonly TextBox _txtDatabase = new TextBox();
        private readonly Button _btnTestDb = new Button();
        private readonly Button _btnTestNux = new Button();
        private readonly Button _btnShowTables = new Button();
        private readonly Button _btnShowData = new Button();
        private readonly Button _btnClear = new Button();
        private readonly Button _btnOpenGate = new Button();
        private readonly Button _btnStatus = new Button();
        private readonly TextBox _txtChipBuscar = new TextBox();
        private readonly Button _btnSimularLectura = new Button();
        private readonly Button _btnBuscarSocio = new Button();
        private readonly Button _btnVerEventos = new Button();
        private readonly PictureBox _picFotoSocio = new PictureBox();
        private readonly TextBox _txtLog = new TextBox();

        private IConfiguration _config;
        private string _rutaFotos = "http://www.ceeldense.es/cee_2/qazxsw84/foto/socee/";

        private string _ipEntrada = "192.168.1.222";
        private int _portEntrada = 720;
        private int _releVerde = 1;
        private int _releRojo = 2;
        private int _tiempoEsMs = 300;
        private string _sodelsExe = @"C:\\Program Files (x86)\\Sodels\\SodelsCot Empresarial\\sdcot.exe";

        public Form1()
        {
            Text = "CAPORTMSQL v2 - Prueba";
            ClientSize = new Size(900, 700);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font(Font.FontFamily, Font.Size + 4);
            MinimumSize = new Size(700, 550);

            // Cargar configuración
            _config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var lblConn = new Label { Text = "Conexión", AutoSize = true, Location = new Point(16, 20) };
            _cboConnection.Location = new Point(140, 16);
            _cboConnection.Width = 180;
            _cboConnection.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboConnection.Items.AddRange(new[] { "Local (controlaccesos)", "Remota (bdd_cont)" });
            _cboConnection.SelectedIndex = 0;
            _cboConnection.SelectedIndexChanged += (_, _) => LoadConnectionConfig();

            var lblServer = new Label { Text = "Servidor", AutoSize = true, Location = new Point(16, 60) };
            _txtServer.Location = new Point(140, 56);
            _txtServer.Width = 180;

            var lblPort = new Label { Text = "Puerto", AutoSize = true, Location = new Point(340, 60) };
            _txtPort.Location = new Point(420, 56);
            _txtPort.Width = 60;

            var lblUser = new Label { Text = "Usuario", AutoSize = true, Location = new Point(16, 100) };
            _txtUser.Location = new Point(140, 96);
            _txtUser.Width = 180;

            var lblPassword = new Label { Text = "Clave", AutoSize = true, Location = new Point(340, 100) };
            _txtPassword.Location = new Point(420, 96);
            _txtPassword.Width = 140;
            _txtPassword.UseSystemPasswordChar = true;

            var lblDb = new Label { Text = "Base de datos", AutoSize = true, Location = new Point(16, 140) };
            _txtDatabase.Location = new Point(140, 136);
            _txtDatabase.Width = 180;

            _btnTestDb.Text = "Probar MySQL";
            _btnTestDb.Location = new Point(16, 180);
            _btnTestDb.Size = new Size(100, 35);
            _btnTestDb.Click += (_, _) => TestMySql();

            _btnTestNux.Text = "Probar NuxIO";
            _btnTestNux.Location = new Point(125, 180);
            _btnTestNux.Size = new Size(100, 35);
            _btnTestNux.Click += (_, _) => TestNuxIo();

            _btnShowTables.Text = "Ver Tablas";
            _btnShowTables.Location = new Point(234, 180);
            _btnShowTables.Size = new Size(100, 35);
            _btnShowTables.Click += (_, _) => ShowTables();

            _btnShowData.Text = "Ver Datos";
            _btnShowData.Location = new Point(343, 180);
            _btnShowData.Size = new Size(100, 35);
            _btnShowData.Click += (_, _) => ShowSampleData();

            _btnClear.Text = "Limpiar";
            _btnClear.Location = new Point(452, 180);
            _btnClear.Size = new Size(100, 35);
            _btnClear.Click += (_, _) => _txtLog.Clear();

            _btnOpenGate.Text = "Abrir + Saludo";
            _btnOpenGate.Location = new Point(561, 180);
            _btnOpenGate.Size = new Size(120, 35);
            _btnOpenGate.Click += (_, _) => OpenGateAndGreet();

            _btnStatus.Text = "Estado relés";
            _btnStatus.Location = new Point(686, 180);
            _btnStatus.Size = new Size(120, 35);
            _btnStatus.Click += (_, _) => ShowRelayStatus();

            var lblBuscar = new Label { Text = "Buscar Chip:", AutoSize = true, Location = new Point(16, 232) };
            _txtChipBuscar.Location = new Point(100, 228);
            _txtChipBuscar.Width = 100;
            _txtChipBuscar.PlaceholderText = "Chip (5-6 dígitos)";

            _btnSimularLectura.Text = "Buscar";
            _btnSimularLectura.Location = new Point(210, 225);
            _btnSimularLectura.Size = new Size(70, 35);
            _btnSimularLectura.Click += async (_, _) => await SimularLecturaChipAsync();

            _btnBuscarSocio.Text = "Buscar por Nombre";
            _btnBuscarSocio.Location = new Point(290, 225);
            _btnBuscarSocio.Size = new Size(140, 35);
            _btnBuscarSocio.Click += (_, _) => AbrirBuscarSocio();

            _btnVerEventos.Text = "Ver Eventos";
            _btnVerEventos.Location = new Point(440, 225);
            _btnVerEventos.Size = new Size(100, 35);
            _btnVerEventos.Click += (_, _) => AbrirEventos();

            _picFotoSocio.Location = new Point(420, 225);
            _picFotoSocio.Size = new Size(120, 150);
            _picFotoSocio.SizeMode = PictureBoxSizeMode.Zoom;
            _picFotoSocio.BorderStyle = BorderStyle.FixedSingle;
            _picFotoSocio.BackColor = Color.LightGray;

            _txtLog.Location = new Point(16, 385);
            _txtLog.Size = new Size(ClientSize.Width - 32, ClientSize.Height - 290);
            _txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _txtLog.Multiline = true;
            _txtLog.ScrollBars = ScrollBars.Vertical;
            _txtLog.Font = new Font("Consolas", 10);

            Controls.AddRange(new Control[]
            {
                lblConn, _cboConnection,
                lblServer, _txtServer, lblPort, _txtPort,
                lblUser, _txtUser, lblPassword, _txtPassword,
                lblDb, _txtDatabase, _btnTestDb, _btnTestNux, _btnShowTables, _btnShowData, _btnClear, _btnOpenGate, _btnStatus,
                lblBuscar, _txtChipBuscar, _btnSimularLectura, _btnBuscarSocio, _btnVerEventos, _picFotoSocio, _txtLog
            });
            Load += (_, _) =>
            {
                LoadConnectionConfig();
                LoadHardwareConfig();
                PrefillFromEnv();
            };
        }

        private void LoadConnectionConfig()
        {
            try
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                    .Build();

                var section = _cboConnection.SelectedIndex == 0 ? "ConnectionLocal" : "ConnectionRemote";
                var conn = config.GetSection(section);

                _txtServer.Text = conn["Server"] ?? "";
                _txtPort.Text = conn["Port"] ?? "3306";
                _txtUser.Text = conn["User"] ?? "";
                _txtPassword.Text = conn["Password"] ?? "";
                _txtDatabase.Text = conn["Database"] ?? "";

                Append($"Config cargada: {section}");
            }
            catch (Exception ex)
            {
                Append("Error al leer config: " + ex.Message);
            }
        }

        private void PrefillFromEnv()
        {
            // Rellena desde variable de entorno opcional CAPORT_CONN: "server;port;user;password;database"
            var env = Environment.GetEnvironmentVariable("CAPORT_CONN");
            if (string.IsNullOrWhiteSpace(env)) return;
            var parts = env.Split(';');
            if (parts.Length >= 5)
            {
                _txtServer.Text = parts[0];
                _txtPort.Text = parts[1];
                _txtUser.Text = parts[2];
                _txtPassword.Text = parts[3];
                _txtDatabase.Text = parts[4];
                Append("Variables cargadas desde CAPORT_CONN.");
            }
        }

        private void TestMySql()
        {
            try
            {
                var builder = new MySqlConnectionStringBuilder
                {
                    Server = _txtServer.Text,
                    Port = uint.TryParse(_txtPort.Text, out var p) ? p : 3306,
                    UserID = _txtUser.Text,
                    Password = _txtPassword.Text,
                    Database = _txtDatabase.Text,
                    ConnectionTimeout = 5
                };

                using var cn = new MySqlConnection(builder.ConnectionString);
                cn.Open();
                using var cmd = new MySqlCommand("SELECT 1", cn);
                var result = cmd.ExecuteScalar();
                Append($"MySQL OK (SELECT 1 → {result}).");
            }
            catch (Exception ex)
            {
                Append("MySQL ERROR: " + ex.Message);
            }
        }

        private void LoadHardwareConfig()
        {
            try
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                    .Build();

                var hw = config.GetSection("Hardware");
                _ipEntrada = hw["ip_torno_entrada"] ?? _ipEntrada;
                _sodelsExe = hw["SodelsPath"] ?? _sodelsExe;
                _rutaFotos = hw["RutaFotos"] ?? _rutaFotos;

                if (!int.TryParse(hw["puerto_torno_entrada"], out _portEntrada)) _portEntrada = 720;
                if (!int.TryParse(hw["rele_verde"], out _releVerde)) _releVerde = 1;
                if (!int.TryParse(hw["rele_rojo"], out _releRojo)) _releRojo = 2;
                if (!int.TryParse(hw["tiempo_es"], out _tiempoEsMs)) _tiempoEsMs = 300;
            }
            catch (Exception ex)
            {
                Append("Error al leer hardware: " + ex.Message);
            }
        }

        private void OpenGateAndGreet()
        {
            NuxIO nx = null;
            try
            {
                nx = new NuxIO();
                nx.DestinationAddress = _ipEntrada;
                nx.PortNo = 0; // Puerto local automático para Bind
                var openCode = nx.Open();
                
                if (openCode == 0)
                {
                    Append($"ERROR NuxIO.Open(): {nx.LastError}");
                    return;
                }
                
                Append($"NuxIO open OK ({openCode})");

                // Configurar puerto destino para enviar comandos
                nx.PortNo = _portEntrada;
                nx.SetRelay(_releVerde, true);
                Thread.Sleep(_tiempoEsMs);
                // Igual que el proyecto original: al final apaga rojo y verde
                nx.SetRelay(_releRojo, false);
                nx.SetRelay(_releVerde, false);

                Append($"Torno abierto (rele {_releVerde}, {_tiempoEsMs} ms).");

                if (File.Exists(_sodelsExe))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = _sodelsExe,
                        Arguments = "PASE POR FAVOR",
                        UseShellExecute = false,
                        CreateNoWindow = true
                    });
                    Append("Saludo por voz lanzado (Sodels).");
                }
                else
                {
                    Append("Saludo por voz no lanzado: sdcot.exe no encontrado.");
                }
            }
            catch (Exception ex)
            {
                Append("ERROR al abrir torno: " + ex.Message);
            }
            finally
            {
                if (nx != null)
                {
                    try
                    {
                        nx.SetRelay(_releRojo, false);
                        nx.SetRelay(_releVerde, false);
                        nx.Close();
                    }
                    catch { /* ignore cleanup errors */ }
                }
            }
        }

        private void ShowRelayStatus()
        {
            NuxIO nx = null;
            try
            {
                nx = new NuxIO();
                nx.DestinationAddress = _ipEntrada;
                nx.PortNo = 0;
                var openCode = nx.Open();

                if (openCode == 0)
                {
                    Append($"ERROR NuxIO.Open(): {nx.LastError}");
                    return;
                }

                var sb = new StringBuilder();
                sb.AppendLine($"NuxIO abierto OK ({openCode})");
                
                nx.PortNo = _portEntrada;

                // Intento de reflexión para ver si la DLL expone algún método de estado
                var mi = nx.GetType().GetMethod("GetIOStatus") ?? nx.GetType().GetMethod("GetStatus");
                if (mi != null)
                {
                    var status = mi.Invoke(nx, null);
                    sb.AppendLine($"Estado relés (GetIOStatus): {status}");
                }
                else
                {
                    sb.AppendLine("La DLL NuxIOAPI no expone un método de lectura de estado (GetIOStatus no encontrado).");
                    sb.AppendLine("Se confirma únicamente que la conexión abre correctamente.");
                }

                Append(sb.ToString());
            }
            catch (Exception ex)
            {
                Append("ERROR al consultar estado: " + ex.Message);
            }
            finally
            {
                if (nx != null)
                {
                    try { nx.Close(); } catch { }
                }
            }
        }

        private void TestNuxIo()
        {
            try
            {
                // Carga de la librería y creación mínima del objeto
                var nux = new NuxIO();
                Append("NuxIOAPI OK (instancia creada).");
            }
            catch (Exception ex)
            {
                Append("NuxIOAPI ERROR: " + ex.Message);
            }
        }

        private void ShowTables()
        {
            try
            {
                var builder = new MySqlConnectionStringBuilder
                {
                    Server = _txtServer.Text,
                    Port = uint.TryParse(_txtPort.Text, out var p) ? p : 3306,
                    UserID = _txtUser.Text,
                    Password = _txtPassword.Text,
                    Database = _txtDatabase.Text,
                    ConnectionTimeout = 5
                };

                using var cn = new MySqlConnection(builder.ConnectionString);
                cn.Open();
                using var cmd = new MySqlCommand("SHOW TABLES", cn);
                using var reader = cmd.ExecuteReader();
                
                var tables = new StringBuilder();
                tables.AppendLine($"=== TABLAS EN '{_txtDatabase.Text}' ===");
                tables.AppendLine();
                int count = 0;
                while (reader.Read())
                {
                    tables.AppendLine($"  {count + 1,3}. {reader.GetString(0)}");
                    count++;
                }
                tables.AppendLine();
                tables.AppendLine($"Total: {count} tablas");
                Append(tables.ToString());
            }
            catch (Exception ex)
            {
                Append("ERROR al listar tablas: " + ex.Message);
            }
        }

        private void ShowSampleData()
        {
            try
            {
                var builder = new MySqlConnectionStringBuilder
                {
                    Server = _txtServer.Text,
                    Port = uint.TryParse(_txtPort.Text, out var p) ? p : 3306,
                    UserID = _txtUser.Text,
                    Password = _txtPassword.Text,
                    Database = _txtDatabase.Text,
                    ConnectionTimeout = 5
                };

                using var cn = new MySqlConnection(builder.ConnectionString);
                cn.Open();

                // Determinar qué tabla consultar según la base de datos
                string tableName = _txtDatabase.Text.ToLower() == "controlaccesos" 
                    ? "empleados" 
                    : "g_torn01";

                var data = new StringBuilder();
                data.AppendLine($"=== DATOS DE '{tableName}' (límite 10) ===");
                data.AppendLine();

                using var cmd = new MySqlCommand($"SELECT * FROM {tableName} LIMIT 10", cn);
                using var reader = cmd.ExecuteReader();
                
                // Nombres de columnas
                var columns = new List<string>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    columns.Add(reader.GetName(i));
                }
                data.AppendLine(string.Join("\t", columns));
                data.AppendLine(new string('=', 120));

                // Datos
                int rowCount = 0;
                while (reader.Read())
                {
                    var values = new List<string>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        var value = reader.IsDBNull(i) ? "NULL" : reader.GetValue(i).ToString();
                        values.Add(value?.Length > 30 ? value.Substring(0, 27) + "..." : value ?? "");
                    }
                    data.AppendLine(string.Join("\t", values));
                    rowCount++;
                }
                data.AppendLine(new string('=', 120));
                data.AppendLine($"Total: {rowCount} registros");
                data.AppendLine();
                Append(data.ToString());
            }
            catch (Exception ex)
            {
                Append("ERROR al obtener datos: " + ex.Message);
            }
        }

        private void SimularLecturaChip()
        {
            // Método sincrónico que no se usa más, pero se mantiene para compatibilidad
        }

        private async Task SimularLecturaChipAsync()
        {
            if (string.IsNullOrWhiteSpace(_txtChipBuscar.Text))
            {
                Append("⚠️ Ingresa un número de chip");
                return;
            }

            string chip = NormalizarChip(_txtChipBuscar.Text);

            Append("═══════════════════════════════════════════════");
            Append($"🔍 BÚSQUEDA DE CHIP");
            Append($"📟 Chip buscado: {chip}");
            Append($"📍 Punto: ENTRADA PORT (simulado)");
            Append($"⏰ Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Append("Procesando... por favor espera...");
            Append("═══════════════════════════════════════════════");

            // Ejecutar en thread pool para no bloquear UI
            await BuscarDatosSocioAsync(chip);
        }

        private async Task BuscarDatosSocioAsync(string chip)
        {
            Append($"🔎 Buscando datos del chip {chip} en la base de datos...");
            
            // Limpiar foto anterior
            _picFotoSocio.Image?.Dispose();
            _picFotoSocio.Image = null;
            
            try
            {
                // Ejecutar en background thread
                var result = await Task.Run(() => ConsultarBD(chip));
                
                if (result != null)
                {
                    Append("✅ SOCIO ENCONTRADO - TODOS LOS DATOS:");
                    Append("═══════════════════════════════════════════════");
                    
                    string rutaFoto = null;
                    
                    foreach (var campo in result)
                    {
                        Append($"   {campo.Key}: {campo.Value}");
                        
                        // Guardar ruta de foto para cargarla después
                        if (campo.Key.ToLower() == "torn_foto")
                        {
                            rutaFoto = campo.Value;
                        }
                    }
                    
                    // Cargar foto del socio
                    if (!string.IsNullOrEmpty(rutaFoto) && rutaFoto != "[NULL]")
                    {
                        await CargarFotoSocioAsync(rutaFoto);
                    }
                    else
                    {
                        Append("   📷 No hay foto disponible");
                    }
                }
                else
                {
                    Append("❌ Chip NO encontrado en la base de datos");
                    Append("   El chip no corresponde a ningún socio registrado");
                }
            }
            catch (Exception ex)
            {
                Append($"❌ ERROR al buscar en BD: {ex.Message}");
            }
            
            Append("═══════════════════════════════════════════════");
        }

        private async Task CargarFotoSocioAsync(string nombreFoto)
        {
            try
            {
                string urlFoto = _rutaFotos + nombreFoto;
                Append($"📷 Cargando foto: {urlFoto}");
                
                using (var client = new System.Net.Http.HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(5);
                    var imageBytes = await client.GetByteArrayAsync(urlFoto);
                    
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        _picFotoSocio.Image = Image.FromStream(ms);
                        Append("✅ Foto cargada correctamente");
                    }
                }
            }
            catch (Exception ex)
            {
                Append($"⚠️ No se pudo cargar la foto: {ex.Message}");
                _picFotoSocio.Image = null;
            }
        }

        private Dictionary<string, string> ConsultarBD(string chip)
        {
            var resultado = new Dictionary<string, string>();
            
            try
            {
                var builder = new MySqlConnectionStringBuilder
                {
                    Server = _txtServer.Text,
                    Port = uint.TryParse(_txtPort.Text, out var p) ? p : 3306,
                    UserID = _txtUser.Text,
                    Password = _txtPassword.Text,
                    Database = _txtDatabase.Text,
                    ConnectionTimeout = 5
                };
                
                // Consulta a la tabla g_torn01 (socios) en bdd_cont - TODOS LOS CAMPOS
                                string query = @"SELECT * FROM g_torn01 
                                            WHERE Right(CONCAT('000000',CAST(torn_chip AS CHAR)),6) = @chip 
                                            LIMIT 1";

                using var connection = new MySqlConnection(builder.ConnectionString);
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@chip", chip);
                
                connection.Open();
                using var reader = command.ExecuteReader();
                
                if (reader.Read())
                {
                    // Iterar todos los campos de la tabla
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        var fieldName = reader.GetName(i);
                        var fieldValue = reader.IsDBNull(i) ? "[NULL]" : reader.GetValue(i).ToString();
                        resultado[fieldName] = fieldValue;
                    }
                    return resultado;
                }
                
                return null;
            }
            catch (Exception ex)
            {
                throw;
            }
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

        private void AbrirBuscarSocio()
        {
            try
            {
                var formBuscar = new FormBuscarSocio(
                    _txtServer.Text,
                    uint.TryParse(_txtPort.Text, out var p) ? p : 3306,
                    _txtUser.Text,
                    _txtPassword.Text,
                    _txtDatabase.Text,
                    _rutaFotos
                );
                formBuscar.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir búsqueda: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AbrirEventos()
        {
            try
            {
                // Obtener configuración de conexión LOCAL y REMOTA
                var connLocal = _config.GetSection("ConnectionLocal");
                var connRemote = _config.GetSection("ConnectionRemote");
                
                var formEventos = new FormEventos(
                    // Conexión LOCAL para eventos
                    connLocal["Server"] ?? "192.168.1.80",
                    uint.TryParse(connLocal["Port"], out var pLocal) ? pLocal : 3306,
                    connLocal["User"] ?? "root",
                    connLocal["Password"] ?? "",
                    "controlaccesos",
                    // Conexión REMOTA para socios
                    connRemote["Server"] ?? "127.0.0.1",
                    uint.TryParse(connRemote["Port"], out var pRemote) ? pRemote : 3333,
                    connRemote["User"] ?? "root",
                    connRemote["Password"] ?? "",
                    "bdd_cont",
                    // Ruta de fotos
                    _rutaFotos
                );
                formEventos.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir eventos: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Append(string message)
        {
            var sb = new StringBuilder(_txtLog.Text);
            if (sb.Length > 0) sb.AppendLine();
            sb.Append($"[{DateTime.Now:HH:mm:ss}] {message}");
            _txtLog.Text = sb.ToString();
            
            // Auto-scroll al final
            _txtLog.SelectionStart = _txtLog.Text.Length;
            _txtLog.ScrollToCaret();
        }
    }
}
