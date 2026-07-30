// Decompiled with JetBrains decompiler
// Type: Frame.Render.PrefabLightmapData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using AtmosphericHeightFog;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;



#nullable disable
namespace Frame.Render;

public class PrefabLightmapData : MonoBehaviour
{
  [HideInInspector]
  public static PrefabLightmapData currentLightMapData = (PrefabLightmapData) null;
  [HideInInspector]
  private static string currentSceneName = "";
  [Tooltip("各平台的光照贴图数据，如果为空则使用默认光照贴图")]
  public PrefabLightmapData.PlatformLightmapData[] platformLightmapData;
  [Tooltip("默认光照贴图资源路径")]
  public string[] defaultLightmapPaths;
  [Tooltip("默认方向光照贴图资源路径")]
  public string[] defaultLightmapDirPaths;
  public PrefabLightmapData.RendererInfo[] m_RendererInfo;
  public Texture2D[] m_Lightmaps;
  public Texture2D[] m_LightmapDirs;
  [ColorUsage(true, true)]
  public Color RimMcColor;
  public Material skyBox;
  public Texture cubemap;
  public AmbientMode ambientMode;
  [Range(0.0f, 10f)]
  public float ambientIntensity;
  [ColorUsage(false, true)]
  public Color ambientLight;
  [ColorUsage(false, true)]
  public Color skyColor;
  [ColorUsage(false, true)]
  public Color equatorColor;
  [ColorUsage(false, true)]
  public Color groundColor;
  public GameObject screenEffect;
  public LightMapType lightMapData;
  public bool Decal;
  public bool CustomPost;
  public bool SSPR;
  public float worldPosYFix;
  public Color ssrColor = new Color(0.5f, 0.5f, 0.5f, 1f);
  [Tooltip("启用或禁用草地渲染系统")]
  public bool GrassRendering;
  public float GrassSpacingLow = 0.6f;
  public int GrassMeshSubdivisionLow = 2;
  public float GrassMaxBufferCountLow = 0.5f;
  public float GrassDrawDistanceLow = 100f;
  public float GrassFullDensityDistanceLow = 30f;
  public float GrassDrawDistanceMedium = 120f;
  public float GrassFullDensityDistanceMedium = 50f;
  public float GrassSpacingMedium = 0.5f;
  public int GrassMeshSubdivisionMedium = 3;
  public float GrassMaxBufferCountMedium = 0.8f;
  public float GrassDrawDistanceHigh = 150f;
  public float GrassFullDensityDistanceHigh = 50f;
  public float GrassSpacingHigh = 0.4f;
  public int GrassMeshSubdivisionHigh = 5;
  public float GrassMaxBufferCountHigh = 1f;
  private EffectLevel _lastAppliedGrassLevel = EffectLevel.High;
  protected bool isInit;
  private bool _isDisposed;
  private PrefabLightmapData.PlatformType _currentPlatform;
  private PrefabLightmapData.PlatformLightmapData _currentPlatformData;
  private Texture2D[] _cachedLightmaps;
  private Texture2D[] _cachedLightmapDirs;
  private PrefabLightmapData.RendererInfo[] _cachedRendererInfos;
  private Texture _cubeMap;
  private float _ambientIntensity;
  private AmbientMode _ambientMode;
  private Color _ambientLight;
  private Color _skyColor;
  private Color _equatorColor;
  private Color _groundColor;
  private readonly Color Normal = new Color(0.0f, 0.0f, 0.0f, 0.0f);
  private readonly Color DefaultRimColor = new Color(0.0f, 0.8f, 1.1f, 1f);
  private HeightFogGlobal _default;
  private UniversalRendererData _forwardRenderer;

  private void Awake()
  {
    this._currentPlatform = this.DeterminePlatform();
    this.PreloadPlatformData();
    if (this.lightMapData != LightMapType.Null)
    {
      RenderMachineMgr.RegisterLightMap(this.lightMapData, this);
      RenderStateType renderStateType = RenderMachineMgr.LightMapType2RenderState(this.lightMapData);
      StateBase activeState = RenderMachineMgr.activeState;
      if ((activeState != null ? (activeState.renderStateType == renderStateType ? 1 : 0) : 0) == 0)
      {
        StateBase nextState = RenderMachineMgr.nextState;
        if ((nextState != null ? (nextState.renderStateType == renderStateType ? 1 : 0) : 0) == 0)
          return;
      }
      this.Init();
    }
    else
      this.Init();
  }

