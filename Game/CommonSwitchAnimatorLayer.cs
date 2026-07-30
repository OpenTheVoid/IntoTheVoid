// Decompiled with JetBrains decompiler
// Type: CommonSwitchAnimatorLayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.UltimateCharacterController.Character;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonSwitchAnimatorLayer : CommonComponentBase
{
  public SharedPBeUnit TargetBeUnit;
  public AnimatorMonitor.LayerState LayerState;

  public override void OnAwake(int uid) => this.TargetBeUnit?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonSwitchAnimatorLayer switchAnimatorLayer = ReferencePool.Acquire<CommonSwitchAnimatorLayer>();
    switchAnimatorLayer.TargetBeUnit = this.TargetBeUnit?.Copy();
    switchAnimatorLayer.LayerState = this.LayerState;
    return (IComponent) switchAnimatorLayer;
  }

  public override void Clear()
  {
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit == null)
      return;
    ((IReference) targetBeUnit).Release();
  }

  public override bool OnEnter()
  {
    if (this.TargetBeUnit == null || this.TargetBeUnit.Value == null || (Object) this.TargetBeUnit.Value.beObject == (Object) null || (Object) this.TargetBeUnit.Value.beObject.AnimatorMonitor == (Object) null)
      return false;
    this.TargetBeUnit.Value.beObject.SetAnimatorMonitorLayer(this.LayerState);
    return true;
  }

  public override bool OnExit() => true;
}
