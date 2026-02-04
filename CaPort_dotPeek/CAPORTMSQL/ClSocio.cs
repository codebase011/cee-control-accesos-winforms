// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.ClSocio
// Assembly: CAPORTMSQL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 7D1D03CE-DD8C-41AF-AF49-0E5BB4754A02
// Assembly location: C:\Program Files\GestionCd\CaPort\CAPORTMSQL.exe

using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

#nullable disable
namespace CAPORTMSQL;

public class ClSocio
{
  public bool encontrado;
  public string nombreC;
  public string nombre;
  public string apellidos;
  public string foto;
  public string accion;
  public string chip;
  public string nivel;
  public static List<string> puertas = new List<string>();
  public string msgvoz;
  public string msgtxt;
  public bool bloquear;

  public ClSocio(string Nchip)
  {
    string str1 = "BICIS ";
    globales.desconectado = false;
    this.encontrado = false;
    this.nombreC = globales.NoDisponible;
    this.nombre = globales.NoDisponible;
    this.apellidos = globales.NoDisponible;
    this.foto = globales.NoDisponible;
    this.accion = globales.NoDisponible;
    this.chip = Nchip;
    ClSocio.puertas.Clear();
    this.nivel = "2";
    this.msgvoz = "TARJETA NO VALIDA CONSULTE EN PORTERIA";
    this.msgtxt = $"TARJETA CON CHIP {Nchip} NO VALIDA";
    this.bloquear = true;
    MySqlCommand mySqlCommand1 = new MySqlCommand();
    MySqlConnection mySqlConnection1 = new MySqlConnection(globales.cadxr);
    mySqlCommand1.Connection = mySqlConnection1;
    mySqlCommand1.CommandText = Nchip.Length != 5 ? $"Select * FROM g_torn01 WHERE Right(CONCAT('000000',CAST(`torn_chip` AS CHAR)),6)='{Nchip}';" : $"Select * FROM g_torn01 WHERE torn_chip='{Nchip}';";
    MySqlConnection mySqlConnection2;
    MySqlCommand mySqlCommand2;
    MySqlDataReader mySqlDataReader1;
    try
    {
      mySqlConnection1.Open();
      MySqlDataReader mySqlDataReader2 = mySqlCommand1.ExecuteReader();
      if (!mySqlDataReader2.Read())
      {
        mySqlConnection1.Close();
        mySqlConnection2 = (MySqlConnection) null;
        mySqlCommand2 = (MySqlCommand) null;
        mySqlDataReader1 = (MySqlDataReader) null;
      }
      else
      {
        this.encontrado = true;
        this.nombreC = mySqlDataReader2["Torn_nomb"].ToString();
        this.nombre = Operators.CompareString(mySqlDataReader2["Torn_alia"].ToString(), "", false) == 0 ? Strings.Split(this.nombreC)[0].ToString() : mySqlDataReader2["Torn_alia"].ToString();
        this.apellidos = mySqlDataReader2["torn_apel"].ToString();
        this.foto = mySqlDataReader2["torn_foto"].ToString();
        this.accion = mySqlDataReader2["torn_acci"].ToString();
        this.chip = Nchip;
        int num1 = checked (mySqlDataReader2.FieldCount - 1);
        int i = 0;
        while (i <= num1)
        {
          string name = mySqlDataReader2.GetName(i);
          if (Operators.CompareString(Strings.Left(name, 7), "torn_pu", false) == 0)
          {
            string str2 = mySqlDataReader2[name].ToString();
            ClSocio.puertas.Add(str2);
          }
          checked { ++i; }
        }
        if (Operators.CompareString(globales.PuntoAcceso, "ENTRADA BICIS", false) == 0)
        {
          string puerta = ClSocio.puertas[0];
          if (Operators.CompareString(puerta, "11", false) != 0)
          {
            if (Operators.CompareString(puerta, "12", false) != 0)
            {
              if (Operators.CompareString(puerta, "0", false) == 0 || Operators.CompareString(puerta, "10", false) == 0)
              {
                this.bloquear = true;
                this.msgtxt = "NO ESTA DADO DE ALTA EN ESTE ACCESO";
                this.msgvoz = str1 + " POR FAVOR CONSULTE EN PORTERIA";
                this.nivel = "2";
              }
              else
              {
                int num2 = checked (Funciones.NumAvisos("ENTRADA PORT", this.chip) + 1);
                if (num2 > 3)
                {
                  this.bloquear = true;
                  this.msgtxt = "BLOQUEO: ATRASO EN CUOTAS";
                  this.msgvoz = $"{str1}{this.nombre} POR FAVOR CONSULTE EN PORTERIA";
                  this.nivel = "2";
                }
                else
                {
                  this.bloquear = false;
                  this.msgtxt = $"AVISO Nº:{Conversions.ToString(num2)} PROXIMO BLOQUEO, ATRASO EN CUOTAS";
                  this.msgvoz = str1 + " POR FAVOR CONSULTE EN PORTERIA";
                  this.nivel = "1";
                }
              }
            }
            else
            {
              this.bloquear = false;
              this.msgtxt = "AVISO: REVISAR ESTADO CUOTA";
              this.msgvoz = $"{str1}{this.nombre} POR FAVOR CONSULTE EN PORTERIA";
              this.nivel = "1";
            }
          }
          else
          {
            this.bloquear = false;
            this.msgtxt = str1 + " BIENVENIDO";
            this.msgvoz = str1 + this.nombre;
            this.nivel = "0";
          }
        }
        else
        {
          string puerta = ClSocio.puertas[0];
          if (Operators.CompareString(puerta, "11", false) != 0)
          {
            if (Operators.CompareString(puerta, "12", false) != 0)
            {
              if (Operators.CompareString(puerta, "0", false) == 0 || Operators.CompareString(puerta, "10", false) == 0)
              {
                this.bloquear = true;
                this.msgtxt = "NO ESTA DADO DE ALTA EN ESTE ACCESO";
                this.msgvoz = $"{Funciones.Momento()}{this.nombre} POR FAVOR CONSULTE EN PORTERIA";
                this.nivel = "2";
              }
              else
              {
                int num3 = checked (Funciones.NumAvisos("ENTRADA PORT", this.chip) + 1);
                if (num3 > 3)
                {
                  this.bloquear = true;
                  this.msgtxt = "BLOQUEO: ATRASO EN CUOTAS";
                  this.msgvoz = $"{Funciones.Momento()}{this.nombre} POR FAVOR CONSULTE EN PORTERIA";
                  this.nivel = "2";
                  Funciones.RegistrarAviso(this.chip, "ENTRADA PORT", "bloqueo", "ATRASO EN CUOTAS", this.nombreC, this.apellidos, this.foto, this.accion);
                }
                else
                {
                  this.bloquear = false;
                  this.msgtxt = $"AVISO Nº:{Conversions.ToString(num3)} PROXIMO BLOQUEO, ATRASO EN CUOTAS";
                  this.msgvoz = $"{Funciones.Momento()}{this.nombre}POR FAVOR CONSULTE EN PORTERIA";
                  this.nivel = "1";
                  Funciones.RegistrarAviso(this.chip, "ENTRADA PORT", "aviso, pasa", "ATRASO EN CUOTAS", this.nombreC, this.apellidos, this.foto, this.accion);
                }
              }
            }
            else
            {
              this.bloquear = false;
              this.msgtxt = "AVISO: REVISAR ESTADO CUOTA";
              this.msgvoz = $"{Funciones.Momento()}{this.nombre} POR FAVOR CONSULTE EN PORTERIA";
              this.nivel = "1";
            }
          }
          else
          {
            this.bloquear = false;
            this.msgtxt = "CIUDAD DEPORTIVA: BIENVENIDO";
            this.msgvoz = Funciones.Momento() + this.nombre;
            this.nivel = "0";
            Funciones.BorrarAvisos(this.chip, "ENTRADA PORT");
          }
        }
        mySqlConnection1.Close();
        mySqlConnection2 = (MySqlConnection) null;
        mySqlCommand2 = (MySqlCommand) null;
        mySqlDataReader1 = (MySqlDataReader) null;
      }
    }
    catch (Exception ex)
    {
      ProjectData.SetProjectError(ex);
      this.nivel = "1";
      this.msgvoz = "PASE POR FAVOR";
      this.msgtxt = "DESCONECTADO DE LA BD\r\nVERIFICAR CONEXION A INTERNET\r\nREINICIAR PROGRAMA";
      this.bloquear = false;
      globales.desconectado = true;
      mySqlConnection1.Close();
      mySqlConnection2 = (MySqlConnection) null;
      mySqlCommand2 = (MySqlCommand) null;
      mySqlDataReader1 = (MySqlDataReader) null;
      ProjectData.ClearProjectError();
    }
  }
}
