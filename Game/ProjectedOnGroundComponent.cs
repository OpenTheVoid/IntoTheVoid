// Decompiled with JetBrains decompiler
// Type: ProjectedOnGroundComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class ProjectedOnGroundComponent : EntityComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<ProjectedOnGroundComponent>();
  }

  public override bool OnEnter()
  {
    Vector3 position = this.m_Entity.beObject.transform.position;
    if (!Utility.ProjectionOnGround(ref position))
      return false;
    this.m_Entity.SetPosition(position);
    return true;
  }
}
