// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.FireSkillAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime;

public class FireSkillAttr : SkillAttrBase
{
  protected override int CalSkillMaxCdValue()
  {
    return !(this.m_AttrHolder is CharacterUnit attrHolder) ? 0 : attrHolder.GetAttrValue(AttributeType.AtkSpd, AttributeStateType.Final, false).Hundred();
  }
}
