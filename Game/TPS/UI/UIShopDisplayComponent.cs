// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIShopDisplayComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Manager;
using CODEROR.Scripts.Utility;
using Frame.Render;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

#nullable disable
namespace TPS.UI;

public class UIShopDisplayComponent : MonoBehaviour
{
  private bool _isDisposed;
  private RawImage _rawImage;
  private Camera _renderCamera;
  private RenderTexture _mRenderTexture;
  private Action<GameObject> _onLoadedCallBack;
  private List<Camera> _renderCameraList;
  private ShowShopManager _manager;
  private ShopDisplayEntityData _currentShopData;

  public RenderTexture RenderTexture
  {
    get
    {
      if ((bool) (UnityEngine.Object) this._mRenderTexture)
        return this._mRenderTexture;
      Vector2 rtSize = this.CalculateRTSize();
      int byGraphicsQuality = Singleton<QualityManager>.instance.GetRTAAByGraphicsQuality();
      this._mRenderTexture = RenderUtility.CreateRenderTexture((int) rtSize.x, (int) rtSize.y, true, true, byGraphicsQuality);
      this._mRenderTexture.name = "UIShopDisplayComponent_RenderTexture";
      this._mRenderTexture.filterMode = Singleton<QualityManager>.instance.GetTextureFilterMode();
      if (QualitySettings.anisotropicFiltering > AnisotropicFiltering.Disable)
        this._mRenderTexture.anisoLevel = (int) QualitySettings.anisotropicFiltering;
      return this._mRenderTexture;
    }
  }

  private void Awake()
  {
    this._manager = new ShowShopManager();
    this._renderCameraList = new List<Camera>();
  }

  public void StartLoad(int displayResID, RawImage rawImg, Action<GameObject> cb = null)
  {
    if (displayResID <= 0)
      return;
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(displayResID, ref empty);
    if (string.IsNullOrEmpty(empty))
      return;
    this._isDisposed = false;
    this._rawImage = rawImg;
    this._rawImage.SetAlpha(0.0f);
    this._onLoadedCallBack = cb;
    this.SetRawImgSize();
    this._manager.LoadShopDisplayByID(displayResID, empty, new Action(this.OnShopDisplayLoadBefore), new Action<ShopDisplayEntityData>(this.OnShopDisplayLoaded), new Action<string>(this.OnShopDisplayError));
  }

  private void OnShopDisplayLoadBefore()
  {
    if (this._currentShopData == null)
      return;
    this._manager.UnmarkAsDisplayed(this._currentShopData.ResID);
    this._currentShopData?.Recycle();
    this._currentShopData = (ShopDisplayEntityData) null;
  }

  private void OnShopDisplayLoaded(ShopDisplayEntityData shopDisplayData)
  {
    this._currentShopData = shopDisplayData;
    this._manager.MarkAsDisplayed(shopDisplayData.ResID);
    if ((UnityEngine.Object) this._rawImage == (UnityEngine.Object) null || this._isDisposed)
    {
      this.ReleaseEntity();
    }
    else
    {
      this.SetCamera((BaseObject) shopDisplayData.GetBeObject);
      this.SetEntityPosition((BaseObject) shopDisplayData.GetBeObject);
      this.ResetRenderState();
      this.SetLuaCallBack(shopDisplayData.GetBeObject.gameObject);
    }
  }

  public void ResetRenderState()
  {
    if (this._currentShopData == null)
      return;
    this.SetRenderState();
    this.SetLightMap(this._currentShopData.GetBeObject.transform);
  }

  private void OnShopDisplayError(string message) => this.Dispose();

  public void ResetPrefabLightmapData() => this._currentShopData?.ResetLightmapData();

  public void Dispose()
  {
    this._isDisposed = true;
    this._onLoadedCallBack = (Action<GameObject>) null;
    this.ReleaseRenderTexture();
    this.ReleaseEntity();
    this._manager?.ClearAll();
  }

  public void Recycle()
  {
    this._isDisposed = true;
    this._onLoadedCallBack = (Action<GameObject>) null;
    this.ReleaseRenderTexture();
    this.ReleaseEntity();
  }

