// Decompiled with JetBrains decompiler
// Type: GetBossSpawnerIDByLevelComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class GetBossSpawnerIDByLevelComponent : EntityComponentBase
{
  public SharedPInt R_BossSpawnerID;

  public override void OnAwake(int uid) => this.R_BossSpawnerID?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    GetBossSpawnerIDByLevelComponent byLevelComponent = ReferencePool.Acquire<GetBossSpawnerIDByLevelComponent>();
    byLevelComponent.R_BossSpawnerID = this.R_BossSpawnerID?.Copy();
    return (IComponent) byLevelComponent;
  }

  public override void Clear()
  {
    SharedPInt rBossSpawnerId = this.R_BossSpawnerID;
    if (rBossSpawnerId == null)
      return;
    ((IReference) rBossSpawnerId).Release();
  }

  public override bool OnEnter() => base.OnEnter();
}
