// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3D_Img
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

#nullable disable
namespace UI.ThreeDimensional;

[AddComponentMenu("UI/UIObject3D/UIObject3D_Img")]
public class UIObject3D_Img : UIObject3DBase
{
  private static bool copyTextureSupportedPopulated;
  private static bool _copyTextureSupported;
  private Texture2D _texture2D;
  private Sprite _sprite;
  [SerializeField]
  [HideInInspector]
  private Image _imageComponent;

  private static bool copyTextureSupported
  {
    get
    {
      if (!UIObject3D_Img.copyTextureSupportedPopulated)
      {
        UIObject3D_Img._copyTextureSupported = (SystemInfo.copyTextureSupport & CopyTextureSupport.RTToTexture) == CopyTextureSupport.RTToTexture;
        UIObject3D_Img.copyTextureSupportedPopulated = true;
      }
      return UIObject3D_Img._copyTextureSupported;
    }
  }

  protected Texture2D texture2D
  {
    get
    {
      if ((Object) this._texture2D == (Object) null)
        this._texture2D = !this.UseCacheObj() ? new Texture2D((int) this.TextureSize.x, (int) this.TextureSize.y, TextureFormat.ARGB32, false, false) : this.uiData.mTexture2D;
      return this._texture2D;
    }
  }

  protected Sprite sprite
  {
    get
    {
      if ((Object) this._sprite == (Object) null)
        this._sprite = !this.UseCacheObj() ? Sprite.Create(this.texture2D, new Rect(0.0f, 0.0f, (float) (int) this.TextureSize.x, (float) (int) this.TextureSize.y), new Vector2(0.5f, 0.5f)) : this.uiData.mSprite;
      return this._sprite;
    }
  }

  private Image imageComponent
  {
    get
    {
      bool flag = false;
      if ((Object) this._imageComponent == (Object) null)
      {
        this._imageComponent = this.GetComponent<Image>();
        flag = true;
      }
      if ((Object) this._imageComponent == (Object) null)
      {
        this._imageComponent = this.gameObject.AddComponent<Image>();
        flag = true;
      }
      if (flag)
      {
        this._imageComponent.type = Image.Type.Simple;
        this._imageComponent.preserveAspect = true;
      }
      return this._imageComponent;
    }
  }

  public override Graphic imgGraphic => (Graphic) this.imageComponent;

  public override void Update()
  {
    if (!Application.isPlaying || !this.started)
      return;
    base.Update();
    this.timeSinceLastRender += Time.unscaledDeltaTime;
    if (this.limitFrameRate && (double) this.timeSinceLastRender < (double) this.timeBetweenFrames || !this.renderQueued && !this.renderConstantly)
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

  public new void SetObjectActive(bool bShow)
  {
    if (!(bool) (Object) this.target)
      return;
    this.target.gameObject.CustomActive(bShow);
  }

  public override void Cleanup()
  {
    base.Cleanup();
    this._texture2D = (Texture2D) null;
    this._sprite = (Sprite) null;
  }

  private void Prepare()
  {
    if ((Object) this.imageComponent.sprite != (Object) this.sprite)
      this.imageComponent.sprite = this.sprite;
    this.SetupTargetCamera();
  }

  protected override void DestroyResources()
  {
    if ((Object) this._targetCamera != (Object) null)
      this._targetCamera.targetTexture = (RenderTexture) null;
    if (!this.UseCacheObj())
    {
      if ((Object) this._sprite != (Object) null)
        this._Destroy((Object) this._sprite);
      if ((Object) this._texture2D != (Object) null)
        this._Destroy((Object) this._texture2D);
    }
    base.DestroyResources();
  }

  private void _Destroy(Object o)
  {
    if (Application.isPlaying)
      Object.Destroy(o);
    else
      Object.DestroyImmediate(o);
  }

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
      if (!(bool) (Object) this.targetCamera)
        return;
      RenderTexture active = RenderTexture.active;
      if (!UIObject3D_Img.copyTextureSupported)
        RenderTexture.active = this.renderTexture;
      GL.Clear(true, true, this.targetCamera.backgroundColor);
      if ((Object) this.targetCamera.targetTexture != (Object) this.renderTexture)
        this.targetCamera.targetTexture = this.renderTexture;
      this.targetCamera.Render();
      if (UIObject3D_Img.copyTextureSupported)
      {
        Graphics.CopyTexture((Texture) this.renderTexture, (Texture) this.texture2D);
      }
      else
      {
        this.texture2D.ReadPixels(new Rect(0.0f, 0.0f, (float) (int) this.TextureSize.x, (float) (int) this.TextureSize.y), 0, 0);
        this.texture2D.Apply();
      }
      if (!UIObject3D_Img.copyTextureSupported)
        RenderTexture.active = active;
      this.renderQueued = false;
    }
  }
}
