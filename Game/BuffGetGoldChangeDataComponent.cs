// Decompiled with JetBrains decompiler
// Type: BuffGetGoldChangeDataComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;

#nullable disable
public class BuffGetGoldChangeDataComponent : BuffComponentBase
{
  public BuffGetGoldChangeDataComponent.BuffTriggerType TriggerType;
  public SharedPFloat R_changeValue;
  public SharedPFloat R_finalValue;

  public override void OnAwake(int uid)
  {
    this.R_changeValue?.SafeSetReferenceID(uid);
    this.R_finalValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffGetGoldChangeDataComponent changeDataComponent = ReferencePool.Acquire<BuffGetGoldChangeDataComponent>();
    changeDataComponent.TriggerType = this.TriggerType;
    changeDataComponent.R_changeValue = this.R_changeValue?.Copy();
    changeDataComponent.R_finalValue = this.R_finalValue?.Copy();
    return (IComponent) changeDataComponent;
  }

  public override void Clear()
  {
    SharedPFloat rChangeValue = this.R_changeValue;
    if (rChangeValue != null)
      ((IReference) rChangeValue).Release();
    SharedPFloat rFinalValue = this.R_finalValue;
    if (rFinalValue == null)
      return;
    ((IReference) rFinalValue).Release();
  }

  public override bool OnEnter()
  {
    this.R_changeValue?.SetValue(0.0f);
    this.R_finalValue?.SetValue(0.0f);
    EventParams.OnAttrValueChange onAttrValueChange;
    if (!this.m_Buff.TryGetEventArg<EventParams.OnAttrValueChange>(BuffTriggerEventType.OnAttrValueChange, out onAttrValueChange))
    {
      LogManager.BCLogError((BuffComponentBase) this, $"@策划 获取{(Enum) BuffTriggerEventType.OnAttrValueChange}参数失败，请检查配置");
      return false;
    }
    float changeValue = onAttrValueChange.ChangeValue;
    float finalValue = onAttrValueChange.FinalValue;
    if ((double) changeValue == 0.0 || this.TriggerType == BuffGetGoldChangeDataComponent.BuffTriggerType.OnAddGold && (double) changeValue < 0.0 || this.TriggerType == BuffGetGoldChangeDataComponent.BuffTriggerType.OnCostGold && (double) changeValue > 0.0)
      return false;
    this.R_changeValue?.SetValue(changeValue);
    this.R_finalValue?.SetValue(finalValue);
    return true;
  }

  public override bool OnExit()
  {
    this.R_changeValue?.SetValue(0.0f);
    this.R_finalValue?.SetValue(0.0f);
    return true;
  }

  public enum BuffTriggerType : byte
  {
    OnAddGold,
    OnCostGold,
  }
}
