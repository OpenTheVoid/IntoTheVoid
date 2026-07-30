// Decompiled with JetBrains decompiler
// Type: EntityPointComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class EntityPointComponent : EntityComponentBase
{
  public SharedPBeUnit target;
  public SharedPVector3 objPositionOffset;
  private int index;
  private IAxisOfRotUnitPoint unitPoint;

  public override void OnAwake(int uid)
  {
    this.target?.SafeSetReferenceID(uid);
    this.objPositionOffset?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityPointComponent entityPointComponent = ReferencePool.Acquire<EntityPointComponent>();
    entityPointComponent.objPositionOffset = this.objPositionOffset?.Copy();
    entityPointComponent.target = this.target?.Copy();
    return (IComponent) entityPointComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.target;
    if (target != null)
      ((IReference) target).Release();
    SharedPVector3 objPositionOffset = this.objPositionOffset;
    if (objPositionOffset == null)
      return;
    ((IReference) objPositionOffset).Release();
  }

  public override bool OnEnter()
  {
    this.index = 0;
    this.unitPoint = (IAxisOfRotUnitPoint) null;
    if (this.target.Value == null)
      return false;
    if (!(this.target.Value.beObject is IAxisOfRotUnitPoint beObject))
    {
      LogManager.LogError($"@策划 目前只有角色和怪物才支持EntityPoint type={this.target.Value.GetType()}");
      return false;
    }
    this.unitPoint = beObject;
    GameObject gameObject;
    Vector3 axisOfRotPointPos = beObject.GetAxisOfRotPointPos(TPSData.PointType.entityPoint, out this.index, out gameObject);
    if ((bool) (Object) gameObject && this.index > 0)
    {
      if (this.objPositionOffset != null)
        axisOfRotPointPos += this.objPositionOffset.Value;
      this.m_EntityObj.transform.position = axisOfRotPointPos;
      this.m_EntityObj.transform.SetParent(gameObject.transform);
      beObject.RegisterAxisOfRotPointObj(TPSData.PointType.entityPoint, this.index, this.m_EntityObj.gameObject);
    }
    return true;
  }

  public override bool OnExit()
  {
    if (!(bool) (Object) this.m_EntityObj)
      return false;
    if (this.index > 0 && this.unitPoint != null)
      this.unitPoint.RemoveAxisOfRotPointObj(TPSData.PointType.entityPoint, this.index, this.m_EntityObj.gameObject);
    this.index = 0;
    return true;
  }
}
