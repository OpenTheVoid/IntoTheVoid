// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnitStateFlagEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public static class BeUnitStateFlagEx
{
  public static bool HasPerformanceState(this IBeUnitState self, PerformFlag flag)
  {
    return (self.PFlag & flag) != 0;
  }

  public static void AddPerformanceState(this IBeUnitState self, PerformFlag flag)
  {
    self.PFlag |= flag;
  }

  public static void RemovePerformanceState(this IBeUnitState self, PerformFlag flag)
  {
    self.PFlag &= ~flag;
  }

  public static bool HasState(this IBeUnitState self, StateFlag flag)
  {
    int num;
    bool flag1 = self.BTagFlag != null && self.BTagFlag.TryGetValue(flag, out num) && num > 0;
    return (((self.LFlag & flag) != StateFlag.NUll ? 1 : ((self.BFlag & flag) != 0 ? 1 : 0)) | (flag1 ? 1 : 0)) != 0 || (self.SystemFlag & flag) != StateFlag.NUll || self.HasSkillFlag(flag);
  }

  public static void ClearBuffState(this IBeUnitState self) => self.SetBuffState(StateFlag.NUll);

  public static void SetBuffState(this IBeUnitState self, StateFlag flag) => self.BFlag = flag;

  public static void AddBuffState(this IBeUnitState self, StateFlag flag) => self.BFlag |= flag;

  public static void SetState(this IBeUnitState self, StateFlag flag)
  {
    self.LFlag = flag;
    self.ModifyState();
  }

  public static void AddState(this IBeUnitState self, StateFlag flag)
  {
    self.LFlag |= flag;
    self.ModifyState();
  }

  public static void RemoveState(this IBeUnitState self, StateFlag flag)
  {
    self.LFlag &= ~flag;
    self.ModifyState();
  }

  public static void AddBuffTagState(this IBeUnitState self, StateFlag flag)
  {
    IBeUnitState beUnitState = self;
    if (beUnitState.BTagFlag == null)
      beUnitState.BTagFlag = IDictionaryPool<StateFlag, int>.Get();
    int num;
    if (self.BTagFlag.TryGetValue(flag, out num))
      self.BTagFlag[flag] = num + 1;
    else
      self.BTagFlag.Add(flag, 1);
    self.ModifyState();
  }

  public static void RemoveBuffTagState(this IBeUnitState self, StateFlag flag)
  {
    if (self.BTagFlag == null)
      return;
    int num;
    if (self.BTagFlag.TryGetValue(flag, out num))
      self.BTagFlag[flag] = num - 1;
    self.ModifyState();
  }

  public static void SetSystemState(this IBeUnitState self, StateFlag flag)
  {
    self.SystemFlag = flag;
    self.ModifyState();
  }

  public static void AddSystemState(this IBeUnitState self, StateFlag flag)
  {
    self.SystemFlag |= flag;
    self.ModifyState();
  }

  public static void RemoveSystemState(this IBeUnitState self, StateFlag flag)
  {
    self.SystemFlag &= ~flag;
    self.ModifyState();
  }

  public static void AddSkillState(this IBeUnitState self, ISkillFlag flag)
  {
    IBeUnitState beUnitState = self;
    if (beUnitState.SkillFlagGroup == null)
      beUnitState.SkillFlagGroup = IHashSetPool<ISkillFlag>.Get(1);
    self.SkillFlagGroup.Add(flag);
    self.ModifyState();
  }

  public static void RemoveSkillState(this IBeUnitState self, ISkillFlag flag)
  {
    if (self.SkillFlagGroup == null || !self.SkillFlagGroup.Remove(flag))
      return;
    self.ModifyState();
  }

  public static bool HasSkillFlag(this IBeUnitState self, StateFlag flag)
  {
    if (self.SkillFlagGroup == null)
      return false;
    foreach (ISkillFlag skillFlag in self.SkillFlagGroup)
    {
      if (skillFlag.Flag.HasStateFlag(flag))
        return true;
    }
    return false;
  }
}
