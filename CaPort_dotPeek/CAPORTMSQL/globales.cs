// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.globales
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using Microsoft.VisualBasic.CompilerServices;
using System;
using System.Collections.Generic;
using System.Drawing;

#nullable disable
namespace CAPORTMSQL;

[StandardModule]
internal sealed class globales
{
  public static string[,] VarRegistro;
  public static string TarActSal;
  public static string TarActEnt;
  public static string NoDisponible = "";
  public static int contador;
  public static int contadorbicis;
  public static string FAnterior = DateTime.Today.ToString("d");
  public static ClSocio socio;
  public static bool desconectado;
  public static List<Bitmap> iconos = new List<Bitmap>();
  public static string cadxr;
  public static string cadxl;
  public static bool Admin;
  public static string UltChip;
  public static DateTime UltTime = new DateTime(636503616000000000L);
  public static string PuntoAcceso = (string) null;
  public static bool ConecServerFotos = true;
  public static string nd = (string) null;

  public enum aj
  {
    ip_entrada,
    port_entrada,
    ip_bicis,
    port_bicis,
    ip_salida,
    port_salida,
    tiempo_es,
    rele_verde,
    rele_rojo,
    rele_verde_bicis,
    rele_rojo_bicis,
    rele_verde_salida,
    rele_rojo_salida,
    PuertoEscucha,
    IntervaloPing,
    RutaFotos,
    ServidorSQL,
    User,
    Pass,
    ControlarErrores,
    DarAvisosCuotas,
    PuertoSql,
    ServidorLocal,
    UserLocal,
    PassLocal,
    PuertoLocal,
    NivelControlPantallaPortero,
    PosXSeguimiento,
    PosYSeguimiento,
    PosXSegAviso,
    PosYSegAviso,
    TmpReboteSalida,
  }
}
