// Decompiled with JetBrains decompiler
// Type: BuffAttrChangeComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;

#nullable disable
public class BuffAttrChangeComponent : BuffComponentBase
{
  public BuffAttrChangeComponent.SourceAttribute SourceAttr;
  public SharedPFloat FixValue;
  public BuffAttrChangeComponent.SetValueEnum Operator;
  public BuffAttrChangeComponent.TargetAttribute TargetAttr;
  public BuffAttrChangeComponent.TriggerEnum TriggerType;
  private bool wasEntry;

  public override void EditorInit() => this.FixValue = SharedPFloat.Acquire();

  public override void OnAwake(int uid)
  {
    this.SourceAttr?.SafeSetReferenceID(uid);
    this.TargetAttr?.SafeSetReferenceID(uid);
    this.FixValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffAttrChangeComponent attrChangeComponent = ReferencePool.Acquire<BuffAttrChangeComponent>();
    attrChangeComponent.SourceAttr = this.SourceAttr?.Copy();
    attrChangeComponent.TargetAttr = this.TargetAttr?.Copy();
    attrChangeComponent.Operator = this.Operator;
    attrChangeComponent.FixValue = this.FixValue?.Copy();
    attrChangeComponent.TriggerType = this.TriggerType;
    return (IComponent) attrChangeComponent;
  }

  public override void Clear()
  {
    this.SourceAttr?.Clear();
    this.TargetAttr?.Clear();
    this.FixValue?.Clear();
  }

