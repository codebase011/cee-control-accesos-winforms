// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.FrmControl
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using CAPORTMSQL.My;
using CAPORTMSQL.My.Resources;
using ClasesG;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using NuxIOAPI;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

#nullable disable
namespace CAPORTMSQL;

[DesignerGenerated]
public class FrmControl : Form
{
  private IContainer components;
  private FrmSeguimiento frm;
  private string ipe;
  private int port_e;
  private string ipb;
  private int port_b;
  private string ips;
  private int port_s;
  public string nivel;
  public long minutos;
  public string saludo;
  public string mensaje;
  public string caso;
  public string[] inf;
  public int cnt;
  public string informacion;
  public string origen;
  public int tiempoes;
  public int ReleVerde;
  public int ReleRojo;
  public int ReleRojoBicis;
  public int ReleVerdeBicis;
  public int ReleRojoSalida;
  public int ReleVerdeSalida;

  public FrmControl()
  {
    this.FormClosing += new FormClosingEventHandler(this.FrmControl_FormClosing);
    this.Load += new EventHandler(this.FrmControl_Load);
    this.frm = (FrmSeguimiento) Application.OpenForms["FrmSeguimiento"];
    this.nivel = "0";
    this.mensaje = "";
    this.caso = "OK";
    this.inf = new string[5];
    this.origen = "Puerta principal";
    this.tiempoes = Conversions.ToInteger(globales.VarRegistro[6, 1]);
    this.ReleVerde = Conversions.ToInteger(globales.VarRegistro[7, 1]);
    this.ReleRojo = Conversions.ToInteger(globales.VarRegistro[8, 1]);
    this.ReleRojoBicis = Conversions.ToInteger(globales.VarRegistro[10, 1]);
    this.ReleVerdeBicis = Conversions.ToInteger(globales.VarRegistro[9, 1]);
    this.ReleRojoSalida = Conversions.ToInteger(globales.VarRegistro[12, 1]);
    this.ReleVerdeSalida = Conversions.ToInteger(globales.VarRegistro[11, 1]);
    this.NxIo_entrada = new NuxIO();
    this.NxIo_bicis = new NuxIO();
    this.NxIo_Salida = new NuxIO();
    this.InitializeComponent();
  }

  [DebuggerNonUserCode]
  protected override void Dispose(bool disposing)
  {
    try
    {
      if (!disposing || this.components == null)
        return;
      this.components.Dispose();
    }
    finally
    {
      base.Dispose(disposing);
    }
  }

