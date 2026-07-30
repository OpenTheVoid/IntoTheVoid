// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraShake_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CameraShake_VFX : EffectComponent
{
  [SerializeField]
  private bool _lockDir;
  [SerializeField]
  private Vector3 _positional;
  [SerializeField]
  private Vector3 _rotational;
  [SerializeField]
  protected float _magnitude;
  [SerializeField]
  private float _roughness;
  [SerializeField]
  private float _fadeIn;
  [SerializeField]
  private float _sustain;
  [SerializeField]
  private float _fadeOut;
  public ExtraShakeBase focusShake;

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    ExtraShakeBase focusShake = this.focusShake;
    if ((focusShake != null ? (focusShake.Condition(ownerObj) ? 1 : 0) : 0) != 0)
      this.focusShake.Invoke();
    else
      this.Shake();
  }

  private void Shake()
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
