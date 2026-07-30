// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnWeigthInterface
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Map;

#nullable disable
namespace TPS.Spawner;

public interface SpawnWeigthInterface
{
  SpawnWeightBounds weightBounds { get; set; }

  SpawnWeightBounds globalWeightBounds { get; set; }

  RoomBase roomBase { get; set; }

  void SetRoomBase(RoomBase roomBase);

  void ResetWeightData();
}
