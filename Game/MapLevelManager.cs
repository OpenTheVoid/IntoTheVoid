// Decompiled with JetBrains decompiler
// Type: MapLevelManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
public class MapLevelManager : MonoBehaviour
{
  public Camera mapCamera;
  [SerializeField]
  private float cameraMinX;
  [SerializeField]
  private float cameraMaxX;
  [SerializeField]
  private float cameraMinZ;
  [SerializeField]
  private float cameraMaxZ;
  [SerializeField]
  private float Inertia = GameConfigUtilities.CityMapInertia[0];
  [SerializeField]
  private MapMovementType MovementType = (MapMovementType) GameConfigUtilities.CityMapMovementType[0];
  [SerializeField]
  private float Elasticity = GameConfigUtilities.CityMapMovementType[1];
  [SerializeField]
  private float moveOffset = 2f;
  [SerializeField]
  private float defaultView = 75f;
  [SerializeField]
  private float CityMapViewSpeed = 7f;
  [SerializeField]
  private float minCameraView = (float) GameConfigUtilities.CityMapView[0];
  [SerializeField]
  private float maxCameraView = (float) GameConfigUtilities.CityMapView[1];
  [SerializeField]
  private float rotationSpeed = 1f;
  [SerializeField]
  private float minCameraRotationX = (float) GameConfigUtilities.CityMapCarmeraRotationX[0];
  [SerializeField]
  private float maxCameraRotationX = (float) GameConfigUtilities.CityMapCarmeraRotationX[1];
  [SerializeField]
  private float minCameraY = GameConfigUtilities.CityMapCarmeraY[0];
  [SerializeField]
  private float maxCameraY = GameConfigUtilities.CityMapCarmeraY[1];
  private float defaultCameraY;
  private Volume levelVolume;
  [SerializeField]
  private float volumeTime;
  private LensDistortion _lensDistortion;
  private Vignette _vignette;
  private MapInputProcessor mapInputProcessor;
  private MapMover mapMover;
  private CameraMover cameraMover;
  private GameObject mapObj;
  public MapLineGenerator MapLineGenerator;
  private MapMoveConf MoveConf;
  private Color initialColor = Color.black;
  private Color targetColor = Color.white;
  private float cameraPosX;
  private float cameraPosZ;

  private void Awake()
  {
    GameObject gameObject1 = new GameObject("MapCamera");
    gameObject1.transform.SetParent(this.transform);
    gameObject1.transform.localPosition = new Vector3(0.0f, 200f, 0.0f);
    this.mapCamera = gameObject1.SafeAddComponent<Camera>();
    UniversalAdditionalCameraData additionalCameraData = this.mapCamera.gameObject.SafeAddComponent<UniversalAdditionalCameraData>();
    this.mapCamera.cullingMask = 1 << LayerManager.WorldMap;
    LayerMask layerMask = (LayerMask) (1 << LayerManager.WorldMap);
    additionalCameraData.volumeLayerMask = layerMask;
    this.mapCamera.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
    this.mapCamera.gameObject.CustomActive(false);
    this.defaultCameraY = this.mapCamera.transform.localPosition.y;
    this.cameraMinX = GameConfigUtilities.CityMapCarmeraX[0];
    this.cameraMaxX = GameConfigUtilities.CityMapCarmeraX[1];
    this.cameraMinZ = GameConfigUtilities.CityMapCarmeraZ[0];
    this.cameraMaxZ = GameConfigUtilities.CityMapCarmeraZ[1];
    this.levelVolume = this.transform.Find("GlobalVolume")?.GetComponent<Volume>();
    this.volumeTime = 0.2f;
    this.mapObj = this.transform.Find("Map").gameObject;
    GameObject gameObject2 = this.mapObj.transform.Find("Plane").gameObject;
    if ((Object) gameObject2.GetComponent<MeshCollider>() == (Object) null)
      gameObject2.AddComponent<MeshCollider>().sharedMesh = gameObject2.GetComponent<MeshFilter>().mesh;
    MapPCInput mapPcInput = new MapPCInput();
    this.mapInputProcessor = new MapInputProcessor(gameObject1, (IMapInput) mapPcInput);
    this.MoveConf = new MapMoveConf()
    {
      CityMapCameraX = (this.cameraMinX, this.cameraMaxX),
      CityMapCameraZ = (this.cameraMinZ, this.cameraMaxZ),
      CameraViewRange = (this.minCameraView, this.maxCameraView),
      CameraRotationXRange = (this.minCameraRotationX, this.maxCameraRotationX),
      RotationSpeed = this.rotationSpeed,
      Inertia = this.Inertia,
      MovementType = this.MovementType,
      Elasticity = this.Elasticity,
      CityMapViewSpeed = this.CityMapViewSpeed,
      CityMapCameraY = (this.minCameraY, this.maxCameraY)
    };
    this.mapInputProcessor.CanOperateOverUI = true;
    this.mapMover = new MapMover(this.mapObj, this.mapInputProcessor, this.MoveConf);
    this.cameraMover = new CameraMover(gameObject1, this.mapMover, this.mapInputProcessor, this.MoveConf);
    this.MapLineGenerator = new MapLineGenerator(this.transform.Find("Roads2").gameObject);
  }

