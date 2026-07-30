// Decompiled with JetBrains decompiler
// Type: InvalidComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class InvalidComponent : EntityComponentBase
{
  public override IComponent Copy() => (IComponent) ReferencePool.Acquire<InvalidComponent>();

  public override bool OnEnter()
  {
    if (this.m_Entity == null || !(bool) (Object) this.m_EntityObj)
      return false;
    EnemyUnit environment = Singleton<EnvironmentManager>.instance.Environment;
    if (environment == null)
      return false;
    if (this.m_Entity.OriginalCreator == null || this.m_Entity.OriginalCreator.UID != environment.UID)
    {
      LogManager.ECLogError((EntityComponentBase) this, "只有通过Spawner创建的实体才能使用该组件！！");
      return false;
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityUnit>((object) environment, "OnEntityInvalid", this.m_Entity);
    return true;
  }

  public override bool OnExit() => true;
}
