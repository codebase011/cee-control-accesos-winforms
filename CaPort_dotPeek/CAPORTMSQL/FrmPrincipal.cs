// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.FrmPrincipal
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using CAPORTMSQL.My;
using CAPORTMSQL.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

#nullable disable
namespace CAPORTMSQL;

[DesignerGenerated]
public class FrmPrincipal : Form
{
  private IContainer components;

  public FrmPrincipal()
  {
    this.Load += new EventHandler(this.FrmPrincipal_Load);
    this.InitializeComponent();
  }

  private void AjustesToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (this.FrmCargada("FrmAjustes"))
      return;
    FrmAjustes frmAjustes = new FrmAjustes();
    frmAjustes.MdiParent = (Form) this;
    frmAjustes.Show();
  }

  private void FichaDeSocioToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (this.FrmCargada("FrmFicha"))
      return;
    MyProject.Forms.FrmFicha.MdiParent = (Form) this;
    MyProject.Forms.FrmFicha.Show();
  }

  private void IniciarControlAccesoToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (this.FrmCargada("FrmControl"))
      return;
    MyProject.Forms.FrmControl.MdiParent = (Form) this;
    MyProject.Forms.FrmControl.Show();
  }

  private void FrmPrincipal_Load(object sender, EventArgs e)
  {
    try
    {
      globales.VarRegistro = Interaction.GetAllSettings(MyProject.Application.Info.AssemblyName, "Inicio");
      if (Information.IsNothing((object) globales.VarRegistro))
      {
        int num1 = (int) Interaction.MsgBox((object) "CARGUE AJUSTES POR DEFECTO");
        int num2 = (int) MyProject.Forms.FrmAjustes.ShowDialog();
      }
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      ProjectData.ClearProjectError();
    }
    globales.cadxr = $"server={globales.VarRegistro[16 /*0x10*/, 1]};user id={globales.VarRegistro[17, 1]};password={globales.VarRegistro[18, 1]};port={globales.VarRegistro[21, 1]};database=bdd_cont; Connect Timeout=300";
    globales.cadxl = $"server={globales.VarRegistro[22, 1]};user id={Funciones.Desencriptar(globales.VarRegistro[23, 1])};password={Funciones.Desencriptar(globales.VarRegistro[24, 1])};port={globales.VarRegistro[25, 1]};database=controlaccesos; Connect Timeout=300";
    globales.iconos.Add(Resource1.verde);
    globales.iconos.Add(Resource1.ambar);
    globales.iconos.Add(Resource1.rojo);
    globales.iconos.Add(Resource1.bici);
    globales.iconos.Add(Resource1.torno);
    globales.iconos.Add(Resource1.descon);
    globales.Admin = false;
    Funciones.ControlMenus(this.MenuStrip1);
    globales.contador = this.NumReg(globales.PuntoAcceso);
    globales.contadorbicis = this.NumReg(globales.PuntoAcceso);
    MyProject.Forms.FrmCnx.MdiParent = (Form) this;
    MyProject.Forms.FrmCnx.Show();
    MyProject.Forms.FrmCnx.Hide();
    if (!this.FrmCargada("FrmControl"))
    {
      MyProject.Forms.FrmControl.MdiParent = (Form) this;
      MyProject.Forms.FrmControl.Show();
    }
    if (this.FrmCargada("FrmAbrir"))
      return;
    MyProject.Forms.FrmAbrir.Show();
  }

  private void RegistroAccesoToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (this.FrmCargada("FrmRegistro"))
      return;
    MyProject.Forms.FrmRegistro.MdiParent = (Form) this;
    MyProject.Forms.FrmRegistro.Show();
  }

  private void SalirToolStripMenuItem_Click(object sender, EventArgs e) => this.Close();

  private void VerEstadoPlaca()
  {
    string str;
    try
    {
      str = !MyProject.Computer.Network.Ping(globales.VarRegistro[0, 1], 100) ? " Entrada Desconectada" : " Entrada Conectada";
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      str = "(NO HAY RED)";
      ProjectData.ClearProjectError();
    }
    this.StatusStrip.Items["EtiEstado"].Text = str;
  }

  private bool FrmCargada(string NombreFrm)
  {
    Form[] mdiChildren = this.MdiChildren;
    int index = 0;
    bool flag;
    while (index < mdiChildren.Length)
    {
      if (Operators.CompareString(mdiChildren[index].Name, NombreFrm, false) == 0)
      {
        flag = true;
        break;
      }
      checked { ++index; }
    }
    return flag;
  }

  private void Tm_ping_placas_Tick(object sender, EventArgs e) => this.VerEstadoPlaca();

  private void SeguimientoToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (this.FrmCargada("FrmFrmSeguimiento"))
      return;
    MyProject.Forms.FrmSeguimiento.Show();
  }

  public int NumReg(string canal)
  {
    string cmdText = $"select count(*) FROM controlaccesos.eventos WHERE (DATE_FORMAT(even_fecha,'%m/%d/%Y') =DATE_FORMAT(curdate(),'%m/%d/%Y')) And (even_accion='{canal}');";
    MySqlConnection connection = new MySqlConnection(globales.cadxl);
    MySqlCommand mySqlCommand = new MySqlCommand(cmdText, connection);
    int integer;
    try
    {
      connection.Open();
      integer = Conversions.ToInteger(mySqlCommand.ExecuteScalar());
      checked { ++integer; }
      goto label_4;
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      connection.Close();
      ProjectData.ClearProjectError();
    }
    connection.Close();
label_4:
    return integer;
  }

  private void FijarSeguimientoToolStripMenuItem_Click(object sender, EventArgs e)
  {
    try
    {
      Point location = MyProject.Forms.FrmSeguimiento.Location;
      int x = location.X;
      location = MyProject.Forms.FrmSeguimiento.Location;
      int y = location.Y;
      Point point = new Point(x, y);
      Interaction.SaveSetting(MyProject.Application.Info.AssemblyName, "Inicio", "PosXSeguimiento", point.X.ToString());
      Interaction.SaveSetting(MyProject.Application.Info.AssemblyName, "Inicio", "PosYSeguimiento", point.Y.ToString());
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      ProjectData.ClearProjectError();
    }
  }

  private void FijarAvisoToolStripMenuItem_Click(object sender, EventArgs e)
  {
    try
    {
      Point location = MyProject.Forms.FrmSeguimiento.Location;
      int x = location.X;
      location = MyProject.Forms.FrmSeguimiento.Location;
      int y = location.Y;
      Point point = new Point(x, y);
      Interaction.SaveSetting(MyProject.Application.Info.AssemblyName, "Inicio", "PosXSegAviso", point.X.ToString());
      Interaction.SaveSetting(MyProject.Application.Info.AssemblyName, "Inicio", "PosYSegAviso", point.Y.ToString());
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      ProjectData.ClearProjectError();
    }
  }

  private void AdministradorToolStripMenuItem_Click(object sender, EventArgs e)
  {
    int num = (int) MyProject.Forms.LoginForm1.ShowDialog();
    Funciones.ControlMenus(this.MenuStrip1);
    this.TmBloquear.Enabled = true;
    this.TmBloquear.Start();
  }

  private void TmBloquear_Tick(object sender, EventArgs e)
  {
    globales.Admin = false;
    Funciones.ControlMenus(this.MenuStrip1);
    this.TmBloquear.Stop();
    this.TmBloquear.Enabled = false;
  }

  private void EnviarInformeAccesosToolStripMenuItem_Click(object sender, EventArgs e)
  {
    Funciones.EnviarEmail(Funciones.InformeBloqueos());
  }

  private void ControlTornoToolStripMenuItem_Click(object sender, EventArgs e)
  {
    if (this.FrmCargada("FrmAbrir"))
      return;
    MyProject.Forms.FrmAbrir.Show();
  }

  private void EstServ_DoWork(object sender, DoWorkEventArgs e)
  {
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
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (FrmPrincipal));
    this.StatusStrip = new StatusStrip();
    this.EtiEstado = new ToolStripStatusLabel();
    this.EtiServer = new ToolStripStatusLabel();
    this.MenuStrip1 = new MenuStrip();
    this.ArchivoToolStripMenuItem = new ToolStripMenuItem();
    this.IniciarControlAccesoToolStripMenuItem = new ToolStripMenuItem();
    this.SalirToolStripMenuItem = new ToolStripMenuItem();
    this.HerramientasToolStripMenuItem = new ToolStripMenuItem();
    this.FichaDeSocioToolStripMenuItem = new ToolStripMenuItem();
    this.RegistroAccesoToolStripMenuItem = new ToolStripMenuItem();
    this.SeguimientoToolStripMenuItem = new ToolStripMenuItem();
    this.EnviarInformeAccesosToolStripMenuItem = new ToolStripMenuItem();
    this.ControlTornoToolStripMenuItem = new ToolStripMenuItem();
    this.OpcionesToolStripMenuItem = new ToolStripMenuItem();
    this.AjustesToolStripMenuItem = new ToolStripMenuItem();
    this.FijarSeguimientoToolStripMenuItem = new ToolStripMenuItem();
    this.FijarAvisoToolStripMenuItem = new ToolStripMenuItem();
    this.AdministradorToolStripMenuItem = new ToolStripMenuItem();
    this.TmBloquear = new Timer(this.components);
    this.EstServ = new BackgroundWorker();
    this.StatusStrip.SuspendLayout();
    this.MenuStrip1.SuspendLayout();
    this.SuspendLayout();
    this.StatusStrip.Items.AddRange(new ToolStripItem[2]
    {
      (ToolStripItem) this.EtiEstado,
      (ToolStripItem) this.EtiServer
    });
    this.StatusStrip.Location = new Point(0, 451);
    this.StatusStrip.Name = "StatusStrip";
    this.StatusStrip.Size = new Size(831, 22);
    this.StatusStrip.TabIndex = 1;
    this.StatusStrip.Text = "StatusStrip";
    this.EtiEstado.Name = "EtiEstado";
    this.EtiEstado.Size = new Size(189, 17);
    this.EtiEstado.Text = "estado de conexion: desconectado";
    this.EtiServer.Name = "EtiServer";
    this.EtiServer.Size = new Size(121, 17);
    this.EtiServer.Text = "Estado de la conexion";
    this.MenuStrip1.Items.AddRange(new ToolStripItem[3]
    {
      (ToolStripItem) this.ArchivoToolStripMenuItem,
      (ToolStripItem) this.HerramientasToolStripMenuItem,
      (ToolStripItem) this.OpcionesToolStripMenuItem
    });
    this.MenuStrip1.Location = new Point(0, 0);
    this.MenuStrip1.Name = "MenuStrip1";
    this.MenuStrip1.Size = new Size(831, 24);
    this.MenuStrip1.TabIndex = 2;
    this.MenuStrip1.Text = "MenuStrip1";
    this.ArchivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[2]
    {
      (ToolStripItem) this.IniciarControlAccesoToolStripMenuItem,
      (ToolStripItem) this.SalirToolStripMenuItem
    });
    this.ArchivoToolStripMenuItem.Name = "ArchivoToolStripMenuItem";
    this.ArchivoToolStripMenuItem.Size = new Size(60, 20);
    this.ArchivoToolStripMenuItem.Text = "Archivo";
    this.IniciarControlAccesoToolStripMenuItem.Name = "IniciarControlAccesoToolStripMenuItem";
    this.IniciarControlAccesoToolStripMenuItem.Size = new Size(186, 22);
    this.IniciarControlAccesoToolStripMenuItem.Text = "Iniciar control acceso";
    this.SalirToolStripMenuItem.Name = "SalirToolStripMenuItem";
    this.SalirToolStripMenuItem.Size = new Size(186, 22);
    this.SalirToolStripMenuItem.Text = "Salir";
    this.HerramientasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[5]
    {
      (ToolStripItem) this.FichaDeSocioToolStripMenuItem,
      (ToolStripItem) this.RegistroAccesoToolStripMenuItem,
      (ToolStripItem) this.SeguimientoToolStripMenuItem,
      (ToolStripItem) this.EnviarInformeAccesosToolStripMenuItem,
      (ToolStripItem) this.ControlTornoToolStripMenuItem
    });
    this.HerramientasToolStripMenuItem.Name = "HerramientasToolStripMenuItem";
    this.HerramientasToolStripMenuItem.Size = new Size(90, 20);
    this.HerramientasToolStripMenuItem.Text = "Herramientas";
    this.FichaDeSocioToolStripMenuItem.Name = "FichaDeSocioToolStripMenuItem";
    this.FichaDeSocioToolStripMenuItem.Size = new Size(195, 22);
    this.FichaDeSocioToolStripMenuItem.Tag = (object) "admin";
    this.FichaDeSocioToolStripMenuItem.Text = "Ficha de socio";
    this.RegistroAccesoToolStripMenuItem.Name = "RegistroAccesoToolStripMenuItem";
    this.RegistroAccesoToolStripMenuItem.Size = new Size(195, 22);
    this.RegistroAccesoToolStripMenuItem.Text = "Registro acceso";
    this.SeguimientoToolStripMenuItem.Name = "SeguimientoToolStripMenuItem";
    this.SeguimientoToolStripMenuItem.Size = new Size(195, 22);
    this.SeguimientoToolStripMenuItem.Text = "Seguimiento";
    this.EnviarInformeAccesosToolStripMenuItem.Name = "EnviarInformeAccesosToolStripMenuItem";
    this.EnviarInformeAccesosToolStripMenuItem.Size = new Size(195, 22);
    this.EnviarInformeAccesosToolStripMenuItem.Text = "Enviar informe accesos";
    this.ControlTornoToolStripMenuItem.Name = "ControlTornoToolStripMenuItem";
    this.ControlTornoToolStripMenuItem.Size = new Size(195, 22);
    this.ControlTornoToolStripMenuItem.Text = "Control torno";
    this.OpcionesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[4]
    {
      (ToolStripItem) this.AjustesToolStripMenuItem,
      (ToolStripItem) this.FijarSeguimientoToolStripMenuItem,
      (ToolStripItem) this.FijarAvisoToolStripMenuItem,
      (ToolStripItem) this.AdministradorToolStripMenuItem
    });
    this.OpcionesToolStripMenuItem.Name = "OpcionesToolStripMenuItem";
    this.OpcionesToolStripMenuItem.Size = new Size(69, 20);
    this.OpcionesToolStripMenuItem.Text = "Opciones";
    this.AjustesToolStripMenuItem.Name = "AjustesToolStripMenuItem";
    this.AjustesToolStripMenuItem.Size = new Size(165, 22);
    this.AjustesToolStripMenuItem.Tag = (object) "admin";
    this.AjustesToolStripMenuItem.Text = "Ajustes";
    this.FijarSeguimientoToolStripMenuItem.Name = "FijarSeguimientoToolStripMenuItem";
    this.FijarSeguimientoToolStripMenuItem.Size = new Size(165, 22);
    this.FijarSeguimientoToolStripMenuItem.Tag = (object) "admin";
    this.FijarSeguimientoToolStripMenuItem.Text = "Fijar seguimiento";
    this.FijarAvisoToolStripMenuItem.Name = "FijarAvisoToolStripMenuItem";
    this.FijarAvisoToolStripMenuItem.Size = new Size(165, 22);
    this.FijarAvisoToolStripMenuItem.Tag = (object) "admin";
    this.FijarAvisoToolStripMenuItem.Text = "Fijar Aviso";
    this.AdministradorToolStripMenuItem.Name = "AdministradorToolStripMenuItem";
    this.AdministradorToolStripMenuItem.Size = new Size(165, 22);
    this.AdministradorToolStripMenuItem.Text = "Administrador";
    this.TmBloquear.Interval = 300000;
    this.EstServ.WorkerSupportsCancellation = true;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.ClientSize = new Size(831, 473);
    this.Controls.Add((Control) this.StatusStrip);
    this.Controls.Add((Control) this.MenuStrip1);
    this.FormBorderStyle = FormBorderStyle.FixedSingle;
    this.Icon = (Icon) componentResourceManager.GetObject("$this.Icon");
    this.IsMdiContainer = true;
    this.MainMenuStrip = this.MenuStrip1;
    this.Name = nameof (FrmPrincipal);
    this.Text = "CONTROL DE ACCESO A CIUDAD DEPORTIVA";
    this.StatusStrip.ResumeLayout(false);
    this.StatusStrip.PerformLayout();
    this.MenuStrip1.ResumeLayout(false);
    this.MenuStrip1.PerformLayout();
    this.ResumeLayout(false);
    this.PerformLayout();
  }

  [field: AccessedThroughProperty("StatusStrip")]
  internal virtual StatusStrip StatusStrip { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("EtiEstado")]
  internal virtual ToolStripStatusLabel EtiEstado { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("MenuStrip1")]
  internal virtual MenuStrip MenuStrip1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  [field: AccessedThroughProperty("ArchivoToolStripMenuItem")]
  internal virtual ToolStripMenuItem ArchivoToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual ToolStripMenuItem SalirToolStripMenuItem
  {
    get => this._SalirToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.SalirToolStripMenuItem_Click);
      ToolStripMenuItem toolStripMenuItem1 = this._SalirToolStripMenuItem;
      if (toolStripMenuItem1 != null)
        toolStripMenuItem1.Click -= eventHandler;
      this._SalirToolStripMenuItem = value;
      ToolStripMenuItem toolStripMenuItem2 = this._SalirToolStripMenuItem;
      if (toolStripMenuItem2 == null)
        return;
      toolStripMenuItem2.Click += eventHandler;
    }
  }

  [field: AccessedThroughProperty("HerramientasToolStripMenuItem")]
  internal virtual ToolStripMenuItem HerramientasToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual ToolStripMenuItem FichaDeSocioToolStripMenuItem
  {
    get => this._FichaDeSocioToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.FichaDeSocioToolStripMenuItem_Click);
      ToolStripMenuItem toolStripMenuItem1 = this._FichaDeSocioToolStripMenuItem;
      if (toolStripMenuItem1 != null)
        toolStripMenuItem1.Click -= eventHandler;
      this._FichaDeSocioToolStripMenuItem = value;
      ToolStripMenuItem toolStripMenuItem2 = this._FichaDeSocioToolStripMenuItem;
      if (toolStripMenuItem2 == null)
        return;
      toolStripMenuItem2.Click += eventHandler;
    }
  }

  [field: AccessedThroughProperty("OpcionesToolStripMenuItem")]
  internal virtual ToolStripMenuItem OpcionesToolStripMenuItem { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual ToolStripMenuItem AjustesToolStripMenuItem
  {
    get => this._AjustesToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.AjustesToolStripMenuItem_Click);
      ToolStripMenuItem toolStripMenuItem1 = this._AjustesToolStripMenuItem;
      if (toolStripMenuItem1 != null)
        toolStripMenuItem1.Click -= eventHandler;
      this._AjustesToolStripMenuItem = value;
      ToolStripMenuItem toolStripMenuItem2 = this._AjustesToolStripMenuItem;
      if (toolStripMenuItem2 == null)
        return;
      toolStripMenuItem2.Click += eventHandler;
    }
  }

  internal virtual ToolStripMenuItem IniciarControlAccesoToolStripMenuItem
  {
    get => this._IniciarControlAccesoToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.IniciarControlAccesoToolStripMenuItem_Click);
      ToolStripMenuItem toolStripMenuItem1 = this._IniciarControlAccesoToolStripMenuItem;
      if (toolStripMenuItem1 != null)
        toolStripMenuItem1.Click -= eventHandler;
      this._IniciarControlAccesoToolStripMenuItem = value;
      ToolStripMenuItem toolStripMenuItem2 = this._IniciarControlAccesoToolStripMenuItem;
      if (toolStripMenuItem2 == null)
        return;
      toolStripMenuItem2.Click += eventHandler;
    }
  }

  internal virtual ToolStripMenuItem RegistroAccesoToolStripMenuItem
  {
    get => this._RegistroAccesoToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.RegistroAccesoToolStripMenuItem_Click);
      ToolStripMenuItem toolStripMenuItem1 = this._RegistroAccesoToolStripMenuItem;
      if (toolStripMenuItem1 != null)
        toolStripMenuItem1.Click -= eventHandler;
      this._RegistroAccesoToolStripMenuItem = value;
      ToolStripMenuItem toolStripMenuItem2 = this._RegistroAccesoToolStripMenuItem;
      if (toolStripMenuItem2 == null)
        return;
      toolStripMenuItem2.Click += eventHandler;
    }
  }

  internal virtual ToolStripMenuItem SeguimientoToolStripMenuItem
  {
    get => this._SeguimientoToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.SeguimientoToolStripMenuItem_Click);
      ToolStripMenuItem toolStripMenuItem1 = this._SeguimientoToolStripMenuItem;
      if (toolStripMenuItem1 != null)
        toolStripMenuItem1.Click -= eventHandler;
      this._SeguimientoToolStripMenuItem = value;
      ToolStripMenuItem toolStripMenuItem2 = this._SeguimientoToolStripMenuItem;
      if (toolStripMenuItem2 == null)
        return;
      toolStripMenuItem2.Click += eventHandler;
    }
  }

  internal virtual ToolStripMenuItem FijarSeguimientoToolStripMenuItem
  {
    get => this._FijarSeguimientoToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.FijarSeguimientoToolStripMenuItem_Click);
      ToolStripMenuItem toolStripMenuItem1 = this._FijarSeguimientoToolStripMenuItem;
      if (toolStripMenuItem1 != null)
        toolStripMenuItem1.Click -= eventHandler;
      this._FijarSeguimientoToolStripMenuItem = value;
      ToolStripMenuItem toolStripMenuItem2 = this._FijarSeguimientoToolStripMenuItem;
      if (toolStripMenuItem2 == null)
        return;
      toolStripMenuItem2.Click += eventHandler;
    }
  }

  internal virtual ToolStripMenuItem FijarAvisoToolStripMenuItem
  {
    get => this._FijarAvisoToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.FijarAvisoToolStripMenuItem_Click);
      ToolStripMenuItem toolStripMenuItem1 = this._FijarAvisoToolStripMenuItem;
      if (toolStripMenuItem1 != null)
        toolStripMenuItem1.Click -= eventHandler;
      this._FijarAvisoToolStripMenuItem = value;
      ToolStripMenuItem toolStripMenuItem2 = this._FijarAvisoToolStripMenuItem;
      if (toolStripMenuItem2 == null)
        return;
      toolStripMenuItem2.Click += eventHandler;
    }
  }

  internal virtual ToolStripMenuItem AdministradorToolStripMenuItem
  {
    get => this._AdministradorToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.AdministradorToolStripMenuItem_Click);
      ToolStripMenuItem toolStripMenuItem1 = this._AdministradorToolStripMenuItem;
      if (toolStripMenuItem1 != null)
        toolStripMenuItem1.Click -= eventHandler;
      this._AdministradorToolStripMenuItem = value;
      ToolStripMenuItem toolStripMenuItem2 = this._AdministradorToolStripMenuItem;
      if (toolStripMenuItem2 == null)
        return;
      toolStripMenuItem2.Click += eventHandler;
    }
  }

  internal virtual Timer TmBloquear
  {
    get => this._TmBloquear;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.TmBloquear_Tick);
      Timer tmBloquear1 = this._TmBloquear;
      if (tmBloquear1 != null)
        tmBloquear1.Tick -= eventHandler;
      this._TmBloquear = value;
      Timer tmBloquear2 = this._TmBloquear;
      if (tmBloquear2 == null)
        return;
      tmBloquear2.Tick += eventHandler;
    }
  }

  internal virtual ToolStripMenuItem EnviarInformeAccesosToolStripMenuItem
  {
    get => this._EnviarInformeAccesosToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.EnviarInformeAccesosToolStripMenuItem_Click);
      ToolStripMenuItem toolStripMenuItem1 = this._EnviarInformeAccesosToolStripMenuItem;
      if (toolStripMenuItem1 != null)
        toolStripMenuItem1.Click -= eventHandler;
      this._EnviarInformeAccesosToolStripMenuItem = value;
      ToolStripMenuItem toolStripMenuItem2 = this._EnviarInformeAccesosToolStripMenuItem;
      if (toolStripMenuItem2 == null)
        return;
      toolStripMenuItem2.Click += eventHandler;
    }
  }

  [field: AccessedThroughProperty("EtiServer")]
  internal virtual ToolStripStatusLabel EtiServer { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

  internal virtual ToolStripMenuItem ControlTornoToolStripMenuItem
  {
    get => this._ControlTornoToolStripMenuItem;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      EventHandler eventHandler = new EventHandler(this.ControlTornoToolStripMenuItem_Click);
      ToolStripMenuItem toolStripMenuItem1 = this._ControlTornoToolStripMenuItem;
      if (toolStripMenuItem1 != null)
        toolStripMenuItem1.Click -= eventHandler;
      this._ControlTornoToolStripMenuItem = value;
      ToolStripMenuItem toolStripMenuItem2 = this._ControlTornoToolStripMenuItem;
      if (toolStripMenuItem2 == null)
        return;
      toolStripMenuItem2.Click += eventHandler;
    }
  }

  internal virtual BackgroundWorker EstServ
  {
    get => this._EstServ;
    [MethodImpl(MethodImplOptions.Synchronized)] set
    {
      DoWorkEventHandler workEventHandler = new DoWorkEventHandler(this.EstServ_DoWork);
      BackgroundWorker estServ1 = this._EstServ;
      if (estServ1 != null)
        estServ1.DoWork -= workEventHandler;
      this._EstServ = value;
      BackgroundWorker estServ2 = this._EstServ;
      if (estServ2 == null)
        return;
      estServ2.DoWork += workEventHandler;
    }
  }
}
