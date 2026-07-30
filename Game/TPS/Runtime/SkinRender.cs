// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkinRender
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using MEC;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SkinRender
{
  public static readonly Dictionary<string, Texture> MatTextureDic = new Dictionary<string, Texture>();
  private CoroutineHandle _delayerTimer;
  private CoroutineHandle _delayerTimer2;
  private List<MaterialData> _materialList;
  private List<int> _newMatIndex;
  private List<Material> _normalMat;
  private Material[] _shareMaterial;
  private Renderer _skin;
  private bool _materialsInstantiated;
  private Material[] _originMats;
  private Dictionary<int, object> _originalProperties = new Dictionary<int, object>();

  public bool Enable => this._skin.enabled;

  public Material[] Materials { get; private set; }

  public Renderer Skin => this._skin;

  public Material[] ShareMaterial => this._shareMaterial;

  public SkinRender(Renderer skin, bool instantiateMaterials = false)
  {
    this._skin = skin;
    if (!instantiateMaterials)
      return;
    this.InstantiateMaterials();
  }

  public void SetSharedMaterialsReference(Material[] materials) => this.Materials = materials;

  public List<MaterialData> GetMatBalls()
  {
    return !this.EnsureMaterialsInstantiated() ? (List<MaterialData>) null : this._materialList;
  }

  public int GetMatBallCount()
  {
    return !this.EnsureMaterialsInstantiated() || this._materialList == null ? 0 : this._materialList.Count;
  }

  public MaterialData GetMatBall(int index)
  {
    return !this.EnsureMaterialsInstantiated() || this._materialList == null || index < 0 || index >= this._materialList.Count ? (MaterialData) null : this._materialList[index];
  }

  public void SetSharedMaterials(Material[] materials)
  {
    if (materials == null || (UnityEngine.Object) this._skin == (UnityEngine.Object) null)
      return;
    if (this._originMats == null || this._originMats.Length == 0)
      this._originMats = this._skin.sharedMaterials;
    this._skin.sharedMaterials = materials;
    this.Materials = materials;
    this.UpdateMaterialList();
  }

  private bool EnsureMaterialsInstantiated()
  {
    if (!this._materialsInstantiated && (UnityEngine.Object) this._skin != (UnityEngine.Object) null)
      this.InstantiateMaterials();
    return this._materialsInstantiated;
  }

  public void InstantiateMaterials()
  {
    this._materialsInstantiated = true;
    this.Materials = this._skin.materials;
    this._materialList = new List<MaterialData>(this._skin.sharedMaterials.Length);
    for (int index = 0; index < this.Materials.Length; ++index)
      this._materialList.Add(new MaterialData(this.Materials[index], this._skin.sharedMaterials[index]));
  }

  public void SetMaterials(Material[] share) => this._shareMaterial = share;

  public void Enabled(bool active)
  {
    if ((UnityEngine.Object) this._skin == (UnityEngine.Object) null)
      return;
    this._skin.enabled = active;
  }

  public void SetActive(bool active)
  {
    if ((UnityEngine.Object) this._skin == (UnityEngine.Object) null)
      return;
    this._skin.gameObject.SetActive(active);
  }

  public void ChangeMatProperty(SkinRender.MatProperty property)
  {
    this.ChangeMatProperty(MaterialDataManager.RimColor, property.Color, property.Itensity);
    this.ChangeMatProperty(MaterialDataManager.RimStrength, property.Rimstrength);
    this.ChangeMatProperty(MaterialDataManager.RimMin, property.RimMin);
    this.ChangeMatProperty(MaterialDataManager.RimMax, property.RimMax);
  }

  public void ReplaceMat(Material material, float resetTimer, int index = -1)
  {
    if ((UnityEngine.Object) this._skin == (UnityEngine.Object) null || this._materialList == null && !this.EnsureMaterialsInstantiated())
      return;
    if (this._normalMat == null)
    {
      this._normalMat = new List<Material>();
      this._skin.GetMaterials(this._normalMat);
    }
    List<Material> list = this._normalMat.ToList<Material>();
    if (index != -1 && index < list.Count)
    {
      list[index] = material;
      this._materialList[index] = new MaterialData(material, material);
    }
    else
    {
      int count = this._materialList.Count;
      this._materialList.Clear();
      this._materialList = new List<MaterialData>(count);
      list.Clear();
      for (int index1 = 0; index1 < count; ++index1)
      {
        this._materialList.Add(new MaterialData(material, material));
        list.Add(material);
      }
    }
    this._skin.materials = list.ToArray();
    this.AutoResetSkin(resetTimer);
    this.UpdateMaterialList();
  }

  private void UpdateMaterialList()
  {
    if ((UnityEngine.Object) this._skin == (UnityEngine.Object) null)
      return;
    Material[] sharedMaterials = this._skin.sharedMaterials;
    if (this._materialList == null)
      this._materialList = new List<MaterialData>();
    else
      this._materialList.Clear();
    foreach (Material material in sharedMaterials)
    {
      if ((UnityEngine.Object) material != (UnityEngine.Object) null)
        this._materialList.Add(new MaterialData(material, material));
    }
    this._materialsInstantiated = true;
  }

  public void AddMat(Material material, float resetTimer)
  {
    if ((UnityEngine.Object) this._skin == (UnityEngine.Object) null || !this.EnsureMaterialsInstantiated())
      return;
    this._materialList.Add(new MaterialData(material, material));
    List<Material> m = new List<Material>();
    this._skin.GetMaterials(m);
    if (this._newMatIndex == null)
      this._newMatIndex = new List<int>();
    this._newMatIndex.Add(m.Count);
    m.Add(material);
    this.Materials = m.ToArray();
    this._skin.materials = this.Materials;
    this.AutoResetTempMat(resetTimer);
    this.UpdateMaterialList();
  }

  public void AutoResetTempMat(float timer)
  {
    if ((double) timer == -1.0)
      return;
    Timing.KillCoroutines(this._delayerTimer);
    this._delayerTimer = Timing.CallDelayed(timer, new Action(this.ResetTempMat));
  }

  public void AutoResetSkin(float timer)
  {
    if ((double) timer == -1.0)
      return;
    Timing.KillCoroutines(this._delayerTimer2);
    this._delayerTimer2 = Timing.CallDelayed(timer, new Action(this.ResetSkin));
  }

  public void ResetSkin()
  {
    if ((UnityEngine.Object) this._skin == (UnityEngine.Object) null)
      return;
    Timing.KillCoroutines(this._delayerTimer2);
    if (this._normalMat == null)
      return;
    this._skin.materials = this._normalMat.ToArray();
    this._materialList = new List<MaterialData>(this._normalMat.Count);
    for (int index = 0; index < this._normalMat.Count; ++index)
      this._materialList.Add(new MaterialData(this._normalMat[index], this._normalMat[index]));
  }

  public void SetMatShader(string shaderName)
  {
    foreach (MaterialData material in this._materialList)
      material.SetMatShader(shaderName);
  }

  public void HurtBoxBeHitRim(Color color, float strength, ref Sequence sequence)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.HurtBoxBeHitRim(color, strength, ref sequence);
  }

  public void ResetTempMat()
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    Timing.KillCoroutines(this._delayerTimer);
    if ((UnityEngine.Object) this._skin == (UnityEngine.Object) null || LinqExtensions.IsNullOrEmpty<int>((IList<int>) this._newMatIndex))
      return;
    List<Material> m = new List<Material>();
    this._skin.GetMaterials(m);
    try
    {
      this._newMatIndex.Sort((Comparison<int>) ((a, b) => b.CompareTo(a)));
      foreach (int index in this._newMatIndex)
      {
        if (index >= 0 && index < this._materialList.Count && index < m.Count)
        {
          this._materialList.RemoveAt(index);
          m.RemoveAt(index);
        }
        else
          Debug.LogWarning((object) $"尝试移除无效索引: {index}, 材质列表长度: {this._materialList.Count}, 临时列表长度: {m.Count}");
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ("ResetTempMat 发生错误: " + ex.Message));
    }
    this.Materials = m.ToArray();
    this._skin.materials = this.Materials;
    this._newMatIndex.Clear();
  }

  public void ResetMatProperty()
  {
    if (!this._materialsInstantiated && (UnityEngine.Object) this._skin != (UnityEngine.Object) null || this._materialList == null)
      return;
    foreach (MaterialData material in this._materialList)
      material.ResetMatProperty();
  }

  public void ChangeRenderQueue(int targetQueue, string name = "")
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeRenderQueue(targetQueue, name);
  }

  public void ChangeMatProperty(
    string name,
    float endValue,
    float duration,
    Ease easeType,
    float overShoot,
    float period)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(name, endValue, duration, easeType, overShoot, period);
  }

  public void ChangeMatProperty(string name, float endValue, float duration, Ease easeType)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(name, endValue, duration, easeType);
  }

  public void ChangeMatProperty(
    string name,
    float startValue,
    float endValue,
    float duration,
    Ease easeType)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(name, startValue, endValue, duration, easeType);
  }

  public void ChangeMatProperty(string name, Color color, float duration, Ease easeType)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(name, color, duration, easeType);
  }

  public void ChangeMatProperty(
    string name,
    Color startValue,
    Color endValue,
    float duration,
    Ease easeType)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(name, startValue, endValue, duration, easeType);
  }

  public void ChangeMatProperty(
    string name,
    Color color,
    float duration,
    Ease easeType,
    float overShoot,
    float period)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(name, color, duration, easeType, overShoot, period);
  }

  public bool TryGetMatPropertyColor(string name, out Color color)
  {
    color = Color.black;
    if (!this.EnsureMaterialsInstantiated())
      return false;
    foreach (MaterialData material in this._materialList)
    {
      if (material.TryGetMatPropertyColor(name, out color))
        return true;
    }
    return false;
  }

  public bool TryGetOriginalMatPropertyColor(string name, out Color color)
  {
    color = Color.black;
    if (!this.EnsureMaterialsInstantiated())
      return false;
    using (List<MaterialData>.Enumerator enumerator = this._materialList.GetEnumerator())
    {
      if (enumerator.MoveNext())
      {
        MaterialData current = enumerator.Current;
        Singleton<MaterialDataManager>.instance.SaveColor(current.SharedMaterialID, name);
        color = Singleton<MaterialDataManager>.instance.GetColor(current.SharedMaterialID, name);
        return true;
      }
    }
    return false;
  }

  public void ChangeMatProperty(string nameID, Color color, float intensity)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(nameID, color, intensity);
  }

  public bool SetMaterialProperty(string propertyName, object value, int materialIndex = 0)
  {
    if (string.IsNullOrEmpty(propertyName) || value == null || !this.Enable || !this.EnsureMaterialsInstantiated() || materialIndex < 0 || materialIndex >= this.Materials.Length)
      return false;
    MaterialData material = this._materialList[materialIndex];
    if (material == null || (UnityEngine.Object) material.Material == (UnityEngine.Object) null)
      return false;
    switch (value)
    {
      case Color color:
        material.ChangeMatProperty(propertyName, color);
        return true;
      case float num1:
        material.ChangeMatProperty(propertyName, num1);
        return true;
      case int num2:
        material.ChangeMatProperty(propertyName, num2);
        return true;
      case bool flag:
        material.ChangeMatProperty(propertyName, flag ? 1 : 0);
        return true;
      case string texturePath:
        material.ChangeMatProperty(propertyName, texturePath, false);
        return true;
      case ValueTuple<Color, float> valueTuple:
        Shader.PropertyToID(propertyName);
        material.ChangeMatProperty(propertyName, valueTuple.Item1, valueTuple.Item2);
        return true;
      default:
        return false;
    }
  }

  public bool SetMaterialColorWithIntensity(
    string propertyName,
    Color color,
    float intensity,
    int materialIndex = 0)
  {
    if (string.IsNullOrEmpty(propertyName) || !this.Enable || materialIndex < 0 || materialIndex >= this.Materials.Length)
      return false;
    MaterialData material = this._materialList[materialIndex];
    if (material == null || (UnityEngine.Object) material.Material == (UnityEngine.Object) null)
      return false;
    material.ChangeMatProperty(propertyName, color, intensity);
    return true;
  }

  public void ChangeMatProperty(int name, Color color)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(name, color);
  }

  public void ChangeMatProperty(string name, Color color)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(name, color);
  }

  public void ChangeMatProperty(string name, float value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(name, value);
  }

  public void ChangeMatProperty(string name, int value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(name, value);
  }

  public void ChangeMatProperty(int nameID, float value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(nameID, value);
  }

  public void ChangeMatAlphaProperty(
    string name,
    float startValue,
    float endValue,
    float duration,
    Ease easeType)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatAlphaProperty(name, startValue, endValue, duration, easeType);
  }

  public void ChangeMatProperty(string name, string texturePath, bool globalProperty)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeMatProperty(name, texturePath, globalProperty);
  }

  public void SetMatProperty(SkinRender.ShaderVfxType type, ref Sequence sequence, object userData = null)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    switch (type)
    {
      case SkinRender.ShaderVfxType.AddIce:
        this.AddMatIceProperty();
        break;
      case SkinRender.ShaderVfxType.RemoveIce:
        this.RemoveMatIceProperty(ref sequence);
        break;
      case SkinRender.ShaderVfxType.ChangeCharacter:
        this.ChangeCharacter(ref sequence);
        break;
      case SkinRender.ShaderVfxType.BeHitRimLighting:
        this.BeHitRim(ref sequence);
        break;
      case SkinRender.ShaderVfxType.BeHitShieldLighting:
        this.BeHitShieldRim(ref sequence);
        break;
      case SkinRender.ShaderVfxType.Blingbling:
        this.Bling(ref sequence);
        break;
      case SkinRender.ShaderVfxType.Dissolve:
        this.Dissolve(ref sequence, userData);
        break;
      case SkinRender.ShaderVfxType.InverseDissolve:
        this.InverseDissolve(ref sequence, userData);
        break;
    }
  }

  private void ChangeCharacter(ref Sequence sequence)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeCharacter(ref sequence);
  }

  private void AddMatIceProperty()
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.AddMatIceProperty();
  }

  private void RemoveMatIceProperty(ref Sequence sequence)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.RemoveMatIceProperty(ref sequence);
  }

  private void BeHitRim(ref Sequence sequence)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.BeHitRim(ref sequence);
  }

  private void BeHitShieldRim(ref Sequence sequence)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.BeHitShieldRim(ref sequence);
  }

  private void Bling(ref Sequence sequence)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.Bling(ref sequence);
  }

  private void Dissolve(ref Sequence sequence, object userData)
  {
    if (!this.EnsureMaterialsInstantiated() || !(userData is DissolveConfigBase config))
      return;
    if (!config.dissolveAllChild)
    {
      Dictionary<SkinnedMeshRenderer, DissolveChildRootConfig> childRootConfigs = config.childRootConfigs;
      if (childRootConfigs != null && childRootConfigs.Count > 0)
      {
        if (!(this._skin is SkinnedMeshRenderer skin) || !config.childRootConfigs.ContainsKey(skin))
          return;
        using (List<MaterialData>.Enumerator enumerator = this._materialList.GetEnumerator())
        {
          while (enumerator.MoveNext())
            enumerator.Current.Dissolve(ref sequence, config);
          return;
        }
      }
    }
    foreach (MaterialData material in this._materialList)
      material.Dissolve(ref sequence, config);
  }

  private void InverseDissolve(ref Sequence sequence, object userData)
  {
    if (!this.EnsureMaterialsInstantiated() || !(userData is DissolveConfigBase config))
      return;
    if (!config.dissolveAllChild)
    {
      Dictionary<SkinnedMeshRenderer, DissolveChildRootConfig> childRootConfigs = config.childRootConfigs;
      if (childRootConfigs != null && childRootConfigs.Count > 0)
      {
        if (!(this._skin is SkinnedMeshRenderer skin) || !config.childRootConfigs.ContainsKey(skin))
          return;
        using (List<MaterialData>.Enumerator enumerator = this._materialList.GetEnumerator())
        {
          while (enumerator.MoveNext())
            enumerator.Current.InverseDissolve(ref sequence, config);
          return;
        }
      }
    }
    foreach (MaterialData material in this._materialList)
      material.InverseDissolve(ref sequence, config);
  }

  public void OnStart(SkinRender.ShaderVfxType type, object userData)
  {
    if (type != SkinRender.ShaderVfxType.Dissolve && type != SkinRender.ShaderVfxType.InverseDissolve || !this.EnsureMaterialsInstantiated() || !(userData is DissolveConfigBase config))
      return;
    if (!config.dissolveAllChild)
    {
      Dictionary<SkinnedMeshRenderer, DissolveChildRootConfig> childRootConfigs = config.childRootConfigs;
      if (childRootConfigs != null && childRootConfigs.Count > 0)
      {
        DissolveChildRootConfig dissolveChildRootConfig;
        if (!(this._skin is SkinnedMeshRenderer skin) || !config.childRootConfigs.TryGetValue(skin, out dissolveChildRootConfig))
          return;
        if (dissolveChildRootConfig != null)
        {
          List<int> matIndex = dissolveChildRootConfig.matIndex;
          if (matIndex != null && matIndex.Count > 0)
          {
            using (List<int>.Enumerator enumerator = dissolveChildRootConfig.matIndex.GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                int current = enumerator.Current;
                if (current >= 0 && current < this._materialList.Count)
                  this._materialList[current].DissolveStart(config);
                else
                  Debug.LogWarning((object) $"溶解效果指定的材质索引 {current} 超出范围 (0-{this._materialList.Count - 1})");
              }
              return;
            }
          }
        }
        using (List<MaterialData>.Enumerator enumerator = this._materialList.GetEnumerator())
        {
          while (enumerator.MoveNext())
            enumerator.Current.DissolveStart(config);
          return;
        }
      }
    }
    foreach (MaterialData material in this._materialList)
      material.DissolveStart(config);
  }

  public void ResetDissolve()
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ResetDissolve();
  }

  public void DissolveComplete()
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.DissolveComplete();
  }

  public void ChangeRimMCColor(Color color)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.ChangeRimMCColor(color);
  }

  public void OnDead()
  {
    if (this.EnsureMaterialsInstantiated())
    {
      foreach (MaterialData material in this._materialList)
        material.OnDead();
    }
    Timing.KillCoroutines(this._delayerTimer);
    Timing.KillCoroutines(this._delayerTimer2);
  }

  public void OnObjectDestroy()
  {
    Timing.KillCoroutines(this._delayerTimer);
    Timing.KillCoroutines(this._delayerTimer2);
    if (this._materialList != null)
    {
      foreach (MaterialData material in this._materialList)
        material.OnObjectDestroy();
      this._materialList.Clear();
      this._materialList = (List<MaterialData>) null;
    }
    this.Materials = (Material[]) null;
    this._skin = (Renderer) null;
    this._shareMaterial = (Material[]) null;
    this._normalMat = (List<Material>) null;
    this._newMatIndex?.Clear();
    this._newMatIndex = (List<int>) null;
    if (SkinRender.MatTextureDic == null)
      return;
    foreach (KeyValuePair<string, Texture> keyValuePair in SkinRender.MatTextureDic)
      ResourceManager.UnloadAsset((object) keyValuePair.Value);
    SkinRender.MatTextureDic.Clear();
  }

  public bool HasProperty(string propertyName)
  {
    return this.EnsureMaterialsInstantiated() && this._materialList != null && this._materialList.Count != 0 && this._materialList[0].Material.HasProperty(propertyName);
  }

  public bool HasProperty(int nameID)
  {
    return this.EnsureMaterialsInstantiated() && this._materialList != null && this._materialList.Count != 0 && this._materialList[0].Material.HasProperty(nameID);
  }

  public int GetInt(int nameID)
  {
    return !this.EnsureMaterialsInstantiated() || this._materialList == null || this._materialList.Count == 0 ? 0 : this._materialList[0].Material.GetInt(nameID);
  }

  public float GetFloat(int nameID)
  {
    return !this.EnsureMaterialsInstantiated() || this._materialList == null || this._materialList.Count == 0 ? 0.0f : this._materialList[0].Material.GetFloat(nameID);
  }

  public Vector4 GetVector(int nameID)
  {
    return !this.EnsureMaterialsInstantiated() || this._materialList == null || this._materialList.Count == 0 ? Vector4.zero : this._materialList[0].Material.GetVector(nameID);
  }

  public Texture GetTexture(int nameID)
  {
    return !this.EnsureMaterialsInstantiated() || this._materialList == null || this._materialList.Count == 0 ? (Texture) null : this._materialList[0].Material.GetTexture(nameID);
  }

  public void SetInt(int nameID, int value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
    {
      if (material.Material.HasProperty(nameID))
        material.Material.SetInt(nameID, value);
    }
  }

  public void SetInt(string keyword, int value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    this.SetInt(Shader.PropertyToID(keyword), value);
  }

  public void SetFloat(int nameID, float value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
    {
      if (material.Material.HasProperty(nameID))
        material.Material.SetFloat(nameID, value);
    }
  }

  public void SetFloat(string keyword, float value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    this.SetFloat(Shader.PropertyToID(keyword), value);
  }

  public void SetColor(int nameID, Color value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
    {
      if (material.Material.HasProperty(nameID))
        material.Material.SetColor(nameID, value);
    }
  }

  public void SetColor(string keyword, Color value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    this.SetColor(Shader.PropertyToID(keyword), value);
  }

  public void SetVector(int nameID, Vector4 value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
    {
      if (material.Material.HasProperty(nameID))
        material.Material.SetVector(nameID, value);
    }
  }

  public void SetVector(string keyword, Vector4 value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    this.SetVector(Shader.PropertyToID(keyword), value);
  }

  public void SetTexture(int nameID, Texture value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
    {
      if (material.Material.HasProperty(nameID))
        material.Material.SetTexture(nameID, value);
    }
  }

  public void SetTexture(string keyword, Texture value)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    this.SetTexture(Shader.PropertyToID(keyword), value);
  }

  public void EnableKeyword(string keyword)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.Material.EnableKeyword(keyword);
  }

  public void DisableKeyword(string keyword)
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (MaterialData material in this._materialList)
      material.Material.DisableKeyword(keyword);
  }

  public int RenderQueue
  {
    get
    {
      return !this.EnsureMaterialsInstantiated() || this._materialList == null || this._materialList.Count == 0 ? 0 : this._materialList[0].Material.renderQueue;
    }
    set
    {
      if (!this.EnsureMaterialsInstantiated())
        return;
      foreach (MaterialData material in this._materialList)
        material.Material.renderQueue = value;
    }
  }

  public void RecordOriginalProperty(int nameID)
  {
    if (!this.EnsureMaterialsInstantiated() || this._materialList == null || this._materialList.Count == 0)
      return;
    Material material = this._materialList[0].Material;
    if (material.HasProperty(nameID))
    {
      try
      {
        float num = material.GetFloat(nameID);
        this._originalProperties[nameID] = (object) num;
      }
      catch
      {
        try
        {
          Color color = material.GetColor(nameID);
          this._originalProperties[nameID] = (object) color;
        }
        catch
        {
          try
          {
            Vector4 vector = material.GetVector(nameID);
            this._originalProperties[nameID] = (object) vector;
          }
          catch
          {
            try
            {
              Texture texture = material.GetTexture(nameID);
              if ((UnityEngine.Object) texture != (UnityEngine.Object) null)
                this._originalProperties[nameID] = (object) texture;
            }
            catch
            {
            }
          }
        }
      }
    }
    this._originalProperties[-1] = (object) material.renderQueue;
  }

  public void RestoreOriginalProperties()
  {
    if (!this.EnsureMaterialsInstantiated())
      return;
    foreach (KeyValuePair<int, object> originalProperty in this._originalProperties)
    {
      if (originalProperty.Key == -1)
        this.RenderQueue = (int) originalProperty.Value;
      else if (originalProperty.Value is float num)
        this.ChangeMatProperty(originalProperty.Key, num);
      else if (originalProperty.Value is Color color)
        this.ChangeMatProperty(originalProperty.Key, color);
      else if (originalProperty.Value is Vector4 vector4)
      {
        foreach (MaterialData material in this._materialList)
        {
          if (material.Material.HasProperty(originalProperty.Key))
            material.Material.SetVector(originalProperty.Key, vector4);
        }
      }
      else if (originalProperty.Value is Texture texture)
      {
        foreach (MaterialData material in this._materialList)
        {
          if (material.Material.HasProperty(originalProperty.Key))
            material.Material.SetTexture(originalProperty.Key, texture);
        }
      }
    }
  }

  public bool TryGetOriginalProperty<T>(int nameID, out T value)
  {
    object obj1;
    if (this._originalProperties.TryGetValue(nameID, out obj1) && obj1 is T obj2)
    {
      value = obj2;
      return true;
    }
    value = default (T);
    return false;
  }

  public enum ShaderVfxType
  {
    AddIce,
    RemoveIce,
    ChangeCharacter,
    BeHitRimLighting,
    BeHitShieldLighting,
    Blingbling,
    Dissolve,
    InverseDissolve,
    Max,
  }

  public struct MatProperty
  {
    public Color Color;
    public float Itensity;
    public float Rimstrength;
    public float RimMin;
    public float RimMax;
  }
}