  private void OnDestroy() => this.Dispose();

  public virtual void Init()
  {
    if (!this.CanBeActiveMapData())
      return;
    PrefabLightmapData.currentLightMapData = this;
    this.isInit = true;
    PrefabLightmapData.currentSceneName = SceneManager.GetActiveScene().name;
    this.InitLightMap();
    this.InitSkyBox();
    this.InitFog();
    this.InitCubeMap();
    this.InitPlayerRimMcColor();
    this.InitSceenEffect();
    this.InitDecal();
    this.InitSSRP();
    this.InitCustomPost();
    this.InitGrassRendering();
  }

  public void ReActive()
  {
    if (!this.CanBeActiveMapData())
      return;
    if (!this.isInit)
    {
      this.Init();
    }
    else
    {
      string name = SceneManager.GetActiveScene().name;
      if (this.Equals((object) PrefabLightmapData.currentLightMapData) && PrefabLightmapData.currentSceneName == name)
        return;
      PrefabLightmapData.currentSceneName = name;
      PrefabLightmapData.currentLightMapData = this;
      this.InitLightMap();
      this.InitSceenEffect();
      this.InitSkyBox();
      this.InitCubeMap();
      this.InitPlayerRimMcColor();
      this.InitDecal();
      this.InitSSRP();
      this.InitCustomPost();
      this.InitGrassRendering();
    }
  }

  public virtual bool CanBeActiveMapData() => true;

  public void UnInit()
  {
    Singleton<QualityManager>.GetInstance().DecalFeatureEnable(false);
    Singleton<URPRenderManager>.GetInstance().CustomPostFeatureEnable(false);
    Singleton<QualityManager>.GetInstance().SSPREnable(false);
    this.isInit = false;
  }

  public void ChangeSkyboxMatProperty(string propertyName, float value, float lerpTime)
  {
    if ((UnityEngine.Object) this.skyBox == (UnityEngine.Object) null || !this.skyBox.HasProperty(propertyName))
      return;
    if ((double) lerpTime <= 0.0)
    {
      this.skyBox.SetFloat(propertyName, value);
    }
    else
    {
      float oldVal = this.skyBox.GetFloat(propertyName);
      TweenSettingsExtensions.SetAutoKill<TweenerCore<float, float, FloatOptions>>(DOTween.To((DOGetter<float>) (() => oldVal), (DOSetter<float>) (x => this.skyBox.SetFloat(propertyName, x)), value, lerpTime), true);
    }
  }

  public void SetAmbientParameter(Texture cubemap, AmbientMode ambientMode, float ambientIntensity)
  {
    RenderSettings.customReflection = cubemap;
    RenderSettings.ambientMode = ambientMode;
    RenderSettings.ambientIntensity = ambientIntensity;
    this._cubeMap = cubemap;
    this._ambientIntensity = ambientIntensity;
    this._ambientMode = ambientMode;
  }

  public void SetAmbientParameter(Texture cubemap, AmbientMode ambientMode, Color ambientLight)
  {
    RenderSettings.customReflection = cubemap;
    RenderSettings.ambientMode = ambientMode;
    RenderSettings.ambientLight = ambientLight;
    this._cubeMap = cubemap;
    this._ambientMode = ambientMode;
    this._ambientLight = ambientLight;
  }

  public void SetAmbientParameter(
    Texture cubemap,
    AmbientMode ambientMode,
    Color skyColor,
    Color equatorColor,
    Color groundColor)
  {
    RenderSettings.customReflection = cubemap;
    RenderSettings.ambientMode = ambientMode;
    RenderSettings.ambientSkyColor = skyColor;
    RenderSettings.ambientEquatorColor = equatorColor;
    RenderSettings.ambientGroundColor = groundColor;
    this._cubeMap = cubemap;
    this._ambientMode = ambientMode;
    this._skyColor = skyColor;
    this._equatorColor = equatorColor;
    this._groundColor = groundColor;
  }

