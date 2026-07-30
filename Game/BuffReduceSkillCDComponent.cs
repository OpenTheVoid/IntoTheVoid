// Decompiled with JetBrains decompiler
// Type: BuffReduceSkillCDComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPSData;

#nullable disable
public class BuffReduceSkillCDComponent : BuffComponentBase
{
  public SharedPBeUnit Target;
  public BuffReduceSkillCDComponent.SkillReduceType eType;
  public SkillIndex index;
  public SharedPInt skillID;
  public SharedPFloat cdReduce;

  public override void OnAwake(int uid)
  {
    this.Target?.SafeSetReferenceID(uid);
    this.skillID?.SafeSetReferenceID(uid);
    this.cdReduce?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffReduceSkillCDComponent skillCdComponent = ReferencePool.Acquire<BuffReduceSkillCDComponent>();
    skillCdComponent.Target = this.Target?.Copy();
    skillCdComponent.eType = this.eType;
    skillCdComponent.index = this.index;
    skillCdComponent.skillID = this.skillID?.Copy();
    skillCdComponent.cdReduce = this.cdReduce?.Copy();
    return (IComponent) skillCdComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.Target;
    if (target != null)
      ((IReference) target).Release();
    SharedPInt skillId = this.skillID;
    if (skillId != null)
      ((IReference) skillId).Release();
    SharedPFloat cdReduce = this.cdReduce;
    if (cdReduce == null)
      return;
    ((IReference) cdReduce).Release();
  }

  public override bool OnEnter()
  {
    BeUnit beUnit = this.Target?.GetValue() ?? this.m_BuffTarget;
    float num = this.cdReduce.Value;
    switch (this.eType)
    {
      case BuffReduceSkillCDComponent.SkillReduceType.All:
        beUnit.AddAttrValue(AttributeType.CDReduce, num);
        break;
      case BuffReduceSkillCDComponent.SkillReduceType.SpecifyIndex:
        if (beUnit is CharacterUnit characterUnit)
        {
          int skillId = characterUnit.GetSkillID(this.index);
          characterUnit.AddSkillAttrValue(skillId, SkillAttr.AttrType.CdReduceFix, num);
          break;
        }
        break;
      case BuffReduceSkillCDComponent.SkillReduceType.SpecifyID:
        beUnit.AddSkillAttrValue(this.skillID.Value, SkillAttr.AttrType.CdReduceFix, num);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    return true;
  }

  public enum SkillReduceType : byte
  {
    All,
    SpecifyIndex,
    SpecifyID,
  }
}
