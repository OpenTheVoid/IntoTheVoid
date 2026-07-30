// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillActiveFlagEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.GameEvent;

#nullable disable
namespace TPS.RunTime.Skill;

public static class SkillActiveFlagEx
{
  private static SkillActiveFlag Flag { get; set; }

  public static bool HasFlag(SkillActiveFlag flag) => (SkillActiveFlagEx.Flag & flag) != 0;

  public static bool HasFlag() => SkillActiveFlagEx.Flag != 0;

  public static void AddFlag(SkillActiveFlag flag)
  {
    if (SkillActiveFlagEx.Flag == (SkillActiveFlagEx.Flag | flag))
      return;
    SkillActiveFlagEx.Flag |= flag;
    SkillActiveFlagEx.OnValueChange();
  }

  public static void RemoveFlag(SkillActiveFlag flag)
  {
    if ((SkillActiveFlagEx.Flag & flag) == 0)
      return;
    SkillActiveFlagEx.Flag &= ~flag;
    SkillActiveFlagEx.OnValueChange();
  }

  private static void OnValueChange()
  {
    if (SkillActiveFlagEx.Flag == SkillActiveFlag.NUll)
    {
      Singleton<SkillUIManager>.instance.SetCanvasRootUIActive(true);
      Singleton<SkillUIManager>.instance.SetSkillRaycasterActive(true);
      GameEventInteractBubble.SetCanvasUIActive(true);
    }
    else
    {
      Singleton<SkillUIManager>.instance.SetCanvasRootUIActive(false);
      Singleton<SkillUIManager>.instance.SetSkillRaycasterActive(false);
      GameEventInteractBubble.SetCanvasUIActive(false);
    }
  }
}