  private Vector2 CalculateRTSize()
  {
    return (UnityEngine.Object) this._rawImage == (UnityEngine.Object) null ? Vector2.zero : UGUITool.GetRTSize(this._rawImage.rectTransform);
  }

  private void SetRawImgSize()
  {
    if (!(bool) (UnityEngine.Object) this._rawImage)
      return;
    Vector2 rootUiSize = Singleton<UILayerManager>.instance.GetRootUISize();
    this._rawImage.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
    this._rawImage.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
    this._rawImage.rectTransform.anchoredPosition = Vector2.zero;
    float width = this._rawImage.rectTransform.rect.width;
    float height = this._rawImage.rectTransform.rect.height;
    if ((double) Mathf.Abs(rootUiSize.x - width) <= 0.5 && (double) Mathf.Abs(rootUiSize.y - height) <= 0.5)
      return;
    this._rawImage.rectTransform.sizeDelta = new Vector2(rootUiSize.x, rootUiSize.y);
  }

  private void SetCamera(BaseObject entity)
  {
    if (!(bool) (UnityEngine.Object) this._rawImage)
      return;
    if ((bool) (UnityEngine.Object) Singleton<CameraManager>.instance.MainCamera)
      TimelineManager.SetCinemachineBrainEnabled(false);
    Camera componentInChildren = entity.transform.GetComponentInChildren<Camera>();
    if (!(bool) (UnityEngine.Object) componentInChildren)
      return;
    componentInChildren.enabled = true;
    componentInChildren.gameObject.SafeAddComponent<SetCameraQuality>();
    componentInChildren.gameObject.SafeAddComponent<TextureQualityController>().uiCamera = true;
    this._renderCamera = componentInChildren;
    this._renderCamera.depth = 0.0f;
    this._renderCamera.targetTexture = this.RenderTexture;
    this._renderCameraList.Add(this._renderCamera);
    this._rawImage.SetAlpha(1f);
    this._rawImage.texture = (Texture) this.RenderTexture;
  }

  private void SetEntityPosition(BaseObject entity)
  {
    if (!(bool) (UnityEngine.Object) entity)
      return;
    entity.transform.position = new Vector3(800f, 800f, 800f);
  }

  private void SetLightMap(Transform entity)
  {
    if (!(bool) (UnityEngine.Object) entity)
      return;
    PrefabLightmapData componentInChildren = entity.GetComponentInChildren<PrefabLightmapData>();
    if (!(bool) (UnityEngine.Object) componentInChildren)
      return;
    componentInChildren.ReActive();
  }

  private void SetLuaCallBack(GameObject entity)
  {
    Action<GameObject> onLoadedCallBack = this._onLoadedCallBack;
    if (onLoadedCallBack != null)
      onLoadedCallBack(entity);
    this._onLoadedCallBack = (Action<GameObject>) null;
  }

  private void ReleaseEntity()
  {
    if (this._currentShopData == null)
      return;
    this._manager.UnmarkAsDisplayed(this._currentShopData.ResID);
    this._currentShopData.Recycle();
    this._currentShopData = (ShopDisplayEntityData) null;
  }

  private void ReleaseRenderTexture()
  {
    if ((bool) (UnityEngine.Object) this._renderCamera)
    {
      this._renderCamera.targetTexture = (RenderTexture) null;
      this._renderCamera = (Camera) null;
    }
    if (this._renderCameraList != null && this._renderCameraList.Count > 0)
    {
      for (int index = 0; index < this._renderCameraList.Count; ++index)
      {
        Camera renderCamera = this._renderCameraList[index];
        if ((bool) (UnityEngine.Object) renderCamera && !renderCamera.IsNull())
          renderCamera.targetTexture = (RenderTexture) null;
      }
      this._renderCameraList.Clear();
    }
    if ((bool) (UnityEngine.Object) this._mRenderTexture)
    {
      RenderTexture.ReleaseTemporary(this._mRenderTexture);
      this._mRenderTexture = (RenderTexture) null;
    }
    if (!(bool) (UnityEngine.Object) this._rawImage)
      return;
    this._rawImage = (RawImage) null;
  }

  public void SetRenderState() => RenderMachineMgr.EnterState(RenderStateType.ShopDisplayState);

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
}
