// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BuffTargetExMethod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public static class BuffTargetExMethod
{
  public static bool ImmuneBuff(this IBuffTarget self, BuffUnit buff)
  {
    return self._CheckImmuneFlag(buff) || self._CheckImmuneTag(buff);
  }

  public static bool RemoveBuffByTag(this IBuffTarget self, BuffUnit buffUnit)
  {
    Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.GetInstance().GetBuffs(self);
    foreach (int num in buffs.Keys.ToList<int>())
    {
      BuffUnit buff = buffs[num];
      if (BuffTargetExMethod._CheckRemoveFlag(buffUnit, buff))
        Singleton<BuffManager>.GetInstance().RemoveBuff(self, num);
    }
    return false;
  }

  public static void RecalculateImmune(this IBuffTarget self, Dictionary<int, BuffUnit> buffDic)
  {
    InfinityFlags<BuffFlag> infinityFlags = new InfinityFlags<BuffFlag>();
    foreach (KeyValuePair<int, BuffUnit> keyValuePair in buffDic)
    {
      BuffUnit buffUnit = keyValuePair.Value;
      infinityFlags |= buffUnit.BuffImmuneFlag;
    }
    self.ImmuneFlag = infinityFlags;
  }

  public static void RemoveImmune(this IBuffTarget self, BuffUnit buffUnit)
  {
    foreach (BuffTag key in buffUnit.BuffImmuneTag)
    {
      int num;
      if (self.ImmuneTagDic.TryGetValue(key, out num) && num > 0)
      {
        --num;
        self.ImmuneTagDic[key] = num;
      }
    }
  }

  private static bool _CheckRemoveFlag(BuffUnit self, BuffUnit buff)
  {
    return !(self.BuffRemoveFlag == (InfinityFlags<BuffFlag>) BuffFlag.Null) && !(buff.BuffFlag == (InfinityFlags<BuffFlag>) BuffFlag.Null) && (self.BuffRemoveFlag & buff.BuffFlag) != 0;
  }

  private static bool _CheckImmuneFlag(this IBuffTarget self, BuffUnit buff)
  {
    return !(self.ImmuneFlag == (InfinityFlags<BuffFlag>) BuffFlag.Null) && !(buff.BuffFlag == (InfinityFlags<BuffFlag>) BuffFlag.Null) && (self.ImmuneFlag & buff.BuffFlag) != 0;
  }

  public static void MergeImmuneFlag(this IBuffTarget self, BuffUnit buff)
  {
    self.ImmuneFlag |= buff.BuffImmuneFlag;
  }

  private static bool _CheckImmuneTag(this IBuffTarget self, BuffUnit buff)
  {
    foreach (BuffTag key in buff.BuffTag)
    {
      int num;
      if (key != BuffTag.Null && self.ImmuneTagDic.TryGetValue(key, out num))
        return num > 0;
    }
    return false;
  }

  public static void MergeImmuneTag(this IBuffTarget self, BuffUnit buff)
  {
    foreach (BuffTag key in buff.BuffImmuneTag)
    {
      int num;
      if (self.ImmuneTagDic.TryGetValue(key, out num))
      {
        ++num;
        self.ImmuneTagDic[key] = num;
      }
      else
        self.ImmuneTagDic.Add(key, 1);
    }
  }
}