  [DebuggerStepThrough]
  private void InitializeComponent()
  {
    this.components = (IContainer) new System.ComponentModel.Container();
    DataGridViewCellStyle gridViewCellStyle = new DataGridViewCellStyle();
    this.RojoEntrada = new BackgroundWorker();
    this.VerdeEntrada = new BackgroundWorker();
    this.VerdeRojo_on = new BackgroundWorker();
    this.TabConReg = new TabControl();
    this.PagTabControl = new TabPage();
    this.GroupBox1 = new GroupBox();
    this.FotoSocio = new PictureBox();
    this.GroupBox2 = new GroupBox();
    this.TxChip = new TextBox();
    this.TxCodigoSocio = new TextBox();
    this.TxApellidosSocio = new TextBox();
    this.TxNombreSocio = new TextBox();
    this.GroupBox3 = new GroupBox();
    this.TxInformacion = new TextBox();
    this.PagTabRegistro = new TabPage();
    this.DataRegistro = new DataGridView();
    this.Foto = new DataGridViewImageColumn();
    this.RojoBicis = new BackgroundWorker();
    this.VerdeBicis = new BackgroundWorker();
    this.VerdeSalida = new BackgroundWorker();
    this.RojoSalida = new BackgroundWorker();
    this.TmReboteSalida = new System.Windows.Forms.Timer(this.components);
    this.Button1 = new Button();
    this.TabConReg.SuspendLayout();
    this.PagTabControl.SuspendLayout();
    this.GroupBox1.SuspendLayout();
    ((ISupportInitialize) this.FotoSocio).BeginInit();
    this.GroupBox2.SuspendLayout();
    this.GroupBox3.SuspendLayout();
    this.PagTabRegistro.SuspendLayout();
    ((ISupportInitialize) this.DataRegistro).BeginInit();
    this.SuspendLayout();
    this.RojoEntrada.WorkerReportsProgress = true;
    this.RojoEntrada.WorkerSupportsCancellation = true;
    this.VerdeEntrada.WorkerReportsProgress = true;
    this.VerdeEntrada.WorkerSupportsCancellation = true;
    this.VerdeRojo_on.WorkerReportsProgress = true;
    this.VerdeRojo_on.WorkerSupportsCancellation = true;
    this.TabConReg.Controls.Add((Control) this.PagTabControl);
    this.TabConReg.Controls.Add((Control) this.PagTabRegistro);
    this.TabConReg.Location = new Point(12, 12);
    this.TabConReg.Name = "TabConReg";
    this.TabConReg.SelectedIndex = 0;
    this.TabConReg.Size = new Size(678, 460);
    this.TabConReg.TabIndex = 0;
    this.PagTabControl.Controls.Add((Control) this.GroupBox1);
    this.PagTabControl.Controls.Add((Control) this.GroupBox2);
    this.PagTabControl.Controls.Add((Control) this.GroupBox3);
    this.PagTabControl.Location = new Point(4, 22);
    this.PagTabControl.Name = "PagTabControl";
    this.PagTabControl.Padding = new Padding(3);
    this.PagTabControl.Size = new Size(670, 434);
    this.PagTabControl.TabIndex = 0;
    this.PagTabControl.Text = "CONTROL DE ACCESO";
    this.PagTabControl.UseVisualStyleBackColor = true;
    this.GroupBox1.Controls.Add((Control) this.FotoSocio);
    this.GroupBox1.Location = new Point(35, 16 /*0x10*/);
    this.GroupBox1.Name = "GroupBox1";
    this.GroupBox1.Size = new Size(178, 209);
    this.GroupBox1.TabIndex = 9;
    this.GroupBox1.TabStop = false;
    this.FotoSocio.ErrorImage = (Image) CAPORTMSQL.My.Resources.Resources.imgnodisp;
    this.FotoSocio.InitialImage = (Image) null;
    this.FotoSocio.Location = new Point(6, 13);
    this.FotoSocio.Name = "FotoSocio";
    this.FotoSocio.Size = new Size(164, 190);
    this.FotoSocio.SizeMode = PictureBoxSizeMode.Zoom;
    this.FotoSocio.TabIndex = 4;
    this.FotoSocio.TabStop = false;
    this.GroupBox2.Controls.Add((Control) this.TxChip);
    this.GroupBox2.Controls.Add((Control) this.TxCodigoSocio);
    this.GroupBox2.Controls.Add((Control) this.TxApellidosSocio);
    this.GroupBox2.Controls.Add((Control) this.TxNombreSocio);
    this.GroupBox2.Location = new Point(248, 6);
    this.GroupBox2.Name = "GroupBox2";
    this.GroupBox2.Size = new Size(389, 228);
    this.GroupBox2.TabIndex = 10;
    this.GroupBox2.TabStop = false;
    this.TxChip.BackColor = SystemColors.InactiveBorder;
    this.TxChip.Font = new Font("Microsoft Sans Serif", 14.25f, FontStyle.Italic, GraphicsUnit.Point, (byte) 0);
    this.TxChip.Location = new Point(26, 19);
    this.TxChip.Name = "TxChip";
    this.TxChip.Size = new Size(341, 29);
    this.TxChip.TabIndex = 6;
    this.TxCodigoSocio.BackColor = SystemColors.InactiveBorder;
    this.TxCodigoSocio.Font = new Font("Microsoft Sans Serif", 14.25f, FontStyle.Italic, GraphicsUnit.Point, (byte) 0);
    this.TxCodigoSocio.Location = new Point(26, 74);
    this.TxCodigoSocio.Name = "TxCodigoSocio";
    this.TxCodigoSocio.Size = new Size(341, 29);
    this.TxCodigoSocio.TabIndex = 3;
    this.TxApellidosSocio.BackColor = SystemColors.InactiveBorder;
    this.TxApellidosSocio.Font = new Font("Microsoft Sans Serif", 14.25f, FontStyle.Italic, GraphicsUnit.Point, (byte) 0);
    this.TxApellidosSocio.Location = new Point(26, 179);
    this.TxApellidosSocio.Name = "TxApellidosSocio";
    this.TxApellidosSocio.Size = new Size(341, 29);
    this.TxApellidosSocio.TabIndex = 1;
    this.TxNombreSocio.BackColor = SystemColors.InactiveBorder;
    this.TxNombreSocio.Font = new Font("Microsoft Sans Serif", 14.25f, FontStyle.Italic, GraphicsUnit.Point, (byte) 0);
    this.TxNombreSocio.Location = new Point(26, 123);
    this.TxNombreSocio.Name = "TxNombreSocio";
    this.TxNombreSocio.Size = new Size(341, 29);
    this.TxNombreSocio.TabIndex = 0;
    this.GroupBox3.Controls.Add((Control) this.Button1);
    this.GroupBox3.Controls.Add((Control) this.TxInformacion);
    this.GroupBox3.Location = new Point(35, 239);
    this.GroupBox3.Name = "GroupBox3";
    this.GroupBox3.Size = new Size(602, 173);
    this.GroupBox3.TabIndex = 11;
    this.GroupBox3.TabStop = false;
    this.TxInformacion.BackColor = Color.FromArgb((int) byte.MaxValue, (int) byte.MaxValue, 192 /*0xC0*/);
    this.TxInformacion.Font = new Font("Microsoft Sans Serif", 15.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    this.TxInformacion.Location = new Point(15, 19);
    this.TxInformacion.Multiline = true;
    this.TxInformacion.Name = "TxInformacion";
    this.TxInformacion.Size = new Size(565, 128 /*0x80*/);
    this.TxInformacion.TabIndex = 2;
    this.PagTabRegistro.Controls.Add((Control) this.DataRegistro);
    this.PagTabRegistro.Location = new Point(4, 22);
    this.PagTabRegistro.Name = "PagTabRegistro";
    this.PagTabRegistro.Padding = new Padding(3);
    this.PagTabRegistro.Size = new Size(670, 434);
    this.PagTabRegistro.TabIndex = 1;
    this.PagTabRegistro.Text = "REGISTRO";
    this.PagTabRegistro.UseVisualStyleBackColor = true;
    this.DataRegistro.AllowUserToAddRows = false;
    this.DataRegistro.AllowUserToDeleteRows = false;
    this.DataRegistro.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    this.DataRegistro.Columns.AddRange((DataGridViewColumn) this.Foto);
    this.DataRegistro.Location = new Point(15, 16 /*0x10*/);
    this.DataRegistro.MultiSelect = false;
    this.DataRegistro.Name = "DataRegistro";
    this.DataRegistro.ReadOnly = true;
    this.DataRegistro.RowHeadersVisible = false;
    this.DataRegistro.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
    gridViewCellStyle.Font = new Font("Arial Narrow", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    this.DataRegistro.RowsDefaultCellStyle = gridViewCellStyle;
    this.DataRegistro.Size = new Size(635, 391);
    this.DataRegistro.TabIndex = 1;
    this.Foto.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
    this.Foto.HeaderText = "Foto";
    this.Foto.Name = "Foto";
    this.Foto.ReadOnly = true;
    this.Foto.Width = 34;
    this.RojoBicis.WorkerReportsProgress = true;
    this.RojoBicis.WorkerSupportsCancellation = true;
    this.VerdeBicis.WorkerReportsProgress = true;
    this.VerdeBicis.WorkerSupportsCancellation = true;
    this.VerdeSalida.WorkerReportsProgress = true;
    this.VerdeSalida.WorkerSupportsCancellation = true;
    this.RojoSalida.WorkerReportsProgress = true;
    this.RojoSalida.WorkerSupportsCancellation = true;
    this.Button1.Location = new Point(527, 144 /*0x90*/);
    this.Button1.Name = "Button1";
    this.Button1.Size = new Size(75, 23);
    this.Button1.TabIndex = 3;
    this.Button1.Text = "Button1";
    this.Button1.UseVisualStyleBackColor = true;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(698, 515);
    this.Controls.Add((Control) this.TabConReg);
    this.Name = nameof (FrmControl);
    this.Text = "CONTROL DE ACCESO A CIUDAD DEPORTIVA";
    this.TabConReg.ResumeLayout(false);
    this.PagTabControl.ResumeLayout(false);
    this.GroupBox1.ResumeLayout(false);
    ((ISupportInitialize) this.FotoSocio).EndInit();
    this.GroupBox2.ResumeLayout(false);
    this.GroupBox2.PerformLayout();
    this.GroupBox3.ResumeLayout(false);
    this.GroupBox3.PerformLayout();
    this.PagTabRegistro.ResumeLayout(false);
    ((ISupportInitialize) this.DataRegistro).EndInit();
    this.ResumeLayout(false);
  }

  internal virtual BackgroundWorker RojoEntrada
  {
    get => this._RojoEntrada;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      DoWorkEventHandler workEventHandler = new DoWorkEventHandler(this.RojoEntrada_DoWork);
      BackgroundWorker rojoEntrada1 = this._RojoEntrada;
      if (rojoEntrada1 != null)
        rojoEntrada1.DoWork -= workEventHandler;
      this._RojoEntrada = value;
      BackgroundWorker rojoEntrada2 = this._RojoEntrada;
      if (rojoEntrada2 == null)
        return;
      rojoEntrada2.DoWork += workEventHandler;
    }
  }

  internal virtual BackgroundWorker VerdeEntrada
  {
    get => this._VerdeEntrada;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      DoWorkEventHandler workEventHandler = new DoWorkEventHandler(this.VerdeEntrada_DoWork);
      BackgroundWorker verdeEntrada1 = this._VerdeEntrada;
      if (verdeEntrada1 != null)
        verdeEntrada1.DoWork -= workEventHandler;
      this._VerdeEntrada = value;
      BackgroundWorker verdeEntrada2 = this._VerdeEntrada;
      if (verdeEntrada2 == null)
        return;
      verdeEntrada2.DoWork += workEventHandler;
    }
  }

