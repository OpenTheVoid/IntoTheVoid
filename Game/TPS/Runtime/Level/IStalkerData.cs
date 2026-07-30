// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.IStalkerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.RunTime.Level;

public interface IStalkerData : IDisposable
{
  bool IsReadyToSpawnStalkerEnemy { get; }

  float CurrentStalkerWeight { get; }

  void Initialize();

  void ReceiveStalkerDropResponse(StalkerDropResponse response);

  void SetStalkerWeight(float weight);
}
