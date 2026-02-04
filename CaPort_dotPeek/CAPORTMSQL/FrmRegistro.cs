// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.FrmRegistro
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

#nullable disable
namespace CAPORTMSQL;

[DesignerGenerated]
public class FrmRegistro : Form
{
  private IContainer components;
  private long contador;

  public FrmRegistro()
  {
    this.Load += new EventHandler(this.FrmRegistro_Load);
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
    this.DataRegistro = new DataGridView();
    this.Foto = new DataGridViewImageColumn();
    this.DtDesde = new DateTimePicker();
    this.DtHasta = new DateTimePicker();
    ((ISupportInitialize) this.DataRegistro).BeginInit();
    this.SuspendLayout();
    this.DataRegistro.AllowUserToAddRows = false;
    this.DataRegistro.AllowUserToDeleteRows = false;
    this.DataRegistro.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
    this.DataRegistro.Columns.AddRange((DataGridViewColumn) this.Foto);
    this.DataRegistro.Location = new Point(21, 89);
    this.DataRegistro.Name = "DataRegistro";
    this.DataRegistro.ReadOnly = true;
    this.DataRegistro.Size = new Size(878, 361);
    this.DataRegistro.TabIndex = 0;
    this.Foto.HeaderText = "Foto";
    this.Foto.Name = "Foto";
    this.Foto.ReadOnly = true;
    this.DtDesde.Location = new Point(21, 30);
    this.DtDesde.Name = "DtDesde";
    this.DtDesde.Size = new Size(216, 20);
    this.DtDesde.TabIndex = 2;
    this.DtHasta.Location = new Point(285, 30);
    this.DtHasta.Name = "DtHasta";
    this.DtHasta.Size = new Size(193, 20);
    this.DtHasta.TabIndex = 3;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(933, 496);
    this.Controls.Add((Control) this.DtHasta);
    this.Controls.Add((Control) this.DtDesde);
    this.Controls.Add((Control) this.DataRegistro);
    this.Name = nameof (FrmRegistro);
    this.Text = "Registro de accesos";
    ((ISupportInitialize) this.DataRegistro).EndInit();
    this.ResumeLayout(false);
  }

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

  [field: AccessedThroughProperty("DtDesde")]
  internal virtual DateTimePicker DtDesde { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("DtHasta")]
  internal virtual DateTimePicker DtHasta { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  private void FrmRegistro_Load(object sender, EventArgs e)
  {
    using (SqlConnection connection = new SqlConnection($"Data Source={globales.VarRegistro[16 /*0x10*/, 1]}; Network Library=DBMSSOCN; Initial Catalog=DatosSocios;User ID={globales.VarRegistro[17, 1]};Password={globales.VarRegistro[18, 1]};"))
    {
      SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(new SqlCommand("SELECT [FechaHora] AS 'Fecha/hora',[Num_tarjeta] AS 'Chip',[Num_socio] AS 'NºSocio',[Nombre],[Resultado] FROM [RegPort] ORDER BY [FechaHora] DESC", connection)
      {
        CommandType = CommandType.Text
      });
      DataTable dataTable = new DataTable();
      sqlDataAdapter.Fill(dataTable);
      this.DataRegistro.DataSource = (object) dataTable;
    }
    this.DataRegistro.RowTemplate.Height = 65;
  }

  private void DataRegistro_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
  {
    Image.GetThumbnailImageAbort callback = new Image.GetThumbnailImageAbort(this.MycallBack);
    if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(this.DataRegistro.Columns[e.ColumnIndex].Name.ToString(), "Foto", false) != 0)
      return;
    try
    {
      Bitmap bitmap = new Bitmap($"{globales.VarRegistro[15, 1]}{Strings.Right("00000000" + Strings.Trim(this.DataRegistro["NºSocio", e.RowIndex].Value.ToString()), 8)}.jpg");
      e.Value = (object) bitmap.GetThumbnailImage(40, 60, callback, IntPtr.Zero);
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      ProjectData.ClearProjectError();
    }
  }

  public bool MycallBack() => false;
}
