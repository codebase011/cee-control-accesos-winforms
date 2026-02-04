// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.My.MyProject
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

#nullable disable
namespace CAPORTMSQL.My;

[StandardModule]
[HideModuleName]
[GeneratedCode("MyTemplate", "11.0.0.0")]
internal sealed class MyProject
{
  private static readonly MyProject.ThreadSafeObjectProvider<MyComputer> m_ComputerObjectProvider = new MyProject.ThreadSafeObjectProvider<MyComputer>();
  private static readonly MyProject.ThreadSafeObjectProvider<MyApplication> m_AppObjectProvider = new MyProject.ThreadSafeObjectProvider<MyApplication>();
  private static readonly MyProject.ThreadSafeObjectProvider<User> m_UserObjectProvider = new MyProject.ThreadSafeObjectProvider<User>();
  private static MyProject.ThreadSafeObjectProvider<MyProject.MyForms> m_MyFormsObjectProvider = new MyProject.ThreadSafeObjectProvider<MyProject.MyForms>();
  private static readonly MyProject.ThreadSafeObjectProvider<MyProject.MyWebServices> m_MyWebServicesObjectProvider = new MyProject.ThreadSafeObjectProvider<MyProject.MyWebServices>();

  [HelpKeyword("My.Computer")]
  internal static MyComputer Computer
  {
    [DebuggerHidden] get => MyProject.m_ComputerObjectProvider.GetInstance;
  }

  [HelpKeyword("My.Application")]
  internal static MyApplication Application
  {
    [DebuggerHidden] get => MyProject.m_AppObjectProvider.GetInstance;
  }

  [HelpKeyword("My.User")]
  internal static User User
  {
    [DebuggerHidden] get => MyProject.m_UserObjectProvider.GetInstance;
  }

  [HelpKeyword("My.Forms")]
  internal static MyProject.MyForms Forms
  {
    [DebuggerHidden] get => MyProject.m_MyFormsObjectProvider.GetInstance;
  }

  [HelpKeyword("My.WebServices")]
  internal static MyProject.MyWebServices WebServices
  {
    [DebuggerHidden] get => MyProject.m_MyWebServicesObjectProvider.GetInstance;
  }

