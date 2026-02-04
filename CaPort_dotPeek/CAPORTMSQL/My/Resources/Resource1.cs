// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.My.Resources.Resource1
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

#nullable disable
namespace CAPORTMSQL.My.Resources;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "15.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class Resource1
{
  private static ResourceManager resourceMan;
  private static CultureInfo resourceCulture;

  internal Resource1()
  {
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  public static ResourceManager ResourceManager
  {
    get
    {
      if (object.ReferenceEquals((object) Resource1.resourceMan, (object) null))
        Resource1.resourceMan = new ResourceManager("CAPORTMSQL.Resource1", typeof (Resource1).Assembly);
      return Resource1.resourceMan;
    }
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  public static CultureInfo Culture
  {
    get => Resource1.resourceCulture;
    set => Resource1.resourceCulture = value;
  }

  public static Bitmap ambar
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(Resource1.ResourceManager.GetObject(nameof (ambar), Resource1.resourceCulture));
    }
  }

  public static Bitmap azul
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(Resource1.ResourceManager.GetObject(nameof (azul), Resource1.resourceCulture));
    }
  }

  public static Bitmap bici
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(Resource1.ResourceManager.GetObject(nameof (bici), Resource1.resourceCulture));
    }
  }

  public static Bitmap descon
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(Resource1.ResourceManager.GetObject(nameof (descon), Resource1.resourceCulture));
    }
  }

  public static Bitmap rojo
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(Resource1.ResourceManager.GetObject(nameof (rojo), Resource1.resourceCulture));
    }
  }

  public static Bitmap torno
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(Resource1.ResourceManager.GetObject(nameof (torno), Resource1.resourceCulture));
    }
  }

  public static Bitmap verde
  {
    get
    {
      return (Bitmap) RuntimeHelpers.GetObjectValue(Resource1.ResourceManager.GetObject(nameof (verde), Resource1.resourceCulture));
    }
  }
}
