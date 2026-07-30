// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LimbDisable_IK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using RootMotion.FinalIK;
using System;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class LimbDisable_IK : IKSettingBase
{
  public bool EnableToggle = true;
  private AnimatorMonitor _monitor;
  private LimbIK _limbIK;

  public override void Update(AnimatorMonitor monitor)
  {
    this._limbIK = this.TryGetLimbIK(monitor);
    this._limbIK.enabled = false;
  }

  private LimbIK TryGetLimbIK(AnimatorMonitor monitor)
  {
    if ((UnityEngine.Object) this._limbIK == (UnityEngine.Object) null)
    {
      this._limbIK = monitor.gameObject.GetComponent<LimbIK>();
      this._monitor = monitor;
    }
    else if ((UnityEngine.Object) this._monitor != (UnityEngine.Object) null && (UnityEngine.Object) this._monitor != (UnityEngine.Object) monitor)
    {
      this._limbIK = monitor.gameObject.GetComponent<LimbIK>();
      this._monitor = monitor;
    }
    return this._limbIK;
  }

  protected bool Disable() => !this.EnableToggle;
}
