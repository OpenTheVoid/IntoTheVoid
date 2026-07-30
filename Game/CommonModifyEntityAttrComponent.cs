// Decompiled with JetBrains decompiler
// Type: CommonModifyEntityAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class CommonModifyEntityAttrComponent : CommonComponentBase
{
  public SharedPBeUnit m_EntityUnit;
  public SharedPBeUnitList m_EntityUnits;
  public EntityAttr.AttrType AttrType;
  public CommonModifyEntityAttrComponent.ModifyType modifyType;
  public SharedPFloat RawValue;

  public override void OnAwake(int uid)
  {
    this.m_EntityUnit?.SafeSetReferenceID(uid);
    this.m_EntityUnits?.SafeSetReferenceID(uid);
    this.RawValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonModifyEntityAttrComponent entityAttrComponent = ReferencePool.Acquire<CommonModifyEntityAttrComponent>();
    entityAttrComponent.m_EntityUnit = this.m_EntityUnit?.Copy();
    entityAttrComponent.m_EntityUnits = this.m_EntityUnits?.Copy();
    entityAttrComponent.AttrType = this.AttrType;
    entityAttrComponent.modifyType = this.modifyType;
    entityAttrComponent.RawValue = this.RawValue?.Copy();
    return (IComponent) entityAttrComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit entityUnit = this.m_EntityUnit;
    if (entityUnit != null)
      ((IReference) entityUnit).Release();
    SharedPBeUnitList entityUnits = this.m_EntityUnits;
    if (entityUnits != null)
      ((IReference) entityUnits).Release();
    SharedPFloat rawValue = this.RawValue;
    if (rawValue == null)
      return;
    ((IReference) rawValue).Release();
  }

  public override bool OnEnter()
  {
    this.SetEntityUnit();
    this.SetEntityUnits();
    return true;
  }

  private void SetEntityUnit()
  {
    BeUnit self = this.m_EntityUnit?.GetValue();
    float num = this.RawValue.GetValue();
    if (self == null)
      self = (BeUnit) (this.Self as EntityUnit);
    if (!(self is EntityUnit entityUnit))
      return;
    switch (this.modifyType)
    {
      case CommonModifyEntityAttrComponent.ModifyType.Plus:
        entityUnit.AddValue(this.AttrType, this.RawValue.Value);
        break;
      case CommonModifyEntityAttrComponent.ModifyType.Multiply:
        float attrValue = entityUnit.GetAttrValue(this.AttrType);
        entityUnit.SetAttrValue(this.AttrType, attrValue * num);
        break;
      case CommonModifyEntityAttrComponent.ModifyType.Set:
        entityUnit.SetAttrValue(this.AttrType, this.RawValue.Value);
        break;
    }
  }

  private void SetEntityUnits()
  {
    List<BeUnit> beUnitList = this.m_EntityUnits?.GetValue();
    float rawValue = this.RawValue.GetValue();
    if (LinqExtensions.IsNullOrEmpty<BeUnit>((IList<BeUnit>) beUnitList))
      return;
    foreach (BeUnit beUnit in beUnitList)
    {
      if (beUnit is EntityUnit entityUnit)
      {
        switch (this.modifyType)
        {
          case CommonModifyEntityAttrComponent.ModifyType.Plus:
            entityUnit.AddValue(this.AttrType, rawValue);
            continue;
          case CommonModifyEntityAttrComponent.ModifyType.Multiply:
            float attrValue = entityUnit.GetAttrValue(this.AttrType);
            entityUnit.SetAttrValue(this.AttrType, attrValue * rawValue);
            continue;
          case CommonModifyEntityAttrComponent.ModifyType.Set:
            entityUnit.SetAttrValue(this.AttrType, rawValue);
            continue;
          default:
            continue;
        }
      }
    }
  }

  public enum ModifyType : byte
  {
    Plus,
    Multiply,
    Set,
  }
}