  public void DontDragMapOverUI()
  {
    if (this.mapInputProcessor == null)
      return;
    this.mapInputProcessor.CanOperateOverUI = false;
  }

  private void Update()
  {
    this.mapInputProcessor.TickScrollEvent();
    this.mapInputProcessor.TickBtnEvent();
    this.mapMover.Tick();
  }

  public void SetMapEntityView(bool bActive, bool isPlayingDialogue = false)
  {
    if (!((Object) this.mapCamera != (Object) null))
      return;
    if (bActive)
    {
      this.mapCamera.gameObject.CustomActive(true);
      Singleton<CameraManager>.instance.AddCameraToStack(this.mapCamera, 0);
    }
    else
      Singleton<CameraManager>.instance.RmvCameraToStack(this.mapCamera);
    Singleton<URPRenderManager>.GetInstance().CustomPostFeatureEnable(bActive);
    Singleton<URPRenderManager>.GetInstance().DecalFeatureEnable(bActive);
    if (!bActive)
      this.mapMover.KillTween();
    if (isPlayingDialogue)
      return;
    this.ResetMapCameraView();
  }

  public void SetMapCameraFocus(GameObject targetObj)
  {
    if ((Object) targetObj == (Object) null)
      return;
    Vector3 position = targetObj.transform.position;
    UnityEngine.Plane plane = new UnityEngine.Plane(Vector3.up, position);
    Rect pixelRect = this.mapCamera.pixelRect;
    Vector3 pos = new Vector3(pixelRect.x + pixelRect.width / 2f, pixelRect.y + pixelRect.height / 2f, 0.0f);
    pos -= new Vector3(300f, 0.0f, 0.0f);
    Ray ray = this.mapCamera.ScreenPointToRay(pos);
    float enter;
    if (!plane.Raycast(ray, out enter))
      return;
    Vector3 point = ray.GetPoint(enter);
    this.mapMover.DotweenSetMapPosWithinBound((this.mapObj.transform.position - (position - point)) with
    {
      y = 0.0f
    }, 0.5f);
  }

  public void SetMapCameraFocus(Vector3 targetPos, Vector3 offset, float duration = 0.5f)
  {
    UnityEngine.Plane plane = new UnityEngine.Plane(Vector3.up, targetPos);
    Rect pixelRect = this.mapCamera.pixelRect;
    Ray ray = this.mapCamera.ScreenPointToRay(new Vector3(pixelRect.x + pixelRect.width / 2f, pixelRect.y + pixelRect.height / 2f, 0.0f) - offset);
    float enter;
    if (!plane.Raycast(ray, out enter))
      return;
    Vector3 point = ray.GetPoint(enter);
    this.mapMover.DotweenSetMapPosWithinBound((this.mapObj.transform.position - (targetPos - point)) with
    {
      y = 0.0f
    }, duration);
  }

  private Vector3 ConvertToWorldToLocal(Vector3 worldPosition)
  {
    return this.mapCamera.transform.parent.InverseTransformPoint(worldPosition);
  }

