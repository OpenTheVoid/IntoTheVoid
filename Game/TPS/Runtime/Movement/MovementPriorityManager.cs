// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Movement.MovementPriorityManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Movement;

public static class MovementPriorityManager
{
  private static readonly Dictionary<MoveType, int> _defaultPriorities = new Dictionary<MoveType, int>()
  {
    {
      MoveType.HitFly,
      100
    },
    {
      MoveType.HitFlyAdsorbed,
      95
    },
    {
      MoveType.Teleport,
      80 /*0x50*/
    },
    {
      MoveType.PhysicsKnockback,
      70
    },
    {
      MoveType.BeatBack,
      60
    },
    {
      MoveType.Adsorbed,
      65
    }
  };

  public static int GetDefaultPriority(MoveType moveType)
  {
    int num;
    return !MovementPriorityManager._defaultPriorities.TryGetValue(moveType, out num) ? 0 : num;
  }

  public static bool CanOverride(AIMovementState currentState, MoveData newRequest)
  {
    if (!currentState.inMove)
      return true;
    int num = newRequest.Priority > 0 ? newRequest.Priority : MovementPriorityManager.GetDefaultPriority(newRequest.MoveType);
    return newRequest.MoveType == MoveType.Adsorbed && currentState.currentRequest.MoveType == MoveType.HitFly || newRequest.MoveType == MoveType.HitFly && currentState.currentRequest.MoveType == MoveType.Adsorbed || newRequest.MoveType == MoveType.Adsorbed && currentState.currentRequest.MoveType == MoveType.BeatBack || newRequest.MoveType == MoveType.BeatBack && currentState.currentRequest.MoveType == MoveType.Adsorbed || num >= currentState.currentPriority;
  }

  public static bool CanStack(MoveType currentType, MoveType newType)
  {
    return currentType == MoveType.HitFly && newType == MoveType.Adsorbed || currentType == MoveType.Adsorbed && newType == MoveType.HitFly || currentType == MoveType.BeatBack && newType == MoveType.Adsorbed || currentType == MoveType.Adsorbed && newType == MoveType.BeatBack;
  }
}
