// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

#nullable disable
namespace UI.ThreeDimensional;

[AddComponentMenu("UI/UIObject3D/UIObject3D")]
public class UIObject3D : UIObject3DBase
{
  [FormerlySerializedAs("AccuracyOfResolution")]
  [Header("分辨率倍率,倍率越高精度越大，默认两倍")]
  [Range(1f, 3f)]
  public int accuracyOfResolution = 1;
  private RawImage _rawImage;
  public Vector3 animatorBindRotation;
  private Vector3 lastAnimatorBindRot;

  public Vector2 ResolutionRatio
  {
    get
    {
      Vector2 vector2 = default;
      ref Vector2 local = ref vector2;
      Rect rect = this.rectTransform.rect;
      double x = (double) Mathf.Abs(Mathf.Floor(rect.width));
      rect = this.rectTransform.rect;
      double y = (double) Mathf.Abs(Mathf.Floor(rect.height));
      local = new Vector2((float) x, (float) y);
      if ((double) vector2.x == 0.0 || (double) vector2.y == 0.0)
        vector2 = new Vector2(256f, 256f);
      return vector2 * (float) this.accuracyOfResolution;
    }
  }

  public RawImage rawImage
  {
    get
    {
      if (this._rawImage == null)
        this._rawImage = this.GetComponent<RawImage>();
      return this._rawImage;
    }
  }

  public override Graphic imgGraphic => (Graphic) this.rawImage;

  public override void Update()
  {
    if (this.m_PauseRender || !Application.isPlaying || !this.started)
      return;
    base.Update();
    this.timeSinceLastRender += Time.unscaledDeltaTime;
    if (!this.lastAnimatorBindRot.Equals(this.animatorBindRotation))
    {
      this.lastAnimatorBindRot = this.animatorBindRotation;
      this.TargetRotation = this.animatorBindRotation;
    }
    if (!this.renderQueued && !this.renderConstantly)
      return;
    this.Render(true);
    this.timeSinceLastRender = 0.0f;
  }

  public override void UpdateDisplay(bool instantRender = false)
  {
    if (!Application.isPlaying && !this.started)
      this.Start();
    if (!this.started || (Object) this.target == (Object) null)
      return;
    this.Prepare();
    this.UpdateTargetPositioningAndScale();
    this.UpdateTargetCameraPositioningEtc();
    if (this.onUpdateTarget != null)
      this.onUpdateTarget.Invoke();
    this.Render(instantRender);
    if ((Object) this.targetContainer != (Object) null)
      this.targetContainer.gameObject.CustomActive(true);
    if (!((Object) this._container != (Object) null))
      return;
    this._container.gameObject.CustomActive(true);
  }

  public override void Cleanup()
  {
    base.Cleanup();
    if ((bool) (Object) this._renderTexture)
    {
      RenderTexture.ReleaseTemporary(this._renderTexture);
      this._renderTexture = (RenderTexture) null;
    }
    if ((Object) this._rawImage != (Object) null)
      this._rawImage.texture = (Texture) null;
    this.lastAnimatorBindRot = Vector3.zero;
    this.animatorBindRotation = Vector3.zero;
  }

  private void Prepare() => this.SetupTargetCamera();

  internal override void Render(bool instant = false)
  {
    if (this.m_PauseRender || !this.isRender)
      return;
    if (Application.isPlaying && !instant)
    {
      this.renderQueued = true;
    }
    else
    {
      if (!(bool) (Object) this.targetCamera || !(bool) (Object) this.rawImage)
        return;
      if (this.rawImage.texture != this.renderTexture)
        this.rawImage.texture = (Texture) this.renderTexture;
      if ((Object) this.targetCamera.targetTexture != (Object) this.renderTexture)
        this.targetCamera.targetTexture = this.renderTexture;
      this.renderQueued = false;
    }
  }
}
