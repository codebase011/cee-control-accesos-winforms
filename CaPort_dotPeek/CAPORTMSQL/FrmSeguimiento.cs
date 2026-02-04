// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.FrmSeguimiento
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

#nullable disable
namespace CAPORTMSQL;

[DesignerGenerated]
public class FrmSeguimiento : Form
{
  private IContainer components;

  public FrmSeguimiento() => this.InitializeComponent();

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
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (FrmSeguimiento));
    this.Datos_0 = new TextBox();
    this.Datos_1 = new TextBox();
    this.Datos_2 = new TextBox();
    this.Datos_3 = new TextBox();
    this.TInfo = new Timer(this.components);
    this.Icono_3 = new PictureBox();
    this.Foto_3 = new PictureBox();
    this.Icono_2 = new PictureBox();
    this.Foto_2 = new PictureBox();
    this.Icono_1 = new PictureBox();
    this.Foto_1 = new PictureBox();
    this.Icono_0 = new PictureBox();
    this.Foto_0 = new PictureBox();
    this.IcoAcc_0 = new PictureBox();
    this.IcoAcc_1 = new PictureBox();
    this.IcoAcc_2 = new PictureBox();
    this.Icoacc_3 = new PictureBox();
    ((ISupportInitialize) this.Icono_3).BeginInit();
    ((ISupportInitialize) this.Foto_3).BeginInit();
    ((ISupportInitialize) this.Icono_2).BeginInit();
    ((ISupportInitialize) this.Foto_2).BeginInit();
    ((ISupportInitialize) this.Icono_1).BeginInit();
    ((ISupportInitialize) this.Foto_1).BeginInit();
    ((ISupportInitialize) this.Icono_0).BeginInit();
    ((ISupportInitialize) this.Foto_0).BeginInit();
    ((ISupportInitialize) this.IcoAcc_0).BeginInit();
    ((ISupportInitialize) this.IcoAcc_1).BeginInit();
    ((ISupportInitialize) this.IcoAcc_2).BeginInit();
    ((ISupportInitialize) this.Icoacc_3).BeginInit();
    this.SuspendLayout();
    this.Datos_0.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    this.Datos_0.Location = new Point(113, 5);
    this.Datos_0.Multiline = true;
    this.Datos_0.Name = "Datos_0";
    this.Datos_0.ReadOnly = true;
    this.Datos_0.Size = new Size(276, 125);
    this.Datos_0.TabIndex = 5;
    this.Datos_1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    this.Datos_1.Location = new Point(113, 132);
    this.Datos_1.Multiline = true;
    this.Datos_1.Name = "Datos_1";
    this.Datos_1.ReadOnly = true;
    this.Datos_1.Size = new Size(276, 125);
    this.Datos_1.TabIndex = 8;
    this.Datos_2.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    this.Datos_2.Location = new Point(113, 261);
    this.Datos_2.Multiline = true;
    this.Datos_2.Name = "Datos_2";
    this.Datos_2.ReadOnly = true;
    this.Datos_2.Size = new Size(276, 125);
    this.Datos_2.TabIndex = 11;
    this.Datos_3.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    this.Datos_3.Location = new Point(113, 391);
    this.Datos_3.Multiline = true;
    this.Datos_3.Name = "Datos_3";
    this.Datos_3.ReadOnly = true;
    this.Datos_3.Size = new Size(276, 125);
    this.Datos_3.TabIndex = 14;
    this.TInfo.Interval = 5000;
    this.Icono_3.Enabled = false;
    this.Icono_3.Location = new Point(396, 397);
    this.Icono_3.Name = "Icono_3";
    this.Icono_3.Size = new Size(50, 50);
    this.Icono_3.SizeMode = PictureBoxSizeMode.Zoom;
    this.Icono_3.TabIndex = 15;
    this.Icono_3.TabStop = false;
    this.Foto_3.BackgroundImageLayout = ImageLayout.None;
    this.Foto_3.Enabled = false;
    this.Foto_3.Location = new Point(14, 391);
    this.Foto_3.Name = "Foto_3";
    this.Foto_3.Size = new Size(94, 125);
    this.Foto_3.SizeMode = PictureBoxSizeMode.Zoom;
    this.Foto_3.TabIndex = 13;
    this.Foto_3.TabStop = false;
    this.Icono_2.Enabled = false;
    this.Icono_2.Location = new Point(396, 273);
    this.Icono_2.Name = "Icono_2";
    this.Icono_2.Size = new Size(50, 50);
    this.Icono_2.SizeMode = PictureBoxSizeMode.Zoom;
    this.Icono_2.TabIndex = 12;
    this.Icono_2.TabStop = false;
    this.Foto_2.BackgroundImageLayout = ImageLayout.None;
    this.Foto_2.Enabled = false;
    this.Foto_2.Location = new Point(14, 261);
    this.Foto_2.Name = "Foto_2";
    this.Foto_2.Size = new Size(94, 125);
    this.Foto_2.SizeMode = PictureBoxSizeMode.Zoom;
    this.Foto_2.TabIndex = 10;
    this.Foto_2.TabStop = false;
    this.Icono_1.Enabled = false;
    this.Icono_1.Location = new Point(396, 140);
    this.Icono_1.Name = "Icono_1";
    this.Icono_1.Size = new Size(50, 50);
    this.Icono_1.SizeMode = PictureBoxSizeMode.Zoom;
    this.Icono_1.TabIndex = 9;
    this.Icono_1.TabStop = false;
    this.Foto_1.BackgroundImageLayout = ImageLayout.None;
    this.Foto_1.Enabled = false;
    this.Foto_1.Location = new Point(14, 132);
    this.Foto_1.Name = "Foto_1";
    this.Foto_1.Size = new Size(94, 125);
    this.Foto_1.SizeMode = PictureBoxSizeMode.Zoom;
    this.Foto_1.TabIndex = 7;
    this.Foto_1.TabStop = false;
    this.Icono_0.Enabled = false;
    this.Icono_0.Location = new Point(396, 11);
    this.Icono_0.Name = "Icono_0";
    this.Icono_0.Size = new Size(50, 50);
    this.Icono_0.SizeMode = PictureBoxSizeMode.Zoom;
    this.Icono_0.TabIndex = 6;
    this.Icono_0.TabStop = false;
    this.Foto_0.BackgroundImageLayout = ImageLayout.None;
    this.Foto_0.Enabled = false;
    this.Foto_0.Location = new Point(15, 5);
    this.Foto_0.Name = "Foto_0";
    this.Foto_0.Size = new Size(94, 125);
    this.Foto_0.SizeMode = PictureBoxSizeMode.Zoom;
    this.Foto_0.TabIndex = 4;
    this.Foto_0.TabStop = false;
    this.IcoAcc_0.Enabled = false;
    this.IcoAcc_0.Location = new Point(396, 67);
    this.IcoAcc_0.Name = "IcoAcc_0";
    this.IcoAcc_0.Size = new Size(50, 50);
    this.IcoAcc_0.SizeMode = PictureBoxSizeMode.Zoom;
    this.IcoAcc_0.TabIndex = 16 /*0x10*/;
    this.IcoAcc_0.TabStop = false;
    this.IcoAcc_1.Enabled = false;
    this.IcoAcc_1.Location = new Point(396, 196);
    this.IcoAcc_1.Name = "IcoAcc_1";
    this.IcoAcc_1.Size = new Size(50, 50);
    this.IcoAcc_1.SizeMode = PictureBoxSizeMode.Zoom;
    this.IcoAcc_1.TabIndex = 17;
    this.IcoAcc_1.TabStop = false;
    this.IcoAcc_2.Enabled = false;
    this.IcoAcc_2.Location = new Point(396, 329);
    this.IcoAcc_2.Name = "IcoAcc_2";
    this.IcoAcc_2.Size = new Size(50, 50);
    this.IcoAcc_2.SizeMode = PictureBoxSizeMode.Zoom;
    this.IcoAcc_2.TabIndex = 18;
    this.IcoAcc_2.TabStop = false;
    this.Icoacc_3.Enabled = false;
    this.Icoacc_3.Location = new Point(396, 453);
    this.Icoacc_3.Name = "Icoacc_3";
    this.Icoacc_3.Size = new Size(50, 50);
    this.Icoacc_3.SizeMode = PictureBoxSizeMode.Zoom;
    this.Icoacc_3.TabIndex = 19;
    this.Icoacc_3.TabStop = false;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(451, 524);
    this.Controls.Add((Control) this.Icoacc_3);
    this.Controls.Add((Control) this.IcoAcc_2);
    this.Controls.Add((Control) this.IcoAcc_1);
    this.Controls.Add((Control) this.IcoAcc_0);
    this.Controls.Add((Control) this.Icono_3);
    this.Controls.Add((Control) this.Datos_3);
    this.Controls.Add((Control) this.Foto_3);
    this.Controls.Add((Control) this.Icono_2);
    this.Controls.Add((Control) this.Datos_2);
    this.Controls.Add((Control) this.Foto_2);
    this.Controls.Add((Control) this.Icono_1);
    this.Controls.Add((Control) this.Datos_1);
    this.Controls.Add((Control) this.Foto_1);
    this.Controls.Add((Control) this.Icono_0);
    this.Controls.Add((Control) this.Datos_0);
    this.Controls.Add((Control) this.Foto_0);
    this.FormBorderStyle = FormBorderStyle.FixedSingle;
    this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
    this.MaximizeBox = false;
    this.MinimizeBox = false;
    this.Name = nameof (FrmSeguimiento);
    this.StartPosition = FormStartPosition.Manual;
    this.Text = "SEGUIMIENTO";
    this.TopMost = true;
    ((ISupportInitialize) this.Icono_3).EndInit();
    ((ISupportInitialize) this.Foto_3).EndInit();
    ((ISupportInitialize) this.Icono_2).EndInit();
    ((ISupportInitialize) this.Foto_2).EndInit();
    ((ISupportInitialize) this.Icono_1).EndInit();
    ((ISupportInitialize) this.Foto_1).EndInit();
    ((ISupportInitialize) this.Icono_0).EndInit();
    ((ISupportInitialize) this.Foto_0).EndInit();
    ((ISupportInitialize) this.IcoAcc_0).EndInit();
    ((ISupportInitialize) this.IcoAcc_1).EndInit();
    ((ISupportInitialize) this.IcoAcc_2).EndInit();
    ((ISupportInitialize) this.Icoacc_3).EndInit();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  [field: AccessedThroughProperty("Icono_0")]
  internal virtual PictureBox Icono_0 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Datos_0")]
  public virtual TextBox Datos_0 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Foto_0")]
  public virtual PictureBox Foto_0 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Datos_1")]
  public virtual TextBox Datos_1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Foto_1")]
  public virtual PictureBox Foto_1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Icono_1")]
  internal virtual PictureBox Icono_1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Icono_2")]
  internal virtual PictureBox Icono_2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Datos_2")]
  public virtual TextBox Datos_2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Foto_2")]
  public virtual PictureBox Foto_2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Icono_3")]
  internal virtual PictureBox Icono_3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Datos_3")]
  public virtual TextBox Datos_3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Foto_3")]
  public virtual PictureBox Foto_3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual Timer TInfo
  {
    get => this._TInfo;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.TInfo_Tick);
      Timer tinfo1 = this._TInfo;
      if (tinfo1 != null)
        tinfo1.Tick -= eventHandler;
      this._TInfo = value;
      Timer tinfo2 = this._TInfo;
      if (tinfo2 == null)
        return;
      tinfo2.Tick += eventHandler;
    }
  }

  [field: AccessedThroughProperty("IcoAcc_0")]
  internal virtual PictureBox IcoAcc_0 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("IcoAcc_1")]
  internal virtual PictureBox IcoAcc_1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("IcoAcc_2")]
  internal virtual PictureBox IcoAcc_2 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("Icoacc_3")]
  internal virtual PictureBox Icoacc_3 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  public void Actualizar()
  {
    FrmControl openForm = (FrmControl) Application.OpenForms["FrmControl"];
    this.Foto_3.Image = this.Foto_2.Image;
    this.Foto_2.Image = this.Foto_1.Image;
    this.Foto_1.Image = this.Foto_0.Image;
    this.Foto_0.Image = openForm.FotoSocio.Image;
    this.Datos_3.ForeColor = this.Datos_2.ForeColor;
    this.Datos_3.Text = this.Datos_2.Text;
    this.Datos_2.ForeColor = this.Datos_1.ForeColor;
    this.Datos_2.Text = this.Datos_1.Text;
    this.Datos_1.ForeColor = this.Datos_0.ForeColor;
    this.Datos_1.Text = this.Datos_0.Text;
    this.Icono_3.Image = this.Icono_2.Image;
    this.Icono_2.Image = this.Icono_1.Image;
    this.Icono_1.Image = this.Icono_0.Image;
    this.Icoacc_3.Image = this.IcoAcc_2.Image;
    this.IcoAcc_2.Image = this.IcoAcc_1.Image;
    this.IcoAcc_1.Image = this.IcoAcc_0.Image;
    this.Icono_0.Image = Operators.CompareString(globales.socio.nivel, "0", false) != 0 ? (Operators.CompareString(globales.socio.nivel, "1", false) != 0 ? (Image) globales.iconos[2] : (Image) globales.iconos[1]) : (Image) globales.iconos[0];
    this.IcoAcc_0.Image = Operators.CompareString(globales.PuntoAcceso, "ENTRADA BICIS", false) != 0 ? (Image) globales.iconos[4] : (Image) globales.iconos[3];
    string str1;
    if (globales.desconectado)
    {
      str1 = openForm.TxInformacion.Text;
    }
    else
    {
      string str2;
      if (Operators.CompareString(globales.PuntoAcceso, "ENTRADA PORT", false) == 0)
      {
        str2 = $"ACCESO Nº :{Conversions.ToString(globales.contador)} ";
        openForm.TxInformacion.ForeColor = Color.Black;
      }
      else
      {
        str2 = $"BICICLETA Nº: {Conversions.ToString(globales.contadorbicis)} ";
        openForm.TxInformacion.ForeColor = Color.Blue;
      }
      str1 = $"{str2}  HORA: {Conversions.ToString(DateAndTime.TimeOfDay)}\r\n{openForm.TxChip.Text} / {openForm.TxCodigoSocio.Text}\r\n{Strings.StrDup(90, "-")}\r\n{openForm.TxNombreSocio.Text} {openForm.TxApellidosSocio.Text}\r\n{Strings.StrDup(90, "-")}\r\n{openForm.TxInformacion.Text}";
    }
    if (Operators.CompareString(globales.PuntoAcceso, "ENTRADA PORT", false) == 0)
      this.Datos_0.ForeColor = Color.Black;
    else
      this.Datos_0.ForeColor = Color.Blue;
    this.Datos_0.Text = str1;
  }

  private void TInfo_Tick(object sender, EventArgs e)
  {
    this.TInfo.Enabled = false;
    this.TInfo.Stop();
    Point point;
    try
    {
      point.X = Conversions.ToInteger(globales.VarRegistro[27, 1]);
      point.Y = Conversions.ToInteger(globales.VarRegistro[28, 1]);
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      point.X = 0;
      point.Y = 0;
      ProjectData.ClearProjectError();
    }
    this.Location = point;
  }
}
