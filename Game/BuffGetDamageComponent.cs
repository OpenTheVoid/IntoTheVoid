// Decompiled with JetBrains decompiler
// Type: BuffGetDamageComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
public class BuffGetDamageComponent : BuffComponentBase
{
  public SharedPFloat R_Target;
  public SharedPFloatArray2 R_ElementRate2;
  public SharedPFloatArray2 R_ElementExtraRate2;
  public SharedPGameObject R_gameobj;
  public SharedPVector3 R_ObjPos;
  public SharedPVector3 R_DmgPos;
  public SharedPElementFlagArray R_ElementType;
  public SharedPFloatArray2 R_comMult2;
  public SharedPFloatArray2 R_CalculateDmg;
  public SharedPBool R_IsDot;
  public SharedPBeUnit R_HitUnit;
  public SharedPBeUnit R_HitApplyUnit;
  public BuffTriggerEventType hitType = BuffTriggerEventType.OnHit;

  public override bool OnEnter()
  {
    BuffTriggerEventType hitType = this.hitType;
    bool flag;
    if ((uint) hitType <= 25U)
    {
      switch (hitType)
      {
        case BuffTriggerEventType.OnHitOther:
          flag = this.ProcessDamageEvent(this.hitType, true);
          goto label_17;
        case BuffTriggerEventType.OnHit:
          flag = this.ProcessDamageEvent(this.hitType, false);
          goto label_17;
        case BuffTriggerEventType.OnBreakAttachPoint:
          flag = this.ProcessAttachPointEvent(this.hitType);
          goto label_17;
        case BuffTriggerEventType.OnHitAfter:
          flag = this.ProcessDamageEvent(this.hitType, false);
          goto label_17;
      }
    }
    else if ((uint) hitType <= 47U)
    {
      switch (hitType)
      {
        case BuffTriggerEventType.OnHitOtherBefore:
          flag = this.ProcessDamageEvent(this.hitType, true);
          goto label_17;
        case BuffTriggerEventType.OnHitAttachPoint:
          flag = this.ProcessAttachPointEvent(this.hitType);
          goto label_17;
      }
    }
    else
    {
      switch (hitType)
      {
        case BuffTriggerEventType.CalculateGiveDamageBefore:
          flag = this.ProcessDamageEvent(this.hitType, true);
          goto label_17;
        case BuffTriggerEventType.CalculateBeGiveDamageBefore:
          flag = this.ProcessDamageEvent(this.hitType, true);
          goto label_17;
        case BuffTriggerEventType.CalculateGiveDamageAfter:
          flag = this.ProcessDamageEvent(this.hitType, true);
          goto label_17;
        case BuffTriggerEventType.CalculateBeGiveDamageAfter:
          flag = this.ProcessDamageEvent(this.hitType, true);
          goto label_17;
        case BuffTriggerEventType.OnBreakOtherAttachPoint:
          flag = this.ProcessAttachPointEvent(this.hitType);
          goto label_17;
      }
    }
    flag = this.HandleUnsupportedEvent(this.hitType);
label_17:
    return flag;
  }

  private bool ProcessDamageEvent(BuffTriggerEventType eventType, bool useTotalDamage)
  {
    EventParams.DamageInfoCache damageInfoCache;
    if (!this.m_Buff.TryGetEventArg<EventParams.DamageInfoCache>(eventType, out damageInfoCache))
      return true;
    DamageProcessInfo damageProcessInfo = damageInfoCache.DamageProcessInfo;
    if (damageProcessInfo == null)
    {
      LogManager.BCLogError((BuffComponentBase) this, $"{eventType} 数据有问题！！");
      return true;
    }
    this.SetCommonDamageValues(damageProcessInfo, useTotalDamage);
    this.ProcessElementInfo(damageProcessInfo.elementInfo, useTotalDamage);
    return true;
  }

