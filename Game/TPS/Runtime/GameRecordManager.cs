// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameRecordManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class GameRecordManager : Singleton<GameRecordManager>
{
  public const string GameSetRecordName = "GameSettingData";
  public const string GameSetMouseXKey = "MouseX";
  public const string GameSetMouseYKey = "MouseY";
  public const string GameSetFireTypeKey = "FireType";
  public const string GameSetCamPostKey = "CamPost";
  public const string GameSetCamShakeKey = "CamShake";
  public const string RecordName = "RecordName";
  public const string RecordPassword = "RecordPassword";
  public const string RecordToken = "RecordToken";
  private static readonly Dictionary<string, RecordTable> SRecordCache = new Dictionary<string, RecordTable>();
  private SetingRecord m_setingRecord;
  private static Deserializer des = new Deserializer();

  public SetingRecord setingRecord
  {
    get
    {
      if (this.m_setingRecord == null)
      {
        this.m_setingRecord = new SetingRecord();
        this.m_setingRecord.InitialSetingRecord();
      }
      return this.m_setingRecord;
    }
  }

  public static RecordTable GetData(string recordName)
  {
    if (GameRecordManager.SRecordCache.ContainsKey(recordName))
      return GameRecordManager.SRecordCache[recordName];
    RecordTable data = new RecordTable();
    GameRecordManager.SRecordCache.Add(recordName, data);
    return data;
  }

  private static void SaveData(string recordName, RecordTable data)
  {
  }

  public static void SaveRecord(string recordName, string key, string value)
  {
    RecordTable data = GameRecordManager.GetData(recordName);
    data.SetRecord(key, value);
    GameRecordManager.SaveData(recordName, data);
  }

  public static void SaveRecord(string recordName, string key, int value)
  {
    RecordTable data = GameRecordManager.GetData(recordName);
    data.SetRecord(key, value);
    GameRecordManager.SaveData(recordName, data);
  }

  public static void SaveRecord(string recordName, string key, bool value)
  {
    RecordTable data = GameRecordManager.GetData(recordName);
    data.SetRecord(key, value);
    GameRecordManager.SaveData(recordName, data);
  }

  public static void SaveRecord(string recordName, string key, float value)
  {
    RecordTable data = GameRecordManager.GetData(recordName);
    data.SetRecord(key, value);
    GameRecordManager.SaveData(recordName, data);
  }

  public static void SaveRecord(string recordName, string key, Vector2 value)
  {
    RecordTable data = GameRecordManager.GetData(recordName);
    data.SetRecord(key, value);
    GameRecordManager.SaveData(recordName, data);
  }

  public static void SaveRecord(string recordName, string key, Vector3 value)
  {
    RecordTable data = GameRecordManager.GetData(recordName);
    data.SetRecord(key, value);
    GameRecordManager.SaveData(recordName, data);
  }

  public static void SaveRecord(string recordName, string key, Color value)
  {
    RecordTable data = GameRecordManager.GetData(recordName);
    data.SetRecord(key, value);
    GameRecordManager.SaveData(recordName, data);
  }

  public static void SaveRecord(string recordName, string key, Dictionary<int, int> value)
  {
    RecordTable data = GameRecordManager.GetData(recordName);
    data.SetRecord(key, value);
    GameRecordManager.SaveData(recordName, data);
  }

  public static void SaveRecord(string recordName, string key, Dictionary<int, string> value)
  {
    RecordTable data = GameRecordManager.GetData(recordName);
    data.SetRecord(key, value);
    GameRecordManager.SaveData(recordName, data);
  }

  public static void SaveRecord<T>(string recordName, string key, T value)
  {
    string str = Serializer.Serialize((object) value);
    GameRecordManager.SaveRecord(recordName, key, str);
  }

  public static int GetIntRecord(string recordName, string key, int defaultValue)
  {
    return GameRecordManager.GetData(recordName).GetRecord(key, defaultValue);
  }

  public static string GetStringRecord(string recordName, string key, string defaultValue)
  {
    return GameRecordManager.GetData(recordName).GetRecord(key, defaultValue);
  }

  public static bool GetBoolRecord(string recordName, string key, bool defaultValue)
  {
    return GameRecordManager.GetData(recordName).GetRecord(key, defaultValue);
  }

  public static float GetFloatRecord(string recordName, string key, float defaultValue)
  {
    return GameRecordManager.GetData(recordName).GetRecord(key, defaultValue);
  }

  public static Vector2 GetVector2Record(string recordName, string key, Vector2 defaultValue)
  {
    return GameRecordManager.GetData(recordName).GetRecord(key, defaultValue);
  }

  public static Vector3 GetVector3Record(string recordName, string key, Vector3 defaultValue)
  {
    return GameRecordManager.GetData(recordName).GetRecord(key, defaultValue);
  }

  public static Color GetColorRecord(string recordName, string key, Color defaultValue)
  {
    return GameRecordManager.GetData(recordName).GetRecord(key, defaultValue);
  }

  public static Dictionary<int, string> GetDictionaryIntStringRecord(
    string recordName,
    string key,
    Dictionary<int, string> defaultValue)
  {
    return GameRecordManager.GetData(recordName).GetRecord(key, defaultValue);
  }

  public static Dictionary<int, int> GetDictionaryIntIntRecord(
    string recordName,
    string key,
    Dictionary<int, int> defaultValue)
  {
    return GameRecordManager.GetData(recordName).GetRecord(key, defaultValue);
  }

  public static T GetTRecord<T>(string recordName, string key, T defaultValue)
  {
    string stringRecord = GameRecordManager.GetStringRecord(recordName, key, (string) null);
    return stringRecord == null ? defaultValue : GameRecordManager.des.Deserialize<T>(stringRecord);
  }

  public static void CleanRecord(string recordName)
  {
    RecordTable data = GameRecordManager.GetData(recordName);
    data.Clear();
    GameRecordManager.SaveData(recordName, data);
  }

  public static void CleanAllRecord()
  {
    FileTool.DeleteDirectory(Application.persistentDataPath + "/Record");
    GameRecordManager.CleanCache();
  }

  public static void CleanCache() => GameRecordManager.SRecordCache.Clear();

  public enum RecordType
  {
    int_关卡ID,
    int_世界等级,
  }
}