  private void PreloadPlatformData()
  {
    if (this.platformLightmapData != null && this.platformLightmapData.Length != 0)
    {
      foreach (PrefabLightmapData.PlatformLightmapData platformLightmapData in this.platformLightmapData)
      {
        if (platformLightmapData != null && platformLightmapData.platform == this._currentPlatform)
        {
          this._currentPlatformData = platformLightmapData;
          break;
        }
      }
    }
    if (this._currentPlatformData != null || this.platformLightmapData == null)
      return;
    foreach (PrefabLightmapData.PlatformLightmapData platformLightmapData in this.platformLightmapData)
    {
      if (platformLightmapData != null && platformLightmapData.platform == PrefabLightmapData.PlatformType.Default)
      {
        this._currentPlatformData = platformLightmapData;
        break;
      }
    }
  }

  private PrefabLightmapData.PlatformType DeterminePlatform() => PrefabLightmapData.PlatformType.PC;

  private PrefabLightmapData.RendererInfo[] GetPlatformRendererInfos()
  {
    if (this._cachedRendererInfos != null && this._cachedRendererInfos.Length != 0)
      return this._cachedRendererInfos;
    if (this._currentPlatformData != null && this._currentPlatformData.rendererInfos != null && this._currentPlatformData.rendererInfos.Length != 0)
    {
      this._cachedRendererInfos = this._currentPlatformData.rendererInfos;
      return this._cachedRendererInfos;
    }
    this._cachedRendererInfos = this.m_RendererInfo;
    return this._cachedRendererInfos;
  }

  private Texture2D[] GetPlatformLightmaps()
  {
    if (this._cachedLightmaps != null && this._cachedLightmaps.Length != 0)
      return this._cachedLightmaps;
    if (this._currentPlatformData != null)
    {
      if (this._currentPlatformData.lightmaps != null && this._currentPlatformData.lightmaps.Length != 0)
      {
        this._cachedLightmaps = this._currentPlatformData.lightmaps;
        return this._cachedLightmaps;
      }
      if (this._currentPlatformData.lightmapPaths != null && this._currentPlatformData.lightmapPaths.Length != 0)
      {
        this._currentPlatformData.lightmaps = this.LoadTexturesFromPaths(this._currentPlatformData.lightmapPaths);
        if (this._currentPlatformData.lightmaps != null && this._currentPlatformData.lightmaps.Length != 0)
        {
          this._cachedLightmaps = this._currentPlatformData.lightmaps;
          return this._cachedLightmaps;
        }
      }
    }
    if (this.defaultLightmapPaths != null && this.defaultLightmapPaths.Length != 0)
    {
      this._cachedLightmaps = this.LoadTexturesFromPaths(this.defaultLightmapPaths);
      if (this._cachedLightmaps != null && this._cachedLightmaps.Length != 0)
        return this._cachedLightmaps;
    }
    this._cachedLightmaps = this.m_Lightmaps;
    return this._cachedLightmaps;
  }

  private Texture2D[] GetPlatformLightmapDirs()
  {
    if (this._cachedLightmapDirs != null && this._cachedLightmapDirs.Length != 0)
      return this._cachedLightmapDirs;
    if (this._currentPlatformData != null)
    {
      if (this._currentPlatformData.lightmapDirs != null && this._currentPlatformData.lightmapDirs.Length != 0)
      {
        this._cachedLightmapDirs = this._currentPlatformData.lightmapDirs;
        return this._cachedLightmapDirs;
      }
      if (this._currentPlatformData.lightmapDirPaths != null && this._currentPlatformData.lightmapDirPaths.Length != 0)
      {
        this._currentPlatformData.lightmapDirs = this.LoadTexturesFromPaths(this._currentPlatformData.lightmapDirPaths);
        if (this._currentPlatformData.lightmapDirs != null && this._currentPlatformData.lightmapDirs.Length != 0)
        {
          this._cachedLightmapDirs = this._currentPlatformData.lightmapDirs;
          return this._cachedLightmapDirs;
        }
      }
    }
    if (this.defaultLightmapDirPaths != null && this.defaultLightmapDirPaths.Length != 0)
    {
      this._cachedLightmapDirs = this.LoadTexturesFromPaths(this.defaultLightmapDirPaths);
      if (this._cachedLightmapDirs != null && this._cachedLightmapDirs.Length != 0)
        return this._cachedLightmapDirs;
    }
    this._cachedLightmapDirs = this.m_LightmapDirs;
    return this._cachedLightmapDirs;
  }

