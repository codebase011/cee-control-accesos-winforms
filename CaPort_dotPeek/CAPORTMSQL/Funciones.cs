// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.Funciones
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Net;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.Layout;

#nullable disable
namespace CAPORTMSQL;

[StandardModule]
internal sealed class Funciones
{
  [SpecialName]
  private static string \u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid;
  [SpecialName]
  private static StaticLocalInitFlag \u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid\u0024Init;
  [SpecialName]
  private static DateTime \u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antdate;
  [SpecialName]
  private static StaticLocalInitFlag \u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antdate\u0024Init;
  [SpecialName]
  private static string \u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen;
  [SpecialName]
  private static StaticLocalInitFlag \u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen\u0024Init;

  public static string Encriptar(string Input) => Input;

  public static string Desencriptar(string Input) => Input;

  public static string Momento()
  {
    long num = DateAndTime.DateDiff(DateInterval.Minute, Conversions.ToDate("00:00"), DateAndTime.TimeOfDay);
    return !(num > 0L & num <= 720L) ? (!(num > 720L & num <= 1140L) ? "buenas noches" : "buenas tardes") : "buenos dias";
  }

  public static void RegistrarAviso(
    string chip,
    string canal,
    string respuesta,
    string motivo,
    string nombre,
    string apellidos,
    string foto,
    string accion)
  {
    string cmdText = $"INSERT INTO controlaccesos.avisos  (aviso_chip,aviso_canal,aviso_respuesta,aviso_motivo, aviso_nombre, aviso_apellidos, aviso_foto, aviso_accion) VALUES ('{chip}','{canal}','{respuesta}','{motivo}','{nombre}','{apellidos}','{foto}','{accion}');";
    MySqlConnection connection = new MySqlConnection(globales.cadxl);
    MySqlCommand mySqlCommand1 = new MySqlCommand(cmdText, connection);
    MySqlCommand mySqlCommand2;
    try
    {
      connection.Open();
      mySqlCommand1.ExecuteNonQuery();
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      connection.Close();
      mySqlCommand2 = (MySqlCommand) null;
      ProjectData.ClearProjectError();
    }
    connection.Close();
    mySqlCommand2 = (MySqlCommand) null;
  }

  public static int NumAvisos(string canal, string chip)
  {
    string cmdText = $"SELECT count(*) FROM (SELECT distinct DATE_FORMAT(aviso_fecha, '%d/%m/%Y') as FECHA FROM avisos WHERE aviso_chip='{chip}'  AND aviso_canal='{canal}') as T1;";
    MySqlConnection connection = new MySqlConnection(globales.cadxl);
    MySqlCommand mySqlCommand = new MySqlCommand(cmdText, connection);
    int integer;
    int num;
    try
    {
      connection.Open();
      integer = Conversions.ToInteger(mySqlCommand.ExecuteScalar());
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      num = 0;
      ProjectData.ClearProjectError();
      goto label_4;
    }
    connection.Close();
    num = integer;
label_4:
    return num;
  }

  public static void BorrarAvisos(string chip, string canal)
  {
    string cmdText = $"DELETE FROM controlaccesos.avisos WHERE (aviso_canal='{canal}') AND (aviso_chip='{chip}');";
    MySqlConnection connection = new MySqlConnection(globales.cadxl);
    MySqlCommand mySqlCommand1 = new MySqlCommand(cmdText, connection);
    MySqlCommand mySqlCommand2;
    try
    {
      connection.Open();
      mySqlCommand1.ExecuteNonQuery();
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      connection.Close();
      mySqlCommand2 = (MySqlCommand) null;
      ProjectData.ClearProjectError();
    }
    connection.Close();
    mySqlCommand2 = (MySqlCommand) null;
  }

