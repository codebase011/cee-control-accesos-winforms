// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.FrmAbrir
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
public class FrmAbrir : Form
{
  private IContainer components;

  public FrmAbrir() => this.InitializeComponent();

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
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (FrmAbrir));
    this.AbrirTorno = new Button();
    this.SuspendLayout();
    this.AbrirTorno.Location = new Point(31 /*0x1F*/, 12);
    this.AbrirTorno.Name = "AbrirTorno";
    this.AbrirTorno.Size = new Size(114, 34);
    this.AbrirTorno.TabIndex = 0;
    this.AbrirTorno.Text = "ABRIR TORNO ";
    this.AbrirTorno.UseVisualStyleBackColor = true;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(173, 61);
    this.Controls.Add((Control) this.AbrirTorno);
    this.FormBorderStyle = FormBorderStyle.FixedSingle;
    this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
    this.KeyPreview = true;
    this.MaximizeBox = false;
    this.MinimizeBox = false;
    this.Name = nameof (FrmAbrir);
    this.StartPosition = FormStartPosition.Manual;
    this.Text = "ABRIR TORNO";
    this.TopMost = true;
    this.ResumeLayout(false);
  }

  internal virtual Button AbrirTorno
  {
    get => this._AbrirTorno;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.AbrirTorno_Click);
      Button abrirTorno1 = this._AbrirTorno;
      if (abrirTorno1 != null)
        abrirTorno1.Click -= eventHandler;
      this._AbrirTorno = value;
      Button abrirTorno2 = this._AbrirTorno;
      if (abrirTorno2 == null)
        return;
      abrirTorno2.Click += eventHandler;
    }
  }

  private void AbrirTorno_Click(object sender, EventArgs e)
  {
    try
    {
      MyProject.Forms.FrmControl.VerdeEntrada.RunWorkerAsync();
      Interaction.Shell("C:\\Program Files (x86)\\Sodels\\SodelsCot Empresarial\\sdcot.exe PASE POR FAVOR");
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      ProjectData.ClearProjectError();
    }
  }
}