  public override bool OnEnter()
  {
    if (this.SourceAttr == null || this.TargetAttr == null)
      return false;
    if (this.wasEntry)
    {
      this.SourceAttr.AttrRevert(this.m_BuffTarget);
      this.TargetAttr.AttrRevert(this.m_BuffTarget);
    }
    this.wasEntry = true;
    this.SourceAttr.Init();
    switch (this.TriggerType)
    {
      case BuffAttrChangeComponent.TriggerEnum.Invoke:
        this.AttrChange();
        break;
      case BuffAttrChangeComponent.TriggerEnum.ContinueInvoke:
        this.AttrChange();
        Opsive.Shared.Events.EventHandler.RegisterEvent<int, float, float>((object) this.m_BuffTarget, "OnAttrValueChange", new Action<int, float, float>(this.OnAttrStateValueChange));
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    return true;
  }

  public override bool OnExit()
  {
    if (this.SourceAttr == null || this.TargetAttr == null)
      return false;
    this.SourceAttr.AttrRevert(this.m_BuffTarget);
    this.TargetAttr.AttrRevert(this.m_BuffTarget);
    if (this.TriggerType == BuffAttrChangeComponent.TriggerEnum.ContinueInvoke)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float, float>((object) this.m_BuffTarget, "OnAttrValueChange", new Action<int, float, float>(this.OnAttrStateValueChange));
    this.SourceAttr.UnInit();
    this.wasEntry = false;
    return true;
  }

  private void OnAttrStateValueChange(int attr, float finalValue, float changedValue)
  {
    if (!this.SourceAttr.HasAttr((AttributeType) attr))
      return;
    this.TargetAttr.AttrRevert(this.m_BuffTarget);
    this.AttrChange();
  }

  private void AttrChange()
  {
    BeUnit mBuffTarget = this.m_BuffTarget;
    float sum;
    if (!this.SourceAttr.AttrChange(this.OwnerExcelID, mBuffTarget, out sum))
      return;
    if (this.FixValue != null)
    {
      float num = this.FixValue.GetValue();
      switch (this.Operator)
      {
        case BuffAttrChangeComponent.SetValueEnum.Add:
          sum += num;
          break;
        case BuffAttrChangeComponent.SetValueEnum.Reduce:
          sum -= num;
          break;
        case BuffAttrChangeComponent.SetValueEnum.Multiply:
          sum *= num;
          if (mBuffTarget.Attr is CharacterAttr attr)
          {
            attr.GhostCardBonusValue *= num;
            attr.GhostCardBonusValue_R *= num;
            break;
          }
          break;
        case BuffAttrChangeComponent.SetValueEnum.Divide:
          sum = (double) num == 0.0 ? 0.0f : sum / num;
          break;
        case BuffAttrChangeComponent.SetValueEnum.Replace:
          sum = num;
          break;
      }
    }
    this.TargetAttr.AttrChange(this.m_BuffTarget, sum);
  }

  public class SourceAttribute : 
    IDynamicReference,
    IDynamicCopy<BuffAttrChangeComponent.SourceAttribute>,
    IReference
  {
    public AttributeType[] Attrbutes;
    public AttributeStateType Type;
    public BuffAttrChangeComponent.GetValueEnum GetValueType;
    public SharedPFloat TargetValue;
    public SharedPFloat R_ChangeValue;
    private Dictionary<AttributeType, float> _targetChangeValue;
    private Dictionary<AttributeType, float> _sourceChangeValue;
    private bool change;

    public void EditorInit()
    {
      this.TargetValue = SharedPFloat.Acquire();
      this.R_ChangeValue = SharedPFloat.Acquire();
    }

    public void SafeSetReferenceID(int id)
    {
      this.TargetValue?.SafeSetReferenceID(id);
      this.R_ChangeValue?.SafeSetReferenceID(id);
    }

    public BuffAttrChangeComponent.SourceAttribute Copy()
    {
      BuffAttrChangeComponent.SourceAttribute sourceAttribute = ReferencePool.Acquire<BuffAttrChangeComponent.SourceAttribute>();
      sourceAttribute.Attrbutes = this.Attrbutes.Copy();
      sourceAttribute.Type = this.Type;
      sourceAttribute.GetValueType = this.GetValueType;
      sourceAttribute.TargetValue = this.TargetValue?.Copy();
      sourceAttribute.R_ChangeValue = this.R_ChangeValue?.Copy();
      return sourceAttribute;
    }

    public void Clear()
    {
      SharedPFloat targetValue = this.TargetValue;
      if (targetValue != null)
        ((IReference) targetValue).Release();
      SharedPFloat rChangeValue = this.R_ChangeValue;
      if (rChangeValue == null)
        return;
      ((IReference) rChangeValue).Release();
    }

    public void Init()
    {
      this.change = false;
      if (this._sourceChangeValue == null)
        this._sourceChangeValue = IDictionaryPool<AttributeType, float>.Get();
      if (this._targetChangeValue != null)
        return;
      this._targetChangeValue = IDictionaryPool<AttributeType, float>.Get();
    }

    public void UnInit()
    {
      IDictionaryPool<AttributeType, float>.Release(this._sourceChangeValue);
      this._sourceChangeValue = (Dictionary<AttributeType, float>) null;
      IDictionaryPool<AttributeType, float>.Release(this._targetChangeValue);
      this._targetChangeValue = (Dictionary<AttributeType, float>) null;
    }

    public bool AttrChange(int excelID, BeUnit beUnit, out float sum)
    {
      sum = 0.0f;
      if (this.Attrbutes == null || this.Attrbutes.Length == 0)
      {
        LogManager.LogError($"@策划 {excelID}Buff转换属性组件：SourceAttr的属性为空");
        return false;
      }
      switch (this.GetValueType)
      {
        case BuffAttrChangeComponent.GetValueEnum.Block:
          foreach (AttributeType attrbute in this.Attrbutes)
          {
            this._targetChangeValue[attrbute] = beUnit.GetAttrValue(attrbute, this.Type, true);
            beUnit.BlockAttr(attrbute, this.Type, 0);
            if (!this.change)
            {
              beUnit.AddAttrValue(attrbute, 1f);
              beUnit.AddAttrValue(attrbute, -1f);
            }
            this._sourceChangeValue[attrbute] = 0.0f;
          }
          this.change = true;
          break;
        case BuffAttrChangeComponent.GetValueEnum.ToZero:
          foreach (AttributeType attrbute in this.Attrbutes)
          {
            this._targetChangeValue[attrbute] = beUnit.GetAttrValue(attrbute, this.Type, true);
            beUnit.SetAttrValue(attrbute, 0.0f);
            this._sourceChangeValue[attrbute] = this._targetChangeValue[attrbute];
          }
          break;
        case BuffAttrChangeComponent.GetValueEnum.SetValue:
          SharedPFloat targetValue = this.TargetValue;
          float num = targetValue != null ? targetValue.Value : 0.0f;
          foreach (AttributeType attrbute in this.Attrbutes)
          {
            this._targetChangeValue[attrbute] = beUnit.GetAttrValue(attrbute, this.Type, true) - num;
            beUnit.SetAttrValue(attrbute, num);
            this._sourceChangeValue[attrbute] = num;
          }
          break;
      }
      if (this._targetChangeValue != null)
      {
        sum = this._targetChangeValue.Values.Sum();
        this.ProcessCharacterAttributes(beUnit, sum);
      }
      this.R_ChangeValue?.SetValue(-sum);
      return true;
    }

    private void ProcessCharacterAttributes(BeUnit beUnit, float sum)
    {
      if (!(beUnit.Attr is CharacterAttr attr))
        return;
      attr.GhostCardBonusValue = this.CalculateElementValue(attr.systemElementFlags, attr.systemElementNumbers, attr.GhostCardBonusValue, sum);
      attr.GhostCardBonusValue_R = this.CalculateElementValue(attr.systemElementFlags_R, attr.systemElementNumbers_R, attr.GhostCardBonusValue_R, sum);
    }

    private float CalculateElementValue(
      ElementFlag[] flags,
      float[] numbers,
      float currentValue,
      float sum)
    {
      float elementValue = 0.0f;
      for (int index = 0; index < flags.Length; ++index)
      {
        if (flags[index] != ElementFlag.ELMT0)
          elementValue += numbers[index];
      }
      return elementValue;
    }

    public void AttrRevert(BeUnit beUnit)
    {
      if (beUnit == null)
        return;
      foreach (AttributeType attrbute in this.Attrbutes)
        beUnit.AddAttrValue(attrbute, -this._sourceChangeValue[attrbute]);
      if (this.GetValueType != BuffAttrChangeComponent.GetValueEnum.Block)
        return;
      foreach (AttributeType attrbute in this.Attrbutes)
      {
        beUnit.RemoveBlockAttr(attrbute, this.Type);
        beUnit.AddAttrValue(attrbute, 0.0f);
      }
    }

    public bool HasAttr(AttributeType attr)
    {
      return this.Attrbutes != null && ((IEnumerable<AttributeType>) this.Attrbutes).Contains<AttributeType>(attr);
    }
  }

  public class TargetAttribute : 
    IDynamicReference,
    IDynamicCopy<BuffAttrChangeComponent.TargetAttribute>,
    IReference
  {
    public AttributeType Attr;
    public BuffAttrChangeComponent.SetValueEnum SetValueType;
    private float _sum;

    public void SafeSetReferenceID(int id)
    {
    }

    public BuffAttrChangeComponent.TargetAttribute Copy()
    {
      BuffAttrChangeComponent.TargetAttribute targetAttribute = ReferencePool.Acquire<BuffAttrChangeComponent.TargetAttribute>();
      targetAttribute.Attr = this.Attr;
      targetAttribute.SetValueType = this.SetValueType;
      return targetAttribute;
    }

    public void Clear()
    {
    }

    public void AttrChange(BeUnit beUnit, float sum)
    {
      switch (this.SetValueType)
      {
        case BuffAttrChangeComponent.SetValueEnum.Add:
          this._sum = sum;
          beUnit.AddAttrValue(this.Attr, this._sum);
          break;
        case BuffAttrChangeComponent.SetValueEnum.Reduce:
          this._sum = -sum;
          beUnit.AddAttrValue(this.Attr, this._sum);
          break;
        case BuffAttrChangeComponent.SetValueEnum.Multiply:
          float attrValue1 = beUnit.GetAttrValue(this.Attr, AttributeStateType.Final, false);
          beUnit.MultAttrValue(this.Attr, sum);
          this._sum = beUnit.GetAttrValue(this.Attr, AttributeStateType.Final, false) - attrValue1;
          break;
        case BuffAttrChangeComponent.SetValueEnum.Divide:
          float attrValue2 = beUnit.GetAttrValue(this.Attr, AttributeStateType.Final, false);
          float num = (double) sum == 0.0 ? 0.0f : 1f / sum;
          beUnit.MultAttrValue(this.Attr, num);
          this._sum = beUnit.GetAttrValue(this.Attr, AttributeStateType.Final, false) - attrValue2;
          break;
        case BuffAttrChangeComponent.SetValueEnum.Replace:
          float attrValue3 = beUnit.GetAttrValue(this.Attr, AttributeStateType.Final, false);
          beUnit.SetAttrValue(this.Attr, sum);
          this._sum = beUnit.GetAttrValue(this.Attr, AttributeStateType.Final, false) - attrValue3;
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }

    public void AttrRevert(BeUnit beUnit) => beUnit.AddAttrValue(this.Attr, -this._sum);
  }

  public enum GetValueEnum : byte
  {
    Block,
    ToZero,
    SetValue,
  }

  public enum SetValueEnum : byte
  {
    Add,
    Reduce,
    Multiply,
    Divide,
    Replace,
  }

  public enum TriggerEnum : byte
  {
    Invoke,
    ContinueInvoke,
  }
}
