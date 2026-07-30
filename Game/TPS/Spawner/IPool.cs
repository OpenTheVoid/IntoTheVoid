// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.IPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.Spawner;

public interface IPool
{
  int weight { get; set; }

  int UID { get; set; }

  int priority { get; set; }

  int max { get; set; }

  int min { get; set; }

  int poolID { get; set; }

  int itemId { get; set; }

  int spawnerCount { get; set; }

  int hadSpawnerCount { get; set; }

  int GetOffsetMinCount();

  bool IsHasMax(bool keepData);

  int CanSpawnCount(bool keepData);
}
