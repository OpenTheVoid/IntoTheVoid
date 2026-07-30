// Decompiled with JetBrains decompiler
// Type: InstantiateRecord
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Profiling;

#nullable disable
public static class InstantiateRecord
{
  private static bool ispreload = false;
  private static List<InstantiateRecord.levelLoadStatistics> loadLevelDic = new List<InstantiateRecord.levelLoadStatistics>();
  private static InstantiateRecord.levelLoadStatistics currentLevel;
  private static string tempGoName = "";
  private static Stopwatch watch = new Stopwatch();

  [Conditional("POCO_USE")]
  public static void StartPreLoad(string _mapName)
  {
    InstantiateRecord.levelLoadStatistics levelLoadStatistics = new InstantiateRecord.levelLoadStatistics(_mapName);
    if (InstantiateRecord.loadLevelDic == null)
      InstantiateRecord.loadLevelDic = new List<InstantiateRecord.levelLoadStatistics>();
    InstantiateRecord.loadLevelDic.Add(levelLoadStatistics);
    InstantiateRecord.currentLevel = levelLoadStatistics;
    InstantiateRecord.currentLevel.startPreMemoryStr = $"Texture:{InstantiateRecord.GetResMemory<Texture>()} Mesh:{InstantiateRecord.GetResMemory<Mesh>()}  AnimationClip:{InstantiateRecord.GetResMemory<AnimationClip>()}";
    InstantiateRecord.ispreload = true;
  }

  private static string GetResMemory<T>() where T : UnityEngine.Object
  {
    long byteLength = 0;
    foreach (T o in Resources.FindObjectsOfTypeAll<T>())
      byteLength += Profiler.GetRuntimeMemorySizeLong((UnityEngine.Object) o);
    return InstantiateRecord.GetByteLengthString(byteLength);
  }

  [Conditional("POCO_USE")]
  public static void StartBattle()
  {
    InstantiateRecord.currentLevel.startBattleMemoryStr = $"Texture:{InstantiateRecord.GetResMemory<Texture>()} Mesh:{InstantiateRecord.GetResMemory<Mesh>()}  AnimationClip:{InstantiateRecord.GetResMemory<AnimationClip>()}";
    InstantiateRecord.ispreload = false;
  }

  [Conditional("POCO_USE")]
  public static void BattleEnd()
  {
    InstantiateRecord.currentLevel = (InstantiateRecord.levelLoadStatistics) null;
  }

  [Conditional("POCO_USE")]
  public static void StartTimer(string objName)
  {
    InstantiateRecord.tempGoName = objName;
    InstantiateRecord.watch.Restart();
  }

  [Conditional("POCO_USE")]
  public static void EndTimer()
  {
    InstantiateRecord.watch.Stop();
    if (InstantiateRecord.currentLevel == null)
      return;
    if (InstantiateRecord.ispreload)
      InstantiateRecord.currentLevel.AddPreLoad(InstantiateRecord.tempGoName, InstantiateRecord.watch.Elapsed.TotalMilliseconds);
    else
      InstantiateRecord.currentLevel.AddBattleLoad(InstantiateRecord.tempGoName, InstantiateRecord.watch.Elapsed.TotalMilliseconds);
  }

