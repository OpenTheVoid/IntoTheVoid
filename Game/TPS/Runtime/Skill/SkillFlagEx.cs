// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillFlagEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Skill;

public static class SkillFlagEx
{
  public static bool HasStateFlag(this SkillFlag self, StateFlag flag)
  {
    bool flag1;
    switch (flag)
    {
      case StateFlag.BlockInputMove:
        flag1 = (self & SkillFlag.SkillBlockInputMove) != 0;
        break;
      case StateFlag.BlockInputCamera:
        flag1 = (self & SkillFlag.SkillBlockInputCamera) != 0;
        break;
      case StateFlag.BlockInputJump:
        flag1 = (self & SkillFlag.SkillBlockJump) != 0;
        break;
      case StateFlag.BlockInputRotate:
        flag1 = (self & SkillFlag.SkillBlockInputRotate) != 0;
        break;
      case StateFlag.BlockFootStepAudio:
        flag1 = (self & SkillFlag.SkillBlockFootStepAudio) != 0;
        break;
      default:
        flag1 = false;
        break;
    }
    return flag1;
  }

  public static bool HasFlag(this ISkillFlag self, SkillFlag flag) => (self.Flag & flag) != 0;

  public static void SetFlag(this ISkillFlag self, SkillFlag flag)
  {
    if (self.Flag != flag)
      return;
    self.Flag = flag;
    self.OnValueChange();
  }

  public static void AddFlag(this ISkillFlag self, SkillFlag flag)
  {
    if (self.Flag == (self.Flag | flag))
      return;
    self.Flag |= flag;
    self.OnValueChange();
  }

  public static void RemoveFlag(this ISkillFlag self, SkillFlag flag)
  {
    if ((self.Flag & flag) == 0)
      return;
    self.Flag &= ~flag;
    self.OnValueChange();
  }

  public static void OnValueChange(this ISkillFlag self)
  {
    if (self.Flag == SkillFlag.NUll)
      self.OriginCreate.RemoveSkillState(self);
    else
      self.OriginCreate.AddSkillState(self);
  }
}