  [EditorBrowsable(EditorBrowsableState.Never)]
  [MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "My.MyProject.Forms")]
  internal sealed class MyForms
  {
    [ThreadStatic]
    private static Hashtable m_FormBeingCreated;
    [EditorBrowsable(EditorBrowsableState.Never)]
    public FrmAbrir m_FrmAbrir;
    [EditorBrowsable(EditorBrowsableState.Never)]
    public FrmAjustes m_FrmAjustes;
    [EditorBrowsable(EditorBrowsableState.Never)]
    public FrmCnx m_FrmCnx;
    [EditorBrowsable(EditorBrowsableState.Never)]
    public FrmControl m_FrmControl;
    [EditorBrowsable(EditorBrowsableState.Never)]
    public FrmFicha m_FrmFicha;
    [EditorBrowsable(EditorBrowsableState.Never)]
    public FrmPrincipal m_FrmPrincipal;
    [EditorBrowsable(EditorBrowsableState.Never)]
    public FrmRegistro m_FrmRegistro;
    [EditorBrowsable(EditorBrowsableState.Never)]
    public FrmSeguimiento m_FrmSeguimiento;
    [EditorBrowsable(EditorBrowsableState.Never)]
    public LoginForm1 m_LoginForm1;

    [DebuggerHidden]
    private static T Create__Instance__<T>(T Instance) where T : Form, new()
    {
      if ((object) Instance != null && !Instance.IsDisposed)
        return Instance;
      if (MyProject.MyForms.m_FormBeingCreated != null)
      {
        if (MyProject.MyForms.m_FormBeingCreated.ContainsKey((object) typeof (T)))
          throw new InvalidOperationException(Utils.GetResourceString("WinForms_RecursiveFormCreate"));
      }
      else
        MyProject.MyForms.m_FormBeingCreated = new Hashtable();
      MyProject.MyForms.m_FormBeingCreated.Add((object) typeof (T), (object) null);
      TargetInvocationException invocationException;
      try
      {
        return new T();
      }
      catch (TargetInvocationException ex) when (
      {
        // ISSUE: unable to correctly present filter
        ProjectData.SetProjectError((Exception) ex);
        invocationException = ex;
        if (invocationException.InnerException != null)
        {
          SuccessfulFiltering;
        }
        else
          throw;
      }
      )
      {
        throw new InvalidOperationException(Utils.GetResourceString("WinForms_SeeInnerException", invocationException.InnerException.Message), invocationException.InnerException);
      }
      finally
      {
        MyProject.MyForms.m_FormBeingCreated.Remove((object) typeof (T));
      }
    }

    [DebuggerHidden]
    private void Dispose__Instance__<T>(ref T instance) where T : Form
    {
      instance.Dispose();
      instance = default (T);
    }

    [DebuggerHidden]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public MyForms()
    {
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public override bool Equals(object o) => base.Equals(RuntimeHelpers.GetObjectValue(o));

    [EditorBrowsable(EditorBrowsableState.Never)]
    public override int GetHashCode() => base.GetHashCode();

    [EditorBrowsable(EditorBrowsableState.Never)]
    internal new System.Type GetType() => typeof (MyProject.MyForms);

    [EditorBrowsable(EditorBrowsableState.Never)]
    public override string ToString() => base.ToString();

    public FrmAbrir FrmAbrir
    {
      [DebuggerHidden] get
      {
        this.m_FrmAbrir = MyProject.MyForms.Create__Instance__<FrmAbrir>(this.m_FrmAbrir);
        return this.m_FrmAbrir;
      }
      [DebuggerHidden] set
      {
        if (value == this.m_FrmAbrir)
          return;
        if (value != null)
          throw new ArgumentException("Property can only be set to Nothing");
        this.Dispose__Instance__<FrmAbrir>(ref this.m_FrmAbrir);
      }
    }

    public FrmAjustes FrmAjustes
    {
      [DebuggerHidden] get
      {
        this.m_FrmAjustes = MyProject.MyForms.Create__Instance__<FrmAjustes>(this.m_FrmAjustes);
        return this.m_FrmAjustes;
      }
      [DebuggerHidden] set
      {
        if (value == this.m_FrmAjustes)
          return;
        if (value != null)
          throw new ArgumentException("Property can only be set to Nothing");
        this.Dispose__Instance__<FrmAjustes>(ref this.m_FrmAjustes);
      }
    }

    public FrmCnx FrmCnx
    {
      [DebuggerHidden] get
      {
        this.m_FrmCnx = MyProject.MyForms.Create__Instance__<FrmCnx>(this.m_FrmCnx);
        return this.m_FrmCnx;
      }
      [DebuggerHidden] set
      {
        if (value == this.m_FrmCnx)
          return;
        if (value != null)
          throw new ArgumentException("Property can only be set to Nothing");
        this.Dispose__Instance__<FrmCnx>(ref this.m_FrmCnx);
      }
    }

    public FrmControl FrmControl
    {
      [DebuggerHidden] get
      {
        this.m_FrmControl = MyProject.MyForms.Create__Instance__<FrmControl>(this.m_FrmControl);
        return this.m_FrmControl;
      }
      [DebuggerHidden] set
      {
        if (value == this.m_FrmControl)
          return;
        if (value != null)
          throw new ArgumentException("Property can only be set to Nothing");
        this.Dispose__Instance__<FrmControl>(ref this.m_FrmControl);
      }
    }

    public FrmFicha FrmFicha
    {
      [DebuggerHidden] get
      {
        this.m_FrmFicha = MyProject.MyForms.Create__Instance__<FrmFicha>(this.m_FrmFicha);
        return this.m_FrmFicha;
      }
      [DebuggerHidden] set
      {
        if (value == this.m_FrmFicha)
          return;
        if (value != null)
          throw new ArgumentException("Property can only be set to Nothing");
        this.Dispose__Instance__<FrmFicha>(ref this.m_FrmFicha);
      }
    }

    public FrmPrincipal FrmPrincipal
    {
      [DebuggerHidden] get
      {
        this.m_FrmPrincipal = MyProject.MyForms.Create__Instance__<FrmPrincipal>(this.m_FrmPrincipal);
        return this.m_FrmPrincipal;
      }
      [DebuggerHidden] set
      {
        if (value == this.m_FrmPrincipal)
          return;
        if (value != null)
          throw new ArgumentException("Property can only be set to Nothing");
        this.Dispose__Instance__<FrmPrincipal>(ref this.m_FrmPrincipal);
      }
    }

    public FrmRegistro FrmRegistro
    {
      [DebuggerHidden] get
      {
        this.m_FrmRegistro = MyProject.MyForms.Create__Instance__<FrmRegistro>(this.m_FrmRegistro);
        return this.m_FrmRegistro;
      }
      [DebuggerHidden] set
      {
        if (value == this.m_FrmRegistro)
          return;
        if (value != null)
          throw new ArgumentException("Property can only be set to Nothing");
        this.Dispose__Instance__<FrmRegistro>(ref this.m_FrmRegistro);
      }
    }

    public FrmSeguimiento FrmSeguimiento
    {
      [DebuggerHidden] get
      {
        this.m_FrmSeguimiento = MyProject.MyForms.Create__Instance__<FrmSeguimiento>(this.m_FrmSeguimiento);
        return this.m_FrmSeguimiento;
      }
      [DebuggerHidden] set
      {
        if (value == this.m_FrmSeguimiento)
          return;
        if (value != null)
          throw new ArgumentException("Property can only be set to Nothing");
        this.Dispose__Instance__<FrmSeguimiento>(ref this.m_FrmSeguimiento);
      }
    }

    public LoginForm1 LoginForm1
    {
      [DebuggerHidden] get
      {
        this.m_LoginForm1 = MyProject.MyForms.Create__Instance__<LoginForm1>(this.m_LoginForm1);
        return this.m_LoginForm1;
      }
      [DebuggerHidden] set
      {
        if (value == this.m_LoginForm1)
          return;
        if (value != null)
          throw new ArgumentException("Property can only be set to Nothing");
        this.Dispose__Instance__<LoginForm1>(ref this.m_LoginForm1);
      }
    }
  }

  [EditorBrowsable(EditorBrowsableState.Never)]
  [MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")]
  internal sealed class MyWebServices
  {
    [EditorBrowsable(EditorBrowsableState.Never)]
    [DebuggerHidden]
    public override bool Equals(object o) => base.Equals(RuntimeHelpers.GetObjectValue(o));

    [EditorBrowsable(EditorBrowsableState.Never)]
    [DebuggerHidden]
    public override int GetHashCode() => base.GetHashCode();

    [EditorBrowsable(EditorBrowsableState.Never)]
    [DebuggerHidden]
    internal new System.Type GetType() => typeof (MyProject.MyWebServices);

    [EditorBrowsable(EditorBrowsableState.Never)]
    [DebuggerHidden]
    public override string ToString() => base.ToString();

    [DebuggerHidden]
    private static T Create__Instance__<T>(T instance) where T : new()
    {
      return (object) instance == null ? new T() : instance;
    }

    [DebuggerHidden]
    private void Dispose__Instance__<T>(ref T instance) => instance = default (T);

    [DebuggerHidden]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public MyWebServices()
    {
    }
  }

  [EditorBrowsable(EditorBrowsableState.Never)]
  [ComVisible(false)]
  internal sealed class ThreadSafeObjectProvider<T> where T : new()
  {
    internal T GetInstance
    {
      [DebuggerHidden] get
      {
        if ((object) MyProject.ThreadSafeObjectProvider<T>.m_ThreadStaticValue == null)
          MyProject.ThreadSafeObjectProvider<T>.m_ThreadStaticValue = new T();
        return MyProject.ThreadSafeObjectProvider<T>.m_ThreadStaticValue;
      }
    }

    [DebuggerHidden]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ThreadSafeObjectProvider()
    {
    }
  }
}
