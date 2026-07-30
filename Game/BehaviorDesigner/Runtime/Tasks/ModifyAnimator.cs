// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ModifyAnimator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

public class ModifyAnimator : Action
{
  private EnemyAnimatorMonitor _monitor;
  public Dictionary<AnimatorMonitor.AnimatorState, bool> mStateChange;
  public SharedFloat combatMixerWeight;

  public override void OnStart()
  {
    if (!((Object) this._monitor == (Object) null))
      return;
    this._monitor = this.gameObject.GetComponent<EnemyAnimatorMonitor>();
  }

  private void ApplyStateChange()
  {
  }

  public override TaskStatus OnUpdate()
  {
    if (this.mStateChange != null)
    {
      foreach (int key in this.mStateChange.Keys)
        ;
    }
    return TaskStatus.Success;
  }

  public override void OnPause(bool paused)
  {
  }

  public override void OnReset()
  {
    base.OnReset();
    this._monitor = (EnemyAnimatorMonitor) null;
  }
}