  public void ResetMapCameraView()
  {
    if (!((Object) this.mapCamera != (Object) null))
      return;
    this.mapCamera.transform.localRotation = Quaternion.Euler((float) (((double) this.defaultView - (double) this.minCameraView) * ((double) this.maxCameraRotationX - (double) this.minCameraRotationX) / ((double) this.maxCameraView - (double) this.minCameraView)) + this.minCameraRotationX, 0.0f, 0.0f);
    this.mapCamera.fieldOfView = this.defaultView;
    this.mapCamera.transform.localPosition = new Vector3(0.0f, (float) (((double) this.defaultView - (double) this.minCameraView) / ((double) this.maxCameraView - (double) this.minCameraView) * ((double) this.maxCameraY - (double) this.minCameraY)) + this.minCameraY, 0.0f);
  }

  public void SetLevelVolumeEffect()
  {
    if ((Object) this.levelVolume == (Object) null)
    {
      GlobalEvent.DispatchEvent("ShowLevelNodeGroup");
      LogManager.LogError("[二级地图]Post-processing Volume not found!");
    }
    else
    {
      LensDistortion lensDistortion = this.GetOrAddEffect<LensDistortion>("[二级地图]LensDistortion component not found in the Post-processing Volume!");
      Vignette vignette = this.GetOrAddEffect<Vignette>("[二级地图]Vignette component not found in the Post-processing Volume!");
      ColorAdjustments colorAdjustments = this.GetOrAddEffect<ColorAdjustments>("[二级地图]ColorAdjustments component not found in the Post-processing Volume!");
      this.ActivateEffect((VolumeComponent) lensDistortion);
      this.ActivateEffect((VolumeComponent) vignette);
      this.ActivateEffect((VolumeComponent) colorAdjustments);
      Sequence sequence = DOTween.Sequence();
      if ((Object) colorAdjustments != (Object) null)
      {
        colorAdjustments.colorFilter.overrideState = true;
        colorAdjustments.colorFilter.value = this.initialColor;
        TweenSettingsExtensions.Join(sequence, (Tween) DOTween.To((DOGetter<Color>) (() => colorAdjustments.colorFilter.value), (DOSetter<Color>) (x => colorAdjustments.colorFilter.value = x), this.targetColor, this.volumeTime));
      }
      if ((Object) lensDistortion != (Object) null && (Object) vignette != (Object) null)
      {
        float initialV2 = 10f;
        TweenSettingsExtensions.Join(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(DOTween.To((DOGetter<float>) (() => initialV2), (DOSetter<float>) (v =>
        {
          lensDistortion.xMultiplier.value = v / 20f;
          lensDistortion.yMultiplier.value = v / 20f;
        }), 0.0f, this.volumeTime), Ease.Linear));
        float initialV1 = 10f;
        TweenSettingsExtensions.Join(sequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(DOTween.To((DOGetter<float>) (() => initialV1), (DOSetter<float>) (v => vignette.intensity.value = v), 0.4f, this.volumeTime / 2f), Ease.Linear));
        TweenSettingsExtensions.OnComplete<Sequence>(sequence, (TweenCallback) (() =>
        {
          GlobalEvent.DispatchEvent("ShowLevelNodeGroup");
          this.ResetLevelVolume();
        }));
      }
      else
        GlobalEvent.DispatchEvent("ShowLevelNodeGroup");
      TweenExtensions.Play<Sequence>(sequence);
    }
  }

  private T GetOrAddEffect<T>(string warningMessage) where T : VolumeComponent
  {
    T component;
    if (!this.levelVolume.profile.TryGet<T>(out component))
      component = this.levelVolume.profile.Add<T>();
    return component;
  }

  private void ActivateEffect(VolumeComponent effect)
  {
    if (!((Object) effect != (Object) null))
      return;
    effect.active = true;
  }

  private void ResetLevelVolume()
  {
    if ((Object) this._vignette != (Object) null)
      this._vignette.active = false;
    if ((Object) this._lensDistortion != (Object) null)
      this._lensDistortion.active = false;
    if (!this.levelVolume.profile.TryGet<ColorAdjustments>(out ColorAdjustments _))
      return;
    this.levelVolume.profile.Remove<ColorAdjustments>();
  }

  public Camera LuaGetMapCamera() => this.mapCamera;
}
