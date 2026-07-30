// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.EnemyRoomEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public class EnemyRoomEvent : RoomEventRealizeBase
{
  public EnemyRoomEvent(RoomEventSht sht, RoomBase room)
    : base(sht, room)
  {
    this.StartEventLogic();
  }

  public sealed override void StartEventLogic() => this.SpawnerEnemy();

  public sealed override void CancleEventLogic()
  {
  }

  private void SpawnerEnemy()
  {
    SpawnerSht spawnerSht = Singleton<ExcelDataLoader>.instance.Get<SpawnerSht>(this.roomEventSht.Spawner);
    EnemySetSht sht = Singleton<ExcelDataLoader>.instance.Get<EnemySetSht>(this.roomEventSht.Pool);
    if (spawnerSht == null || sht == null)
    {
      LogManager.SpawnerLogError($"@策划 RoomEventSht={this.roomEventSht.ID} 没有发现ID={this.roomEventSht.Spawner} 的SpawnerSht 或者 ID={this.roomEventSht.Pool}的EnemySetSht");
      this.CancleEventLogic();
    }
    else
    {
      RoomBase roomBase = this.roomBase;
      int enemySpawnCredit = roomBase != null ? roomBase.GetEnemySpawnCredit(spawnerSht) : 0;
      this.roomBase?.EnemySpawner(spawnerSht, sht, enemySpawnCredit);
    }
  }
}
