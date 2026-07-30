// Decompiled with JetBrains decompiler
// Type: UnityEngine.Rendering.Universal.URPRenderManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameOldBoy.Rendering;
using HBAO;
using Opsive.UltimateCharacterController.Game;
using System.Linq;
using System.Reflection;
using TPS.Lua;
using TPS.RunTime;
using UnityEngine.Experimental.Rendering.Universal;
using UnityGameFramework.Runtime;

#nullable disable
namespace UnityEngine.Rendering.Universal;

public class URPRenderManager : Singleton<URPRenderManager>
{
  private ScriptableRendererData[] m_RendererDataList;
  private UniversalRendererData _forwardRenderer;
  private UniversalRenderPipelineAsset urpAsset;
  private PostProcessData postProcessingObj;

  public override void Init()
  {
    this.urpAsset = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
    this.m_RendererDataList = (ScriptableRendererData[]) this.urpAsset.GetType().GetField("m_RendererDataList", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue((object) this.urpAsset);
    if (this.m_RendererDataList != null)
      this._forwardRenderer = (UniversalRendererData) this.m_RendererDataList[0];
    MonoEventManager.s_OnApplicationQuit += new ApplicationVoidCallback(this.ApplicationQuit);
    this.EnemyVFXEnable(false);
    this.ResetForwardRenderer();
    base.Init();
  }

  private void ApplicationQuit()
  {
    MonoEventManager.s_OnApplicationQuit -= new ApplicationVoidCallback(this.ApplicationQuit);
    this.UnInit();
  }

  public override void UnInit()
  {
    this.EnemyVFXEnable(false);
    this.DecalFeatureEnable(false);
    RenderPipelineAsset renderPipeline = QualitySettings.renderPipeline;
    this.m_RendererDataList = (ScriptableRendererData[]) renderPipeline.GetType().GetField("m_RendererDataList", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue((object) renderPipeline);
    if (this.m_RendererDataList != null)
      this._forwardRenderer = (UniversalRendererData) this.m_RendererDataList[0];
    base.UnInit();
  }

  public void CustomPostFeatureEnable(bool enabled)
  {
    CustomPostFeature customPostFeature = this._forwardRenderer.rendererFeatures.OfType<CustomPostFeature>().FirstOrDefault<CustomPostFeature>();
    if (!((Object) customPostFeature != (Object) null))
      return;
    customPostFeature.SetActive(enabled);
  }

  public void SetPostProcessingState(bool enable)
  {
    if (!(bool) (Object) this._forwardRenderer)
      return;
    if (!enable)
    {
      if ((bool) (Object) this._forwardRenderer.postProcessData)
      {
        this.postProcessingObj = this._forwardRenderer.postProcessData;
        this._forwardRenderer.postProcessData = (PostProcessData) null;
      }
    }
    else if (!(bool) (Object) this._forwardRenderer.postProcessData)
    {
      if (!(bool) (Object) this.postProcessingObj)
        this.postProcessingObj = UnityGameFramework.Runtime.GameEntry.GetComponent<RendererComponent>().postProcessData;
      this._forwardRenderer.postProcessData = this.postProcessingObj;
    }
    this._forwardRenderer.SetDirty();
  }

  public void DecalFeatureEnable(bool enable)
  {
    DecalRendererFeature decalRendererFeature = this._forwardRenderer.rendererFeatures.OfType<DecalRendererFeature>().FirstOrDefault<DecalRendererFeature>();
    if (!((Object) decalRendererFeature != (Object) null))
      return;
    decalRendererFeature.SetActive(enable);
  }

  public void SSPREnable(bool enable, float worldPosYFix = 0.0f, Color? col = null)
  {
    if (enable && !LuaCSharpBridgeUtil.UsePcAsset())
      enable = false;
    Color color = col ?? Color.gray;
    SSPRFeature ssprFeature = this._forwardRenderer.rendererFeatures.OfType<SSPRFeature>().FirstOrDefault<SSPRFeature>();
    if ((Object) ssprFeature != (Object) null)
      ssprFeature.SetActive(enable);
    if (!enable)
      return;
    ssprFeature.Settings.HorizontalReflectionPlaneHeightWS = worldPosYFix;
    ssprFeature.Settings.TintColor = color;
  }

  public void FrontHairShadow(bool enable)
  {
    global::FrontHairShadow frontHairShadow = this._forwardRenderer.rendererFeatures.OfType<global::FrontHairShadow>().FirstOrDefault<global::FrontHairShadow>();
    if (!((Object) frontHairShadow != (Object) null))
      return;
    frontHairShadow.SetActive(enable);
  }

  public void RealtimeDepthFeatureEnable(bool enable)
  {
    if (enable && !LuaCSharpBridgeUtil.UsePcAsset())
      enable = false;
    RealtimeDepthFeature realtimeDepthFeature = this._forwardRenderer.rendererFeatures.OfType<RealtimeDepthFeature>().FirstOrDefault<RealtimeDepthFeature>();
    if (!((Object) realtimeDepthFeature != (Object) null))
      return;
    realtimeDepthFeature.SetActive(enable);
  }

  public void Taa(bool enable)
  {
    TAA taa = this._forwardRenderer.rendererFeatures.OfType<TAA>().FirstOrDefault<TAA>();
    if (!((Object) taa != (Object) null))
      return;
    taa.SetActive(enable);
  }

  public void CharacterOutlineLayer(int level)
  {
    foreach (RenderObjects renderObjects in this._forwardRenderer.rendererFeatures.OfType<RenderObjects>())
    {
      if (!(renderObjects.name != "CharacterOutLineFeature") && (Object) renderObjects != (Object) null)
      {
        switch (level)
        {
          case -1:
            renderObjects.settings.filterSettings.LayerMask = (LayerMask) 0;
            continue;
          case 0:
            renderObjects.settings.filterSettings.LayerMask = (LayerMask) (1 << LayerManager.Character | 1 << LayerManager.SubCharacter);
            continue;
          default:
            renderObjects.settings.filterSettings.LayerMask = (LayerMask) ~(1 << LayerManager.UI | 1 << LayerManager.Water | 1 << LayerManager.Dialogue);
            continue;
        }
      }
    }
  }

  public void CustomCharacterVFXEnable(bool enable)
  {
    CharacterVFXFeature characterVfxFeature = this._forwardRenderer.rendererFeatures.OfType<CharacterVFXFeature>().FirstOrDefault<CharacterVFXFeature>();
    if (!((Object) characterVfxFeature != (Object) null))
      return;
    characterVfxFeature.SetActive(enable);
  }

  public void EnemyVFXEnable(bool enable)
  {
    EnemyVFXFeature enemyVfxFeature = this._forwardRenderer.rendererFeatures.OfType<EnemyVFXFeature>().FirstOrDefault<EnemyVFXFeature>();
    if (!((Object) enemyVfxFeature != (Object) null))
      return;
    enemyVfxFeature.SetActive(enable);
  }

  public void CharacterOutlineEnable(bool enable)
  {
    RenderObjects renderObjects = this._forwardRenderer.rendererFeatures.OfType<RenderObjects>().FirstOrDefault<RenderObjects>();
    if (!((Object) renderObjects != (Object) null))
      return;
    renderObjects.SetActive(enable);
  }

  public void HFeatureEnable(bool enable)
  {
    HBAOFeature hbaoFeature = this._forwardRenderer.rendererFeatures.OfType<HBAOFeature>().FirstOrDefault<HBAOFeature>();
    if (!((Object) hbaoFeature != (Object) null))
      return;
    hbaoFeature.SetActive(enable);
  }

  public void DecorateOutlineEnable(bool enable)
  {
    foreach (RenderObjects renderObjects in this._forwardRenderer.rendererFeatures.OfType<RenderObjects>())
    {
      if (renderObjects.name == "DecorateOutline")
      {
        renderObjects.SetActive(enable);
        break;
      }
    }
  }

  public void ResetForwardRenderer()
  {
    this.CharacterOutlineEnable(true);
    foreach (RenderObjects renderObjects in this._forwardRenderer.rendererFeatures.OfType<RenderObjects>())
    {
      if (renderObjects.name == "Opaque Character")
      {
        renderObjects.SetActive(true);
        break;
      }
    }
  }

  public void SetRenderScale(float renderScale)
  {
    if ((Object) this.urpAsset == (Object) null)
      return;
    renderScale = Mathf.Clamp(renderScale, 0.1f, 2f);
    this.urpAsset.renderScale = renderScale;
  }

  public void GrassDataFeatureEnable(bool enable)
  {
    GrassDataRendererFeature dataRendererFeature = this._forwardRenderer.rendererFeatures.OfType<GrassDataRendererFeature>().FirstOrDefault<GrassDataRendererFeature>();
    if (!((Object) dataRendererFeature != (Object) null))
      return;
    dataRendererFeature.SetActive(enable);
  }
}
