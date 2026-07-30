// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class EntityAttr : BeUnitAttr<EntityUnit>
{
  public override void Initial(BeUnit attrHolder)
  {
    this.m_ConstAttrValue = (AttrValues) ReferencePool.Acquire<EntityAttrValues>();
    this.m_BaseAttrValue = (AttrValues) ReferencePool.Acquire<EntityAttrValues>();
    this.m_FinalAttrValue = (AttrValues) ReferencePool.Acquire<EntityAttrValues>();
    this.m_AttrHolder = (EntityUnit) attrHolder;
    for (int index = 0; index < 12; ++index)
    {
      this.m_BaseAttrValue.ValueArray[index] = 0;
      this.m_ConstAttrValue.ValueArray[index] = 0;
      this.m_FinalAttrValue.ValueArray[index] = 0;
    }
  }

  public override IBeUnitAttr Copy()
  {
    EntityAttr entityAttr = ReferencePool.Acquire<EntityAttr>();
    entityAttr.m_AttrHolder = this.m_AttrHolder;
    entityAttr.m_ConstAttrValue = this.m_ConstAttrValue?.Copy();
    entityAttr.m_BaseAttrValue = this.m_BaseAttrValue?.Copy();
    entityAttr.m_FinalAttrValue = this.m_FinalAttrValue?.Copy();
    return (IBeUnitAttr) entityAttr;
  }

  public void SetValueNoThousand(int attr, int value)
  {
    this.AddRawValue(attr, value, AttributeStateType.Base);
    this.UpdateFinalAttr(attr);
  }

  public int GetValueNoThousand(int attr, AttributeStateType type = AttributeStateType.Final)
  {
    return this.GetRawValue(attr, type, false);
  }

  protected override void AddRawValue(int attr, int rawValue, AttributeStateType type = AttributeStateType.Base)
  {
    if (type == AttributeStateType.Base)
    {
      AttrValues baseAttrValue = this.m_BaseAttrValue;
      int max = this.LimitMaxValue(attr);
      int min = this.LimitMinValue(attr, type);
      int a = baseAttrValue.ValueArray[attr];
      baseAttrValue.ValueArray[attr] = Utility.AddInt(a, rawValue, max, min);
      this.UpdateFinalAttr(attr);
    }
    else
      LogManager.UnitLogError((BaseUnit) this.m_AttrHolder, $"修改了不允许修改的属性层级 {type}");
  }

  protected override void UpdateFinalAttr(int attr)
  {
    int rawValue1 = this.GetRawValue(attr, AttributeStateType.Final, true);
    this.m_FinalAttrValue.ValueArray[attr] = this.m_BaseAttrValue.ValueArray[attr];
    int rawValue2 = this.GetRawValue(attr, AttributeStateType.Final, true);
    if (rawValue2 == rawValue1)
      return;
    float finaleValue = rawValue2.DivideHundred();
    float changedValue = (rawValue2 - rawValue1).DivideHundred();
    this.m_AttrHolder.OnEntityAttrValueChange(attr, finaleValue, changedValue);
  }

  protected override int GetRawValue(int attr, AttributeStateType type, bool ignoreBlock = false)
  {
    AttrValues attrValues;
    switch (type)
    {
      case AttributeStateType.Const:
        attrValues = this.m_ConstAttrValue;
        break;
      case AttributeStateType.Base:
        attrValues = this.m_BaseAttrValue;
        break;
      case AttributeStateType.BuffAdd:
        attrValues = this.m_BuffAddAttrValue;
        break;
      case AttributeStateType.Final:
        attrValues = this.m_FinalAttrValue;
        break;
      default:
        attrValues = this.m_FinalAttrValue;
        break;
    }
    return attrValues != null && attr < attrValues.ValueArray.Length ? attrValues.ValueArray[attr] : 0;
  }

  private int LimitMinValue(int attr, AttributeStateType type = AttributeStateType.Base)
  {
    int num = 0;
    switch (type)
    {
      case AttributeStateType.Base:
        num = 0;
        break;
      case AttributeStateType.BuffAdd:
        num = int.MinValue;
        break;
    }
    return num;
  }

  private int LimitMaxValue(int attr, AttributeStateType type = AttributeStateType.Base)
  {
    return int.MaxValue;
  }

  public enum AttrType
  {
    Null,
    CurInteractCount,
    InteractCount,
    BeHitCount,
    Gold,
    EXP,
    Threat,
    RelicID,
    Crit,
    InteractCD,
    Velocity,
    AimCreate,
    MaxCount,
  }
}