  private bool ProcessAttachPointEvent(BuffTriggerEventType eventType)
  {
    EventParams.AttachPointUnitCache attachPointUnitCache;
    if (!this.m_Buff.TryGetEventArg<EventParams.AttachPointUnitCache>(eventType, out attachPointUnitCache))
      return true;
    BeAttachPointUnit attachPointUnit = attachPointUnitCache.AttachPointUnit;
    if (attachPointUnit?.LastDamageInfo == null)
    {
      LogManager.BCLogError((BuffComponentBase) this, $"{eventType} 数据有问题！！");
      return true;
    }
    DamageProcessInfo lastDamageInfo = attachPointUnit.LastDamageInfo;
    this.SetCommonDamageValues(lastDamageInfo, false);
    this.ProcessElementInfo(lastDamageInfo.elementInfo, false);
    return true;
  }

  private void SetCommonDamageValues(DamageProcessInfo damageInfo, bool useTotalDamage)
  {
    this.R_gameobj?.SetValue(damageInfo.hurtBox.gameObject);
    this.R_ObjPos?.SetValue(damageInfo.hurtBox.gameObject.transform.position);
    if (damageInfo.sourceInfo != null)
      this.R_DmgPos?.SetValue(damageInfo.sourceInfo.damageSourcePoint);
    this.R_IsDot?.SetValue(damageInfo.IsDot);
    this.R_HitUnit?.SetValue(damageInfo.Receiver);
    this.R_HitApplyUnit?.SetValue(damageInfo.Attacker);
    if (useTotalDamage)
      return;
    this.R_Target?.SetValue(damageInfo.damage);
  }

  private void ProcessElementInfo(ElementInfo elementInfo, bool useTotalDamage)
  {
    IReadOnlyList<OneElement> elements = elementInfo.Elements;
    int count = ((IReadOnlyCollection<OneElement>) elements).Count;
    ElementFlag[] elementFlagArray = new ElementFlag[count];
    float[] numArray1 = new float[count];
    float[] numArray2 = new float[count];
    float[] numArray3 = new float[count];
    float[] numArray4 = new float[count];
    float num = 0.0f;
    for (int index1 = 0; index1 < count; ++index1)
    {
      OneElement oneElement = elements[index1];
      elementFlagArray[index1] = oneElement.ElementFlag;
      numArray1[index1] = oneElement.Damage.OriginDamage;
      numArray2[index1] = oneElement.Damage.CalculatedDamage;
      float[] numArray5 = numArray3;
      int index2 = index1;
      ElementRateInfo rate = oneElement.Rate;
      double baseRate = (double) rate.BaseRate;
      numArray5[index2] = (float) baseRate;
      float[] numArray6 = numArray4;
      int index3 = index1;
      rate = oneElement.Rate;
      double extraRate = (double) rate.ExtraRate;
      numArray6[index3] = (float) extraRate;
      if (useTotalDamage)
        num += oneElement.Damage.CalculatedDamage;
    }
    if (useTotalDamage)
      this.R_Target?.SetValue(num);
    this.R_ElementType?.SetValue(elementFlagArray);
    this.R_comMult2?.SetValue(numArray1);
    this.R_CalculateDmg?.SetValue(numArray2);
    this.R_ElementRate2?.SetValue(numArray3);
    this.R_ElementExtraRate2?.SetValue(numArray4);
  }

  private bool HandleUnsupportedEvent(BuffTriggerEventType eventType)
  {
    LogManager.BCLogError((BuffComponentBase) this, $"暂不支持该事件类型{eventType}");
    return true;
  }

  public override bool OnExit() => true;

