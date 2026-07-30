// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.IMovementStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Movement;

public interface IMovementStrategy
{
  MoveType SupportedMoveType { get; }

  bool CanExecute(AIMovementState state, MoveData request);

  void Execute(AIMovementState state, MoveData request);

  void Complete(AIMovementState state);

  void ForceComplete(AIMovementState state);

  void OnEnter();
}
