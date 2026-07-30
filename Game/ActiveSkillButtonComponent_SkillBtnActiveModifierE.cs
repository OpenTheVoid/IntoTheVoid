// Decompiled with JetBrains decompiler
// Type: ActiveSkillButtonComponent_SkillBtnActiveModifierEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public static class ActiveSkillButtonComponent_SkillBtnActiveModifierEx
{
  public static void SafeSetReferenceID(
    this ActiveSkillButtonComponent.SkillBtnActiveModifier[] self,
    int uid)
  {
    foreach (ActiveSkillButtonComponent.SkillBtnActiveModifier btnActiveModifier in self)
      btnActiveModifier?.SafeSetReferenceID(uid);
  }

  public static ActiveSkillButtonComponent.SkillBtnActiveModifier[] Copy(
    this ActiveSkillButtonComponent.SkillBtnActiveModifier[] self)
  {
    if (self == null)
      return (ActiveSkillButtonComponent.SkillBtnActiveModifier[]) null;
    ActiveSkillButtonComponent.SkillBtnActiveModifier[] btnActiveModifierArray = new ActiveSkillButtonComponent.SkillBtnActiveModifier[self.Length];
    for (int index = 0; index < self.Length; ++index)
      btnActiveModifierArray[index] = self[index]?.Copy();
    return btnActiveModifierArray;
  }

  public static void Release(
    this ActiveSkillButtonComponent.SkillBtnActiveModifier[] self)
  {
    foreach (ActiveSkillButtonComponent.SkillBtnActiveModifier btnActiveModifier in self)
      btnActiveModifier?.Release();
  }
}
