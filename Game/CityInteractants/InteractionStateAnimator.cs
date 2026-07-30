// Decompiled with JetBrains decompiler
// Type: CityInteractants.InteractionStateAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
namespace CityInteractants;

public abstract class InteractionStateAnimator
{
  private static readonly Dictionary<int, IInteractionStateAnimatorControllerBase> StateChangeEvents = new Dictionary<int, IInteractionStateAnimatorControllerBase>()
  {
    {
      20111011,
      (IInteractionStateAnimatorControllerBase) new CraftStateAnimatorController()
    },
    {
      20112011,
      (IInteractionStateAnimatorControllerBase) new ChestAnimatorController()
    },
    {
      20101117,
      (IInteractionStateAnimatorControllerBase) new SlotMachineRewardController()
    }
  };

  public static void Register(InteractiveUnit unit)
  {
    IInteractionStateAnimatorControllerBase animatorControllerBase;
    if (!InteractionStateAnimator.StateChangeEvents.TryGetValue(unit.LevelID, out animatorControllerBase) || animatorControllerBase == null)
      return;
    animatorControllerBase.Register(unit);
  }

  public static void UnRegister(InteractiveUnit unit)
  {
    IInteractionStateAnimatorControllerBase animatorControllerBase;
    if (!InteractionStateAnimator.StateChangeEvents.TryGetValue(unit.LevelID, out animatorControllerBase) || animatorControllerBase == null)
      return;
    animatorControllerBase.UnRegister(unit);
  }
}
