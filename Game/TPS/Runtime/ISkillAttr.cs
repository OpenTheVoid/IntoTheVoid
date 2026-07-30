// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ISkillAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public interface ISkillAttr : IReference
{
  float GetValue(SkillAttr.AttrType attr, SkillAttr.AttrLayer type = SkillAttr.AttrLayer.Final);

  void BuffAddValue(SkillAttr.AttrType attr, float value);

  void BuffMultValue(SkillAttr.AttrType attr, float value);

  void AddValue(SkillAttr.AttrType attr, float value);

  void SetAttrValue(SkillAttr.AttrType attr, float value);

  void SetAttrHolder(BeUnit attrHolder);

  void RecalculateAttrWhileUpgrade();
}
