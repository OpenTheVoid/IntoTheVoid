// Decompiled with JetBrains decompiler
// Type: BuffModifySkillAttrMultiple
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class BuffModifySkillAttrMultiple : BuffComponentBase
{
  public SharedPBeUnit target;
  public SkillIndex m_SkillType;
  public BuffModifySkillAttrMultiple.Operation m_OperationType;
  public SkillAttr.AttrType m_SkillAttr;
  public SharedPFloat m_Value;
  public SharedPInt skillID;
  private int _skillID;
  private BeUnit _beUnit;
  private float _changeValue;
  private float _originalValue;
  private int _referenceCount;
  private float _accumulatedValue;
  private bool _hasRecordedOriginalValue;

  public override void OnAwake(int uid)
  {
    this.target?.SafeSetReferenceID(uid);
    this.m_Value?.SafeSetReferenceID(uid);
    this.skillID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffModifySkillAttrMultiple skillAttrMultiple = ReferencePool.Acquire<BuffModifySkillAttrMultiple>();
    skillAttrMultiple.target = this.target?.Copy();
    skillAttrMultiple.m_SkillType = this.m_SkillType;
    skillAttrMultiple.m_OperationType = this.m_OperationType;
    skillAttrMultiple.m_SkillAttr = this.m_SkillAttr;
    skillAttrMultiple.m_Value = this.m_Value?.Copy();
    skillAttrMultiple.skillID = this.skillID?.Copy();
    return (IComponent) skillAttrMultiple;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.target;
    if (target != null)
      ((IReference) target).Release();
    SharedPFloat reference = this.m_Value;
    if (reference != null)
      ((IReference) reference).Release();
    SharedPInt skillId = this.skillID;
    if (skillId == null)
      return;
    ((IReference) skillId).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_SkillAttr == SkillAttr.AttrType.Null || this.m_SkillAttr == SkillAttr.AttrType.MaxCount)
      return false;
    this._beUnit = this.m_BuffTarget;
    if (this.target?.Value != null)
      this._beUnit = this.target.Value;
    this._skillID = 0;
    SharedPInt skillId1 = this.skillID;
    int num1;
    if (skillId1 == null)
    {
      num1 = 0;
    }
    else
    {
      int num2 = skillId1.Value;
      num1 = 1;
    }
    if (num1 != 0)
    {
      SharedPInt skillId2 = this.skillID;
      if ((skillId2 != null ? (skillId2.Value != 0 ? 1 : 0) : 1) != 0)
      {
        this._skillID = this.skillID.Value;
        goto label_12;
      }
    }
    if (this._beUnit is CharacterUnit beUnit)
      this._skillID = beUnit.GetSkillID(this.m_SkillType);
label_12:
    this._changeValue = this.m_Value.Value;
    if (!this._hasRecordedOriginalValue)
    {
      this._originalValue = this.m_SkillAttr != SkillAttr.AttrType.ElementFlag ? this._beUnit.GetSkillAttrBase(this._skillID, this.m_SkillAttr) : 0.0f;
      this._hasRecordedOriginalValue = true;
    }
    ++this._referenceCount;
    switch (this.m_OperationType)
    {
      case BuffModifySkillAttrMultiple.Operation.累加:
        this._accumulatedValue += this._changeValue;
        this._beUnit.BuffAddSkillAttrValue(this._skillID, this.m_SkillAttr, this._changeValue);
        break;
      case BuffModifySkillAttrMultiple.Operation.累乘:
        this._accumulatedValue += this._changeValue;
        this._beUnit.BuffMultSkillAttrValue(this._skillID, this.m_SkillAttr, this._changeValue);
        break;
      case BuffModifySkillAttrMultiple.Operation.置为:
        this._beUnit.SetSkillAttrValue(this._skillID, this.m_SkillAttr, this._changeValue);
        break;
    }
    return true;
  }

  public override bool OnExit()
  {
    if (this._beUnit == null || this._beUnit.Invalid())
    {
      this._accumulatedValue = 0.0f;
      this._hasRecordedOriginalValue = false;
      return false;
    }
    if (this.m_SkillAttr == SkillAttr.AttrType.Null || this.m_SkillAttr == SkillAttr.AttrType.MaxCount)
    {
      LogManager.BCLogError((BuffComponentBase) this, $"修改了不存在的属性，请检查配置: {this.m_SkillAttr}");
      return false;
    }
    if (this._referenceCount <= 0)
    {
      LogManager.BCLogError((BuffComponentBase) this, "尝试退出但引用计数已为0");
      return false;
    }
    switch (this.m_OperationType)
    {
      case BuffModifySkillAttrMultiple.Operation.累加:
        this._beUnit.BuffAddSkillAttrValue(this._skillID, this.m_SkillAttr, -this._accumulatedValue);
        break;
      case BuffModifySkillAttrMultiple.Operation.累乘:
        if ((double) this._changeValue != 0.0)
        {
          this._beUnit.BuffMultSkillAttrValue(this._skillID, this.m_SkillAttr, -this._accumulatedValue);
          break;
        }
        break;
      case BuffModifySkillAttrMultiple.Operation.置为:
        this._beUnit.SetSkillAttrValue(this._skillID, this.m_SkillAttr, this._originalValue);
        break;
    }
    this._accumulatedValue = 0.0f;
    this._hasRecordedOriginalValue = false;
    return true;
  }

  public int GetReferenceCount() => this._referenceCount;

  public float GetAccumulatedValue() => this._accumulatedValue;

  public enum Operation : byte
  {
    累加,
    累乘,
    置为,
  }
}
