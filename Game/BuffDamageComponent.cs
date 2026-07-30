// Decompiled with JetBrains decompiler
// Type: BuffDamageComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class BuffDamageComponent : BuffComponentBase
{
  public SharedPFloat m_DelayTime;
  public SharedPFloat m_Damage;
  public ElementFlag m_ElementType = ElementFlag.ELMT0;
  public SharedPInt elementNum;
  public SharedPBool PenetrateShield;
  private CoroutineHandle _timer;

  public override void EditorInit()
  {
    this.m_DelayTime = SharedPFloat.Acquire();
    this.m_Damage = SharedPFloat.Acquire();
    this.PenetrateShield = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_DelayTime?.SafeSetReferenceID(uid);
    this.m_Damage?.SafeSetReferenceID(uid);
    this.elementNum?.SafeSetReferenceID(uid);
    this.PenetrateShield?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffDamageComponent buffDamageComponent = ReferencePool.Acquire<BuffDamageComponent>();
    buffDamageComponent.m_DelayTime = this.m_DelayTime?.Copy();
    buffDamageComponent.m_Damage = this.m_Damage?.Copy();
    buffDamageComponent.elementNum = this.elementNum?.Copy();
    buffDamageComponent.m_ElementType = this.m_ElementType;
    buffDamageComponent.PenetrateShield = this.PenetrateShield?.Copy();
    return (IComponent) buffDamageComponent;
  }

  public override void Clear()
  {
    SharedPFloat delayTime = this.m_DelayTime;
    if (delayTime != null)
      ((IReference) delayTime).Release();
    SharedPFloat damage = this.m_Damage;
    if (damage != null)
      ((IReference) damage).Release();
    SharedPInt elementNum = this.elementNum;
    if (elementNum != null)
      ((IReference) elementNum).Release();
    SharedPBool penetrateShield = this.PenetrateShield;
    if (penetrateShield == null)
      return;
    ((IReference) penetrateShield).Release();
  }

  public override bool OnEnter()
  {
    Timing.KillCoroutines(this._timer);
    SharedPFloat delayTime = this.m_DelayTime;
    float num = delayTime != null ? delayTime.Value : 0.0f;
    if ((double) num <= 1.4012984643248171E-45)
      this.OnComplete();
    else
      this._timer = Timing.CallDelayed(num / 1000f, new Action(this.OnComplete));
    return true;
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timer);
    return true;
  }

  private void OnComplete()
  {
    BeUnit beUnit = this.m_Buff.Target?.GetBeUnit();
    if (beUnit == null || (UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null || beUnit is CharacterUnit characterUnit && characterUnit != Singleton<CharacterManager>.GetInstance().Character)
      return;
    if (this.elementNum != null)
      this.m_ElementType = DamageCalculator.GetElementFlagByIndex(this.elementNum.GetValue());
    HurtBox hurtBox = beUnit.beObject.HurtBox;
    if ((UnityEngine.Object) hurtBox == (UnityEngine.Object) null || (UnityEngine.Object) hurtBox.hurtCollider == (UnityEngine.Object) null)
      return;
    hurtBox.hitPoint = hurtBox.hurtCollider.bounds.center;
    hurtBox.hitNormal = Vector3.zero;
    hurtBox.hurtDis = 0.0f;
    DamageProcessInfo damageProcessInfo = ReferencePool.Acquire<DamageProcessInfo>();
    damageProcessInfo.Use();
    damageProcessInfo.attackerSnapShot = BeUnitSnapShot.SnapShotAndUse(this.m_Buff.OriginalCreator);
    damageProcessInfo.receiverSnapShot = BeUnitSnapShot.SnapShotAndUse(beUnit);
    damageProcessInfo.directUnitID = this.m_Buff.ExcelID;
    damageProcessInfo.hurtBox = hurtBox;
    damageProcessInfo.sourceInfo = (IDamageSourceInfoBase) new BuffSource(this.m_Buff);
    damageProcessInfo.elementInfo = this.CreateElementInfo();
    damageProcessInfo.criticalInfo = new CriticalInfo();
    damageProcessInfo.AddHurtBox(hurtBox);
    damageProcessInfo.AddFlag(DamageFlag.DontTriggerOnHit);
    damageProcessInfo.AddFlag(DamageFlag.FixedDmg);
    SharedPBool penetrateShield = this.PenetrateShield;
    if ((penetrateShield != null ? (penetrateShield.GetValue() ? 1 : 0) : 0) != 0)
      damageProcessInfo.AddFlag(DamageFlag.PenetrateShield);
    Singleton<DamageInfoManager>.instance.Add(damageProcessInfo);
    damageProcessInfo.Recycle();
  }

  private ElementInfo CreateElementInfo()
  {
    SharedPFloat damage = this.m_Damage;
    float num = damage != null ? damage.Value : 0.0f;
    if (double.IsNaN((double) num))
    {
      num = 0.0f;
      LogManager.UnitLogError((BaseUnit) this.m_Buff, "@策划 [伤害Buff],伤害为NaN,请检查配置");
    }
    return new ElementInfo(new OneElement(this.m_ElementType, num));
  }
}
