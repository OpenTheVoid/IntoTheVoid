// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.IGateInterface
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;

#nullable disable
namespace TPS.RunTime.Map;

public interface IGateInterface
{
  void Init(Action<GateObject> cbFun);

  void SetLevelLoot(LevelLootSht lootSht);

  void SetGateType(GateType gateType);

  void ShowOrHideGate(bool isShow);
}
