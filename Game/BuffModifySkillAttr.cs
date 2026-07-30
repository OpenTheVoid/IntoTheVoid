// Decompiled with JetBrains decompiler
// Type: BuffModifySkillAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class BuffModifySkillAttr : BuffComponentBase
{
  public SharedPBeUnit target;
  public SkillIndex m_SkillType;
  public BuffModifySkillAttr.Operation m_OperationType;
  public SkillAttr.AttrType m_SkillAttr;
  public SharedPFloat m_Value;
  public SharedPInt skillID;
  private int _skillID;
  private BeUnit _beUnit;
  private float _changeValue;
  private float _originValue;

  public override void OnAwake(int uid)
  {
    this.target?.SafeSetReferenceID(uid);
    this.m_Value?.SafeSetReferenceID(uid);
    this.skillID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffModifySkillAttr buffModifySkillAttr = ReferencePool.Acquire<BuffModifySkillAttr>();
    buffModifySkillAttr.target = this.target?.Copy();
    buffModifySkillAttr.m_SkillType = this.m_SkillType;
    buffModifySkillAttr.m_OperationType = this.m_OperationType;
    buffModifySkillAttr.m_SkillAttr = this.m_SkillAttr;
    buffModifySkillAttr.m_Value = this.m_Value?.Copy();
    buffModifySkillAttr.skillID = this.skillID?.Copy();
    return (IComponent) buffModifySkillAttr;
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
    {
      LogManager.BCLogError((BuffComponentBase) this, $"修改了不存在的属性，请检查配置: {this.m_SkillAttr}");
      return false;
    }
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
    this._originValue = this.m_SkillAttr != SkillAttr.AttrType.ElementFlag ? this._beUnit.GetSkillAttrBase(this._skillID, this.m_SkillAttr) : 0.0f;
    switch (this.m_OperationType)
    {
      case BuffModifySkillAttr.Operation.累加:
        this._beUnit.BuffAddSkillAttrValue(this._skillID, this.m_SkillAttr, this._changeValue);
        break;
      case BuffModifySkillAttr.Operation.累乘:
        this._beUnit.BuffMultSkillAttrValue(this._skillID, this.m_SkillAttr, this._changeValue);
        break;
      case BuffModifySkillAttr.Operation.置为:
        this._beUnit.SetSkillAttrValue(this._skillID, this.m_SkillAttr, this._changeValue);
        break;
    }
    return true;
  }

  public override bool OnExit()
  {
    if (this._beUnit == null || this._beUnit.Invalid())
      return false;
    if (this.m_SkillAttr == SkillAttr.AttrType.Null || this.m_SkillAttr == SkillAttr.AttrType.MaxCount)
    {
      LogManager.BCLogError((BuffComponentBase) this, $"修改了不存在的属性，请检查配置: {this.m_SkillAttr}");
      return false;
    }
    switch (this.m_OperationType)
    {
      case BuffModifySkillAttr.Operation.累加:
        this._beUnit.BuffAddSkillAttrValue(this._skillID, this.m_SkillAttr, -this._changeValue);
        break;
      case BuffModifySkillAttr.Operation.累乘:
        this._beUnit.BuffMultSkillAttrValue(this._skillID, this.m_SkillAttr, -this._changeValue);
        break;
      case BuffModifySkillAttr.Operation.置为:
        this._beUnit.SetSkillAttrValue(this._skillID, this.m_SkillAttr, this._originValue);
        break;
    }
    return true;
  }

  public enum Operation : byte
  {
    累加,
    累乘,
    置为,
  }
}
