// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObjectData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

public class UIObjectData
{
  public bool mValid => (bool) (Object) this.mRT;

  public Sprite mSprite { get; private set; }

  public RenderTexture mRT { get; private set; }

  public Texture2D mTexture2D { get; private set; }

  public GraphicsQualityType qualityType { get; private set; }

  public UIObjectData(
    Sprite _sprite,
    RenderTexture _rt,
    Texture2D _tex2D,
    GraphicsQualityType graphicsQualityType)
  {
    this.mSprite = _sprite;
    this.mRT = _rt;
    this.mTexture2D = _tex2D;
    this.qualityType = graphicsQualityType;
  }

  public void Dispose()
  {
    if ((bool) (Object) this.mSprite)
    {
      Object.Destroy((Object) this.mSprite);
      this.mSprite = (Sprite) null;
    }
    if ((bool) (Object) this.mRT)
    {
      this.mRT.DiscardContents();
      RenderTexture.ReleaseTemporary(this.mRT);
      this.mRT = (RenderTexture) null;
    }
    if (!(bool) (Object) this.mTexture2D)
      return;
    Object.Destroy((Object) this.mTexture2D);
    this.mTexture2D = (Texture2D) null;
  }

  public void ResetRTSize(int width, int height)
  {
    this.mRT.width = width;
    this.mRT.height = height;
    this.mRT.Release();
    this.mRT.Create();
  }

  public void Recycle()
  {
    this.mRT.DiscardContents();
    this.mRT.Release();
  }
}
