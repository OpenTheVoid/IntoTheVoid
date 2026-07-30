// Decompiled with JetBrains decompiler
// Type: EntityGetDamageComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
public class EntityGetDamageComponent : EntityComponentBase
{
  public SharedPFloat R_OrinSum;
  public SharedPFloat R_CalSum;
  public SharedPFloat R_RealSum;
  public SharedPFloatArray2 R_comMult2;
  public SharedPFloatArray2 R_CalculateDmg;
  public SharedPFloatArray2 R_ElementRate2;
  public SharedPFloatArray2 R_ElementExtraRate2;
  public SharedPGameObject R_gameobj;
  public SharedPVector3 R_ObjPos;
  public SharedPVector3 R_DmgPos;
  public SharedPElementFlagArray R_ElementType;
  public SharedPBeUnit R_HitUnit;
  public SharedPBeUnit R_HitApplyUnit;
  public EntityTriggerType hitType = EntityTriggerType.OnHitOtherAfter;

  public override void EditorInit()
  {
    this.R_OrinSum = SharedPFloat.Acquire();
    this.R_CalSum = SharedPFloat.Acquire();
    this.R_RealSum = SharedPFloat.Acquire();
    this.R_gameobj = SharedPGameObject.Acquire();
    this.R_ElementType = SharedPElementFlagArray.Acquire();
    this.R_ObjPos = SharedPVector3.Acquire();
    this.R_DmgPos = SharedPVector3.Acquire();
    this.R_HitUnit = SharedPBeUnit.Acquire();
    this.R_HitApplyUnit = SharedPBeUnit.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.R_OrinSum?.SafeSetReferenceID(uid);
    this.R_CalSum?.SafeSetReferenceID(uid);
    this.R_RealSum?.SafeSetReferenceID(uid);
    this.R_ElementRate2?.SafeSetReferenceID(uid);
    this.R_ElementExtraRate2?.SafeSetReferenceID(uid);
    this.R_gameobj?.SafeSetReferenceID(uid);
    this.R_ElementType?.SafeSetReferenceID(uid);
    this.R_comMult2?.SafeSetReferenceID(uid);
    this.R_CalculateDmg?.SafeSetReferenceID(uid);
    this.R_ObjPos?.SafeSetReferenceID(uid);
    this.R_HitUnit?.SafeSetReferenceID(uid);
    this.R_HitApplyUnit?.SafeSetReferenceID(uid);
    this.R_DmgPos?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityGetDamageComponent getDamageComponent = ReferencePool.Acquire<EntityGetDamageComponent>();
    getDamageComponent.R_OrinSum = this.R_OrinSum?.Copy();
    getDamageComponent.R_CalSum = this.R_CalSum?.Copy();
    getDamageComponent.R_RealSum = this.R_RealSum?.Copy();
    getDamageComponent.R_ElementRate2 = this.R_ElementRate2?.Copy();
    getDamageComponent.R_ElementExtraRate2 = this.R_ElementExtraRate2?.Copy();
    getDamageComponent.R_gameobj = this.R_gameobj?.Copy();
    getDamageComponent.hitType = this.hitType;
    getDamageComponent.R_ElementType = this.R_ElementType?.Copy();
    getDamageComponent.R_comMult2 = this.R_comMult2?.Copy();
    getDamageComponent.R_CalculateDmg = this.R_CalculateDmg?.Copy();
    getDamageComponent.R_ObjPos = this.R_ObjPos?.Copy();
    getDamageComponent.R_HitUnit = this.R_HitUnit?.Copy();
    getDamageComponent.R_DmgPos = this.R_DmgPos?.Copy();
    getDamageComponent.R_HitApplyUnit = this.R_HitApplyUnit?.Copy();
    return (IComponent) getDamageComponent;
  }

  public override void Clear()
  {
    SharedPFloat rOrinSum = this.R_OrinSum;
    if (rOrinSum != null)
      ((IReference) rOrinSum).Release();
    SharedPFloat rCalSum = this.R_CalSum;
    if (rCalSum != null)
      ((IReference) rCalSum).Release();
    SharedPFloat rRealSum = this.R_RealSum;
    if (rRealSum != null)
      ((IReference) rRealSum).Release();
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
    SharedPBeUnit rHitUnit = this.R_HitUnit;
    if (rHitUnit != null)
      ((IReference) rHitUnit).Release();
    SharedPBeUnit rHitApplyUnit = this.R_HitApplyUnit;
    if (rHitApplyUnit == null)
      return;
    ((IReference) rHitApplyUnit).Release();
  }

  public override bool OnEnter()
  {
    bool flag;
    switch (this.hitType)
    {
      case EntityTriggerType.OnHitOtherAfter:
        flag = this.ProcessDamageEvent(this.hitType);
        break;
      case EntityTriggerType.CalculateGiveDamageAfter:
        flag = this.ProcessDamageEvent(this.hitType);
        break;
      default:
        flag = this.HandleUnsupportedEvent(this.hitType);
        break;
    }
    return flag;
  }

  private bool ProcessDamageEvent(EntityTriggerType eventType)
  {
    EventParams.DamageInfoCache damageInfoCache;
    if (!this.m_Entity.TryGetEventArg<EventParams.DamageInfoCache>(eventType, out damageInfoCache))
      return false;
    DamageProcessInfo damageProcessInfo = damageInfoCache.DamageProcessInfo;
    if (damageProcessInfo == null)
    {
      LogManager.ECLogError((EntityComponentBase) this, $"{eventType} 数据有问题！！");
      return false;
    }
    this.SetCommonDamageValues(damageProcessInfo);
    this.ProcessElementInfo(damageProcessInfo.elementInfo);
    return true;
  }

  private void SetCommonDamageValues(DamageProcessInfo damageInfo)
  {
    this.R_gameobj?.SetValue(damageInfo.hurtBox.gameObject);
    this.R_ObjPos?.SetValue(damageInfo.hurtBox.gameObject.transform.position);
    if (damageInfo.sourceInfo != null)
      this.R_DmgPos?.SetValue(damageInfo.sourceInfo.damageSourcePoint);
    this.R_RealSum?.SetValue(damageInfo.damage);
    this.R_HitUnit?.SetValue(damageInfo.Receiver);
    this.R_HitApplyUnit?.SetValue(damageInfo.Attacker);
  }

  private void ProcessElementInfo(ElementInfo elementInfo)
  {
    IReadOnlyList<OneElement> elements = elementInfo.Elements;
    int count = ((IReadOnlyCollection<OneElement>) elements).Count;
    ElementFlag[] elementFlagArray = new ElementFlag[count];
    float[] numArray1 = new float[count];
    float[] numArray2 = new float[count];
    float[] numArray3 = new float[count];
    float[] numArray4 = new float[count];
    float num1 = 0.0f;
    float num2 = 0.0f;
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
      num1 += oneElement.Damage.OriginDamage;
      num2 += oneElement.Damage.CalculatedDamage;
    }
    this.R_OrinSum?.SetValue(num1);
    this.R_CalSum?.SetValue(num2);
    this.R_ElementType?.SetValue(elementFlagArray);
    this.R_comMult2?.SetValue(numArray1);
    this.R_CalculateDmg?.SetValue(numArray2);
    this.R_ElementRate2?.SetValue(numArray3);
    this.R_ElementExtraRate2?.SetValue(numArray4);
  }

  private bool HandleUnsupportedEvent(EntityTriggerType eventType)
  {
    LogManager.ECLogError((EntityComponentBase) this, $"暂不支持该事件类型{eventType}");
    return true;
  }

  public override bool OnExit() => true;
}
