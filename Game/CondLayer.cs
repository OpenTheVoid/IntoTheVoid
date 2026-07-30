// Decompiled with JetBrains decompiler
// Type: CondLayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Game;
using RootMotion;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CondLayer : ConditionBase
{
  public MyLayerMask m_ImpactLayers = (MyLayerMask) LayerManager.Enemy;

  public override IConditionComponent Copy()
  {
    CondLayer condLayer = ReferencePool.Acquire<CondLayer>();
    condLayer.m_ImpactLayers = this.m_ImpactLayers;
    return (IConditionComponent) condLayer;
  }

  public override bool OnCondition()
  {
    EventParams.OnCollision onCollision;
    if (this.beUnit is EntityUnit beUnit && beUnit.TryGetEventArg<EventParams.OnCollision>(EntityTriggerType.OnCollision, out onCollision))
    {
      foreach (CollisionInfo collisionInfo in onCollision.CollisionCache)
      {
        if (collisionInfo != null && !((Object) collisionInfo.hitGameObject == (Object) null) && LayerMaskExtensions.Contains((LayerMask) (int) this.m_ImpactLayers, collisionInfo.hitGameObject.layer))
          return true;
      }
    }
    return false;
  }
}
