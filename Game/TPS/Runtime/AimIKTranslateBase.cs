// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AimIKTranslateBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public abstract class AimIKTranslateBase
{
  protected AnimStateController animStateCtrl;
  protected float blendInTime;
  protected float BlendInTime = 0.2f;
  protected float blendOutTime;
  protected float BlendOutTime = 0.3f;

  public AimIKTranslateBase(AnimStateController stateCtrl) => this.animStateCtrl = stateCtrl;

  public AnimatorMonitor.IKTargetType lastIKTargetType { get; set; }

  public abstract void Dispose();

  public abstract bool RefreshIK(BeObject beObject, AnimatorMonitor monitor);

  public abstract bool OnDeadIK(AnimatorMonitor monitor);

  public abstract Transform GetIKObj();

  public abstract void OverrideIKWeight(float overrideIKValue);
}
