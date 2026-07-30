// Decompiled with JetBrains decompiler
// Type: CommonSetGuideSkillButtonFuncEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public static class CommonSetGuideSkillButtonFuncEx
{
  public static SkillIndex[] Copy(this SkillIndex[] list)
  {
    if (list == null)
      return (SkillIndex[]) null;
    SkillIndex[] skillIndexArray = new SkillIndex[list.Length];
    for (int index = 0; index < list.Length; ++index)
      skillIndexArray[index] = list[index];
    return skillIndexArray;
  }
}
