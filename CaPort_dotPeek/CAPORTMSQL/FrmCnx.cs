// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.FrmCnx
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using CAPORTMSQL.My;
using Microsoft.VisualBasic.CompilerServices;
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
public class FrmCnx : Form
{
  private IContainer components;
  private Thread tareas;

  public FrmCnx()
  {
    this.Load += new EventHandler(this.FrmCnx_Load);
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
    this.TmVerificar = new System.Windows.Forms.Timer(this.components);
    this.SuspendLayout();
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(471, 159);
    this.MaximizeBox = false;
    this.Name = nameof (FrmCnx);
    this.StartPosition = FormStartPosition.CenterScreen;
    this.Text = "Estado de las conexiones";
    this.ResumeLayout(false);
  }

  internal virtual System.Windows.Forms.Timer TmVerificar
  {
    get => this._TmVerificar;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.TmVerificar_Tick);
      System.Windows.Forms.Timer tmVerificar1 = this._TmVerificar;
      if (tmVerificar1 != null)
        tmVerificar1.Tick -= eventHandler;
      this._TmVerificar = value;
      System.Windows.Forms.Timer tmVerificar2 = this._TmVerificar;
      if (tmVerificar2 == null)
        return;
      tmVerificar2.Tick += eventHandler;
    }
  }

  private void FrmCnx_Load(object sender, EventArgs e) => this.TmVerificar.Interval = 1000;

  private void TmVerificar_Tick(object sender, EventArgs e)
  {
  }

  private void VerEstadoServidor()
  {
    Uri uri = new Uri(globales.VarRegistro[15, 1]);
    try
    {
      globales.ConecServerFotos = MyProject.Computer.Network.Ping(uri.Host, Conversions.ToInteger(globales.VarRegistro[7, 1]));
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      globales.ConecServerFotos = false;
      ProjectData.ClearProjectError();
    }
  }
}
