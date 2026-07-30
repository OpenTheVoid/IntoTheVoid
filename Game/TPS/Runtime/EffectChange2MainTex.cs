// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EffectChange2MainTex
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EffectChange2MainTex : MonoBehaviour
{
  private const string COLOR_TEXTURE_PROPERTY = "_MainTex1";
  public List<EffectChange2MainTex.BuffColorConfig> buffColorConfigs = new List<EffectChange2MainTex.BuffColorConfig>();
  private EffectChange2MainTexConfig.EffectBuffTag _currentActiveBuffTag;
  private bool _initialized;
  private Dictionary<string, Texture2D> _textureCache = new Dictionary<string, Texture2D>();
  private Dictionary<Renderer, MaterialPropertyBlock> _propertyBlocks = new Dictionary<Renderer, MaterialPropertyBlock>();
  private Dictionary<TrailRenderer, Material> _trailMaterials = new Dictionary<TrailRenderer, Material>();

  private void Awake() => this.InitializeMaterialReferences();

  private void InitializeMaterialReferences()
  {
    if (this._initialized)
      return;
    for (int index1 = 0; index1 < this.buffColorConfigs.Count; ++index1)
    {
      EffectChange2MainTex.BuffColorConfig buffColorConfig = this.buffColorConfigs[index1];
      for (int index2 = 0; index2 < buffColorConfig.colorConfigs.Count; ++index2)
      {
        EffectChange2MainTex.ColorChangeConfig colorConfig = buffColorConfig.colorConfigs[index2];
        if (!((UnityEngine.Object) colorConfig.targetObject == (UnityEngine.Object) null))
        {
          if (colorConfig.isTrail)
          {
            ParticleSystem component1 = colorConfig.targetObject.GetComponent<ParticleSystem>();
            TrailRenderer component2 = colorConfig.targetObject.GetComponent<TrailRenderer>();
            if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
            {
              colorConfig.particleSystem = component1;
              colorConfig.isParticleTrail = true;
              ParticleSystem.TrailModule trails = component1.trails;
              if ((trails).enabled)
              {
                Renderer component3 = ((Component) component1).GetComponent<Renderer>();
                if ((UnityEngine.Object) component3 != (UnityEngine.Object) null)
                {
                  colorConfig.renderer = component3;
                  Material[] sharedMaterials = component3.sharedMaterials;
                  colorConfig.originalMaterials = new Material[sharedMaterials.Length];
                  for (int index3 = 0; index3 < sharedMaterials.Length; ++index3)
                  {
                    colorConfig.originalMaterials[index3] = sharedMaterials[index3];
                    if ((UnityEngine.Object) sharedMaterials[index3] != (UnityEngine.Object) null && sharedMaterials[index3].HasProperty("_MainTex1") && (UnityEngine.Object) colorConfig.originalTexture == (UnityEngine.Object) null)
                      colorConfig.originalTexture = sharedMaterials[index3].GetTexture("_MainTex1") as Texture2D;
                  }
                }
              }
            }
            else if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
            {
              colorConfig.trailRenderer = component2;
              colorConfig.isParticleTrail = false;
              Material sharedMaterial = component2.sharedMaterial;
              if ((UnityEngine.Object) sharedMaterial != (UnityEngine.Object) null)
              {
                colorConfig.originalMaterial = sharedMaterial;
                if (sharedMaterial.HasProperty("_MainTex1"))
                  colorConfig.originalTexture = sharedMaterial.GetTexture("_MainTex1") as Texture2D;
              }
            }
          }
          else
          {
            Renderer component = colorConfig.targetObject.GetComponent<Renderer>();
            if (!((UnityEngine.Object) component == (UnityEngine.Object) null) && component.sharedMaterials.Length != 0)
            {
              foreach (Material sharedMaterial in component.sharedMaterials)
              {
                if (!((UnityEngine.Object) sharedMaterial == (UnityEngine.Object) null))
                {
                  colorConfig.renderer = component;
                  if (sharedMaterial.HasProperty("_MainTex1"))
                    colorConfig.originalTexture = sharedMaterial.GetTexture("_MainTex1") as Texture2D;
                }
              }
            }
            else
              continue;
          }
          buffColorConfig.colorConfigs[index2] = colorConfig;
        }
      }
      this.buffColorConfigs[index1] = buffColorConfig;
    }
    this._initialized = true;
  }

  public void ApplyColorChange(BuffTag buffTag)
  {
    EffectChange2MainTexConfig.EffectBuffTag effectBuffTag = this.ConvertToEffectBuffTag(buffTag);
    if (this._currentActiveBuffTag == effectBuffTag)
      return;
    if (!this._initialized)
      this.InitializeMaterialReferences();
    UniRx.Async.UniTaskExtensions.Forget(this.ApplyColorChangeAsync(effectBuffTag));
  }

  private EffectChange2MainTexConfig.EffectBuffTag ConvertToEffectBuffTag(BuffTag buffTag)
  {
    switch (buffTag)
    {
      case BuffTag.EffectTex1:
        return EffectChange2MainTexConfig.EffectBuffTag.EffectTex1;
      case BuffTag.EffectTex2:
        return EffectChange2MainTexConfig.EffectBuffTag.EffectTex2;
      case BuffTag.EffectTex3:
        return EffectChange2MainTexConfig.EffectBuffTag.EffectTex3;
      default:
        return EffectChange2MainTexConfig.EffectBuffTag.Null;
    }
  }

  private async UniTask ApplyColorChangeAsync(
    EffectChange2MainTexConfig.EffectBuffTag effectBuffTag)
  {
    this.ResetToOriginalTextures();
    if (effectBuffTag == EffectChange2MainTexConfig.EffectBuffTag.Null)
      ;
    else
    {
      EffectChange2MainTex.BuffColorConfig buffColorConfig = this.buffColorConfigs.FirstOrDefault<EffectChange2MainTex.BuffColorConfig>((Func<EffectChange2MainTex.BuffColorConfig, bool>) (config => config.effectBuffTag == effectBuffTag));
      if (buffColorConfig.colorConfigs == null)
        ;
      else if (buffColorConfig.colorConfigs.Count == 0)
        ;
      else
      {
        foreach (EffectChange2MainTex.ColorChangeConfig colorConfig1 in buffColorConfig.colorConfigs)
        {
          EffectChange2MainTex.ColorChangeConfig colorConfig = colorConfig1;
          string texturePath = EffectChange2MainTexConfig.TexturePathMap[colorConfig.textureName];
          Texture2D texture2D;
          if (!this._textureCache.TryGetValue(texturePath, out texture2D))
          {
            texture2D = await ResourceManager.LoadAssetsAsync<Texture2D>(texturePath);
            if ((UnityEngine.Object) texture2D != (UnityEngine.Object) null)
              this._textureCache[texturePath] = texture2D;
          }
          if ((UnityEngine.Object) texture2D != (UnityEngine.Object) null)
          {
            if (colorConfig.isTrail)
            {
              if (colorConfig.isParticleTrail && (UnityEngine.Object) colorConfig.particleSystem != (UnityEngine.Object) null)
              {
                ParticleSystem.TrailModule trails = colorConfig.particleSystem.trails;
                if ((trails).enabled && (UnityEngine.Object) colorConfig.renderer != (UnityEngine.Object) null)
                {
                  Material[] materials = colorConfig.renderer.materials;
                  bool flag = false;
                  for (int index = 0; index < materials.Length; ++index)
                  {
                    Material material = materials[index];
                    if ((UnityEngine.Object) material != (UnityEngine.Object) null && material.HasProperty("_MainTex1"))
                    {
                      material.SetTexture("_MainTex1", (Texture) texture2D);
                      flag = true;
                    }
                  }
                  if (flag)
                    colorConfig.renderer.materials = materials;
                }
              }
              else if ((UnityEngine.Object) colorConfig.trailRenderer != (UnityEngine.Object) null && (UnityEngine.Object) colorConfig.trailRenderer.material != (UnityEngine.Object) null && colorConfig.trailRenderer.material.HasProperty("_MainTex1"))
                colorConfig.trailRenderer.material.SetTexture("_MainTex1", (Texture) texture2D);
            }
            else
            {
              Renderer renderer = colorConfig.renderer;
              if (!((UnityEngine.Object) renderer == (UnityEngine.Object) null))
              {
                MaterialPropertyBlock properties;
                if (!this._propertyBlocks.TryGetValue(renderer, out properties))
                {
                  properties = new MaterialPropertyBlock();
                  this._propertyBlocks[renderer] = properties;
                }
                properties.SetTexture("_MainTex1", (Texture) texture2D);
                renderer.SetPropertyBlock(properties, 0);
              }
              else
                continue;
            }
          }
          texturePath = (string) null;
          colorConfig = new EffectChange2MainTex.ColorChangeConfig();
        }
        this._currentActiveBuffTag = effectBuffTag;
      }
    }
  }

  public void ResetToOriginalTextures()
  {
    if (!this._initialized)
      this.InitializeMaterialReferences();
    foreach (EffectChange2MainTex.BuffColorConfig buffColorConfig in this.buffColorConfigs)
    {
      foreach (EffectChange2MainTex.ColorChangeConfig colorConfig in buffColorConfig.colorConfigs)
      {
        if (colorConfig.isTrail)
        {
          if (colorConfig.isParticleTrail && (UnityEngine.Object) colorConfig.renderer != (UnityEngine.Object) null && colorConfig.originalMaterials != null)
          {
            Material[] materials = colorConfig.renderer.materials;
            bool flag = false;
            for (int index = 0; index < materials.Length && index < colorConfig.originalMaterials.Length; ++index)
            {
              if ((UnityEngine.Object) colorConfig.originalMaterials[index] != (UnityEngine.Object) null && (UnityEngine.Object) materials[index] != (UnityEngine.Object) null && materials[index].HasProperty("_MainTex1"))
              {
                if ((UnityEngine.Object) colorConfig.originalTexture != (UnityEngine.Object) null)
                  materials[index].SetTexture("_MainTex1", (Texture) colorConfig.originalTexture);
                flag = true;
              }
            }
            if (flag)
              colorConfig.renderer.materials = materials;
          }
          else if ((UnityEngine.Object) colorConfig.trailRenderer != (UnityEngine.Object) null)
          {
            MaterialPropertyBlock properties;
            if (!this._propertyBlocks.TryGetValue((Renderer) colorConfig.trailRenderer, out properties))
            {
              properties = new MaterialPropertyBlock();
              this._propertyBlocks[(Renderer) colorConfig.trailRenderer] = properties;
            }
            if ((UnityEngine.Object) colorConfig.originalTexture != (UnityEngine.Object) null)
            {
              properties.SetTexture("_MainTex1", (Texture) colorConfig.originalTexture);
              colorConfig.trailRenderer.SetPropertyBlock(properties, 0);
            }
            else
            {
              properties.Clear();
              colorConfig.trailRenderer.SetPropertyBlock(properties, 0);
            }
          }
        }
        else
        {
          Renderer renderer = colorConfig.renderer;
          if (!((UnityEngine.Object) renderer == (UnityEngine.Object) null))
          {
            MaterialPropertyBlock properties;
            if (!this._propertyBlocks.TryGetValue(renderer, out properties))
            {
              properties = new MaterialPropertyBlock();
              this._propertyBlocks[renderer] = properties;
            }
            if ((UnityEngine.Object) colorConfig.originalTexture != (UnityEngine.Object) null)
            {
              properties.SetTexture("_MainTex1", (Texture) colorConfig.originalTexture);
              renderer.SetPropertyBlock(properties, 0);
            }
            else
            {
              properties.Clear();
              renderer.SetPropertyBlock(properties, 0);
            }
          }
        }
      }
    }
    this._currentActiveBuffTag = EffectChange2MainTexConfig.EffectBuffTag.Null;
  }

  public void OnHide()
  {
    this.StopAllCoroutines();
    this.ResetToOriginalTextures();
  }

  private void OnDestroy()
  {
    foreach (KeyValuePair<TrailRenderer, Material> trailMaterial in this._trailMaterials)
    {
      if ((UnityEngine.Object) trailMaterial.Value != (UnityEngine.Object) null && (UnityEngine.Object) trailMaterial.Value != (UnityEngine.Object) trailMaterial.Key.sharedMaterial)
        UnityEngine.Object.DestroyImmediate((UnityEngine.Object) trailMaterial.Value);
    }
    this._trailMaterials.Clear();
    this._propertyBlocks.Clear();
    foreach (Texture2D asset in this._textureCache.Values)
    {
      if ((UnityEngine.Object) asset != (UnityEngine.Object) null)
        ResourceManager.UnloadAsset((object) asset);
    }
    this._textureCache.Clear();
  }

  public void RemoveInvalidObjects()
  {
    foreach (EffectChange2MainTex.BuffColorConfig buffColorConfig in this.buffColorConfigs)
      buffColorConfig.colorConfigs.RemoveAll((Predicate<EffectChange2MainTex.ColorChangeConfig>) (config =>
      {
        if ((UnityEngine.Object) config.targetObject == (UnityEngine.Object) null)
          return true;
        if (!config.isTrail)
          return (UnityEngine.Object) config.targetObject.GetComponent<Renderer>() == (UnityEngine.Object) null;
        if ((UnityEngine.Object) config.targetObject.GetComponent<TrailRenderer>() != (UnityEngine.Object) null)
          return false;
        ParticleSystem component = config.targetObject.GetComponent<ParticleSystem>();
        if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
          return true;
        ParticleSystem.TrailModule trails = component.trails;
        return !(trails).enabled;
      }));
    this.buffColorConfigs.RemoveAll((Predicate<EffectChange2MainTex.BuffColorConfig>) (config => config.colorConfigs.Count == 0));
  }

  private EffectChange2MainTex.TextureGroup GetTextureGroup(
    EffectChange2MainTexConfig.ColorTextureName textureName)
  {
    string str = textureName.ToString();
    return str.StartsWith("Green") || !str.StartsWith("Purple") ? EffectChange2MainTex.TextureGroup.Green : EffectChange2MainTex.TextureGroup.Purple;
  }

  private string GetTextureDisplayName(
    EffectChange2MainTexConfig.ColorTextureName textureName)
  {
    object[] customAttributes = typeof (EffectChange2MainTexConfig.ColorTextureName).GetField(textureName.ToString()).GetCustomAttributes(typeof (LabelTextAttribute), false);
    return customAttributes.Length != 0 ? ((LabelTextAttribute) customAttributes[0]).Text : textureName.ToString();
  }

  [Serializable]
  public struct ColorChangeConfig
  {
    public GameObject targetObject;
    public EffectChange2MainTexConfig.ColorTextureName textureName;
    public bool isTrail;
    public bool isParticleTrail;
    [HideInInspector]
    public Texture2D originalTexture;
    [HideInInspector]
    public Material originalMaterial;
    [HideInInspector]
    public Material[] originalMaterials;

    [HideInInspector]
    public Renderer renderer { get; set; }

    [HideInInspector]
    public TrailRenderer trailRenderer { get; set; }

    [HideInInspector]
    public ParticleSystem particleSystem { get; set; }
  }

  [Serializable]
  public struct BuffColorConfig
  {
    public EffectChange2MainTexConfig.EffectBuffTag effectBuffTag;
    public List<EffectChange2MainTex.ColorChangeConfig> colorConfigs;
  }

  private enum TextureGroup
  {
    Green,
    Purple,
  }
}
