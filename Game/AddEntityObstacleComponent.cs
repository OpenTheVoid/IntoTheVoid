// Decompiled with JetBrains decompiler
// Type: AddEntityObstacleComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Pathfinding.RVO;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class AddEntityObstacleComponent : EntityComponentBase
{
  public SharedPBool isAddObstacle;
  public SharedPFloat height;
  public SharedPVector2 size;
  public SharedPVector2 center;

  public override void OnAwake(int uid)
  {
    this.isAddObstacle?.SafeSetReferenceID(uid);
    this.height?.SafeSetReferenceID(uid);
    this.size?.SafeSetReferenceID(uid);
    this.center?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    AddEntityObstacleComponent obstacleComponent = ReferencePool.Acquire<AddEntityObstacleComponent>();
    obstacleComponent.isAddObstacle = this.isAddObstacle?.Copy();
    obstacleComponent.height = this.height?.Copy();
    obstacleComponent.size = this.size?.Copy();
    obstacleComponent.center = this.center?.Copy();
    return (IComponent) obstacleComponent;
  }

  public override void Clear()
  {
    SharedPBool isAddObstacle = this.isAddObstacle;
    if (isAddObstacle != null)
      ((IReference) isAddObstacle).Release();
    SharedPFloat height = this.height;
    if (height != null)
      ((IReference) height).Release();
    SharedPVector2 size = this.size;
    if (size != null)
      ((IReference) size).Release();
    SharedPVector2 center = this.center;
    if (center == null)
      return;
    ((IReference) center).Release();
  }

  public override bool OnEnter()
  {
    if (this.Invalid || (Object) this.m_EntityGO == (Object) null)
      return false;
    if (this.isAddObstacle == null)
    {
      LogManager.LogError("@策划 在组件[AddEntityObstacleComponent]中 isAddObstacle 没有配置 无法启用该功能");
      return false;
    }
    bool flag = this.isAddObstacle.Value;
    RVOSquareObstacle rvoSquareObstacle1 = this.m_EntityObj.GetComponent<RVOSquareObstacle>();
    if ((Object) rvoSquareObstacle1 == (Object) null && !flag)
      return true;
    if (!(bool) (Object) rvoSquareObstacle1)
      rvoSquareObstacle1 = this.m_EntityObj.gameObject.SafeAddComponent<RVOSquareObstacle>();
    RVOSquareObstacle rvoSquareObstacle2 = rvoSquareObstacle1;
    SharedPVector2 size = this.size;
    Vector2 vector2_1 = size != null ? size.Value : Vector2.one;
    rvoSquareObstacle2.size = vector2_1;
    RVOSquareObstacle rvoSquareObstacle3 = rvoSquareObstacle1;
    SharedPVector2 center = this.center;
    Vector2 vector2_2 = center != null ? center.Value : Vector2.zero;
    rvoSquareObstacle3.center = vector2_2;
    RVOSquareObstacle rvoSquareObstacle4 = rvoSquareObstacle1;
    SharedPFloat height = this.height;
    double num = height != null ? (double) height.Value : 1.0;
    rvoSquareObstacle4.height = (float) num;
    ((Behaviour) rvoSquareObstacle1).enabled = flag;
    return true;
  }

  public override bool OnExit()
  {
    if ((bool) (Object) this.m_EntityObj)
    {
      RVOSquareObstacle component = this.m_EntityObj.GetComponent<RVOSquareObstacle>();
      if ((bool) (Object) component)
        ((Behaviour) component).enabled = false;
    }
    return base.OnExit();
  }
}
