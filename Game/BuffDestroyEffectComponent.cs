// Decompiled with JetBrains decompiler
// Type: BuffDestroyEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;

#nullable disable
public class BuffDestroyEffectComponent : BuffComponentBase
{
  public SharedPInt destroyDelay;
  public SharedPInt effectID;
  public SharedPInt Number;
  private CoroutineHandle _timer;

  public override void EditorInit()
  {
    this.destroyDelay = SharedPInt.Acquire();
    this.effectID = SharedPInt.Acquire();
    this.Number = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.destroyDelay?.SafeSetReferenceID(uid);
    this.effectID?.SafeSetReferenceID(uid);
    this.Number?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffDestroyEffectComponent destroyEffectComponent = ReferencePool.Acquire<BuffDestroyEffectComponent>();
    destroyEffectComponent.destroyDelay = this.destroyDelay?.Copy();
    destroyEffectComponent.effectID = this.effectID?.Copy();
    destroyEffectComponent.Number = this.Number?.Copy();
    return (IComponent) destroyEffectComponent;
  }

  public override void Clear()
  {
    SharedPInt destroyDelay = this.destroyDelay;
    if (destroyDelay != null)
      ((IReference) destroyDelay).Release();
    SharedPInt effectId = this.effectID;
    if (effectId != null)
      ((IReference) effectId).Release();
    SharedPInt number = this.Number;
    if (number == null)
      return;
    ((IReference) number).Release();
  }

  public override bool OnEnter()
  {
    Timing.KillCoroutines(this._timer);
    if (this.destroyDelay.Value == 0)
      this.DestroyEffect();
    else
      this._timer = Timing.CallDelayed((float) this.destroyDelay.Value / 1000f, new Action(this.DestroyEffect));
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timer);
    return true;
  }

  private void DestroyEffect()
  {
    BuffUnit mBuff1 = this.m_Buff;
    SharedPInt number1 = this.Number;
    int num1 = number1 != null ? number1.Value : int.MaxValue;
    mBuff1.EffectNumber = num1;
    BuffUnit mBuff2 = this.m_Buff;
    SharedPInt effectId1 = this.effectID;
    int num2 = effectId1 != null ? effectId1.Value : 0;
    SharedPInt number2 = this.Number;
    int num3 = number2 != null ? number2.Value : int.MaxValue;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BaseUnit, int, int>("OnDestroyEntityEffect", (BaseUnit) mBuff2, num2, num3);
    BuffUnit mBuff3 = this.m_Buff;
    SharedPInt effectId2 = this.effectID;
    int num4 = effectId2 != null ? effectId2.Value : 0;
    SharedPInt number3 = this.Number;
    int num5 = number3 != null ? number3.Value : int.MaxValue;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) mBuff3, "OnDestroyEntityEffect", num4, num5);
  }
}
