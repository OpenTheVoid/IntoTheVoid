// Decompiled with JetBrains decompiler
// Type: EnemyAdsorbedComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Movement;
using TPSData;
using UnityEngine;

#nullable disable
public class EnemyAdsorbedComponent : EntityComponentBase
{
  public SharedPBeUnitList R_DamageTarget;
  public SharedPInt LifeTime;
  public MyLayerMask StopLayers;
  public MyLayerMask StuckButNotStopLayers;
  public SharedPBool m_NotStickOnGround;
  public IEnemyAdsorbed cal;

  public override void OnAwake(int uid)
  {
    this.R_DamageTarget?.SafeSetReferenceID(uid);
    this.LifeTime?.SafeSetReferenceID(uid);
    this.m_NotStickOnGround?.SafeSetReferenceID(uid);
    this.cal?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EnemyAdsorbedComponent adsorbedComponent = ReferencePool.Acquire<EnemyAdsorbedComponent>();
    adsorbedComponent.R_DamageTarget = this.R_DamageTarget?.Copy();
    adsorbedComponent.LifeTime = this.LifeTime?.Copy();
    adsorbedComponent.StopLayers = this.StopLayers;
    adsorbedComponent.StuckButNotStopLayers = this.StuckButNotStopLayers;
    adsorbedComponent.m_NotStickOnGround = this.m_NotStickOnGround?.Copy();
    adsorbedComponent.cal = this.cal?.Copy();
    return (IComponent) adsorbedComponent;
  }

  public override void Clear()
  {
    SharedPBeUnitList rDamageTarget = this.R_DamageTarget;
    if (rDamageTarget != null)
      ((IReference) rDamageTarget).Release();
    SharedPInt lifeTime = this.LifeTime;
    if (lifeTime != null)
      ((IReference) lifeTime).Release();
    SharedPBool notStickOnGround = this.m_NotStickOnGround;
    if (notStickOnGround != null)
      ((IReference) notStickOnGround).Release();
    this.cal?.Release();
  }

  public override bool OnEnter()
  {
    if (this.R_DamageTarget == null)
    {
      LogManager.LogError($"{this.m_Entity.ExcelID} 【怪物吸附】 R_DamageTarget == null");
      return false;
    }
    List<BeUnit> beUnitList = this.R_DamageTarget.Value;
    if (beUnitList == null)
      return false;
    foreach (BeUnit self in beUnitList)
    {
      if (self is EnemyUnit && !self.HasState(StateFlag.DontBeAdsorption) && !((Object) self.beObject == (Object) null) && !((Object) self.beObject.HurtBox == (Object) null) && self.Camp == CampType.Enemy)
      {
        Vector3 position = self.beObject.transform.position;
        Vector3 endPos = this.cal.GetEndPos(position);
        SharedPInt lifeTime = this.LifeTime;
        int num = lifeTime != null ? lifeTime.Value : (int) ((double) Time.deltaTime * 1000.0);
        SharedPBool notStickOnGround = this.m_NotStickOnGround;
        bool flag = (notStickOnGround != null ? (notStickOnGround.Value ? 1 : 0) : 0) == 0;
        Debug.DrawLine(position, endPos, Color.red, 5f, false);
        MoveData moveData = new MoveData()
        {
          direction = endPos - position,
          lifeTime = num,
          stop = (LayerMask) (int) this.StopLayers,
          stuck = (LayerMask) (int) this.StuckButNotStopLayers,
          stickOnGround = flag,
          Priority = 1,
          MoveType = TPS.RunTime.Movement.MoveType.Adsorbed
        };
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeAIUnit, MoveData>("GameEventEnemyMove", (BeAIUnit) self, moveData);
      }
    }
    return true;
  }

  public override bool OnExit() => true;
}
