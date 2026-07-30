// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ShakeRecoil
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class ShakeRecoil : ExtraShakeBase
{
  public override bool Condition(GameObject gameObject)
  {
    BeObject beObject = gameObject.TryGetBeObject();
    if ((Object) beObject == (Object) null || !(beObject is CharacterObject characterObject))
      return false;
    FocusState focusStateAbility = characterObject.FocusStateAbility;
    return focusStateAbility != null && focusStateAbility.IsEffect;
  }

  public override void Invoke()
  {
    if ((double) this._fadeIn == 0.0)
      this._fadeIn = 0.01f;
    if ((double) this._fadeOut == 0.0)
      this._fadeOut = 0.01f;
    CameraShakeInstance cameraShakeInstance = Singleton<CameraManager>.instance.CameraController.ShakeOnce(this._magnitude, this._roughness, this._fadeIn, this._sustain, this._fadeOut, !this._lockDir);
    if (cameraShakeInstance == null)
      return;
    cameraShakeInstance.PositionInfluence = this._positional;
    cameraShakeInstance.RotationInfluence = this._rotational;
  }
}