  public static DateTime UltimoRegistro(string canal)
  {
    string cmdText = $"SELECT max( DATE_FORMAT(aviso_fecha, '%d/%m/%Y')) FROM controlaccesos.avisos WHERE aviso_canal='{canal}';";
    MySqlConnection connection = new MySqlConnection(globales.cadxl);
    MySqlCommand mySqlCommand1 = new MySqlCommand(cmdText, connection);
    DateTime date;
    MySqlCommand mySqlCommand2;
    try
    {
      connection.Open();
      date = Conversions.ToDate(mySqlCommand1.ExecuteScalar());
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      connection.Close();
      mySqlCommand2 = (MySqlCommand) null;
      ProjectData.ClearProjectError();
    }
    connection.Close();
    mySqlCommand2 = (MySqlCommand) null;
    return date;
  }

  public static bool EnviarEmail(string Mensaje)
  {
    bool flag;
    if (Operators.CompareString(Mensaje, "No hay datos", false) == 0)
    {
      flag = false;
    }
    else
    {
      MailMessage message = new MailMessage();
      SmtpClient smtpClient = new SmtpClient();
      smtpClient.Credentials = (ICredentialsByHost) new NetworkCredential("jacaravaca_ce-eldense", "jAC-810gh");
      smtpClient.Host = "smtp.ce-eldense.org";
      smtpClient.Port = 25;
      smtpClient.EnableSsl = false;
      message.To.Add("jacaravaca@ce-eldense.org");
      message.To.Add("ce-eldense@ce-eldense.org");
      message.To.Add("porteriacd@gmail.com");
      message.From = new MailAddress("jacaravaca@ce-eldense.org", "Jose Antonio Caravaca", Encoding.UTF8);
      message.Subject = "Informe de accesos a Ciudad Deportiva";
      message.SubjectEncoding = Encoding.UTF8;
      message.Body = Mensaje;
      message.BodyEncoding = Encoding.UTF8;
      message.Priority = MailPriority.Normal;
      message.IsBodyHtml = true;
      try
      {
        smtpClient.Send(message);
      }
      catch (SmtpException ex)
      {
        ProjectData.SetProjectError((Exception) ex);
        ProjectData.ClearProjectError();
      }
    }
    return flag;
  }

  public static string InformeBloqueos()
  {
    MySqlConnection connection = new MySqlConnection(globales.cadxl);
    MySqlCommand mySqlCommand1 = new MySqlCommand("SELECT DISTINCT DATE_FORMAT(aviso_fecha, '%d/%m/%Y') AS FECHA, aviso_canal AS ACCESO,  aviso_accion As ACCION, aviso_chip AS CHIP, aviso_nombre As NOMBRE, aviso_apellidos AS APELLIDOS, aviso_motivo As MOTIVO, aviso_respuesta AS RESPUESTA  FROM avisos  WHERE  (aviso_canal <> 'ENTRADA CICLO') AND  (aviso_enviado = 'N') ", connection);
    MySqlCommand mySqlCommand2 = new MySqlCommand("UPDATE avisos SET avisos.aviso_enviado = 'S' WHERE (avisos.aviso_enviado = 'N')", connection);
    MySqlDataReader mySqlDataReader;
    MySqlCommand mySqlCommand3;
    string str1;
    try
    {
      connection.Open();
      mySqlDataReader = mySqlCommand1.ExecuteReader();
      if (!mySqlDataReader.HasRows)
      {
        connection.Close();
        connection = (MySqlConnection) null;
        mySqlCommand3 = (MySqlCommand) null;
        mySqlDataReader = (MySqlDataReader) null;
        str1 = "No hay datos";
      }
      else
      {
        string str2 = "INCIDENCIAS EN ACCESOS CIUDAD DEPORTIVA \r\n\r\n" + "<TABLE  border='1'>" + "<TH>FECHA</TD>" + "<TD>ACCESO</TD>" + "<TD>ACCION</TD>" + "<TD>CHIP</TD>" + "<TD>NOMBRE</TD>" + "<TD>APELLIDOS</TD>" + "<TD>MOTIVO</TD>" + "<TD>RESPUESTA</TD>" + "</TH>";
        while (mySqlDataReader.Read())
          str2 = $"{$"{$"{$"{$"{$"{$"{$"{str2 + "<TR>"}<TD>{mySqlDataReader["FECHA"].ToString()}</TD>"}<TD>{mySqlDataReader["ACCESO"].ToString()}</TD>"}<TD>{mySqlDataReader["ACCION"].ToString()}</TD>"}<TD>{mySqlDataReader["CHIP"].ToString()}</TD>"}<TD>{mySqlDataReader["NOMBRE"].ToString()}</TD>"}<TD>{mySqlDataReader["APELLIDOS"].ToString()}</TD>"}<TD>{mySqlDataReader["MOTIVO"].ToString()}</TD>"}<TD>{mySqlDataReader["RESPUESTA"].ToString()}</TD>" + "</TR>";
        string str3 = str2 + "</TABLE>";
        mySqlDataReader.Close();
        mySqlCommand2.ExecuteNonQuery();
        str1 = str3;
      }
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      connection.Close();
      mySqlDataReader.Close();
      mySqlCommand3 = (MySqlCommand) null;
      str1 = "Error al recuperar los datos";
      ProjectData.ClearProjectError();
    }
    return str1;
  }