  internal virtual BackgroundWorker VerdeRojo_on
  {
    get => this._VerdeRojo_on;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      DoWorkEventHandler workEventHandler = new DoWorkEventHandler(this.VerdeRojo_on_DoWork);
      BackgroundWorker verdeRojoOn1 = this._VerdeRojo_on;
      if (verdeRojoOn1 != null)
        verdeRojoOn1.DoWork -= workEventHandler;
      this._VerdeRojo_on = value;
      BackgroundWorker verdeRojoOn2 = this._VerdeRojo_on;
      if (verdeRojoOn2 == null)
        return;
      verdeRojoOn2.DoWork += workEventHandler;
    }
  }

  [field: AccessedThroughProperty("TabConReg")]
  internal virtual TabControl TabConReg { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("PagTabControl")]
  internal virtual TabPage PagTabControl { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("GroupBox1")]
  internal virtual GroupBox GroupBox1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("GroupBox2")]
  internal virtual GroupBox GroupBox2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("TxChip")]
  internal virtual TextBox TxChip { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("TxCodigoSocio")]
  internal virtual TextBox TxCodigoSocio { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("TxApellidosSocio")]
  internal virtual TextBox TxApellidosSocio { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("TxNombreSocio")]
  internal virtual TextBox TxNombreSocio { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("GroupBox3")]
  internal virtual GroupBox GroupBox3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("TxInformacion")]
  internal virtual TextBox TxInformacion { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("PagTabRegistro")]
  internal virtual TabPage PagTabRegistro { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual DataGridView DataRegistro
  {
    get => this._DataRegistro;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      DataGridViewCellFormattingEventHandler formattingEventHandler = new DataGridViewCellFormattingEventHandler(this.DataRegistro_CellFormatting);
      DataGridView dataRegistro1 = this._DataRegistro;
      if (dataRegistro1 != null)
        dataRegistro1.CellFormatting -= formattingEventHandler;
      this._DataRegistro = value;
      DataGridView dataRegistro2 = this._DataRegistro;
      if (dataRegistro2 == null)
        return;
      dataRegistro2.CellFormatting += formattingEventHandler;
    }
  }

  [field: AccessedThroughProperty("Foto")]
  internal virtual DataGridViewImageColumn Foto { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("FotoSocio")]
  public virtual PictureBox FotoSocio { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual BackgroundWorker RojoBicis
  {
    get => this._RojoBicis;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      DoWorkEventHandler workEventHandler = new DoWorkEventHandler(this.RojoBicis_DoWork);
      BackgroundWorker rojoBicis1 = this._RojoBicis;
      if (rojoBicis1 != null)
        rojoBicis1.DoWork -= workEventHandler;
      this._RojoBicis = value;
      BackgroundWorker rojoBicis2 = this._RojoBicis;
      if (rojoBicis2 == null)
        return;
      rojoBicis2.DoWork += workEventHandler;
    }
  }

  internal virtual BackgroundWorker VerdeBicis
  {
    get => this._VerdeBicis;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      DoWorkEventHandler workEventHandler = new DoWorkEventHandler(this.VerdeBicis_DoWork);
      BackgroundWorker verdeBicis1 = this._VerdeBicis;
      if (verdeBicis1 != null)
        verdeBicis1.DoWork -= workEventHandler;
      this._VerdeBicis = value;
      BackgroundWorker verdeBicis2 = this._VerdeBicis;
      if (verdeBicis2 == null)
        return;
      verdeBicis2.DoWork += workEventHandler;
    }
  }

  internal virtual BackgroundWorker VerdeSalida
  {
    get => this._VerdeSalida;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      DoWorkEventHandler workEventHandler = new DoWorkEventHandler(this.VerdeSalida_DoWork);
      BackgroundWorker verdeSalida1 = this._VerdeSalida;
      if (verdeSalida1 != null)
        verdeSalida1.DoWork -= workEventHandler;
      this._VerdeSalida = value;
      BackgroundWorker verdeSalida2 = this._VerdeSalida;
      if (verdeSalida2 == null)
        return;
      verdeSalida2.DoWork += workEventHandler;
    }
  }

  [field: AccessedThroughProperty("RojoSalida")]
  internal virtual BackgroundWorker RojoSalida { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual System.Windows.Forms.Timer TmReboteSalida
  {
    get => this._TmReboteSalida;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.TmReboteSalida_Tick);
      System.Windows.Forms.Timer tmReboteSalida1 = this._TmReboteSalida;
      if (tmReboteSalida1 != null)
        tmReboteSalida1.Tick -= eventHandler;
      this._TmReboteSalida = value;
      System.Windows.Forms.Timer tmReboteSalida2 = this._TmReboteSalida;
      if (tmReboteSalida2 == null)
        return;
      tmReboteSalida2.Tick += eventHandler;
    }
  }

  [field: AccessedThroughProperty("Button1")]
  internal virtual Button Button1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  private virtual NuxIO NxIo_entrada
  {
    get => this._NxIo_entrada;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      NuxIO.ValueEnteredEventHandler enteredEventHandler = new NuxIO.ValueEnteredEventHandler(this.NxIo_entrada_ValueEnteredEvent);
      NuxIO nxIoEntrada1 = this._NxIo_entrada;
      if (nxIoEntrada1 != null)
        nxIoEntrada1.ValueEnteredEvent -= enteredEventHandler;
      this._NxIo_entrada = value;
      NuxIO nxIoEntrada2 = this._NxIo_entrada;
      if (nxIoEntrada2 == null)
        return;
      nxIoEntrada2.ValueEnteredEvent += enteredEventHandler;
    }
  }

  private virtual NuxIO NxIo_bicis
  {
    get => this._NxIo_bicis;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      NuxIO.ValueEnteredEventHandler enteredEventHandler = new NuxIO.ValueEnteredEventHandler(this.NxIo_bicis_ValueEnteredEvent);
      NuxIO nxIoBicis1 = this._NxIo_bicis;
      if (nxIoBicis1 != null)
        nxIoBicis1.ValueEnteredEvent -= enteredEventHandler;
      this._NxIo_bicis = value;
      NuxIO nxIoBicis2 = this._NxIo_bicis;
      if (nxIoBicis2 == null)
        return;
      nxIoBicis2.ValueEnteredEvent += enteredEventHandler;
    }
  }

  private virtual NuxIO NxIo_Salida
  {
    get => this._NxIo_Salida;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      NuxIO.ValueEnteredEventHandler enteredEventHandler = new NuxIO.ValueEnteredEventHandler(this.NxIo_Salida_ValueEnteredEvent);
      NuxIO nxIoSalida1 = this._NxIo_Salida;
      if (nxIoSalida1 != null)
        nxIoSalida1.ValueEnteredEvent -= enteredEventHandler;
      this._NxIo_Salida = value;
      NuxIO nxIoSalida2 = this._NxIo_Salida;
      if (nxIoSalida2 == null)
        return;
      nxIoSalida2.ValueEnteredEvent += enteredEventHandler;
    }
  }

  private void FrmControl_FormClosing(object sender, FormClosingEventArgs e)
  {
    if (Interaction.MsgBox((object) "¿ ESTA SEGURO DE CERRAR EL CONTROL DE ACCESOS ?\nSI LO HACE EL LECTOR DEJARÁ DE FUNCIONAR", MsgBoxStyle.YesNo | MsgBoxStyle.Question, (object) "CONFIRME ACCION") == MsgBoxResult.No)
    {
      e.Cancel = true;
    }
    else
    {
      try
      {
        this.NxIo_entrada.SetRelay(1, false);
        this.NxIo_entrada.SetRelay(2, false);
        this.NxIo_entrada.Close();
        this.NxIo_bicis.SetRelay(1, false);
        this.NxIo_bicis.SetRelay(2, false);
        this.NxIo_bicis.Close();
        this.NxIo_Salida.SetRelay(1, false);
        this.NxIo_Salida.SetRelay(2, false);
        this.NxIo_Salida.Close();
        this.VerdeEntrada.CancelAsync();
        this.RojoEntrada.CancelAsync();
        this.VerdeRojo_on.CancelAsync();
        this.VerdeBicis.CancelAsync();
        this.RojoBicis.CancelAsync();
        this.VerdeSalida.CancelAsync();
        this.RojoSalida.CancelAsync();
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        Exception exception = ex;
        if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
        {
          int num = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}");
        }
        ProjectData.ClearProjectError();
      }
    }
  }

  private void FrmControl_Load(object sender, EventArgs e)
  {
    this.ipe = globales.VarRegistro[0, 1];
    this.port_e = Conversions.ToInteger(globales.VarRegistro[1, 1]);
    this.ipb = globales.VarRegistro[2, 1];
    this.port_b = Conversions.ToInteger(globales.VarRegistro[3, 1]);
    this.ips = globales.VarRegistro[4, 1];
    this.port_s = Conversions.ToInteger(globales.VarRegistro[5, 1]);
    Control.CheckForIllegalCrossThreadCalls = true;
    int num1;
    try
    {
      this.NxIo_entrada.DestinationAddress = this.ipe;
      this.NxIo_entrada.PortNo = this.port_e;
      num1 = this.NxIo_entrada.Open();
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Exception exception = ex;
      if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
      {
        int num2 = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}");
      }
      ProjectData.ClearProjectError();
    }
    try
    {
      this.NxIo_bicis.DestinationAddress = this.ipb;
      this.NxIo_bicis.PortNo = this.port_b;
      num1 = this.NxIo_bicis.Open();
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Exception exception = ex;
      if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
      {
        int num3 = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}");
      }
      ProjectData.ClearProjectError();
    }
    try
    {
      this.NxIo_Salida.DestinationAddress = this.ips;
      this.NxIo_Salida.PortNo = this.port_s;
      num1 = this.NxIo_Salida.Open();
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Exception exception = ex;
      if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
      {
        int num4 = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}");
      }
      ProjectData.ClearProjectError();
    }
    this.DataRegistro.RowTemplate.Height = 65;
    MyProject.Forms.FrmSeguimiento.Location = new Point()
    {
      X = Conversions.ToInteger(globales.VarRegistro[27, 1]),
      Y = Conversions.ToInteger(globales.VarRegistro[28, 1])
    };
    MyProject.Forms.FrmSeguimiento.Show();
    this.TmReboteSalida.Enabled = false;
    this.TmReboteSalida.Interval = 31 /*0x1F*/;
  }

  private void NxIo_entrada_ValueEnteredEvent(object sender, ValueEnteredEventArgs e)
  {
    if (this.RojoEntrada.IsBusy | this.VerdeEntrada.IsBusy | this.VerdeRojo_on.IsBusy)
      return;
    globales.PuntoAcceso = "ENTRADA PORT";
    try
    {
      if (e.Type == 2)
      {
        ExtraerChip extraerChip = new ExtraerChip();
        extraerChip.entrada = e.Value;
        extraerChip.extaer();
        this.ProcesarEntrada(Funciones.FormatCeros(extraerChip.salida, 6));
      }
      else
      {
        if (e.Type == 4)
          this.AperturaManual();
        if (e.Type == 3)
          this.Registrar("CONTADOR", $"{e.IPAddress}-{e.Type.ToString()}", "", "SALIDA PORT", "", "", (byte) 1, "", "", globales.contador.ToString());
      }
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Exception exception = ex;
      if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
      {
        int num = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}");
      }
      ProjectData.ClearProjectError();
    }
  }

  private void RojoEntrada_DoWork(object sender, DoWorkEventArgs e)
  {
    this.NxIo_entrada.DestinationAddress = this.ipe;
    this.NxIo_entrada.SetRelay(this.ReleRojo, true);
    Thread.Sleep(this.tiempoes);
    this.NxIo_entrada.DestinationAddress = this.ipe;
    this.NxIo_entrada.SetRelay(this.ReleRojo, false);
    this.NxIo_entrada.SetRelay(this.ReleVerde, false);
  }

  private void VerdeEntrada_DoWork(object sender, DoWorkEventArgs e)
  {
    this.NxIo_entrada.DestinationAddress = this.ipe;
    this.NxIo_entrada.SetRelay(this.ReleVerde, true);
    Thread.Sleep(this.tiempoes);
    this.NxIo_entrada.DestinationAddress = this.ipe;
    this.NxIo_entrada.SetRelay(this.ReleRojo, false);
    this.NxIo_entrada.SetRelay(this.ReleVerde, false);
  }

  private void VerdeRojo_on_DoWork(object sender, DoWorkEventArgs e)
  {
    this.NxIo_entrada.DestinationAddress = this.ipe;
    this.NxIo_entrada.SetRelay(this.ReleVerde, true);
    this.NxIo_entrada.SetRelay(this.ReleRojo, true);
    Thread.Sleep(this.tiempoes);
    this.NxIo_entrada.DestinationAddress = this.ipe;
    this.NxIo_entrada.SetRelay(this.ReleRojo, false);
    this.NxIo_entrada.SetRelay(this.ReleVerde, false);
  }

  private void DataRegistro_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
  {
  }

  public bool MycallBack() => false;

  private void ActualizarGrid()
  {
  }

  public void ProcesarEntrada(string evalue)
  {
    globales.socio = new ClSocio(evalue);
    if (Operators.CompareString(globales.FAnterior, DateTime.Today.ToString("d"), false) != 0)
    {
      globales.contador = 0;
      globales.contadorbicis = 0;
      globales.FAnterior = DateTime.Today.ToString("d");
      Funciones.EnviarEmail(Funciones.InformeBloqueos());
    }
    else if (Operators.CompareString(globales.PuntoAcceso, "ENTRADA PORT", false) == 0)
      checked { ++globales.contador; }
    else
      checked { ++globales.contadorbicis; }
    Array.Clear((Array) this.inf, 0, 4);
    try
    {
      if (globales.socio.encontrado)
      {
        if (!globales.socio.bloquear)
          this.VerdeEntrada.RunWorkerAsync();
        else
          this.RojoEntrada.RunWorkerAsync();
        this.PresentarInformacion();
        int num = Operators.CompareString(globales.PuntoAcceso, "ENTRADA PORT", false) != 0 ? globales.contadorbicis : globales.contador;
        this.Registrar("SOCIO", globales.socio.accion, globales.socio.chip, globales.PuntoAcceso, $"{globales.socio.nombreC}, {globales.socio.apellidos}", globales.socio.msgtxt, (byte) 1, "", Conversions.ToString(globales.socio.bloquear), Conversions.ToString(num));
      }
      else
      {
        ClEmp Clemp = new ClEmp(evalue);
        if (Clemp.encontrado)
        {
          if (Funciones.DatosValidos(evalue, DateAndTime.Now, "E") == 0)
            Funciones.RegistrarEmpleado(Clemp, "E");
          this.VerdeEntrada.RunWorkerAsync();
        }
      }
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Exception exception = ex;
      if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
      {
        int num = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}");
      }
      ProjectData.ClearProjectError();
    }
  }

  private void PresentarInformacion()
  {
    if (this.InvokeRequired)
    {
      this.Invoke((Delegate) new FrmControl.PresentarInformacionDel(this.PresentarInformacion));
    }
    else
    {
      Point point = new Point();
      point.X = Conversions.ToInteger(globales.VarRegistro[29, 1]);
      point.Y = Conversions.ToInteger(globales.VarRegistro[30, 1]);
      MyProject.Forms.FrmSeguimiento.TopMost = true;
      if (Operators.CompareString(globales.socio.nivel, "1", false) == 0)
      {
        MyProject.Forms.FrmSeguimiento.TInfo.Enabled = true;
        MyProject.Forms.FrmSeguimiento.TInfo.Start();
        MyProject.Forms.FrmSeguimiento.Location = point;
      }
      if (Operators.CompareString(globales.socio.nivel, "2", false) == 0)
      {
        MyProject.Forms.FrmSeguimiento.TInfo.Enabled = true;
        MyProject.Forms.FrmSeguimiento.Location = point;
        MyProject.Forms.FrmSeguimiento.TInfo.Start();
      }
      try
      {
        Interaction.Shell("C:\\Program Files (x86)\\Sodels\\SodelsCot Empresarial\\sdcot.exe " + globales.socio.msgvoz);
      }
      catch (Exception ex)
      {
        ProjectData.SetProjectError(ex);
        Exception exception = ex;
        if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
        {
          int num = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}");
        }
        ProjectData.ClearProjectError();
      }
      if (globales.ConecServerFotos)
      {
        try
        {
          this.FotoSocio.ImageLocation = globales.VarRegistro[15, 1] + globales.socio.foto;
          this.FotoSocio.Load();
        }
        catch (Exception ex)
        {
          ProjectData.SetProjectError(ex);
          this.FotoSocio.Image = (Image) CAPORTMSQL.My.Resources.Resources.imgnodisp;
          ProjectData.ClearProjectError();
        }
      }
      else
        this.FotoSocio.Image = (Image) Resource1.descon;
      this.TxCodigoSocio.Text = "Nº SOCIO: " + globales.socio.accion;
      this.TxChip.Text = "NUMERO CHIP: " + globales.socio.chip;
      this.TxNombreSocio.Text = globales.socio.nombreC;
      this.TxApellidosSocio.Text = globales.socio.apellidos;
      this.TxInformacion.Text = globales.socio.msgtxt;
      MyProject.Forms.FrmSeguimiento.Actualizar();
    }
  }

  private void Registrar(
    string sujeto,
    string identificador,
    string chip,
    string accion,
    string datos,
    string resultado,
    byte activo,
    string nota,
    string respuesta,
    string contador)
  {
    MySqlConnection connection = new MySqlConnection(globales.cadxl);
    MySqlCommand mySqlCommand = new MySqlCommand($"INSERT INTO controlaccesos.eventos  (even_sujeto,even_identificador,even_chip,even_accion,even_datos,even_resultado,even_activo,even_nota,even_respuesta,even_contador) VALUES ('{sujeto}','{identificador}','{chip}','{accion}','{datos}','{resultado}',1,'{nota}','{respuesta}','{contador}');", connection);
    try
    {
      connection.Open();
      mySqlCommand.ExecuteNonQuery();
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      connection.Close();
      ProjectData.ClearProjectError();
    }
    connection.Close();
  }

  private void VerdeBicis_DoWork(object sender, DoWorkEventArgs e)
  {
    try
    {
      this.NxIo_bicis.DestinationAddress = this.ipb;
      this.NxIo_bicis.SetRelay(this.ReleVerdeBicis, true);
      Thread.Sleep(500);
      this.NxIo_bicis.DestinationAddress = this.ipb;
      this.NxIo_bicis.SetRelay(this.ReleRojoBicis, false);
      this.NxIo_bicis.SetRelay(this.ReleVerdeBicis, false);
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Exception exception = ex;
      if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
      {
        int num = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}");
      }
      ProjectData.ClearProjectError();
    }
  }

  private void RojoBicis_DoWork(object sender, DoWorkEventArgs e)
  {
    this.NxIo_bicis.DestinationAddress = this.ipb;
    this.NxIo_bicis.SetRelay(this.ReleRojoBicis, true);
    Thread.Sleep(500);
    this.NxIo_bicis.DestinationAddress = this.ipb;
    this.NxIo_bicis.SetRelay(this.ReleRojoBicis, false);
    this.NxIo_bicis.SetRelay(this.ReleVerdeBicis, false);
  }

  private void NxIo_bicis_ValueEnteredEvent(object sender, ValueEnteredEventArgs e)
  {
    globales.PuntoAcceso = "ENTRADA BICIS";
    if (this.RojoBicis.IsBusy | this.VerdeBicis.IsBusy)
      return;
    try
    {
      if (e.Type == 2)
        this.VerdeBicis.RunWorkerAsync();
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Exception exception = ex;
      if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
      {
        int num = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}");
      }
      ProjectData.ClearProjectError();
    }
  }

  public void ProcesarEntradaBicis(string ntar)
  {
    globales.socio = new ClSocio(ntar);
    Array.Clear((Array) this.inf, 0, 4);
    try
    {
      if (!globales.socio.bloquear)
        this.VerdeBicis.RunWorkerAsync();
      else
        this.RojoBicis.RunWorkerAsync();
      this.PresentarInformacion();
      this.Registrar("SOCIO", globales.socio.accion, globales.socio.chip, globales.PuntoAcceso, $"{globales.socio.nombreC}, {globales.socio.apellidos}", globales.socio.msgtxt, (byte) 1, "", Conversions.ToString(globales.socio.bloquear), Conversions.ToString(globales.contador));
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      ProjectData.ClearProjectError();
    }
  }

  private void AperturaManual()
  {
    try
    {
      this.VerdeEntrada.RunWorkerAsync();
      this.Registrar("SOCIO", "", "", "APERTURA MANUAL", "N.D", "", (byte) 1, "", "", Conversions.ToString(globales.contador));
      Interaction.Shell("C:\\Program Files (x86)\\Sodels\\SodelsCot Empresarial\\sdcot.exe PASE POR FAVOR, RECUERDE USAR SU CARNET DE SOCIO. GRACIAS");
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      ProjectData.ClearProjectError();
    }
  }

  private void NxIo_Salida_ValueEnteredEvent(object sender, ValueEnteredEventArgs e)
  {
    if (this.RojoSalida.IsBusy | this.VerdeSalida.IsBusy)
      return;
    globales.PuntoAcceso = "SALIDA PORT";
    try
    {
      if (e.Type == 2)
      {
        ExtraerChip extraerChip = new ExtraerChip();
        extraerChip.entrada = e.Value;
        extraerChip.extaer();
        ClEmp Clemp = new ClEmp(Funciones.FormatCeros(extraerChip.salida, 6));
        if (Clemp.encontrado)
        {
          if (Funciones.DatosValidos(Clemp.chip, DateAndTime.Now, "S") == 0)
            Funciones.RegistrarEmpleado(Clemp, "S");
          else
            Interaction.Beep();
          this.VerdeSalida.RunWorkerAsync();
        }
      }
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Exception exception = ex;
      if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
      {
        int num = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}");
      }
      ProjectData.ClearProjectError();
    }
  }

  private void VerdeSalida_DoWork(object sender, DoWorkEventArgs e)
  {
    try
    {
      this.NxIo_Salida.DestinationAddress = this.ips;
      this.NxIo_Salida.SetRelay(this.ReleVerdeSalida, true);
      Thread.Sleep(500);
      this.NxIo_Salida.DestinationAddress = this.ips;
      this.NxIo_Salida.SetRelay(this.ReleRojoSalida, false);
      this.NxIo_Salida.SetRelay(this.ReleVerdeSalida, false);
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Exception exception = ex;
      if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
      {
        int num = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}");
      }
      ProjectData.ClearProjectError();
    }
  }

  private void TmReboteSalida_Tick(object sender, EventArgs e)
  {
    this.TmReboteSalida.Enabled = false;
    this.TmReboteSalida.Stop();
  }

  private void PruebaPlaca(ref ValueEnteredEventArgs ee)
  {
    ee.Type = 2;
    ee.Value = "99999";
  }

  public delegate void PresentarInformacionDel();
}
