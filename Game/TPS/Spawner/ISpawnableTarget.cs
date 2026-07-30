// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.ISpawnableTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Map;

#nullable disable
namespace TPS.Spawner;

public interface ISpawnableTarget
{
  ICounter SpawnerObjCounter { get; set; }

  RoomBase RoomBase { get; set; }

  object Userdata { get; set; }
}
