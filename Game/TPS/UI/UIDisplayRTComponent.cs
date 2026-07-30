// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIDisplayRTComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Utility;
using Frame.Render;
using System;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using XLua;

#nullable disable
namespace TPS.UI;

[LuaCallCSharp(GenFlag.No)]
public class UIDisplayRTComponent : MonoBehaviour
{
  private CommonEntityData _entityLoadData;
  private Action _disPoeCallBack;
  private RawImage rawImage;
  private RenderTexture mRenderTexture;
  private Camera renderCamera;
  private bool isDisposed;

  private TPSFramework.CreateBeObjectSuccessCallback OnShowEntity { get; set; }

  public RenderTexture renderTexture
  {
    get
    {
      if ((UnityEngine.Object) this.mRenderTexture == (UnityEngine.Object) null)
      {
        Vector2 rtSize = this.CalculateRTSize();
        int byGraphicsQuality = Singleton<QualityManager>.instance.GetRTAAByGraphicsQuality();
        this.mRenderTexture = RenderUtility.CreateRenderTexture((int) rtSize.x, (int) rtSize.y, true, true, byGraphicsQuality);
        if (QualitySettings.anisotropicFiltering > AnisotropicFiltering.Disable)
          this.mRenderTexture.anisoLevel = (int) QualitySettings.anisotropicFiltering;
        this.mRenderTexture.filterMode = Singleton<QualityManager>.instance.GetTextureFilterMode();
        this.mRenderTexture.name = "UIDisplayRTComponent_RenderTexture";
      }
      return this.mRenderTexture;
    }
  }

  public void StartLoad(int displayResID, RawImage rawImg, Action<BaseObject> cb = null)
  {
    if (displayResID <= 0)
      return;
    this.isDisposed = false;
    this.ReleaseEntity();
    this.rawImage = rawImg;
    this.SetRawImgSize();
    this.rawImage.SetAlpha(0.0f);
    if (this.OnShowEntity == null)
    {
      TPSFramework.CreateBeObjectSuccessCallback objectSuccessCallback;
      this.OnShowEntity = objectSuccessCallback = (TPSFramework.CreateBeObjectSuccessCallback) (e =>
      {
        if (this.isDisposed)
          this.Dispose();
        this.SetRenderState();
        this.SetCamera((BaseObject) e);
        this.SetEntityPosition((BaseObject) e);
        this.SetLightMap(e.transform);
        Action<BaseObject> action = cb;
        if (action == null)
          return;
        action((BaseObject) e);
      });
    }
    this._entityLoadData = EntityExtension.Show3DUIEntity(displayResID, this.OnShowEntity);
  }

  public void AddPlayableStopAction(PlayableDirector playable, Action action)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || action == null)
      return;
    Action<PlayableDirector> handler = (Action<PlayableDirector>) null;
    handler = (Action<PlayableDirector>) (_ =>
    {
      playable.stopped -= handler;
      action();
    });
    playable.stopped += handler;
  }

  public void Dispose()
  {
    this.isDisposed = true;
    Action disPoeCallBack = this._disPoeCallBack;
    if (disPoeCallBack != null)
      disPoeCallBack();
    this._disPoeCallBack = (Action) null;
    this.OnShowEntity = (TPSFramework.CreateBeObjectSuccessCallback) null;
    this.ReleaseRenderTexture();
    this.ReleaseEntity();
  }

  private void ReleaseEntity()
  {
    if (this._entityLoadData == null)
      return;
    GameEntry.Entity.HideEntity(this._entityLoadData.Id);
    this._entityLoadData = (CommonEntityData) null;
  }

  private void SetCamera(BaseObject entity)
  {
    if ((bool) (UnityEngine.Object) Singleton<CameraManager>.instance.MainCamera)
      TimelineManager.SetCinemachineBrainEnabled(false);
    Camera componentInChildren = entity.transform.GetComponentInChildren<Camera>();
    if (!(bool) (UnityEngine.Object) componentInChildren)
      return;
    componentInChildren.gameObject.SafeAddComponent<SetCameraQuality>();
    componentInChildren.gameObject.SafeAddComponent<TextureQualityController>().uiCamera = true;
    this.renderCamera = componentInChildren;
    this.renderCamera.depth = 0.0f;
    this.renderCamera.targetTexture = this.renderTexture;
    this.rawImage.texture = (Texture) this.renderTexture;
    this.rawImage.SetAlpha(1f);
    this._disPoeCallBack = (Action) (() =>
    {
      this._entityLoadData?.OnRecycle();
      this._entityLoadData = (CommonEntityData) null;
    });
  }

  public void SetRenderState() => RenderMachineMgr.EnterState(RenderStateType.WindowState);

  private void SetLightMap(Transform entity)
  {
    PrefabLightmapData componentInChildren = entity.GetComponentInChildren<PrefabLightmapData>();
    if (!(bool) (UnityEngine.Object) componentInChildren)
      return;
    componentInChildren.ReActive();
  }

  private void SetEntityPosition(BaseObject entity)
  {
    entity.transform.position = new Vector3(800f, 800f, 800f);
  }

  private Vector2 CalculateRTSize() => UGUITool.GetRTSize(this.rawImage.rectTransform);

  private void SetRawImgSize()
  {
    Vector2 rootUiSize = Singleton<UILayerManager>.instance.GetRootUISize();
    this.rawImage.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
    this.rawImage.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
    this.rawImage.rectTransform.anchoredPosition = Vector2.zero;
    float width = this.rawImage.rectTransform.rect.width;
    float height = this.rawImage.rectTransform.rect.height;
    if ((double) Mathf.Abs(rootUiSize.x - width) <= 0.5 && (double) Mathf.Abs(rootUiSize.y - height) <= 0.5)
      return;
    this.rawImage.rectTransform.sizeDelta = new Vector2(rootUiSize.x, rootUiSize.y);
  }

  private void ReleaseRenderTexture()
  {
    if ((bool) (UnityEngine.Object) this.renderCamera)
      this.renderCamera.targetTexture = (RenderTexture) null;
    if ((bool) (UnityEngine.Object) this.mRenderTexture)
      RenderTexture.ReleaseTemporary(this.mRenderTexture);
    this.mRenderTexture = (RenderTexture) null;
    this.rawImage = (RawImage) null;
  }
}