  private Texture2D[] LoadTexturesFromPaths(string[] paths)
  {
    if (paths == null || paths.Length == 0)
      return (Texture2D[]) null;
    List<Texture2D> texture2DList = new List<Texture2D>();
    foreach (string path in paths)
    {
      if (!string.IsNullOrEmpty(path))
      {
        try
        {
          Texture2D texture2D = ResourceManager.LoadAssetSync<Texture2D>(path);
          if ((UnityEngine.Object) texture2D != (UnityEngine.Object) null)
            texture2DList.Add(texture2D);
          else
            Debug.LogWarning((object) ("无法加载光照贴图: " + path));
        }
        catch (Exception ex)
        {
          Debug.LogError((object) $"加载光照贴图出错: {path}, 错误: {ex.Message}");
        }
      }
    }
    return texture2DList.Count <= 0 ? (Texture2D[]) null : texture2DList.ToArray();
  }

  private void InitLightMap()
  {
    try
    {
      this.InternalInitLightMap();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"初始化光照贴图出错: {ex.Message}\n{ex.StackTrace}");
    }
  }

  private void InternalInitLightMap()
  {
    PrefabLightmapData.RendererInfo[] platformRendererInfos = this.GetPlatformRendererInfos();
    if (platformRendererInfos == null || platformRendererInfos.Length == 0)
    {
      Debug.LogWarning((object) "没有找到可用的渲染器信息");
    }
    else
    {
      Texture2D[] platformLightmaps = this.GetPlatformLightmaps();
      Texture2D[] platformLightmapDirs = this.GetPlatformLightmapDirs();
      if (platformLightmaps == null || platformLightmaps.Length == 0)
      {
        Debug.LogWarning((object) "没有找到可用的光照贴图");
      }
      else
      {
        LightmapData[] lightmapDataArray1 = new LightmapData[0];
        int[] lightmapOffsetIndex = new int[platformLightmaps.Length];
        int length = lightmapDataArray1.Length;
        List<LightmapData> lightmapDataList = new List<LightmapData>();
        for (int index1 = 0; index1 < platformLightmaps.Length; ++index1)
        {
          bool flag = false;
          for (int index2 = 0; index2 < lightmapDataArray1.Length; ++index2)
          {
            if ((UnityEngine.Object) platformLightmaps[index1] == (UnityEngine.Object) lightmapDataArray1[index2].lightmapColor)
            {
              flag = true;
              lightmapOffsetIndex[index1] = index2;
            }
          }
          if (!flag)
          {
            lightmapOffsetIndex[index1] = length;
            LightmapData lightmapData = new LightmapData();
            lightmapData.lightmapColor = platformLightmaps[index1];
            if (platformLightmapDirs != null && index1 < platformLightmapDirs.Length)
              lightmapData.lightmapDir = platformLightmapDirs[index1];
            lightmapDataList.Add(lightmapData);
            ++length;
          }
        }
        PrefabLightmapData.ApplyRendererInfo(platformRendererInfos, lightmapOffsetIndex);
        LightmapData[] lightmapDataArray2 = new LightmapData[length];
        lightmapDataArray1.CopyTo((Array) lightmapDataArray2, 0);
        lightmapDataList.ToArray().CopyTo((Array) lightmapDataArray2, lightmapDataArray1.Length);
        LightmapSettings.lightmapsMode = platformLightmapDirs == null ? LightmapsMode.NonDirectional : LightmapsMode.CombinedDirectional;
        LightmapSettings.lightmaps = lightmapDataArray2;
      }
    }
  }

  protected virtual void InitSkyBox()
  {
    Singleton<CutSceneManager>.GetInstance().SetSkyBox(this.skyBox);
  }

  protected virtual void InitFog()
  {
    if (QualityManager.EffectLevel == EffectLevel.Low)
      this.CloseRoomFog();
    else
      this.OpenRoomFog();
  }

  public HeightFogGlobal DefaultFogGlobal
  {
    get
    {
      if ((UnityEngine.Object) this._default == (UnityEngine.Object) null)
        this._default = this.GetComponentInChildren<HeightFogGlobal>();
      return this._default;
    }
  }

  public void CloseRoomFog()
  {
    if (this._default == null)
      this._default = this.GetComponentInChildren<HeightFogGlobal>();
    if (!(bool) (UnityEngine.Object) this._default)
      return;
    ((Component) this._default).gameObject.SetActive(false);
  }

  public void OpenRoomFog()
  {
    if (!(bool) (UnityEngine.Object) this._default)
      return;
    ((Component) this._default).gameObject.SetActive(true);
  }

  private void InitCubeMap()
  {
    switch (this.ambientMode)
    {
      case AmbientMode.Skybox:
        this.SetAmbientParameter(this.cubemap, this.ambientMode, this.ambientIntensity);
        break;
      case AmbientMode.Trilight:
        this.SetAmbientParameter(this.cubemap, this.ambientMode, this.skyColor, this.equatorColor, this.groundColor);
        break;
      case AmbientMode.Flat:
        this.SetAmbientParameter(this.cubemap, this.ambientMode, this.ambientLight);
        break;
    }
  }

  private void InitPlayerRimMcColor()
  {
    Color color = this.RimMcColor;
    if (color == this.Normal)
      color = this.DefaultRimColor;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Color>("ChangeCharacterRimMCColor", color);
  }

  private void InitSceenEffect()
  {
    if (!(bool) (UnityEngine.Object) this.screenEffect)
      return;
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
    {
      Camera main = Camera.main;
      if (!(bool) (UnityEngine.Object) main)
      {
        LogManager.LogError("Dont Find Camera.main");
      }
      else
      {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.screenEffect);
        gameObject.transform.SetParent(main.transform);
        gameObject.transform.localPosition = Vector3.zero;
      }
    }
    else
    {
      if (Singleton<MapManager>.instance.activeRoom == null)
        return;
      GameObject screenEfx = Singleton<MapManager>.instance.activeRoom.screenEfx;
      if ((bool) (UnityEngine.Object) screenEfx && screenEfx.name == this.screenEffect.name)
        return;
      GameObject efxObj = UnityEngine.Object.Instantiate<GameObject>(this.screenEffect);
      efxObj.name = efxObj.name.Replace("(Clone)", string.Empty);
      Singleton<MapManager>.instance.activeRoom.SetRoomScreenEfx(efxObj);
    }
  }

  private void InitSSRP()
  {
    Singleton<URPRenderManager>.GetInstance().SSPREnable(this.SSPR, this.worldPosYFix, new Color?(this.ssrColor));
  }

  private void InitDecal()
  {
    Singleton<QualityManager>.GetInstance().DecalFeatureEnable(this.Decal);
  }

  private void InitCustomPost()
  {
    Singleton<QualityManager>.GetInstance().CustomPostFeatureEnable(this.CustomPost);
  }

  private void InitGrassRendering()
  {
    Singleton<URPRenderManager>.GetInstance().GrassDataFeatureEnable(this.GrassRendering);
    if (!this.GrassRendering)
      return;
    InfiniteGrassRenderer grassRenderer = InfiniteGrassRenderer.instance;
    if ((UnityEngine.Object) grassRenderer == (UnityEngine.Object) null)
      grassRenderer = UnityEngine.Object.FindObjectOfType<InfiniteGrassRenderer>();
    if ((UnityEngine.Object) grassRenderer == (UnityEngine.Object) null)
      Debug.LogWarning((object) "PrefabLightmapData.InitGrassRendering: 未找到 InfiniteGrassRenderer 实例，无法设置草地质量参数。");
    else
      this.ApplyGrassQuality(grassRenderer);
  }

  private void ApplyGrassQuality(InfiniteGrassRenderer grassRenderer)
  {
    switch (QualityManager.EffectLevel)
    {
      case EffectLevel.Low:
        grassRenderer.drawDistance = this.GrassDrawDistanceLow;
        grassRenderer.fullDensityDistance = this.GrassFullDensityDistanceLow;
        grassRenderer.spacing = this.GrassSpacingLow;
        grassRenderer.grassMeshSubdivision = this.GrassMeshSubdivisionLow;
        grassRenderer.maxBufferCount = this.GrassMaxBufferCountLow;
        break;
      case EffectLevel.Middle:
        grassRenderer.drawDistance = this.GrassDrawDistanceMedium;
        grassRenderer.fullDensityDistance = this.GrassFullDensityDistanceMedium;
        grassRenderer.spacing = this.GrassSpacingMedium;
        grassRenderer.grassMeshSubdivision = this.GrassMeshSubdivisionMedium;
        grassRenderer.maxBufferCount = this.GrassMaxBufferCountMedium;
        break;
      case EffectLevel.High:
        grassRenderer.drawDistance = this.GrassDrawDistanceHigh;
        grassRenderer.fullDensityDistance = this.GrassFullDensityDistanceHigh;
        grassRenderer.spacing = this.GrassSpacingHigh;
        grassRenderer.grassMeshSubdivision = this.GrassMeshSubdivisionHigh;
        grassRenderer.maxBufferCount = this.GrassMaxBufferCountHigh;
        break;
      default:
        grassRenderer.drawDistance = this.GrassDrawDistanceMedium;
        grassRenderer.fullDensityDistance = this.GrassFullDensityDistanceMedium;
        grassRenderer.spacing = this.GrassSpacingMedium;
        grassRenderer.grassMeshSubdivision = this.GrassMeshSubdivisionMedium;
        grassRenderer.maxBufferCount = this.GrassMaxBufferCountMedium;
        break;
    }
    this._lastAppliedGrassLevel = QualityManager.EffectLevel;
  }

  private void Update()
  {
    if (!this.isInit || !this.GrassRendering || this._lastAppliedGrassLevel == QualityManager.EffectLevel)
      return;
    InfiniteGrassRenderer grassRenderer = InfiniteGrassRenderer.instance ?? UnityEngine.Object.FindObjectOfType<InfiniteGrassRenderer>();
    if ((UnityEngine.Object) grassRenderer != (UnityEngine.Object) null)
      this.ApplyGrassQuality(grassRenderer);
    else
      Debug.LogWarning((object) "PrefabLightmapData.Update: 未找到 InfiniteGrassRenderer 实例，无法更新草地质量参数。");
  }

  private static void ApplyRendererInfo(
    PrefabLightmapData.RendererInfo[] infos,
    int[] lightmapOffsetIndex)
  {
    if (infos == null || lightmapOffsetIndex == null)
      return;
    for (int index = 0; index < infos.Length; ++index)
    {
      PrefabLightmapData.RendererInfo info = infos[index];
      if (!((UnityEngine.Object) info.renderer == (UnityEngine.Object) null))
      {
        info.renderer.gameObject.isStatic = false;
        info.renderer.lightmapIndex = lightmapOffsetIndex[info.lightmapIndex];
        info.renderer.lightmapScaleOffset = info.lightmapOffsetScale;
        info.renderer.gameObject.isStatic = true;
      }
    }
  }

  protected virtual void Dispose()
  {
    int num = this._cachedLightmaps == null ? 0 : (this._cachedLightmaps == this.m_Lightmaps ? 1 : 0);
    bool flag = this._cachedLightmapDirs != null && this._cachedLightmapDirs == this.m_LightmapDirs;
    if (num == 0)
      this.UnloadTextures(this._cachedLightmaps);
    if (!flag)
      this.UnloadTextures(this._cachedLightmapDirs);
    this._cachedLightmaps = (Texture2D[]) null;
    this._cachedLightmapDirs = (Texture2D[]) null;
    this._cachedRendererInfos = (PrefabLightmapData.RendererInfo[]) null;
    this.m_Lightmaps = (Texture2D[]) null;
    this.m_LightmapDirs = (Texture2D[]) null;
    this.cubemap = (Texture) null;
    this._currentPlatformData = (PrefabLightmapData.PlatformLightmapData) null;
  }

  private void UnloadTextures(Texture2D[] textures)
  {
    if (textures == null)
      return;
    foreach (Texture2D texture in textures)
    {
      if ((UnityEngine.Object) texture != (UnityEngine.Object) null)
      {
        try
        {
          ResourceManager.UnloadAsset((object) texture);
        }
        catch (Exception ex)
        {
          Debug.LogError((object) $"卸载贴图资源出错: {texture.name}, {ex.Message}");
        }
      }
    }
  }

  public enum PlatformType
  {
    Default,
    PC,
    Mobile,
    Console,
  }

  [Serializable]
  public class PlatformLightmapData
  {
    public PrefabLightmapData.PlatformType platform;
    [Tooltip("光照贴图资源路径")]
    public string[] lightmapPaths;
    [Tooltip("方向光照贴图资源路径")]
    public string[] lightmapDirPaths;
    public PrefabLightmapData.RendererInfo[] rendererInfos;
    [NonSerialized]
    public Texture2D[] lightmaps;
    [NonSerialized]
    public Texture2D[] lightmapDirs;
  }

  [Serializable]
  public struct RendererInfo
  {
    public UnityEngine.Renderer renderer;
    public int lightmapIndex;
    public int lightmapDir;
    public Vector4 lightmapOffsetScale;
  }
}
