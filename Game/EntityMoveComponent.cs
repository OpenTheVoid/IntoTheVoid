// Decompiled with JetBrains decompiler
// Type: EntityMoveComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class EntityMoveComponent : EntityComponentBase
{
  private IEntityMoveProject _entityMoveProject;

  public override void OnAwake(int uid) => this._entityMoveProject?.OnAwake(uid);

  public override IComponent Copy()
  {
    EntityMoveComponent entityMoveComponent = ReferencePool.Acquire<EntityMoveComponent>();
    entityMoveComponent._entityMoveProject = this._entityMoveProject?.Copy();
    return (IComponent) entityMoveComponent;
  }

  public override void Clear()
  {
    IEntityMoveProject entityMoveProject = this._entityMoveProject;
    if (entityMoveProject == null)
      return;
    ((IReference) entityMoveProject).Release();
  }

  public override bool OnEnter()
  {
    IEntityMoveProject entityMoveProject = this._entityMoveProject;
    return entityMoveProject != null && entityMoveProject.OnEnter();
  }

  public override bool OnExit()
  {
    IEntityMoveProject entityMoveProject = this._entityMoveProject;
    return entityMoveProject != null && entityMoveProject.OnExit();
  }
}
