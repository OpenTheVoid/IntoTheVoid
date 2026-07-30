// Decompiled with JetBrains decompiler
// Type: CommonDeleteSkillEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;

#nullable disable
public class CommonDeleteSkillEffectComponent : CommonComponentBase
{
  public SharedPFloat delayTime;
  public SharedPBeUnit skillCreator;
  public SharedPInt skillID;
  public SharedPInt effectID;
  public SharedPInt number;
  private CoroutineHandle handle;

  public override void EditorInit()
  {
    this.skillCreator = SharedPBeUnit.Acquire();
    this.skillID = SharedPInt.Acquire();
    this.effectID = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.delayTime?.SafeSetReferenceID(uid);
    this.skillCreator?.SafeSetReferenceID(uid);
    this.skillID?.SafeSetReferenceID(uid);
    this.effectID?.SafeSetReferenceID(uid);
    this.number?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonDeleteSkillEffectComponent skillEffectComponent = ReferencePool.Acquire<CommonDeleteSkillEffectComponent>();
    skillEffectComponent.delayTime = this.delayTime?.Copy();
    skillEffectComponent.skillCreator = this.skillCreator?.Copy();
    skillEffectComponent.skillID = this.skillID?.Copy();
    skillEffectComponent.effectID = this.effectID?.Copy();
    skillEffectComponent.number = this.number?.Copy();
    return (IComponent) skillEffectComponent;
  }

  public override void Clear()
  {
    SharedPFloat delayTime = this.delayTime;
    if (delayTime != null)
      ((IReference) delayTime).Release();
    SharedPBeUnit skillCreator = this.skillCreator;
    if (skillCreator != null)
      ((IReference) skillCreator).Release();
    SharedPInt skillId = this.skillID;
    if (skillId != null)
      ((IReference) skillId).Release();
    SharedPInt effectId = this.effectID;
    if (effectId != null)
      ((IReference) effectId).Release();
    SharedPInt number = this.number;
    if (number == null)
      return;
    ((IReference) number).Release();
  }

  public override bool OnEnter()
  {
    if (this.skillCreator == null || this.skillID == null || this.skillID.Value <= 0 || this.effectID == null || this.effectID.Value <= 0)
      return false;
    SharedPInt number = this.number;
    int delNum = number != null ? number.Value : int.MaxValue;
    SharedPFloat delayTime = this.delayTime;
    if ((delayTime != null ? ((double) delayTime.Value > 0.0 ? 1 : 0) : 0) != 0)
    {
      this.KillTiming();
      this.handle = Timing.CallDelayed(this.delayTime.Value, (Action) (() =>
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, int, int>("OnDestroySkillEffect", this.skillCreator.Value, this.skillID.Value, this.effectID.Value, delNum);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) this.skillCreator.Value, "OnDestroySkillEffect", this.skillID.Value, this.effectID.Value);
      }));
    }
    else
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, int, int>("OnDestroySkillEffect", this.skillCreator.Value, this.skillID.Value, this.effectID.Value, delNum);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) this.skillCreator.Value, "OnDestroySkillEffect", this.skillID.Value, this.effectID.Value);
    }
    return true;
  }

  public override bool OnExit() => true;

  private void KillTiming()
  {
    if (!this.handle.IsValid)
      return;
    Timing.KillCoroutines(this.handle);
  }
}
