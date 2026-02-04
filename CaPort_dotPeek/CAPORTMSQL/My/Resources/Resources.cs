// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.My.Resources.Resources
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

#nullable disable
namespace CAPORTMSQL.My.Resources;

[StandardModule]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "15.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
[HideModuleName]
public sealed class Resources
{
  private static ResourceManager resourceMan;
  private static CultureInfo resourceCulture;

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  public static ResourceManager ResourceManager
  {
    get
    {
      if (object.ReferenceEquals((object) CAPORTMSQL.My.Resources.Resources.resourceMan, (object) null))
        CAPORTMSQL.My.Resources.Resources.resourceMan = new ResourceManager("CAPORTMSQL.Resources", typeof (CAPORTMSQL.My.Resources.Resources).Assembly);
      return CAPORTMSQL.My.Resources.Resources.resourceMan;
    }
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  public static CultureInfo Culture
  {
    get => CAPORTMSQL.My.Resources.Resources.resourceCulture;
    set => CAPORTMSQL.My.Resources.Resources.resourceCulture = value;
  }

  public static Bitmap ambar
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(CAPORTMSQL.My.Resources.Resources.ResourceManager.GetObject(nameof (ambar), CAPORTMSQL.My.Resources.Resources.resourceCulture));
    }
  }

  public static Bitmap azul
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(CAPORTMSQL.My.Resources.Resources.ResourceManager.GetObject(nameof (azul), CAPORTMSQL.My.Resources.Resources.resourceCulture));
    }
  }

  public static Bitmap bici
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(CAPORTMSQL.My.Resources.Resources.ResourceManager.GetObject(nameof (bici), CAPORTMSQL.My.Resources.Resources.resourceCulture));
    }
  }

  public static Bitmap imgnodisp
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(CAPORTMSQL.My.Resources.Resources.ResourceManager.GetObject(nameof (imgnodisp), CAPORTMSQL.My.Resources.Resources.resourceCulture));
    }
  }

  public static Bitmap rojo
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(CAPORTMSQL.My.Resources.Resources.ResourceManager.GetObject(nameof (rojo), CAPORTMSQL.My.Resources.Resources.resourceCulture));
    }
  }

  public static Bitmap torno
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(CAPORTMSQL.My.Resources.Resources.ResourceManager.GetObject(nameof (torno), CAPORTMSQL.My.Resources.Resources.resourceCulture));
    }
  }

  public static Bitmap verde
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(CAPORTMSQL.My.Resources.Resources.ResourceManager.GetObject(nameof (verde), CAPORTMSQL.My.Resources.Resources.resourceCulture));
    }
  }
}
