// Decompiled with JetBrains decompiler
// Type: UIBlurPass
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (RawImage))]
[DisallowMultipleComponent]
[AddComponentMenu("UI/UIBlur")]
public class UIBlurPass : MonoBehaviour
{
  [SerializeField]
  public GameObject[] blurCtrlObjs;
  public UIBlurPass.BlurType blurType = UIBlurPass.BlurType.GlobalBlur;
  private RenderTexture _grabPassRenderTexture;
  private RenderTexture _copyPassRenderTexture;
  private RawImage _mRawImage;
  private int _mFrameCount;
  private bool _mIsClosed;
  private int _imgWidth;
  private int _imgHeight;
  private readonly int RenderFrame;
  private static readonly int BluredTexture = Shader.PropertyToID("_BluredTexture");
  private Action callBack;

  private int screenWidth => Screen.width;

  private int screenHeight => Screen.height;

  private void Awake()
  {
  }

  public void Reset(Action action = null)
  {
    this.Release();
    this.CtrlObjState(false);
    this.callBack = action;
    this._mRawImage = this.gameObject.GetComponent<RawImage>();
    this._mRawImage.enabled = false;
    if (this.blurType == UIBlurPass.BlurType.LocalBlur)
    {
      Rect rect = this._mRawImage.rectTransform.rect;
      this._imgWidth = (int) rect.width;
      this._imgHeight = (int) rect.height;
      this._copyPassRenderTexture = new RenderTexture(this._imgWidth, this._imgHeight, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
      this._copyPassRenderTexture.useMipMap = false;
      this._copyPassRenderTexture.anisoLevel = 0;
    }
    this._grabPassRenderTexture = new RenderTexture(this.screenWidth, this.screenHeight, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
    this._grabPassRenderTexture.useMipMap = false;
    this._grabPassRenderTexture.anisoLevel = 0;
    this._mIsClosed = false;
    this._mFrameCount = 0;
    if (!(bool) (UnityEngine.Object) UIGrabBlurRendererFeature.Instance)
      return;
    UIGrabBlurRendererFeature.Instance.executeRenderer = false;
    UIGrabBlurRendererFeature.Instance.SetActive(true);
  }

  private void CtrlObjState(bool isShow)
  {
    GameObject[] blurCtrlObjs = this.blurCtrlObjs;
    if ((blurCtrlObjs != null ? (LinqExtensions.IsNullOrEmpty<GameObject>((IList<GameObject>) blurCtrlObjs) ? 1 : 0) : 1) != 0)
      return;
    foreach (GameObject blurCtrlObj in this.blurCtrlObjs)
    {
      if ((bool) (UnityEngine.Object) blurCtrlObj)
        blurCtrlObj.CustomActive(isShow);
    }
  }

  private void Update()
  {
    if (!(bool) (UnityEngine.Object) this._mRawImage || !(bool) (UnityEngine.Object) UIGrabBlurRendererFeature.Instance || !UIGrabBlurRendererFeature.Instance.executeRenderer || this._mIsClosed)
      return;
    Vector2 uguiForScreenPos = UGUITool.GetUGUIForScreenPos(this._mRawImage.rectTransform.transform.position);
    Graphics.Blit(Shader.GetGlobalTexture(UIBlurPass.BluredTexture), this._grabPassRenderTexture);
    RenderTexture passRenderTexture = this._grabPassRenderTexture;
    if (this.blurType == UIBlurPass.BlurType.LocalBlur)
    {
      int num1 = this._imgWidth / 2;
      int num2 = this._imgHeight / 2;
      Graphics.CopyTexture((Texture) this._grabPassRenderTexture, 0, 0, (int) Mathf.Max(0.0f, uguiForScreenPos.x - (float) num1), (int) Mathf.Max(0.0f, uguiForScreenPos.y - (float) num2), Mathf.Min(this._imgWidth, this._grabPassRenderTexture.width), Mathf.Min(this._imgHeight, this._grabPassRenderTexture.height), (Texture) this._copyPassRenderTexture, 0, 0, 0, 0);
      passRenderTexture = this._copyPassRenderTexture;
    }
    this._mRawImage.texture = (Texture) passRenderTexture;
    this._mRawImage.enabled = true;
    ++this._mFrameCount;
    this.CloseUIGrabPass();
    this.CtrlObjState(true);
    if (this.callBack == null)
      return;
    this.callBack();
    this.callBack = (Action) null;
  }

  private void OnDisable() => this.CloseUIGrabPass();

  private void OnDestroy() => this.Release();

  private void Release()
  {
    this._mRawImage = (RawImage) null;
    if ((bool) (UnityEngine.Object) this._grabPassRenderTexture)
    {
      this._grabPassRenderTexture.Release();
      UnityEngine.Object.Destroy((UnityEngine.Object) this._grabPassRenderTexture);
    }
    if (!(bool) (UnityEngine.Object) this._copyPassRenderTexture)
      return;
    this._copyPassRenderTexture.Release();
    UnityEngine.Object.Destroy((UnityEngine.Object) this._copyPassRenderTexture);
  }

  private void CloseUIGrabPass()
  {
    if (this._mIsClosed)
      return;
    this._mIsClosed = true;
    UIGrabBlurRendererFeature instance = UIGrabBlurRendererFeature.Instance;
    if (!(bool) (UnityEngine.Object) instance)
      return;
    instance.executeRenderer = false;
    instance.SetActive(false);
  }

  public enum BlurType
  {
    GlobalBlur = 1,
    LocalBlur = 2,
  }
}
