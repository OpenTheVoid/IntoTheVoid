// Decompiled with JetBrains decompiler
// Type: UIGrabPass
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class UIGrabPass : MonoBehaviour
{
  [HideInInspector]
  public RenderTexture grabPassRenderTexture;
  private RawImage m_RawImage;
  private static int s_GrabPassObjectCount;
  private int m_FrameCount;
  private bool m_IsClosed;

  private void OnEnable()
  {
    this.grabPassRenderTexture = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
    this.grabPassRenderTexture.useMipMap = false;
    this.grabPassRenderTexture.anisoLevel = 0;
    this.m_RawImage = this.gameObject.GetComponent<RawImage>();
    if ((Object) this.m_RawImage != (Object) null)
      this.m_RawImage.enabled = false;
    if (UIGrabPass.s_GrabPassObjectCount == 0)
      UIGrabBlurRendererFeature.Instance.SetActive(true);
    ++UIGrabPass.s_GrabPassObjectCount;
    this.m_IsClosed = false;
    this.m_FrameCount = 0;
  }

  private void Update()
  {
    if (this.m_FrameCount > 2)
      this.CloseUIGrabPass();
    else if (this.m_FrameCount == 2)
    {
      Graphics.Blit(Shader.GetGlobalTexture("_BluredTexture"), this.grabPassRenderTexture);
      if ((bool) (Object) this.m_RawImage)
      {
        this.m_RawImage.texture = (Texture) this.grabPassRenderTexture;
        this.m_RawImage.enabled = true;
      }
      ++this.m_FrameCount;
    }
    else
      ++this.m_FrameCount;
  }

  private void OnDisable()
  {
    this.CloseUIGrabPass();
    Object.Destroy((Object) this.grabPassRenderTexture);
  }

  private void CloseUIGrabPass()
  {
    if (this.m_IsClosed)
      return;
    this.m_IsClosed = true;
    --UIGrabPass.s_GrabPassObjectCount;
    if (UIGrabPass.s_GrabPassObjectCount >= 0)
      return;
    UIGrabPass.s_GrabPassObjectCount = 0;
    UIGrabBlurRendererFeature.Instance.SetActive(true);
  }
}
