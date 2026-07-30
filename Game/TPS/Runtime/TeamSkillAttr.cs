// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TeamSkillAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class TeamSkillAttr : SkillAttr
{
  public override float GetValue(int skillID, SkillAttr.AttrType attrType)
  {
    ISkillAttr attr;
    return this.TryGetSkillAttr(skillID, out attr) ? 0.0f : attr.GetValue(attrType);
  }

  public override void BuffAddValue(int skillID, SkillAttr.AttrType attrType, float value)
  {
    ISkillAttr attr;
    if (this.TryGetSkillAttr(skillID, out attr))
      return;
    attr.BuffAddValue(attrType, value);
  }

  public override void BuffMultValue(int skillID, SkillAttr.AttrType attrType, float value)
  {
    ISkillAttr attr;
    if (this.TryGetSkillAttr(skillID, out attr))
      return;
    attr.BuffMultValue(attrType, value);
  }

  public override void AddAttrValue(int skillID, SkillAttr.AttrType attrType, float value)
  {
    ISkillAttr attr;
    if (this.TryGetSkillAttr(skillID, out attr))
      return;
    attr.AddValue(attrType, value);
  }

  public override void SetAttrValue(int skillID, SkillAttr.AttrType attrType, float value)
  {
    ISkillAttr attr;
    if (this.TryGetSkillAttr(skillID, out attr))
      return;
    attr.SetAttrValue(attrType, value);
  }

  public void SetAttrHolder(BeUnit attrHolder)
  {
    this.m_AttrHolder = attrHolder;
    foreach (KeyValuePair<int, ISkillAttr> keyValuePair in this.m_AllSkillAttr)
      keyValuePair.Value.SetAttrHolder(attrHolder);
  }
}
