// Decompiled with JetBrains decompiler
// Type: RecordManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
public class RecordManager
{
  public const string c_directoryName = "Record";
  public const string c_expandName = "json";
  private static Dictionary<string, RecordTable> s_RecordCache = new Dictionary<string, RecordTable>();
  private static Deserializer des = new Deserializer();

  public static RecordTable GetData(string RecordName)
  {
    if (RecordManager.s_RecordCache.ContainsKey(RecordName))
      return RecordManager.s_RecordCache[RecordName];
    string data1 = "";
    string absolutePath = PathTool.GetAbsolutePath(ResLoadLocation.Persistent, PathTool.GetRelativelyPath("Record", RecordName, "json"));
    if (File.Exists(absolutePath))
      data1 = ResourceIOTool.ReadStringByFile(absolutePath);
    RecordTable data2 = !(data1 == "") ? RecordTable.Analysis(data1) : new RecordTable();
    RecordManager.s_RecordCache.Add(RecordName, data2);
    return data2;
  }

  public static void SaveData(string RecordName, RecordTable data)
  {
    ResourceIOTool.WriteStringByFile(PathTool.GetAbsolutePath(ResLoadLocation.Persistent, PathTool.GetRelativelyPath("Record", RecordName, "json")), RecordTable.Serialize(data));
  }

  public static void CleanRecord(string recordName)
  {
    RecordTable data = RecordManager.GetData(recordName);
    data.Clear();
    RecordManager.SaveData(recordName, data);
  }

  public static void CleanAllRecord()
  {
    FileTool.DeleteDirectory(Application.persistentDataPath + "/Record");
    RecordManager.CleanCache();
  }

  public static void CleanCache() => RecordManager.s_RecordCache.Clear();

  public static void SaveRecord(string RecordName, string key, string value)
  {
    RecordTable data = RecordManager.GetData(RecordName);
    data.SetRecord(key, value);
    RecordManager.SaveData(RecordName, data);
  }

  public static void SaveRecord(string RecordName, string key, int value)
  {
    RecordTable data = RecordManager.GetData(RecordName);
    data.SetRecord(key, value);
    RecordManager.SaveData(RecordName, data);
  }

  public static void SaveRecord(string RecordName, string key, bool value)
  {
    RecordTable data = RecordManager.GetData(RecordName);
    data.SetRecord(key, value);
    RecordManager.SaveData(RecordName, data);
  }

  public static void SaveRecord(string RecordName, string key, float value)
  {
    RecordTable data = RecordManager.GetData(RecordName);
    data.SetRecord(key, value);
    RecordManager.SaveData(RecordName, data);
  }

  public static void SaveRecord(string RecordName, string key, Vector2 value)
  {
    RecordTable data = RecordManager.GetData(RecordName);
    data.SetRecord(key, value);
    RecordManager.SaveData(RecordName, data);
  }

  public static void SaveRecord(string RecordName, string key, Vector3 value)
  {
    RecordTable data = RecordManager.GetData(RecordName);
    data.SetRecord(key, value);
    RecordManager.SaveData(RecordName, data);
  }

  public static void SaveRecord(string RecordName, string key, Color value)
  {
    RecordTable data = RecordManager.GetData(RecordName);
    data.SetRecord(key, value);
    RecordManager.SaveData(RecordName, data);
  }

  public static void SaveRecord<T>(string RecordName, string key, T value)
  {
    string str = Serializer.Serialize((object) value);
    RecordManager.SaveRecord(RecordName, key, str);
  }

  public static void SaveRecordNew<T>(string RecordName, string key, T value)
  {
    string str = Serializer.Serialize((object) value);
    RecordManager.SaveRecord(RecordName, key, str);
  }

  public static void LuaCallSaveRecord(string RecordName, string key, object value)
  {
    System.Type[] typeArray = new System.Type[3]
    {
      typeof (string),
      typeof (string),
      value.GetType()
    };
    typeof (RecordManager).GetMethod("SaveRecordNew").MakeGenericMethod(typeArray).Invoke((object) null, new object[3]
    {
      (object) RecordName,
      (object) key,
      value
    });
  }

  public static int GetIntRecord(string RecordName, string key, int defaultValue)
  {
    return RecordManager.GetData(RecordName).GetRecord(key, defaultValue);
  }

  public static string GetStringRecord(string RecordName, string key, string defaultValue)
  {
    return RecordManager.GetData(RecordName).GetRecord(key, defaultValue);
  }

  public static bool GetBoolRecord(string RecordName, string key, bool defaultValue)
  {
    return RecordManager.GetData(RecordName).GetRecord(key, defaultValue);
  }

  public static float GetFloatRecord(string RecordName, string key, float defaultValue)
  {
    return RecordManager.GetData(RecordName).GetRecord(key, defaultValue);
  }

  public static Vector2 GetVector2Record(string RecordName, string key, Vector2 defaultValue)
  {
    return RecordManager.GetData(RecordName).GetRecord(key, defaultValue);
  }

  public static Vector3 GetVector3Record(string RecordName, string key, Vector3 defaultValue)
  {
    return RecordManager.GetData(RecordName).GetRecord(key, defaultValue);
  }

  public static Color GetColorRecord(string RecordName, string key, Color defaultValue)
  {
    return RecordManager.GetData(RecordName).GetRecord(key, defaultValue);
  }

  public static T GetTRecord<T>(string RecordName, string key, T defaultValue)
  {
    string stringRecord = RecordManager.GetStringRecord(RecordName, key, (string) null);
    return stringRecord == null ? defaultValue : RecordManager.des.Deserialize<T>(stringRecord);
  }

  public static object LuaCallGetTRecord(string RecordName, string key, object value)
  {
    System.Type[] typeArray = new System.Type[3]
    {
      typeof (string),
      typeof (string),
      value.GetType()
    };
    return typeof (RecordManager).GetMethod("GetTRecord").MakeGenericMethod(typeArray).Invoke((object) null, new object[3]
    {
      (object) RecordName,
      (object) key,
      value
    });
  }
}
