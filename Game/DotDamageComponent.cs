// Decompiled with JetBrains decompiler
// Type: DotDamageComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class DotDamageComponent : BuffComponentBase
{
  public ElementFlag ElementType;
  public SharedPFloat m_duration;
  public SharedPFloat m_intervalTime;
  public SharedPInt m_CostHitPrice;
  public SharedPBool m_DontTriggerOnHit;
  public SharedPBool PenetrateShield;
  public CollisionCastData CollisionCast;
  public SharedPBool SpecialIndependence;

  public override void EditorInit()
  {
    this.m_CostHitPrice = SharedPInt.Acquire();
    this.m_DontTriggerOnHit = SharedPBool.Acquire(true);
    this.PenetrateShield = SharedPBool.Acquire();
    this.SpecialIndependence = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_CostHitPrice?.SafeSetReferenceID(uid);
    this.m_DontTriggerOnHit?.SafeSetReferenceID(uid);
    this.PenetrateShield?.SafeSetReferenceID(uid);
    this.m_duration?.SafeSetReferenceID(uid);
    this.m_intervalTime?.SafeSetReferenceID(uid);
    this.SpecialIndependence?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    DotDamageComponent dotDamageComponent = ReferencePool.Acquire<DotDamageComponent>();
    dotDamageComponent.ElementType = this.ElementType;
    dotDamageComponent.m_CostHitPrice = this.m_CostHitPrice?.Copy();
    dotDamageComponent.m_DontTriggerOnHit = this.m_DontTriggerOnHit?.Copy();
    dotDamageComponent.PenetrateShield = this.PenetrateShield?.Copy();
    dotDamageComponent.CollisionCast = this.CollisionCast?.Copy();
    dotDamageComponent.m_duration = this.m_duration?.Copy();
    dotDamageComponent.m_intervalTime = this.m_intervalTime?.Copy();
    dotDamageComponent.SpecialIndependence = this.SpecialIndependence?.Copy();
    return (IComponent) dotDamageComponent;
  }

  public override void Clear()
  {
    SharedPInt costHitPrice = this.m_CostHitPrice;
    if (costHitPrice != null)
      ((IReference) costHitPrice).Release();
    SharedPBool dontTriggerOnHit = this.m_DontTriggerOnHit;
    if (dontTriggerOnHit != null)
      ((IReference) dontTriggerOnHit).Release();
    SharedPBool penetrateShield = this.PenetrateShield;
    if (penetrateShield != null)
      ((IReference) penetrateShield).Release();
    SharedPFloat duration = this.m_duration;
    if (duration != null)
      ((IReference) duration).Release();
    SharedPFloat intervalTime = this.m_intervalTime;
    if (intervalTime != null)
      ((IReference) intervalTime).Release();
    SharedPBool specialIndependence = this.SpecialIndependence;
    if (specialIndependence == null)
      return;
    ((IReference) specialIndependence).Release();
  }

  public override bool OnEnter()
  {
    SharedPBool specialIndependence = this.SpecialIndependence;
    if ((specialIndependence != null ? (specialIndependence.GetValue() ? 1 : 0) : 0) != 0)
    {
      BeUnitSnapShot beUnitSnapShot1 = BeUnitSnapShot.SnapShotAndUse((ISnapShootUnit) this.m_Buff);
      BeUnitSnapShot beUnitSnapShot2 = BeUnitSnapShot.SnapShotAndUse(this.m_BuffTarget);
      DotInfo dotInfo = ReferencePool.Acquire<DotInfo>();
      dotInfo.AttackerSnapShot = beUnitSnapShot1;
      dotInfo.ReceiverSnapShot = beUnitSnapShot2;
      dotInfo.DirectUnitID = this.m_Buff.ExcelID;
      dotInfo.Stack = 1;
      this.InitDot(dotInfo);
      Singleton<DotManager>.instance.Add(dotInfo);
    }
    else
    {
      DotInfo dotInfo1;
      if (Singleton<DotManager>.instance.TryGetPre(this.m_Buff.ExcelID, this.m_BuffTarget, out dotInfo1))
      {
        this.InitDot(dotInfo1);
        Singleton<DotManager>.instance.Add(dotInfo1);
      }
      else if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      {
        SharedPFloat duration = this.m_duration;
        float num1 = duration != null ? duration.GetValue() : (float) this.m_Buff.BuffSht.Duration;
        SharedPFloat intervalTime = this.m_intervalTime;
        float num2 = intervalTime != null ? intervalTime.GetValue() : (float) this.m_Buff.BuffSht.IntervalTime;
        DotInfo dotInfo2 = ReferencePool.Acquire<DotInfo>();
        dotInfo2.AttackerSnapShot = BeUnitSnapShot.SnapShotAndUse(this.m_Buff.OriginalCreator);
        dotInfo2.ReceiverSnapShot = BeUnitSnapShot.SnapShotAndUse(this.m_BuffTarget);
        dotInfo2.DirectUnitID = this.m_Buff.ExcelID;
        dotInfo2.SourceBuff = this.m_Buff;
        dotInfo2.Duration = num1;
        dotInfo2.IntervalTime = num2;
        dotInfo2.ElementType = this.ElementType;
        dotInfo2.Stack = 1;
        Singleton<DotManager>.instance.Add(dotInfo2);
      }
    }
    return true;
  }

  public override bool OnExit() => true;

  private void InitDot(DotInfo dotInfo)
  {
    SharedPFloat duration = this.m_duration;
    float num1 = duration != null ? duration.GetValue() : (float) this.m_Buff.BuffSht.Duration;
    SharedPFloat intervalTime = this.m_intervalTime;
    float num2 = intervalTime != null ? intervalTime.GetValue() : (float) this.m_Buff.BuffSht.IntervalTime;
    SharedPInt costHitPrice = this.m_CostHitPrice;
    int num3 = costHitPrice != null ? costHitPrice.GetValue() : 0;
    DamageFlag damageFlag = DamageFlag.Null;
    SharedPBool dontTriggerOnHit = this.m_DontTriggerOnHit;
    if ((dontTriggerOnHit != null ? (dontTriggerOnHit.Value ? 1 : 0) : 0) != 0)
      damageFlag |= DamageFlag.DontTriggerOnHit;
    SharedPBool penetrateShield = this.PenetrateShield;
    if ((penetrateShield != null ? (penetrateShield.GetValue() ? 1 : 0) : 0) != 0)
      damageFlag |= DamageFlag.PenetrateShield;
    dotInfo.DirectUnitID = this.m_Buff.ExcelID;
    dotInfo.SourceBuff = this.m_Buff;
    dotInfo.ElementType = this.ElementType;
    dotInfo.Duration = num1;
    dotInfo.IntervalTime = num2;
    dotInfo.CostHitPrice = (float) num3;
    dotInfo.DamageFlag = damageFlag;
    dotInfo.CollisionCast = this.CollisionCast;
    if (!(dotInfo.CollisionCast is SphereCast collisionCast) || !(collisionCast.radius is Element7FormulaRadius radius))
      return;
    radius.SnapShot = dotInfo.AttackerSnapShot;
    radius.buffUnit = this.m_Buff;
  }
}
