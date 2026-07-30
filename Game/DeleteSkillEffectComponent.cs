// Decompiled with JetBrains decompiler
// Type: DeleteSkillEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using Unity.Profiling;

#nullable disable
public class DeleteSkillEffectComponent : SkillComponentBase
{
  public SharedPFloat delayTime;
  public SharedPInt skillID;
  public SharedPInt effectID;
  public SharedPInt number;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (DeleteSkillEffectComponent));
  private CoroutineHandle handle;

  public override void EditorInit()
  {
    this.skillID = SharedPInt.Acquire();
    this.effectID = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.delayTime?.SafeSetReferenceID(uid);
    this.skillID?.SafeSetReferenceID(uid);
    this.effectID?.SafeSetReferenceID(uid);
    this.number?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    DeleteSkillEffectComponent skillEffectComponent = ReferencePool.Acquire<DeleteSkillEffectComponent>();
    skillEffectComponent.delayTime = this.delayTime?.Copy();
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
    using (DeleteSkillEffectComponent.s_PreparePerfMarker.Auto())
    {
      if (this.m_Caster == null || this.skillID == null || this.skillID.Value <= 0 || this.effectID == null || this.effectID.Value <= 0)
        return false;
      SharedPInt number = this.number;
      int delCount = number != null ? number.Value : int.MaxValue;
      SharedPFloat delayTime = this.delayTime;
      if ((delayTime != null ? ((double) delayTime.Value > 0.0 ? 1 : 0) : 0) != 0)
      {
        this.KillTiming();
        this.handle = Timing.CallDelayed(this.delayTime.Value, (Action) (() =>
        {
          Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, int, int>("OnDestroySkillEffect", this.m_Caster, this.skillID.Value, this.effectID.Value, delCount);
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) this.m_Caster, "OnDestroySkillEffect", this.skillID.Value, this.effectID.Value);
        }));
      }
      else
      {
        Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit, int, int, int>("OnDestroySkillEffect", this.m_Caster, this.skillID.Value, this.effectID.Value, delCount);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) this.m_Caster, "OnDestroySkillEffect", this.skillID.Value, this.effectID.Value);
      }
    }
    return true;
  }

  private void KillTiming()
  {
    if (!this.handle.IsValid)
      return;
    Timing.KillCoroutines(this.handle);
  }

  public override bool OnExit()
  {
    this.KillTiming();
    return true;
  }
}
