// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.DefenceRoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public class DefenceRoom : FixedRoom
{
  public DefenceRoom(RoomSht sht, bool startRoom)
    : base(sht, startRoom)
  {
    this.DefenceEmySpawnerData();
  }

  private void DefenceEmySpawnerData()
  {
    this.SetEnemySpawnerData();
    if (this.enemySpawnerShts.Count <= 1)
      return;
    LogManager.LogError($"@ 策划 [正康] levelType=DefenceRoom 的关卡只允许配置一个Spawner,现在却有{this.enemySpawnerShts.Count}个 leveID={Singleton<LevelManager>.instance.levelSht.ID}");
  }
}
