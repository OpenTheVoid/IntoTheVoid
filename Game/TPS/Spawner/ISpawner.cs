// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.ISpawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.Spawner;

public interface ISpawner
{
  bool IgnoreClearState { get; }

  void PauseSpawner();

  void ResumeSpawner();

  void EndSpawner();

  void Update(float deltaTime);

  void CostCreditEarn(int cost);

  bool CostIsEnough(int needCost);

  bool IsClearAllEntityByState();

  bool CurrentEntityClear();

  void SetCredit(float num);

  void StartSpawner();
}
