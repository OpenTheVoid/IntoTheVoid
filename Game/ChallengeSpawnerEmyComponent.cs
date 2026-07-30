// Decompiled with JetBrains decompiler
// Type: ChallengeSpawnerEmyComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;

#nullable disable
public class ChallengeSpawnerEmyComponent : EntityComponentBase
{
  public SharedPInt spawnerCount;
  private bool isExecute;

  public override void OnAwake(int uid) => this.spawnerCount?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    ChallengeSpawnerEmyComponent spawnerEmyComponent = ReferencePool.Acquire<ChallengeSpawnerEmyComponent>();
    spawnerEmyComponent.spawnerCount = this.spawnerCount?.Copy();
    return (IComponent) spawnerEmyComponent;
  }

  public override void Clear()
  {
    SharedPInt spawnerCount = this.spawnerCount;
    if (spawnerCount == null)
      return;
    ((IReference) spawnerCount).Release();
  }

  public override bool OnEnter()
  {
    if (!this.isExecute)
    {
      this.isExecute = true;
      SharedPInt spawnerCount = this.spawnerCount;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("ChallengeEntitySpawnerEmyCount", spawnerCount != null ? spawnerCount.Value : 0);
    }
    return true;
  }

  public override bool OnExit()
  {
    this.isExecute = false;
    return true;
  }
}