  public override void EditorInit()
  {
    this.R_Target = SharedPFloat.Acquire();
    this.R_gameobj = SharedPGameObject.Acquire();
    this.R_ElementType = SharedPElementFlagArray.Acquire();
    this.R_ObjPos = SharedPVector3.Acquire();
    this.R_DmgPos = SharedPVector3.Acquire();
    this.R_IsDot = SharedPBool.Acquire();
    this.R_HitUnit = SharedPBeUnit.Acquire();
    this.R_HitApplyUnit = SharedPBeUnit.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.R_Target?.SafeSetReferenceID(uid);
    this.R_ElementRate2?.SafeSetReferenceID(uid);
    this.R_ElementExtraRate2?.SafeSetReferenceID(uid);
    this.R_gameobj?.SafeSetReferenceID(uid);
    this.R_ElementType?.SafeSetReferenceID(uid);
    this.R_comMult2?.SafeSetReferenceID(uid);
    this.R_CalculateDmg?.SafeSetReferenceID(uid);
    this.R_ObjPos?.SafeSetReferenceID(uid);
    this.R_IsDot?.SafeSetReferenceID(uid);
    this.R_HitUnit?.SafeSetReferenceID(uid);
    this.R_HitApplyUnit?.SafeSetReferenceID(uid);
    this.R_DmgPos?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffGetDamageComponent getDamageComponent = ReferencePool.Acquire<BuffGetDamageComponent>();
    getDamageComponent.R_Target = this.R_Target?.Copy();
    getDamageComponent.R_ElementRate2 = this.R_ElementRate2?.Copy();
    getDamageComponent.R_ElementExtraRate2 = this.R_ElementExtraRate2?.Copy();
    getDamageComponent.R_gameobj = this.R_gameobj?.Copy();
    getDamageComponent.hitType = this.hitType;
    getDamageComponent.R_ElementType = this.R_ElementType?.Copy();
    getDamageComponent.R_comMult2 = this.R_comMult2?.Copy();
    getDamageComponent.R_CalculateDmg = this.R_CalculateDmg?.Copy();
    getDamageComponent.R_ObjPos = this.R_ObjPos?.Copy();
    getDamageComponent.R_IsDot = this.R_IsDot?.Copy();
    getDamageComponent.R_HitUnit = this.R_HitUnit?.Copy();
    getDamageComponent.R_DmgPos = this.R_DmgPos?.Copy();
    getDamageComponent.R_HitApplyUnit = this.R_HitApplyUnit?.Copy();
    return (IComponent) getDamageComponent;
  }

  public override void Clear()
  {
    SharedPFloat rTarget = this.R_Target;
    if (rTarget != null)
      ((IReference) rTarget).Release();
    SharedPFloatArray2 rElementRate2 = this.R_ElementRate2;
    if (rElementRate2 != null)
      ((IReference) rElementRate2).Release();
    SharedPFloatArray2 elementExtraRate2 = this.R_ElementExtraRate2;
    if (elementExtraRate2 != null)
      ((IReference) elementExtraRate2).Release();
    SharedPGameObject rGameobj = this.R_gameobj;
    if (rGameobj != null)
      ((IReference) rGameobj).Release();
    SharedPElementFlagArray rElementType = this.R_ElementType;
    if (rElementType != null)
      ((IReference) rElementType).Release();
    SharedPFloatArray2 rComMult2 = this.R_comMult2;
    if (rComMult2 != null)
      ((IReference) rComMult2).Release();
    SharedPFloatArray2 rCalculateDmg = this.R_CalculateDmg;
    if (rCalculateDmg != null)
      ((IReference) rCalculateDmg).Release();
    SharedPVector3 rObjPos = this.R_ObjPos;
    if (rObjPos != null)
      ((IReference) rObjPos).Release();
    SharedPVector3 rDmgPos = this.R_DmgPos;
    if (rDmgPos != null)
      ((IReference) rDmgPos).Release();
    SharedPBool rIsDot = this.R_IsDot;
    if (rIsDot != null)
      ((IReference) rIsDot).Release();
    SharedPBeUnit rHitUnit = this.R_HitUnit;
    if (rHitUnit != null)
      ((IReference) rHitUnit).Release();
    SharedPBeUnit rHitApplyUnit = this.R_HitApplyUnit;
    if (rHitApplyUnit == null)
      return;
    ((IReference) rHitApplyUnit).Release();
  }
}
