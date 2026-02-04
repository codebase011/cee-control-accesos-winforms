// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.FrmAjustes
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using CAPORTMSQL.My;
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
public class FrmAjustes : Form
{
  private IContainer components;

  public FrmAjustes()
  {
    this.Load += new EventHandler(this.FrmAjustes_Load);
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
    this.Ajustes = new TextBox();
    this.Aplicar = new Button();
    this.AjustesPorDefecto = new Button();
    this.Aceptar = new Button();
    this.Cancelar = new Button();
    this.desbloquear = new Label();
    this.SuspendLayout();
    this.Ajustes.AcceptsReturn = true;
    this.Ajustes.BackColor = Color.FromArgb((int) byte.MaxValue, 224 /*0xE0*/, 192 /*0xC0*/);
    this.Ajustes.Enabled = false;
    this.Ajustes.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 0);
    this.Ajustes.ForeColor = Color.FromArgb(0, 0, 192 /*0xC0*/);
    this.Ajustes.Location = new Point(12, 25);
    this.Ajustes.Multiline = true;
    this.Ajustes.Name = "Ajustes";
    this.Ajustes.ScrollBars = ScrollBars.Vertical;
    this.Ajustes.Size = new Size(378, 173);
    this.Ajustes.TabIndex = 0;
    this.Aplicar.Location = new Point(150, 203);
    this.Aplicar.Name = "Aplicar";
    this.Aplicar.Size = new Size(67, 33);
    this.Aplicar.TabIndex = 1;
    this.Aplicar.Text = "Aplicar";
    this.Aplicar.UseVisualStyleBackColor = true;
    this.AjustesPorDefecto.Location = new Point(12, 204);
    this.AjustesPorDefecto.Name = "AjustesPorDefecto";
    this.AjustesPorDefecto.Size = new Size(119, 32 /*0x20*/);
    this.AjustesPorDefecto.TabIndex = 2;
    this.AjustesPorDefecto.Text = "Ajustes por defecto";
    this.AjustesPorDefecto.UseVisualStyleBackColor = true;
    this.Aceptar.Location = new Point(236, 203);
    this.Aceptar.Name = "Aceptar";
    this.Aceptar.Size = new Size(67, 33);
    this.Aceptar.TabIndex = 3;
    this.Aceptar.Text = "Aceptar";
    this.Aceptar.UseVisualStyleBackColor = true;
    this.Cancelar.Location = new Point(322, 204);
    this.Cancelar.Name = "Cancelar";
    this.Cancelar.Size = new Size(67, 33);
    this.Cancelar.TabIndex = 4;
    this.Cancelar.Text = "Cancelar";
    this.Cancelar.UseVisualStyleBackColor = true;
    this.desbloquear.AutoSize = true;
    this.desbloquear.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Underline, GraphicsUnit.Point, (byte) 0);
    this.desbloquear.ForeColor = Color.Blue;
    this.desbloquear.Location = new Point(12, 9);
    this.desbloquear.Name = "desbloquear";
    this.desbloquear.Size = new Size(67, 13);
    this.desbloquear.TabIndex = 5;
    this.desbloquear.Text = "Desbloquear";
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(402, 260);
    this.Controls.Add((Control) this.desbloquear);
    this.Controls.Add((Control) this.Cancelar);
    this.Controls.Add((Control) this.Aceptar);
    this.Controls.Add((Control) this.AjustesPorDefecto);
    this.Controls.Add((Control) this.Aplicar);
    this.Controls.Add((Control) this.Ajustes);
    this.FormBorderStyle = FormBorderStyle.FixedSingle;
    this.Name = nameof (FrmAjustes);
    this.Text = "Ajustes de la aplicacion";
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  [field: AccessedThroughProperty("Ajustes")]
  internal virtual TextBox Ajustes { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual Button Aplicar
  {
    get => this._Aplicar;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.Aplicar_Click);
      Button aplicar1 = this._Aplicar;
      if (aplicar1 != null)
        aplicar1.Click -= eventHandler;
      this._Aplicar = value;
      Button aplicar2 = this._Aplicar;
      if (aplicar2 == null)
        return;
      aplicar2.Click += eventHandler;
    }
  }

  internal virtual Button AjustesPorDefecto
  {
    get => this._AjustesPorDefecto;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.AjustesPorDefecto_Click);
      Button ajustesPorDefecto1 = this._AjustesPorDefecto;
      if (ajustesPorDefecto1 != null)
        ajustesPorDefecto1.Click -= eventHandler;
      this._AjustesPorDefecto = value;
      Button ajustesPorDefecto2 = this._AjustesPorDefecto;
      if (ajustesPorDefecto2 == null)
        return;
      ajustesPorDefecto2.Click += eventHandler;
    }
  }

  internal virtual Button Aceptar
  {
    get => this._Aceptar;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.Aceptar_Click);
      Button aceptar1 = this._Aceptar;
      if (aceptar1 != null)
        aceptar1.Click -= eventHandler;
      this._Aceptar = value;
      Button aceptar2 = this._Aceptar;
      if (aceptar2 == null)
        return;
      aceptar2.Click += eventHandler;
    }
  }

  internal virtual Button Cancelar
  {
    get => this._Cancelar;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.Cancelar_Click);
      Button cancelar1 = this._Cancelar;
      if (cancelar1 != null)
        cancelar1.Click -= eventHandler;
      this._Cancelar = value;
      Button cancelar2 = this._Cancelar;
      if (cancelar2 == null)
        return;
      cancelar2.Click += eventHandler;
    }
  }

  internal virtual Label desbloquear
  {
    get => this._desbloquear;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.desbloquear_Click);
      Label desbloquear1 = this._desbloquear;
      if (desbloquear1 != null)
        desbloquear1.Click -= eventHandler;
      this._desbloquear = value;
      Label desbloquear2 = this._desbloquear;
      if (desbloquear2 == null)
        return;
      desbloquear2.Click += eventHandler;
    }
  }

  private void FrmAjustes_Load(object sender, EventArgs e) => this.CargarAjustes();

  private void Aplicar_Click(object sender, EventArgs e) => this.GuardarAjustes();

  private void AjustesPorDefecto_Click(object sender, EventArgs e)
  {
    try
    {
      Interaction.DeleteSetting(MyProject.Application.Info.AssemblyName, "Inicio");
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      ProjectData.ClearProjectError();
    }
    this.IniciarAjustes();
    this.GuardarAjustes();
  }

  private void GuardarAjustes()
  {
    int num = Information.UBound((Array) this.Ajustes.Lines);
    int index = 0;
    while (index <= num)
    {
      if (Strings.InStr(this.Ajustes.Lines[index], "=") > 0)
      {
        string[] strArray = Strings.Split(this.Ajustes.Lines[index], "=");
        Interaction.SaveSetting(MyProject.Application.Info.AssemblyName, "Inicio", strArray[0], strArray[1]);
      }
      checked { ++index; }
    }
    globales.VarRegistro = Interaction.GetAllSettings(MyProject.Application.Info.AssemblyName, "Inicio");
  }

  private void CargarAjustes()
  {
    try
    {
      globales.VarRegistro = Interaction.GetAllSettings(MyProject.Application.Info.AssemblyName, "Inicio");
      if (Information.IsNothing((object) globales.VarRegistro))
      {
        this.IniciarAjustes();
        globales.VarRegistro = Interaction.GetAllSettings(MyProject.Application.Info.AssemblyName, "Inicio");
      }
      int num = Information.UBound((Array) globales.VarRegistro);
      int index = 0;
      while (index <= num)
      {
        this.Ajustes.Text = $"{this.Ajustes.Text}{globales.VarRegistro[index, 0]}={globales.VarRegistro[index, 1]}\r\n";
        checked { ++index; }
      }
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      ProjectData.ClearProjectError();
    }
  }

  public void IniciarAjustes()
  {
    this.Ajustes.Text = $"ip_torno_entrada=192.168.1.222\r\npuerto_torno_entrada=720\r\nip_entrada_bicis=192.168.1.102\r\npuerto_entrada_bicis=701\r\nip_torno_salida=192.168.1.204\r\npuerto_torno_salida=800\r\ntiempo_es=10\r\nrele_verde=1\r\nrele_rojo=2\r\nrele_verde_bicis=1\r\nrele_rojo_bicis=2\r\nrele_verde_salida=1\r\nrele_rojo_salida=2\r\nPuertoEscucha=1010\r\nIntervaloPing=600000\r\nRutaFotos=http://www.vkoficinas.com/cee_2/qazxsw84/foto/socee/\r\nServidorSql=192.168.1.80\r\nUser=jacv\r\nPass=karabaka66974\r\nControlarErrores=0\r\nDarAvisosCuotas=1\r\nPuertoSql=3306\r\nSevidorLocalSql=192.168.1.80\r\nUserLocal={Funciones.Encriptar("jacv")}\r\nPassLocal={Funciones.Encriptar("karabaka66974")}\r\nPuertoLocal=3306\r\nNivelControlPantallaPortero=0\r\nPosXSeguimiento=0\r\nPosYSeguimiento=0\r\nPosXSegAviso=0\r\nPosYSegAviso=0\r\nTmpReboteSalida=1000";
    this.GuardarAjustes();
    this.Ajustes.SelectionLength = 0;
  }

  private void Aceptar_Click(object sender, EventArgs e)
  {
    this.GuardarAjustes();
    this.Close();
  }

  private void Cancelar_Click(object sender, EventArgs e) => this.Close();

  private void desbloquear_Click(object sender, EventArgs e) => this.Ajustes.Enabled = true;
}
