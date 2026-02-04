// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.FrmFicha
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using CAPORTMSQL.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

#nullable disable
namespace CAPORTMSQL;

[DesignerGenerated]
public class FrmFicha : Form
{
  private IContainer components;
  private MySqlConnection cnsq;

  public FrmFicha()
  {
    this.FormClosed += new FormClosedEventHandler(this.FrmFicha_FormClosed);
    this.Load += new EventHandler(this.FrmFicha_Load);
    this.cnsq = new MySqlConnection(globales.cadxr);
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
    this.GridSocios = new DataGridView();
    this.TxEntrada = new TextBox();
    this.SimularEntrada = new Button();
    this.FotoSocio = new PictureBox();
    this.Label1 = new Label();
    this.ISoc = new TextBox();
    this.MenuAcciones = new MenuStrip();
    this.SimularEntradaToolStripMenuItem = new ToolStripMenuItem();
    this.Desbloquear = new ToolStripMenuItem();
    this.SimularEntradaPorteria = new ToolStripMenuItem();
    this.BorrarTodosAvisosEste = new ToolStripMenuItem();
    this.BorrarTodosAvisos = new ToolStripMenuItem();
    this.SimularEntradaBicis = new ToolStripMenuItem();
    ((ISupportInitialize) this.GridSocios).BeginInit();
    ((ISupportInitialize) this.FotoSocio).BeginInit();
    this.MenuAcciones.SuspendLayout();
    this.SuspendLayout();
    this.GridSocios.AllowUserToAddRows = false;
    this.GridSocios.AllowUserToDeleteRows = false;
    this.GridSocios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    this.GridSocios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.GridSocios.GridColor = Color.FromArgb((int) byte.MaxValue, 224 /*0xE0*/, 192 /*0xC0*/);
    this.GridSocios.Location = new Point(12, 238);
    this.GridSocios.MultiSelect = false;
    this.GridSocios.Name = "GridSocios";
    this.GridSocios.ReadOnly = true;
    this.GridSocios.SelectionMode = DataGridViewSelectionMode.CellSelect;
    this.GridSocios.Size = new Size(662, 202);
    this.GridSocios.TabIndex = 0;
    this.TxEntrada.BackColor = Color.FromArgb((int) byte.MaxValue, 224 /*0xE0*/, 192 /*0xC0*/);
    this.TxEntrada.Location = new Point(469, 3);
    this.TxEntrada.Name = "TxEntrada";
    this.TxEntrada.Size = new Size(205, 20);
    this.TxEntrada.TabIndex = 1;
    this.SimularEntrada.Location = new Point(352, 446);
    this.SimularEntrada.Name = "SimularEntrada";
    this.SimularEntrada.Size = new Size(112 /*0x70*/, 23);
    this.SimularEntrada.TabIndex = 2;
    this.SimularEntrada.Text = "Simular Entrada";
    this.SimularEntrada.UseVisualStyleBackColor = true;
    this.FotoSocio.Location = new Point(12, 32 /*0x20*/);
    this.FotoSocio.Name = "FotoSocio";
    this.FotoSocio.Size = new Size(122, 159);
    this.FotoSocio.SizeMode = PictureBoxSizeMode.Zoom;
    this.FotoSocio.TabIndex = 3;
    this.FotoSocio.TabStop = false;
    this.Label1.AutoSize = true;
    this.Label1.Location = new Point(364, 7);
    this.Label1.Name = "Label1";
    this.Label1.Size = new Size(102, 13);
    this.Label1.TabIndex = 4;
    this.Label1.Text = "Buscar por apellidos";
    this.ISoc.Location = new Point(162, 32 /*0x20*/);
    this.ISoc.Multiline = true;
    this.ISoc.Name = "ISoc";
    this.ISoc.Size = new Size(511 /*0x01FF*/, 200);
    this.ISoc.TabIndex = 5;
    this.MenuAcciones.Items.AddRange(new ToolStripItem[1]
    {
      (ToolStripItem) this.SimularEntradaToolStripMenuItem
    });
    this.MenuAcciones.Location = new Point(0, 0);
    this.MenuAcciones.Name = "MenuAcciones";
    this.MenuAcciones.Size = new Size(681, 24);
    this.MenuAcciones.TabIndex = 6;
    this.MenuAcciones.Text = "MenuAcciones";
    this.SimularEntradaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[5]
    {
      (ToolStripItem) this.Desbloquear,
      (ToolStripItem) this.SimularEntradaPorteria,
      (ToolStripItem) this.BorrarTodosAvisosEste,
      (ToolStripItem) this.BorrarTodosAvisos,
      (ToolStripItem) this.SimularEntradaBicis
    });
    this.SimularEntradaToolStripMenuItem.Name = "SimularEntradaToolStripMenuItem";
    this.SimularEntradaToolStripMenuItem.Size = new Size(67, 20);
    this.SimularEntradaToolStripMenuItem.Text = "Acciones";
    this.Desbloquear.Name = "Desbloquear";
    this.Desbloquear.Size = new Size(201, 22);
    this.Desbloquear.Text = "Desbloquear";
    this.SimularEntradaPorteria.Name = "SimularEntradaPorteria";
    this.SimularEntradaPorteria.Size = new Size(201, 22);
    this.SimularEntradaPorteria.Text = "Simular entrada porteria";
    this.BorrarTodosAvisosEste.Name = "BorrarTodosAvisosEste";
    this.BorrarTodosAvisosEste.Size = new Size(201, 22);
    this.BorrarTodosAvisosEste.Tag = (object) "admin";
    this.BorrarTodosAvisosEste.Text = "Borrar avisos de este";
    this.BorrarTodosAvisos.Name = "BorrarTodosAvisos";
    this.BorrarTodosAvisos.Size = new Size(201, 22);
    this.BorrarTodosAvisos.Tag = (object) "admin";
    this.BorrarTodosAvisos.Text = "Borrar avisos de todos";
    this.SimularEntradaBicis.Name = "SimularEntradaBicis";
    this.SimularEntradaBicis.Size = new Size(201, 22);
    this.SimularEntradaBicis.Text = "Simular entrada bicis";
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(681, 478);
    this.Controls.Add((Control) this.ISoc);
    this.Controls.Add((Control) this.Label1);
    this.Controls.Add((Control) this.FotoSocio);
    this.Controls.Add((Control) this.SimularEntrada);
    this.Controls.Add((Control) this.TxEntrada);
    this.Controls.Add((Control) this.GridSocios);
    this.Controls.Add((Control) this.MenuAcciones);
    this.FormBorderStyle = FormBorderStyle.FixedDialog;
    this.MainMenuStrip = this.MenuAcciones;
    this.MaximizeBox = false;
    this.Name = nameof (FrmFicha);
    this.StartPosition = FormStartPosition.CenterParent;
    this.Text = "BUSQUEDA DE SOCIOS";
    ((ISupportInitialize) this.GridSocios).EndInit();
    ((ISupportInitialize) this.FotoSocio).EndInit();
    this.MenuAcciones.ResumeLayout(false);
    this.MenuAcciones.PerformLayout();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  internal virtual DataGridView GridSocios
  {
    get => this._GridSocios;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      DataGridViewCellEventHandler cellEventHandler = new DataGridViewCellEventHandler(this.GridSocios_CellContentDoubleClick);
      DataGridViewCellMouseEventHandler mouseEventHandler = new DataGridViewCellMouseEventHandler(this.GridSocios_CellMouseClick);
      DataGridView gridSocios1 = this._GridSocios;
      if (gridSocios1 != null)
      {
        gridSocios1.CellContentDoubleClick -= cellEventHandler;
        gridSocios1.CellMouseClick -= mouseEventHandler;
      }
      this._GridSocios = value;
      DataGridView gridSocios2 = this._GridSocios;
      if (gridSocios2 == null)
        return;
      gridSocios2.CellContentDoubleClick += cellEventHandler;
      gridSocios2.CellMouseClick += mouseEventHandler;
    }
  }

  internal virtual TextBox TxEntrada
  {
    get => this._TxEntrada;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.TxEntrada_TextChanged);
      TextBox txEntrada1 = this._TxEntrada;
      if (txEntrada1 != null)
        txEntrada1.TextChanged -= eventHandler;
      this._TxEntrada = value;
      TextBox txEntrada2 = this._TxEntrada;
      if (txEntrada2 == null)
        return;
      txEntrada2.TextChanged += eventHandler;
    }
  }

  [field: AccessedThroughProperty("SimularEntrada")]
  internal virtual Button SimularEntrada { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("FotoSocio")]
  internal virtual PictureBox FotoSocio { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Label1")]
  internal virtual Label Label1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual TextBox ISoc
  {
    get => this._ISoc;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.ISoc_TextChanged);
      TextBox isoc1 = this._ISoc;
      if (isoc1 != null)
        isoc1.TextChanged -= eventHandler;
      this._ISoc = value;
      TextBox isoc2 = this._ISoc;
      if (isoc2 == null)
        return;
      isoc2.TextChanged += eventHandler;
    }
  }

  [field: AccessedThroughProperty("MenuAcciones")]
  internal virtual MenuStrip MenuAcciones { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("SimularEntradaToolStripMenuItem")]
  internal virtual ToolStripMenuItem SimularEntradaToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual ToolStripMenuItem SimularEntradaPorteria
  {
    get => this._SimularEntradaPorteria;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.SilumarEntradaPorteriaToolStripMenuItem_Click);
      ToolStripMenuItem simularEntradaPorteria1 = this._SimularEntradaPorteria;
      if (simularEntradaPorteria1 != null)
        simularEntradaPorteria1.Click -= eventHandler;
      this._SimularEntradaPorteria = value;
      ToolStripMenuItem simularEntradaPorteria2 = this._SimularEntradaPorteria;
      if (simularEntradaPorteria2 == null)
        return;
      simularEntradaPorteria2.Click += eventHandler;
    }
  }

  internal virtual ToolStripMenuItem BorrarTodosAvisosEste
  {
    get => this._BorrarTodosAvisosEste;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.BorrarTodosAvisosEste_Click);
      ToolStripMenuItem borrarTodosAvisosEste1 = this._BorrarTodosAvisosEste;
      if (borrarTodosAvisosEste1 != null)
        borrarTodosAvisosEste1.Click -= eventHandler;
      this._BorrarTodosAvisosEste = value;
      ToolStripMenuItem borrarTodosAvisosEste2 = this._BorrarTodosAvisosEste;
      if (borrarTodosAvisosEste2 == null)
        return;
      borrarTodosAvisosEste2.Click += eventHandler;
    }
  }

  internal virtual ToolStripMenuItem BorrarTodosAvisos
  {
    get => this._BorrarTodosAvisos;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.BorrarTodosAvisos_Click);
      ToolStripMenuItem borrarTodosAvisos1 = this._BorrarTodosAvisos;
      if (borrarTodosAvisos1 != null)
        borrarTodosAvisos1.Click -= eventHandler;
      this._BorrarTodosAvisos = value;
      ToolStripMenuItem borrarTodosAvisos2 = this._BorrarTodosAvisos;
      if (borrarTodosAvisos2 == null)
        return;
      borrarTodosAvisos2.Click += eventHandler;
    }
  }

  [field: AccessedThroughProperty("Desbloquear")]
  internal virtual ToolStripMenuItem Desbloquear { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual ToolStripMenuItem SimularEntradaBicis
  {
    get => this._SimularEntradaBicis;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.SimularEntradaBicisToolStripMenuItem_Click);
      ToolStripMenuItem simularEntradaBicis1 = this._SimularEntradaBicis;
      if (simularEntradaBicis1 != null)
        simularEntradaBicis1.Click -= eventHandler;
      this._SimularEntradaBicis = value;
      ToolStripMenuItem simularEntradaBicis2 = this._SimularEntradaBicis;
      if (simularEntradaBicis2 == null)
        return;
      simularEntradaBicis2.Click += eventHandler;
    }
  }

  private void FrmFicha_FormClosed(object sender, FormClosedEventArgs e)
  {
    this.cnsq.Close();
    this.cnsq = (MySqlConnection) null;
  }

  private void FrmFicha_Load(object sender, EventArgs e)
  {
    try
    {
      this.cnsq.Open();
      globales.desconectado = false;
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      int num = (int) Interaction.MsgBox((object) "NO SE PUEDE CONECTAR CON EL SERVIDOR DE DATOS");
      globales.desconectado = true;
      this.cnsq.Close();
      ProjectData.ClearProjectError();
    }
  }

  private void TxEntrada_TextChanged(object sender, EventArgs e)
  {
    MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter($"SELECT torn_acci AS ACCION , torn_chip AS CHIP , torn_nomb AS NOMBRE, torn_apel AS APELLIDOS FROM g_torn01 WHERE torn_apel Like '%{this.TxEntrada.Text}%'", this.cnsq);
    DataTable dataTable = new DataTable();
    try
    {
      ((DbDataAdapter) mySqlDataAdapter).Fill(dataTable);
      this.GridSocios.DataSource = (object) dataTable;
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      ProjectData.ClearProjectError();
    }
  }

  private void GridSocios_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
  {
    this.actualizar();
  }

  private void GridSocios_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
  {
    this.actualizar();
  }

  private void actualizar()
  {
    ClSocio clSocio = new ClSocio(Funciones.FormatCeros(Conversions.ToString(this.GridSocios["CHIP", this.GridSocios.CurrentRow.Index].Value), 6));
    this.ISoc.Text = $"CHIP : {clSocio.chip} ACCION: {clSocio.accion}\r\nNOMBRE: {clSocio.nombreC}, {clSocio.apellidos}\r\n";
    try
    {
      this.FotoSocio.ImageLocation = globales.VarRegistro[15, 1] + clSocio.foto;
      this.FotoSocio.Load();
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      this.FotoSocio.Image = (Image) CAPORTMSQL.My.Resources.Resources.imgnodisp;
      ProjectData.ClearProjectError();
    }
  }

  private void SilumarEntradaPorteriaToolStripMenuItem_Click(object sender, EventArgs e)
  {
    globales.PuntoAcceso = "ENTRADA PORT";
    try
    {
      MyProject.Forms.FrmControl.ProcesarEntrada(this.GridSocios["CHIP", this.GridSocios.CurrentRow.Index].Value.ToString());
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      int num = (int) Interaction.MsgBox((object) "IMPOSIBLE, DESCONECTADO DE LA BASE DE DATOS");
      this.Close();
      ProjectData.ClearProjectError();
    }
  }

  private void BorrarTodosAvisosEste_Click(object sender, EventArgs e)
  {
    if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Interaction.InputBox("CONTRASEÑA", "BORRAR TODOS LOS AVISOS"), "1397", false) != 0)
      return;
    Funciones.BorrarAvisos(this.GridSocios["CHIP", this.GridSocios.CurrentRow.Index].Value.ToString(), "ENTRADA PORT");
  }

  private void BorrarTodosAvisos_Click(object sender, EventArgs e)
  {
    if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Interaction.InputBox("CONTRASEÑA", "BORRAR TODOS LOS AVISOS"), "1397", false) != 0)
      return;
    Funciones.BorrarAvisos("*", "ENTRADA PORT");
  }

  private void SimularEntradaBicisToolStripMenuItem_Click(object sender, EventArgs e)
  {
    globales.PuntoAcceso = "ENTRADA BICIS";
    try
    {
      MyProject.Forms.FrmControl.ProcesarEntradaBicis(this.GridSocios["CHIP", this.GridSocios.CurrentRow.Index].Value.ToString());
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      int num = (int) Interaction.MsgBox((object) "IMPOSIBLE, DESCONECTADO DE LA BASE DE DATOS");
      this.Close();
      ProjectData.ClearProjectError();
    }
  }

  private void ISoc_TextChanged(object sender, EventArgs e)
  {
  }
}
