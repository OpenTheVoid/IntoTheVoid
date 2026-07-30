// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ModifyTargetStateBaseCtrl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class ModifyTargetStateBaseCtrl : ITargetStateControl, IReference
{
  protected BeUnit beUnit;
  protected List<IModifyState> modifyList = new List<IModifyState>(8);

  public virtual void Init(BeUnit beUnit)
  {
    if (beUnit == null || beUnit.Invalid())
    {
      LogManager.LogError("ModifyStateBase BeUnit Is Invalid");
    }
    else
    {
      this.beUnit = beUnit;
      Modify_Frozen modifyFrozen = ReferencePool.Acquire<Modify_Frozen>();
      modifyFrozen.Init(beUnit);
      this.modifyList.Add((IModifyState) modifyFrozen);
      Modify_Ghost modifyGhost = ReferencePool.Acquire<Modify_Ghost>();
      modifyGhost.Init(beUnit);
      this.modifyList.Add((IModifyState) modifyGhost);
      Modify_Stun modifyStun = ReferencePool.Acquire<Modify_Stun>();
      modifyStun.Init(beUnit);
      this.modifyList.Add((IModifyState) modifyStun);
    }
  }

  public virtual void ModifyState()
  {
    if (this.beUnit == null || this.beUnit.Invalid() || LinqExtensions.IsNullOrEmpty<IModifyState>((IList<IModifyState>) this.modifyList))
      return;
    for (int index = 0; index < this.modifyList.Count; ++index)
      this.modifyList[index]?.ModifyState();
  }

  public virtual void Dispose() => ReferencePool.Release((IReference) this);

  public virtual void Clear()
  {
    if (this.modifyList != null)
    {
      for (int index = 0; index < this.modifyList.Count; ++index)
        this.modifyList[index]?.Dispose();
      this.modifyList.Clear();
    }
    this.beUnit = (BeUnit) null;
  }

  public static ITargetStateControl GetBeUnitStateCtrl(BeUnit targetUnit)
  {
    if (targetUnit == null || targetUnit.Invalid())
    {
      LogManager.LogError("TargetUnit==null 不能分配ModifyStateBaseCtrl");
      return (ITargetStateControl) null;
    }
    ModifyTargetStateBaseCtrl beUnitStateCtrl;
    switch (targetUnit)
    {
      case CharacterUnit _:
        beUnitStateCtrl = (ModifyTargetStateBaseCtrl) ReferencePool.Acquire<CharacterModifyTargetStateCtrl>();
        break;
      case EnemyUnit _:
        beUnitStateCtrl = (ModifyTargetStateBaseCtrl) ReferencePool.Acquire<EmyModifyTargetStateCtrl>();
        break;
      case BeAIUnit _:
        beUnitStateCtrl = (ModifyTargetStateBaseCtrl) ReferencePool.Acquire<BeAIModifyTargetStateCtrl>();
        break;
      case EntityUnit _:
        return (ITargetStateControl) null;
      default:
        beUnitStateCtrl = ReferencePool.Acquire<ModifyTargetStateBaseCtrl>();
        break;
    }
    beUnitStateCtrl?.Init(targetUnit);
    return (ITargetStateControl) beUnitStateCtrl;
  }
}