  public static void ControlMenus(MenuStrip Mst)
  {
    try
    {
      foreach (ToolStripMenuItem Oneitem in (ArrangedElementCollection) Mst.Items)
        Funciones.recorrer(Oneitem);
    }
    finally
    {
      IEnumerator enumerator;
      if (enumerator is IDisposable)
        (enumerator as IDisposable).Dispose();
    }
  }

  public static void recorrer(ToolStripMenuItem Oneitem)
  {
    try
    {
      foreach (ToolStripMenuItem dropDownItem in (ArrangedElementCollection) Oneitem.DropDownItems)
      {
        ToolStripMenuItem toolStripMenuItem1 = new ToolStripMenuItem();
        ToolStripMenuItem toolStripMenuItem2 = dropDownItem;
        if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(toolStripMenuItem2.Tag)) && Operators.CompareString(toolStripMenuItem2.Tag.ToString(), "admin", false) == 0)
          toolStripMenuItem2.Enabled = globales.Admin && !toolStripMenuItem2.Enabled;
        if (dropDownItem.DropDownItems.Count > 0)
          Funciones.recorrer(dropDownItem);
      }
    }
    finally
    {
      IEnumerator enumerator;
      if (enumerator is IDisposable)
        (enumerator as IDisposable).Dispose();
    }
  }

  public static void RegistrarEmpleado(ClEmp Clemp, string sentido)
  {
    Funciones.NombrarEmpleado(Clemp.nombreC, sentido);
    string cmdText = $"INSERT INTO controlaccesos.accesosempleados (acce_fecha,acce_sentido,acce_nombre,acce_apellidos,acce_idem,acce_chip) VALUES  ( NOW(),'{sentido}','{Clemp.nombreC}','{Clemp.apellidos}',{Conversions.ToString((long) Clemp.idemp)},'{Clemp.chip}');";
    MySqlConnection connection = new MySqlConnection(globales.cadxl);
    MySqlCommand mySqlCommand1 = new MySqlCommand(cmdText, connection);
    MySqlCommand mySqlCommand2;
    try
    {
      connection.Open();
      mySqlCommand1.ExecuteNonQuery();
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Exception exception = ex;
      connection.Close();
      mySqlCommand2 = (MySqlCommand) null;
      if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
      {
        int num = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}\n{cmdText}");
      }
      ProjectData.ClearProjectError();
    }
    connection.Close();
    mySqlCommand2 = (MySqlCommand) null;
  }

  public static string NombrarEmpleado(string nombre, string sentido)
  {
    try
    {
      Interaction.Shell($"C:\\Program Files (x86)\\Sodels\\SodelsCot Empresarial\\sdcot.exe {Funciones.SaludoEmp(sentido)}{nombre}");
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      Exception exception = ex;
      if (Operators.CompareString(globales.VarRegistro[19, 1], "0", false) > 0)
      {
        int num = (int) Interaction.MsgBox((object) $"{exception.Message} {exception.TargetSite.ToString()}");
      }
      ProjectData.ClearProjectError();
    }
    string str;
    return str;
  }

  public static string StrToHex(ref string Data)
  {
    string hex = "";
    while (Data.Length > 0)
    {
      string str = Conversion.Hex(Strings.Asc(Data.Substring(0, 1).ToString()));
      Data = Data.Substring(1, checked (Data.Length - 1));
      hex += str;
    }
    return hex;
  }

  public static string SaludoEmp(string sentido)
  {
    string[] strArray = new string[2];
    int num = new Random().Next(1, 100);
    strArray[0] = "HOOOLA";
    strArray[1] = "BUENAS";
    return Operators.CompareString(sentido, "E", false) != 0 ? "" : (num >= 50 ? strArray[1] : strArray[0]);
  }

  public static int DatosValidos(string id, DateTime fecha, string sentido)
  {
    if (Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid\u0024Init == null)
      Interlocked.CompareExchange<StaticLocalInitFlag>(ref Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid\u0024Init, new StaticLocalInitFlag(), (StaticLocalInitFlag) null);
    bool lockTaken1 = false;
    try
    {
      Monitor.Enter((object) Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid\u0024Init, ref lockTaken1);
      if (Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid\u0024Init.State == (short) 0)
      {
        Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid\u0024Init.State = (short) 2;
        Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid = (string) null;
      }
      else if (Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid\u0024Init.State == (short) 2)
        throw new IncompleteInitialization();
    }
    finally
    {
      Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid\u0024Init.State = (short) 1;
      if (lockTaken1)
        Monitor.Exit((object) Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid\u0024Init);
    }
    if (Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antdate\u0024Init == null)
      Interlocked.CompareExchange<StaticLocalInitFlag>(ref Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antdate\u0024Init, new StaticLocalInitFlag(), (StaticLocalInitFlag) null);
    bool lockTaken2 = false;
    try
    {
      Monitor.Enter((object) Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antdate\u0024Init, ref lockTaken2);
      if (Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antdate\u0024Init.State == (short) 0)
      {
        Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antdate\u0024Init.State = (short) 2;
        Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antdate = DateAndTime.Now;
      }
      else if (Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antdate\u0024Init.State == (short) 2)
        throw new IncompleteInitialization();
    }
    finally
    {
      Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antdate\u0024Init.State = (short) 1;
      if (lockTaken2)
        Monitor.Exit((object) Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antdate\u0024Init);
    }
    if (Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen\u0024Init == null)
      Interlocked.CompareExchange<StaticLocalInitFlag>(ref Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen\u0024Init, new StaticLocalInitFlag(), (StaticLocalInitFlag) null);
    bool lockTaken3 = false;
    try
    {
      Monitor.Enter((object) Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen\u0024Init, ref lockTaken3);
      if (Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen\u0024Init.State == (short) 0)
      {
        Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen\u0024Init.State = (short) 2;
        Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen = (string) null;
      }
      else if (Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen\u0024Init.State == (short) 2)
        throw new IncompleteInitialization();
    }
    finally
    {
      Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen\u0024Init.State = (short) 1;
      if (lockTaken3)
        Monitor.Exit((object) Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen\u0024Init);
    }
    string Right = string.Format("{0:yyyy-MM-dd hh:mm}", (object) DateAndTime.DateAdd(DateInterval.Minute, 10.0, fecha));
    int num;
    if (Operators.CompareString(id, Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid, false) == 0 & Operators.CompareString(string.Format("{0:yyyy-MM-dd hh:mm}", (object) DateAndTime.DateAdd(DateInterval.Minute, 10.0, fecha)), Right, false) <= 0 & Operators.CompareString(sentido, Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen, false) == 0)
    {
      num = 1;
    }
    else
    {
      num = 0;
      Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antsen = sentido;
      Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antid = id;
      Funciones.\u0024STATIC\u0024DatosValidos\u0024038E1181B9E\u0024antdate = fecha;
    }
    return num;
  }

  public static string FormatCeros(string cad, int numceros)
  {
    return Strings.Right(new string('0', numceros) + cad, numceros);
  }
}
