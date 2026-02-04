// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.LoginForm1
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
public class LoginForm1 : Form
{
  private IContainer components;

  public LoginForm1()
  {
    this.Load += new EventHandler(this.LoginForm1_Load);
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

  [field: AccessedThroughProperty("LogoPictureBox")]
  internal virtual PictureBox LogoPictureBox { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("UsernameLabel")]
  internal virtual Label UsernameLabel { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("PasswordLabel")]
  internal virtual Label PasswordLabel { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("UsernameTextBox")]
  internal virtual TextBox UsernameTextBox { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("PasswordTextBox")]
  internal virtual TextBox PasswordTextBox { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual Button OK
  {
    get => this._OK;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.OK_Click);
      Button ok1 = this._OK;
      if (ok1 != null)
        ok1.Click -= eventHandler;
      this._OK = value;
      Button ok2 = this._OK;
      if (ok2 == null)
        return;
      ok2.Click += eventHandler;
    }
  }

  internal virtual Button Cancel
  {
    get => this._Cancel;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.Cancel_Click);
      Button cancel1 = this._Cancel;
      if (cancel1 != null)
        cancel1.Click -= eventHandler;
      this._Cancel = value;
      Button cancel2 = this._Cancel;
      if (cancel2 == null)
        return;
      cancel2.Click += eventHandler;
    }
  }

  [DebuggerStepThrough]
  private void InitializeComponent()
  {
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (LoginForm1));
    this.LogoPictureBox = new PictureBox();
    this.UsernameLabel = new Label();
    this.PasswordLabel = new Label();
    this.UsernameTextBox = new TextBox();
    this.PasswordTextBox = new TextBox();
    this.OK = new Button();
    this.Cancel = new Button();
    ((ISupportInitialize) this.LogoPictureBox).BeginInit();
    this.SuspendLayout();
    this.LogoPictureBox.Image = (Image) componentResourceManager.GetObject("LogoPictureBox.Image");
    this.LogoPictureBox.Location = new Point(0, 0);
    this.LogoPictureBox.Name = "LogoPictureBox";
    this.LogoPictureBox.Size = new Size(165, 193);
    this.LogoPictureBox.TabIndex = 0;
    this.LogoPictureBox.TabStop = false;
    this.UsernameLabel.Location = new Point(172, 24);
    this.UsernameLabel.Name = "UsernameLabel";
    this.UsernameLabel.Size = new Size(220, 23);
    this.UsernameLabel.TabIndex = 0;
    this.UsernameLabel.Text = "&Nombre de usuario";
    this.UsernameLabel.TextAlign = ContentAlignment.MiddleLeft;
    this.PasswordLabel.Location = new Point(172, 81);
    this.PasswordLabel.Name = "PasswordLabel";
    this.PasswordLabel.Size = new Size(220, 23);
    this.PasswordLabel.TabIndex = 2;
    this.PasswordLabel.Text = "&Contraseña";
    this.PasswordLabel.TextAlign = ContentAlignment.MiddleLeft;
    this.UsernameTextBox.Location = new Point(174, 44);
    this.UsernameTextBox.Name = "UsernameTextBox";
    this.UsernameTextBox.Size = new Size(220, 20);
    this.UsernameTextBox.TabIndex = 1;
    this.PasswordTextBox.Location = new Point(174, 101);
    this.PasswordTextBox.Name = "PasswordTextBox";
    this.PasswordTextBox.PasswordChar = '*';
    this.PasswordTextBox.Size = new Size(220, 20);
    this.PasswordTextBox.TabIndex = 3;
    this.OK.Location = new Point(197, 161);
    this.OK.Name = "OK";
    this.OK.Size = new Size(94, 23);
    this.OK.TabIndex = 4;
    this.OK.Text = "&Aceptar";
    this.Cancel.DialogResult = DialogResult.Cancel;
    this.Cancel.Location = new Point(300, 161);
    this.Cancel.Name = "Cancel";
    this.Cancel.Size = new Size(94, 23);
    this.Cancel.TabIndex = 5;
    this.Cancel.Text = "&Cancelar";
    this.AcceptButton = (IButtonControl) this.OK;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.CancelButton = (IButtonControl) this.Cancel;
    this.ClientSize = new Size(401, 192 /*0xC0*/);
    this.Controls.Add((Control) this.Cancel);
    this.Controls.Add((Control) this.OK);
    this.Controls.Add((Control) this.PasswordTextBox);
    this.Controls.Add((Control) this.UsernameTextBox);
    this.Controls.Add((Control) this.PasswordLabel);
    this.Controls.Add((Control) this.UsernameLabel);
    this.Controls.Add((Control) this.LogoPictureBox);
    this.FormBorderStyle = FormBorderStyle.FixedDialog;
    this.MaximizeBox = false;
    this.MinimizeBox = false;
    this.Name = nameof (LoginForm1);
    this.SizeGripStyle = SizeGripStyle.Hide;
    this.StartPosition = FormStartPosition.CenterParent;
    this.Text = "Loguin de usuario";
    ((ISupportInitialize) this.LogoPictureBox).EndInit();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  private void OK_Click(object sender, EventArgs e)
  {
    if (Operators.CompareString(this.PasswordTextBox.Text, "00", false) == 0)
    {
      globales.Admin = true;
    }
    else
    {
      int num = (int) Interaction.MsgBox((object) "CONTRASEÑA ERRONEA");
      globales.Admin = false;
    }
    this.Close();
  }

  private void Cancel_Click(object sender, EventArgs e) => this.Close();

  private void LoginForm1_Load(object sender, EventArgs e)
  {
    this.UsernameTextBox.Text = "administrador";
  }
}