  [Conditional("POCO_USE")]
  public static void OutputData()
  {
    if (InstantiateRecord.loadLevelDic == null || InstantiateRecord.loadLevelDic.Count == 0)
    {
      UnityEngine.Debug.LogWarning((object) "没有记录任何关卡加载数据");
    }
    else
    {
      string path = $"{Application.dataPath}/实例化记录_{DateTime.Now.ToString("yyyyMMdd_HHmm")}.csv";
      UnityEngine.Debug.LogError((object) ("统计信息保存到: " + path));
      StringBuilder stringBuilder = new StringBuilder();
      stringBuilder.AppendLine("关卡名,类型,资源名,总耗时(ms),加载次数,平均耗时(ms),开始内存(本关卡变化),预加载后内存(本关卡变化)");
      foreach (InstantiateRecord.levelLoadStatistics levelLoadStatistics in InstantiateRecord.loadLevelDic)
      {
        string mapName = levelLoadStatistics.mapName;
        string startPreMemoryStr = levelLoadStatistics.startPreMemoryStr;
        string startBattleMemoryStr = levelLoadStatistics.startBattleMemoryStr;
        if (levelLoadStatistics.preLoadDic != null && levelLoadStatistics.preLoadDic.Count > 0)
        {
          foreach (InstantiateRecord.LoadStatistics loadStatistics in levelLoadStatistics.preLoadDic.Values.OrderByDescending<InstantiateRecord.LoadStatistics, double>((Func<InstantiateRecord.LoadStatistics, double>) (x => x.time)).ToList<InstantiateRecord.LoadStatistics>())
          {
            string str = $"{InstantiateRecord.EscapeCsv(mapName)},预加载,{InstantiateRecord.EscapeCsv(loadStatistics.name)},{loadStatistics.time:F2},{loadStatistics.limit},{(loadStatistics.limit > 0 ? loadStatistics.time / (double) loadStatistics.limit : 0.0):F2},{InstantiateRecord.EscapeCsv(startPreMemoryStr)},{InstantiateRecord.EscapeCsv(startBattleMemoryStr)}";
            stringBuilder.AppendLine(str);
          }
        }
        if (levelLoadStatistics.battleLoadDic != null && levelLoadStatistics.battleLoadDic.Count > 0)
        {
          foreach (InstantiateRecord.LoadStatistics loadStatistics in levelLoadStatistics.battleLoadDic.Values.OrderByDescending<InstantiateRecord.LoadStatistics, double>((Func<InstantiateRecord.LoadStatistics, double>) (x => x.time)).ToList<InstantiateRecord.LoadStatistics>())
          {
            string str = $"{InstantiateRecord.EscapeCsv(mapName)},战斗加载,{InstantiateRecord.EscapeCsv(loadStatistics.name)},{loadStatistics.time:F2},{loadStatistics.limit},{(loadStatistics.limit > 0 ? loadStatistics.time / (double) loadStatistics.limit : 0.0):F2},{InstantiateRecord.EscapeCsv(startPreMemoryStr)},{InstantiateRecord.EscapeCsv(startBattleMemoryStr)}";
            stringBuilder.AppendLine(str);
          }
        }
      }
      File.WriteAllText(path, stringBuilder.ToString());
    }
  }

  private static string EscapeCsv(string input)
  {
    if (string.IsNullOrEmpty(input))
      return "";
    return input.Contains(",") || input.Contains("\"") ? $"\"{input.Replace("\"", "\"\"")}\"" : input;
  }

  private static string GetByteLengthString(long byteLength)
  {
    if (byteLength < 1024L /*0x0400*/)
      return $"{byteLength} Bytes";
    if (byteLength < 1048576L /*0x100000*/)
      return $"{(ValueType) (float) ((double) byteLength / 1024.0):F2} KB";
    if (byteLength < 1073741824L /*0x40000000*/)
      return $"{(ValueType) (float) ((double) byteLength / 1048576.0):F2} MB";
    if (byteLength < 1099511627776L /*0x010000000000*/)
      return $"{(ValueType) (float) ((double) byteLength / 1073741824.0):F2} GB";
    if (byteLength < 1125899906842624L /*0x04000000000000*/)
      return $"{(ValueType) (float) ((double) byteLength / 1099511627776.0):F2} TB";
    return byteLength < 1152921504606846976L /*0x1000000000000000*/ ? $"{(ValueType) (float) ((double) byteLength / 1.12589990684262E+15):F2} PB" : $"{(ValueType) (float) ((double) byteLength / 1.15292150460685E+18):F2} EB";
  }

  public class LoadStatistics
  {
    public string name;
    public double time;
    public int limit;
  }

  public class levelLoadStatistics
  {
    public string mapName = "";
    public string startPreMemoryStr;
    public string startBattleMemoryStr;
    public Dictionary<string, InstantiateRecord.LoadStatistics> preLoadDic = new Dictionary<string, InstantiateRecord.LoadStatistics>();
    public Dictionary<string, InstantiateRecord.LoadStatistics> battleLoadDic = new Dictionary<string, InstantiateRecord.LoadStatistics>();

    public levelLoadStatistics(string _mapName)
    {
      this.mapName = _mapName;
      this.preLoadDic = new Dictionary<string, InstantiateRecord.LoadStatistics>();
      this.battleLoadDic = new Dictionary<string, InstantiateRecord.LoadStatistics>();
    }

    public void AddPreLoad(string name, double time)
    {
      if (this.preLoadDic.ContainsKey(name))
      {
        this.preLoadDic[name].time += time;
        ++this.preLoadDic[name].limit;
      }
      else
        this.preLoadDic.Add(name, new InstantiateRecord.LoadStatistics()
        {
          name = name,
          time = time,
          limit = 1
        });
    }

    public void AddBattleLoad(string name, double time)
    {
      if (this.battleLoadDic.ContainsKey(name))
      {
        this.battleLoadDic[name].time += time;
        ++this.battleLoadDic[name].limit;
      }
      else
        this.battleLoadDic.Add(name, new InstantiateRecord.LoadStatistics()
        {
          name = name,
          time = time,
          limit = 1
        });
    }
  }
}
