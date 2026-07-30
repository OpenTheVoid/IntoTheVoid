// Decompiled with JetBrains decompiler
// Type: ModCacheData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class ModCacheData : TimerCacheBase
{
  public Dictionary<int, SingleCacheData> modCahceDict;
  private static readonly float TimeOutMinutes = 5f;

  public static ModCacheData Create()
  {
    ModCacheData modCacheData = new ModCacheData();
    modCacheData.modCahceDict = new Dictionary<int, SingleCacheData>();
    modCacheData.UpdateAccessTime();
    return modCacheData;
  }

  public bool GetModCacheData(
    int lv,
    out float[] numArray,
    out string[] desArray,
    out string[] convertArray,
    out string finalDes)
  {
    numArray = (float[]) null;
    desArray = (string[]) null;
    convertArray = (string[]) null;
    finalDes = "";
    SingleCacheData singleCacheData;
    if (!this.modCahceDict.TryGetValue(lv, out singleCacheData))
      return false;
    numArray = singleCacheData.numArray;
    desArray = singleCacheData.desArray;
    convertArray = singleCacheData.convertArray;
    finalDes = singleCacheData.finalDes;
    this.UpdateAccessTime();
    return true;
  }

  public void AddModCacheData(
    int lv,
    float[] numArray,
    string[] desArray,
    string[] convertArray,
    string finalDes)
  {
    if (lv <= 0 || LinqExtensions.IsNullOrEmpty<float>((IList<float>) numArray) || LinqExtensions.IsNullOrEmpty<string>((IList<string>) desArray) || string.IsNullOrEmpty(finalDes))
    {
      LogManager.LogError($"AddModCacheData Error ,lv={lv},numArray={numArray},desArray={desArray},finalDes={finalDes} ");
    }
    else
    {
      this.modCahceDict[lv] = new SingleCacheData(lv, numArray, desArray, convertArray, finalDes);
      this.UpdateAccessTime();
    }
  }

  public override void Release() => this.modCahceDict?.Clear();
}
