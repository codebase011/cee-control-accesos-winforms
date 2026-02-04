// Decompiled with JetBrains decompiler
// Type: CAPORTMSQL.ClEmp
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

public class ClEmp
{
  public bool encontrado;
  public int idemp;
  public string chip;
  public string nombreC;
  public string apellidos;
  public string foto;
  public List<string> puertas;
  public string msgtxt;
  public bool bloquear;

  public ClEmp(string Nchip)
  {
    this.puertas = new List<string>() { globales.nd };
    this.encontrado = false;
    this.bloquear = true;
    this.nombreC = globales.nd;
    this.apellidos = globales.nd;
    this.foto = globales.nd;
    this.puertas.Clear();
    this.msgtxt = "NO SE ENCUENTRA";
    MySqlConnection mySqlConnection1 = new MySqlConnection(globales.cadxl);
    MySqlCommand mySqlCommand1 = new MySqlCommand();
    mySqlCommand1.Connection = mySqlConnection1;
    MySqlCommand mySqlCommand2;
    MySqlDataReader mySqlDataReader1;
    MySqlConnection mySqlConnection2;
    try
    {
      mySqlConnection1.Open();
      if (Nchip.Length == 5)
        mySqlCommand1.CommandText = $"Select * FROM empleados WHERE emp_chip='{Nchip}';";
      else
        mySqlCommand1.CommandText = $"Select * FROM empleados WHERE (Right(CONCAT('000000',CAST(`emp_chip`  AS CHAR)),6)='{Nchip}') OR (Right(CONCAT('000000',CAST(`emp_chip1` AS CHAR)),6)='{Nchip}') OR (Right(CONCAT('000000',CAST(`emp_chip2` AS CHAR)),6)='{Nchip}') ; ";
      MySqlDataReader mySqlDataReader2 = mySqlCommand1.ExecuteReader();
      if (!mySqlDataReader2.Read())
      {
        mySqlConnection1.Close();
        mySqlConnection1 = (MySqlConnection) null;
        mySqlCommand2 = (MySqlCommand) null;
        mySqlDataReader1 = (MySqlDataReader) null;
        this.encontrado = false;
        this.bloquear = true;
      }
      else
      {
        this.encontrado = true;
        this.bloquear = false;
        this.msgtxt = "ENCONTRADO";
        this.nombreC = mySqlDataReader2["emp_nombre"].ToString();
        this.apellidos = mySqlDataReader2["emp_apellidos"].ToString();
        this.chip = Nchip;
        this.idemp = Conversions.ToInteger(mySqlDataReader2["emp_id"].ToString());
        int num = checked (mySqlDataReader2.FieldCount - 1);
        int i = 0;
        while (i <= num)
        {
          string name = mySqlDataReader2.GetName(i);
          if (Operators.CompareString(Strings.Left(name, 7), "emp_pue", false) == 0)
            this.puertas.Add(mySqlDataReader2[name].ToString());
          checked { ++i; }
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
      this.msgtxt = "DESCONECTADO";
      this.bloquear = true;
      mySqlConnection1.Close();
      mySqlConnection2 = (MySqlConnection) null;
      mySqlCommand2 = (MySqlCommand) null;
      mySqlDataReader1 = (MySqlDataReader) null;
      ProjectData.ClearProjectError();
    }
  }
}
