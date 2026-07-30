// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkinRendererGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SkinRendererGroup
{
  protected Dictionary<string, List<SkinRender>> m_SkinRenderDic;
  protected Dictionary<SkinRender.ShaderVfxType, Sequence> SequenceDic;
  private LODGroup _lodGroup;
  private int Lod0Level;
  private Transform _parent;
  protected Dictionary<string, Material[]> sharedMaterialsDict = new Dictionary<string, Material[]>();
  protected Dictionary<string, Dictionary<int, bool>> m_InitialEnabledStates;
  private static string[] lodLevels = new string[2]
  {
    "LODGroup/Level02",
    "LODGroup/Level03"
  };
  protected Dictionary<SkinRender.ShaderVfxType, object> _lastUserData = new Dictionary<SkinRender.ShaderVfxType, object>();
  private List<Material> materials = new List<Material>();
  private List<float> startValues = new List<float>();
  private List<float> targetValues = new List<float>();
  private List<Color> colors = new List<Color>();
  private HashSet<Material> materialsToStop = new HashSet<Material>();

  public Dictionary<string, List<SkinRender>> SkinRenderDic => this.m_SkinRenderDic;

  public virtual void SetInvisible(bool state)
  {
    if (this.m_SkinRenderDic == null)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      string key = str;
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        for (int index = 0; index < skinRenderList2.Count; ++index)
        {
          SkinRender skinRender = skinRenderList2[index];
          Dictionary<int, bool> dictionary;
          bool flag;
          if (this.m_InitialEnabledStates != null && this.m_InitialEnabledStates.TryGetValue(key, out dictionary) && dictionary.TryGetValue(index, out flag))
          {
            if (flag)
              skinRender.Enabled(state);
          }
          else
            skinRender.Enabled(state);
        }
      }
    }
  }

  public virtual void ForceSetInvisible(bool state)
  {
    if (this.m_SkinRenderDic == null)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.Enabled(state);
      }
    }
  }

  public bool AddWithLOD(string name, Transform parent)
  {
    if (string.IsNullOrEmpty(name) || (UnityEngine.Object) parent == (UnityEngine.Object) null)
      return false;
    List<SkinRender> skinRenderList1;
    if (this.m_SkinRenderDic != null && this.m_SkinRenderDic.TryGetValue(name, out skinRenderList1) && skinRenderList1 != null && skinRenderList1.Count > 0)
      return true;
    if (this.m_SkinRenderDic == null)
      this.m_SkinRenderDic = new Dictionary<string, List<SkinRender>>();
    Transform transform1 = parent.Find(name);
    if ((UnityEngine.Object) transform1 == (UnityEngine.Object) null)
      return false;
    Renderer component1 = transform1.GetComponent<Renderer>();
    if ((UnityEngine.Object) component1 == (UnityEngine.Object) null)
      return false;
    List<Renderer> rendererList = new List<Renderer>();
    rendererList.Add(component1);
    if ((UnityEngine.Object) this._lodGroup != (UnityEngine.Object) null)
    {
      foreach (string lodLevel in SkinRendererGroup.lodLevels)
      {
        Transform transform2 = parent.Find(lodLevel);
        if (!((UnityEngine.Object) transform2 == (UnityEngine.Object) null))
        {
          Transform transform3 = transform2.Find(name);
          if ((UnityEngine.Object) transform3 != (UnityEngine.Object) null)
          {
            Renderer component2 = transform3.GetComponent<Renderer>();
            if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
              rendererList.Add(component2);
          }
        }
      }
    }
    if (rendererList.Count == 1)
    {
      SkinRender skinRender = new SkinRender(component1);
      this.m_SkinRenderDic[name] = new List<SkinRender>()
      {
        skinRender
      };
      return true;
    }
    Material[] materials = new Material[component1.sharedMaterials.Length];
    for (int index = 0; index < component1.sharedMaterials.Length; ++index)
    {
      if ((UnityEngine.Object) component1.sharedMaterials[index] != (UnityEngine.Object) null)
        materials[index] = new Material(component1.sharedMaterials[index]);
    }
    this.sharedMaterialsDict[name] = materials;
    List<SkinRender> skinRenderList2 = new List<SkinRender>();
    foreach (Renderer skin in rendererList)
    {
      SkinRender skinRender = new SkinRender(skin);
      skinRender.SetSharedMaterials(materials);
      skinRenderList2.Add(skinRender);
    }
    this.m_SkinRenderDic[name] = skinRenderList2;
    return true;
  }

  public bool ModifySingleLODGroup(LODGroup lodGroup, float newDistance)
  {
    if ((UnityEngine.Object) lodGroup == (UnityEngine.Object) null)
      return false;
    LOD[] loDs = lodGroup.GetLODs();
    if (loDs.Length == 0)
      return false;
    LOD[] lods = new LOD[loDs.Length];
    float num = newDistance;
    if (loDs.Length > 1)
    {
      float transitionHeight = loDs[1].screenRelativeTransitionHeight;
      if ((double) num <= (double) transitionHeight)
      {
        num = transitionHeight + 0.01f;
        Debug.LogWarning((object) $"LOD0距离自动调整为 {num}，以确保大于LOD1距离 {transitionHeight}");
      }
    }
    for (int index = 0; index < loDs.Length; ++index)
    {
      if (index == 0)
        lods[index] = new LOD()
        {
          screenRelativeTransitionHeight = num,
          fadeTransitionWidth = loDs[index].fadeTransitionWidth,
          renderers = loDs[index].renderers
        };
      else
        lods[index] = loDs[index];
    }
    lodGroup.SetLODs(lods);
    return true;
  }

  public void ForceLOD1Start(LODGroup lodGroup) => this.ModifySingleLODGroup(lodGroup, 0.9999f);

  public virtual void InitSkinnedMeshRenderer(Transform parent)
  {
    if ((UnityEngine.Object) parent == (UnityEngine.Object) null)
    {
      LogManager.LogError("SkinRendererGroup初始化异常，parent不能为空");
    }
    else
    {
      this._parent = parent;
      this._lodGroup = parent.GetComponentInChildren<LODGroup>();
      this.SequenceDic = new Dictionary<SkinRender.ShaderVfxType, Sequence>();
      for (int key = 0; key < 8; ++key)
        this.SequenceDic[(SkinRender.ShaderVfxType) key] = (Sequence) null;
      Renderer[] componentsInChildren = parent.GetComponentsInChildren<Renderer>();
      if (componentsInChildren == null)
        return;
      if (this.m_SkinRenderDic == null)
        this.m_SkinRenderDic = new Dictionary<string, List<SkinRender>>();
      this.m_InitialEnabledStates = new Dictionary<string, Dictionary<int, bool>>();
      if ((bool) (UnityEngine.Object) this._lodGroup)
        this.InitWithLOD(componentsInChildren);
      else
        this.InitWithoutLOD(componentsInChildren);
      this.RecordInitialStates();
    }
  }

  private void RecordInitialStates()
  {
    if (this.m_SkinRenderDic == null)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      string key = str;
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
        for (int index = 0; index < skinRenderList2.Count; ++index)
          dictionary[index] = skinRenderList2[index].Enable;
        this.m_InitialEnabledStates[key] = dictionary;
      }
    }
  }

  protected virtual void InitWithLOD(Renderer[] skins)
  {
    Dictionary<string, List<Renderer>> dictionary = new Dictionary<string, List<Renderer>>();
    foreach (Renderer skin in skins)
    {
      string baseNameWithoutLod = this.GetBaseNameWithoutLOD(skin.name);
      List<Renderer> rendererList;
      if (!dictionary.TryGetValue(baseNameWithoutLod, out rendererList))
      {
        rendererList = new List<Renderer>();
        dictionary.Add(baseNameWithoutLod, rendererList);
      }
      rendererList.Add(skin);
    }
    foreach (KeyValuePair<string, List<Renderer>> keyValuePair in dictionary)
    {
      string key = keyValuePair.Key;
      List<Renderer> rendererList = keyValuePair.Value;
      if (rendererList.Count > 0)
      {
        Renderer renderer = rendererList[0];
        Material[] materials = new Material[renderer.sharedMaterials.Length];
        for (int index = 0; index < renderer.sharedMaterials.Length; ++index)
        {
          if ((UnityEngine.Object) renderer.sharedMaterials[index] != (UnityEngine.Object) null)
            materials[index] = new Material(renderer.sharedMaterials[index]);
        }
        this.sharedMaterialsDict[key] = materials;
        foreach (Renderer skin in rendererList)
        {
          SkinRender skinRender = new SkinRender(skin);
          skinRender.SetSharedMaterials(materials);
          List<SkinRender> skinRenderList;
          if (this.m_SkinRenderDic.TryGetValue(skin.name, out skinRenderList))
          {
            skinRenderList.Add(skinRender);
          }
          else
          {
            skinRenderList = new List<SkinRender>()
            {
              skinRender
            };
            this.m_SkinRenderDic.Add(skin.name, skinRenderList);
          }
        }
      }
    }
  }

  protected virtual void InitWithoutLOD(Renderer[] skins)
  {
    foreach (Renderer skin in skins)
    {
      string name = skin.name;
      List<SkinRender> skinRenderList;
      if (this.m_SkinRenderDic.TryGetValue(name, out skinRenderList))
      {
        skinRenderList.Add(new SkinRender(skin));
      }
      else
      {
        SkinRender skinRender = new SkinRender(skin);
        skinRenderList = new List<SkinRender>()
        {
          skinRender
        };
        this.m_SkinRenderDic.Add(name, skinRenderList);
        skinRender.SetSharedMaterialsReference(skin.sharedMaterials);
      }
    }
  }

  protected string GetBaseNameWithoutLOD(string name) => name;

  public static int GetCurrentLODIndex(LODGroup lodGroup)
  {
    LOD[] loDs = lodGroup.GetLODs();
    for (int currentLodIndex = 0; currentLodIndex < loDs.Length; ++currentLodIndex)
    {
      LOD lod = loDs[currentLodIndex];
      if (lod.renderers.Length != 0 && lod.renderers[0].isVisible)
        return currentLodIndex;
    }
    return -1;
  }

  public virtual void ResetSkinRendersOnDead()
  {
    this.ResetNormalSkinRenders();
    if (this.SequenceDic != null)
    {
      foreach (KeyValuePair<SkinRender.ShaderVfxType, Sequence> keyValuePair in this.SequenceDic)
      {
        if (keyValuePair.Value != null)
          TweenExtensions.Kill((Tween) keyValuePair.Value);
      }
      this.SequenceDic.Clear();
    }
    this._lastUserData?.Clear();
  }

  private void ResetNormalSkinRenders()
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
        {
          skinRender.ResetMatProperty();
          skinRender.OnDead();
        }
      }
    }
  }

  public virtual void UpdateInitialState(string rendererName, bool enabled)
  {
    List<SkinRender> skinRenderList;
    if (string.IsNullOrEmpty(rendererName) || this.m_SkinRenderDic == null || this.m_InitialEnabledStates == null || !this.m_SkinRenderDic.TryGetValue(rendererName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    Dictionary<int, bool> dictionary;
    if (!this.m_InitialEnabledStates.TryGetValue(rendererName, out dictionary))
    {
      dictionary = new Dictionary<int, bool>();
      this.m_InitialEnabledStates[rendererName] = dictionary;
    }
    for (int key = 0; key < skinRenderList.Count; ++key)
      dictionary[key] = enabled;
  }

  public bool AddWeaponRenderer(Transform weaponTransform, string weaponName = null, bool forceReplace = false)
  {
    if ((UnityEngine.Object) weaponTransform == (UnityEngine.Object) null)
    {
      LogManager.LogError("AddWeaponRenderer: weaponTransform不能为空");
      return false;
    }
    string str = !string.IsNullOrEmpty(weaponName) ? weaponName : weaponTransform.name;
    if (this.m_SkinRenderDic == null)
      this.m_SkinRenderDic = new Dictionary<string, List<SkinRender>>();
    if (this.m_InitialEnabledStates == null)
      this.m_InitialEnabledStates = new Dictionary<string, Dictionary<int, bool>>();
    List<SkinRender> skinRenderList1;
    if (this.m_SkinRenderDic.TryGetValue(str, out skinRenderList1) && skinRenderList1 != null && skinRenderList1.Count > 0)
    {
      if (!forceReplace)
        return true;
      this.RemoveWeaponRenderer(str);
    }
    Renderer[] componentsInChildren = weaponTransform.GetComponentsInChildren<Renderer>();
    if (componentsInChildren == null || componentsInChildren.Length == 0)
      return false;
    List<SkinRender> skinRenderList2 = new List<SkinRender>();
    Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
    if ((UnityEngine.Object) this._lodGroup != (UnityEngine.Object) null)
    {
      Material[] sharedMaterials = this.CreateSharedMaterials(componentsInChildren[0]);
      if (sharedMaterials != null)
        this.sharedMaterialsDict[str] = sharedMaterials;
      for (int key = 0; key < componentsInChildren.Length; ++key)
      {
        Renderer skin = componentsInChildren[key];
        SkinRender skinRender = new SkinRender(skin);
        if (sharedMaterials != null)
          skinRender.SetSharedMaterials(sharedMaterials);
        skinRenderList2.Add(skinRender);
        dictionary[key] = skin.enabled;
      }
    }
    else
    {
      for (int key = 0; key < componentsInChildren.Length; ++key)
      {
        Renderer skin = componentsInChildren[key];
        SkinRender skinRender = new SkinRender(skin);
        skinRender.SetSharedMaterialsReference(skin.sharedMaterials);
        skinRenderList2.Add(skinRender);
        dictionary[key] = skin.enabled;
      }
    }
    this.m_SkinRenderDic[str] = skinRenderList2;
    this.m_InitialEnabledStates[str] = dictionary;
    return true;
  }

  public bool RemoveWeaponRenderer(string weaponName)
  {
    if (string.IsNullOrEmpty(weaponName))
      return false;
    bool flag = false;
    List<SkinRender> skinRenderList;
    if (this.m_SkinRenderDic != null && this.m_SkinRenderDic.TryGetValue(weaponName, out skinRenderList))
    {
      if (skinRenderList != null)
      {
        foreach (SkinRender skinRender in skinRenderList)
          skinRender?.OnObjectDestroy();
      }
      this.m_SkinRenderDic.Remove(weaponName);
      flag = true;
    }
    if (this.m_InitialEnabledStates != null)
      this.m_InitialEnabledStates.Remove(weaponName);
    Material[] materialArray;
    if (this.sharedMaterialsDict != null && this.sharedMaterialsDict.TryGetValue(weaponName, out materialArray))
    {
      if (materialArray != null)
      {
        foreach (Material material in materialArray)
        {
          if ((UnityEngine.Object) material != (UnityEngine.Object) null)
            UnityEngine.Object.Destroy((UnityEngine.Object) material);
        }
      }
      this.sharedMaterialsDict.Remove(weaponName);
    }
    int num = flag ? 1 : 0;
    return flag;
  }

  private Material[] CreateSharedMaterials(Renderer sourceRenderer)
  {
    if ((UnityEngine.Object) sourceRenderer == (UnityEngine.Object) null || sourceRenderer.sharedMaterials == null)
      return (Material[]) null;
    Material[] sharedMaterials = new Material[sourceRenderer.sharedMaterials.Length];
    for (int index = 0; index < sourceRenderer.sharedMaterials.Length; ++index)
    {
      if ((UnityEngine.Object) sourceRenderer.sharedMaterials[index] != (UnityEngine.Object) null)
        sharedMaterials[index] = new Material(sourceRenderer.sharedMaterials[index]);
    }
    return sharedMaterials;
  }

  public bool HasWeaponRenderer(string weaponName)
  {
    List<SkinRender> skinRenderList;
    return !string.IsNullOrEmpty(weaponName) && this.m_SkinRenderDic != null && this.m_SkinRenderDic.TryGetValue(weaponName, out skinRenderList) && skinRenderList != null && skinRenderList.Count > 0;
  }

  public virtual void DestroySkinRenders()
  {
    foreach (Material[] materialArray in this.sharedMaterialsDict.Values)
    {
      foreach (Material material in materialArray)
      {
        if ((UnityEngine.Object) material != (UnityEngine.Object) null)
          UnityEngine.Object.Destroy((UnityEngine.Object) material);
      }
    }
    this.sharedMaterialsDict.Clear();
    if (this.m_InitialEnabledStates != null)
    {
      foreach (Dictionary<int, bool> dictionary in this.m_InitialEnabledStates.Values)
        dictionary.Clear();
      this.m_InitialEnabledStates.Clear();
      this.m_InitialEnabledStates = (Dictionary<string, Dictionary<int, bool>>) null;
    }
    this.DestroyNormalSkinRenders();
    this.DestroySequenceDic();
  }

  private void DestroyNormalSkinRenders()
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.OnObjectDestroy();
        skinRenderList2.Clear();
      }
    }
    this.m_SkinRenderDic.Clear();
    this.m_SkinRenderDic = (Dictionary<string, List<SkinRender>>) null;
  }

  private void DestroySequenceDic()
  {
    if (this.SequenceDic == null)
      return;
    foreach (KeyValuePair<SkinRender.ShaderVfxType, Sequence> keyValuePair in this.SequenceDic)
    {
      if (keyValuePair.Value != null && TweenExtensions.IsActive((Tween) keyValuePair.Value))
        TweenExtensions.Kill((Tween) keyValuePair.Value);
    }
    this.SequenceDic.Clear();
  }

  public void SetActiveByName(string name, bool active)
  {
    if (this.m_SkinRenderDic == null)
      return;
    if ((bool) (UnityEngine.Object) this._lodGroup)
    {
      List<SkinRender> skinRenderList;
      if (!this.m_SkinRenderDic.TryGetValue(name, out skinRenderList))
      {
        if (this.AddWithLOD(name, this._parent))
        {
          skinRenderList = this.m_SkinRenderDic[name];
        }
        else
        {
          if (this.m_SkinRenderDic == null)
            this.m_SkinRenderDic = new Dictionary<string, List<SkinRender>>();
          this.m_SkinRenderDic[name] = (List<SkinRender>) null;
          return;
        }
      }
      if (skinRenderList == null || skinRenderList.Count <= 0)
        return;
      foreach (SkinRender skinRender in skinRenderList)
        skinRender.SetActive(active);
    }
    else
    {
      List<SkinRender> skinRenderList;
      if (!this.m_SkinRenderDic.TryGetValue(name, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
        return;
      foreach (SkinRender skinRender in skinRenderList)
        skinRender.SetActive(active);
    }
  }

  public virtual void RimMccColor(Color color)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeRimMCColor(color);
    }
  }

  public virtual Sequence StartDissolve(DissolveConfigBase config)
  {
    this.SetVfx(SkinRender.ShaderVfxType.Dissolve, (object) config);
    return this.SequenceDic[SkinRender.ShaderVfxType.Dissolve];
  }

  public virtual Sequence StartInverseDissolve(DissolveConfigBase config)
  {
    this.SetVfx(SkinRender.ShaderVfxType.InverseDissolve, (object) config);
    return this.SequenceDic[SkinRender.ShaderVfxType.InverseDissolve];
  }

  public virtual void StopDissolve()
  {
    this.SafeKillSequence(this.SequenceDic, SkinRender.ShaderVfxType.Dissolve);
    this.SafeKillSequence(this.SequenceDic, SkinRender.ShaderVfxType.InverseDissolve);
  }

  protected void SafeKillSequence(
    Dictionary<SkinRender.ShaderVfxType, Sequence> sequenceDic,
    SkinRender.ShaderVfxType type)
  {
    Sequence t;
    if (sequenceDic == null || !sequenceDic.TryGetValue(type, out t) || t == null)
      return;
    if (TweenExtensions.IsActive((Tween) t))
    {
      try
      {
        TweenExtensions.Kill((Tween) t);
      }
      catch (Exception ex)
      {
        Debug.LogWarning((object) ("Kill sequence exception: " + ex.Message));
      }
    }
    sequenceDic[type] = (Sequence) null;
  }

  public virtual void ResetDissolve() => this.ResetBaseDissolve(this.m_SkinRenderDic);

  public virtual void DissolveComplete() => this.DissolveComplete(this.m_SkinRenderDic);

  protected void ResetBaseDissolve(Dictionary<string, List<SkinRender>> dictionary)
  {
    if (dictionary == null || dictionary.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dictionary)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ResetDissolve();
    }
  }

  protected void DissolveComplete(Dictionary<string, List<SkinRender>> dictionary)
  {
    if (dictionary == null || dictionary.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in dictionary)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].DissolveComplete();
    }
  }

  public virtual void SetVfx(SkinRender.ShaderVfxType type, object userData = null)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    this.RestartSequence(this.m_SkinRenderDic, this.SequenceDic, type, userData);
  }

  protected void RestartSequence(
    Dictionary<string, List<SkinRender>> skinDic,
    Dictionary<SkinRender.ShaderVfxType, Sequence> seqDic,
    SkinRender.ShaderVfxType type,
    object userData = null)
  {
    this.OnStart(skinDic, type, userData);
    Sequence t;
    if (seqDic.TryGetValue(type, out t) && t != null)
    {
      bool flag = false;
      if (type == SkinRender.ShaderVfxType.ChangeCharacter)
      {
        object obj;
        if (this._lastUserData.TryGetValue(type, out obj))
        {
          if (userData == null && obj == null)
            flag = true;
          else if (userData != null && userData.Equals(obj))
            flag = true;
        }
        else if (userData == null)
          flag = false;
      }
      if (flag)
      {
        if (TweenExtensions.IsActive((Tween) t))
        {
          TweenExtensions.Restart((Tween) t);
          return;
        }
        this.NewSequence(skinDic, seqDic, type, userData);
        return;
      }
      TweenExtensions.Kill((Tween) t);
    }
    this.NewSequence(skinDic, seqDic, type, userData);
  }

  private void OnStart(
    Dictionary<string, List<SkinRender>> skinDic,
    SkinRender.ShaderVfxType type,
    object userData = null)
  {
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in skinDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].OnStart(type, userData);
    }
  }

  private void NewSequence(
    Dictionary<string, List<SkinRender>> skinDic,
    Dictionary<SkinRender.ShaderVfxType, Sequence> dictionary,
    SkinRender.ShaderVfxType type,
    object userData = null)
  {
    Sequence sequence = TweenSettingsExtensions.SetId<Sequence>(TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false), $"SkinVfx_{type}");
    dictionary[type] = sequence;
    this._lastUserData[type] = userData;
    this.FindDisabledChildrenForDissolve(skinDic, type, userData);
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in skinDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].SetMatProperty(type, ref sequence, userData);
    }
    TweenExtensions.Play<Sequence>(sequence);
  }

  private void FindDisabledChildrenForDissolve(
    Dictionary<string, List<SkinRender>> skinDic,
    SkinRender.ShaderVfxType type,
    object userData)
  {
    if (type != SkinRender.ShaderVfxType.Dissolve && type != SkinRender.ShaderVfxType.InverseDissolve || !(userData is DissolveConfigBase configBase) || !configBase.FindDisableChild)
      return;
    Dictionary<string, List<SkinRender>> targetDic = new Dictionary<string, List<SkinRender>>();
    this.FindDisabledChildrenForDissolve(configBase, targetDic);
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in targetDic)
    {
      if (!skinDic.ContainsKey(keyValuePair.Key))
      {
        skinDic[keyValuePair.Key] = keyValuePair.Value;
      }
      else
      {
        foreach (SkinRender skinRender in keyValuePair.Value)
        {
          if (!skinDic[keyValuePair.Key].Contains(skinRender))
            skinDic[keyValuePair.Key].Add(skinRender);
        }
      }
    }
  }

  private void FindDisabledChildrenForDissolve(
    DissolveConfigBase configBase,
    Dictionary<string, List<SkinRender>> targetDic)
  {
    if (configBase == null || configBase.childRootConfigs == null || configBase.childRootConfigs.Count == 0)
      return;
    foreach (KeyValuePair<SkinnedMeshRenderer, DissolveChildRootConfig> childRootConfig in configBase.childRootConfigs)
    {
      SkinnedMeshRenderer key = childRootConfig.Key;
      if (!((UnityEngine.Object) key == (UnityEngine.Object) null) && !((UnityEngine.Object) key.transform == (UnityEngine.Object) null))
      {
        Renderer[] componentsInChildren = key.transform.GetComponentsInChildren<Renderer>();
        if (componentsInChildren != null && componentsInChildren.Length != 0)
        {
          foreach (Renderer skin in componentsInChildren)
          {
            if (!skin.gameObject.activeInHierarchy)
            {
              string name = skin.name;
              SkinRender skinRender = new SkinRender(skin);
              List<SkinRender> skinRenderList;
              if (targetDic.TryGetValue(name, out skinRenderList))
              {
                if (!skinRenderList.Contains(skinRender))
                  skinRenderList.Add(skinRender);
              }
              else
                targetDic[name] = new List<SkinRender>()
                {
                  skinRender
                };
            }
          }
        }
      }
    }
  }

  public void AddMat(Material material, float resetTimer)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.AddMat(material, resetTimer);
      }
    }
  }

  public void AddMat(string skinRenderName, Material material, float resetTimer)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    if (!string.IsNullOrEmpty(skinRenderName))
    {
      foreach (string key in skinRenderName.Split('|', StringSplitOptions.None))
      {
        List<SkinRender> skinRenderList;
        if (this.m_SkinRenderDic.TryGetValue(key, out skinRenderList) && !LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
        {
          foreach (SkinRender skinRender in skinRenderList)
            skinRender.AddMat(material, resetTimer);
        }
      }
    }
    else
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
      {
        string str;
        List<SkinRender> skinRenderList1;
        keyValuePair.Deconstruct(out str, out skinRenderList1);
        List<SkinRender> skinRenderList2 = skinRenderList1;
        if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        {
          foreach (SkinRender skinRender in skinRenderList2)
            skinRender.AddMat(material, resetTimer);
        }
      }
    }
  }

  public void ReplaceMat(string skinRenderName, Material material, float resetTimer, int index = -1)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    if (!string.IsNullOrEmpty(skinRenderName))
    {
      foreach (string key in skinRenderName.Split('|', StringSplitOptions.None))
      {
        List<SkinRender> skinRenderList;
        if (this.m_SkinRenderDic.TryGetValue(key, out skinRenderList) && !LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
        {
          foreach (SkinRender skinRender in skinRenderList)
            skinRender.ReplaceMat(material, resetTimer, index);
        }
      }
    }
    else
    {
      foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
      {
        string str;
        List<SkinRender> skinRenderList1;
        keyValuePair.Deconstruct(out str, out skinRenderList1);
        List<SkinRender> skinRenderList2 = skinRenderList1;
        if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        {
          foreach (SkinRender skinRender in skinRenderList2)
            skinRender.ReplaceMat(material, resetTimer, index);
        }
      }
    }
  }

  public void ResetSkin()
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ResetSkin();
      }
    }
  }

  public void ResetMat()
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
          skinRender.ResetTempMat();
      }
    }
  }

  public virtual void ChangeRenderQueue(string propertyName, int targetQueue)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeRenderQueue(targetQueue, propertyName);
    }
  }

  public virtual void ChangeChildRenderQueue(
    string childName,
    string propertyName,
    int targetQueue)
  {
    List<SkinRender> skinRenderList;
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0 || !this.m_SkinRenderDic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    skinRenderList[this.Lod0Level].ChangeRenderQueue(targetQueue, propertyName);
  }

  public virtual void ChangeMatProperty(string propertyName, float value)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeMatProperty(propertyName, value);
    }
  }

  public virtual void ChangeMatProperty(
    string propertyName,
    float value,
    float duration,
    Ease easeType,
    float overShoot,
    float period)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeMatProperty(propertyName, value, duration, easeType, overShoot, period);
    }
  }

  public virtual void ChangeMatProperty(
    string propertyName,
    float value,
    float duration,
    Ease easeType)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeMatProperty(propertyName, value, duration, easeType);
    }
  }

  public virtual void ChangeMatProperty(
    string propertyName,
    float startVale,
    float endValue,
    float duration,
    Ease easeType)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeMatProperty(propertyName, startVale, endValue, duration, easeType);
    }
  }

  public virtual void ChangeMatProperty(string propertyName, Color color)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeMatProperty(propertyName, color);
    }
  }

  public virtual void ChangeMatProperty(
    string propertyName,
    Color color,
    float duration,
    Ease easeType)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeMatProperty(propertyName, color, duration, easeType);
    }
  }

  public virtual void ChangeMatProperty(
    string propertyName,
    Color startVale,
    Color endValue,
    float duration,
    Ease easeType)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeMatProperty(propertyName, startVale, endValue, duration, easeType);
    }
  }

  public virtual void ChangeMatProperty(
    string propertyName,
    Color color,
    float duration,
    Ease easeType,
    float overShoot,
    float period)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeMatProperty(propertyName, color, duration, easeType, overShoot, period);
    }
  }

  public void ChangeMatProperty(string propertyName, string texturePath, bool globalProperty = false)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeMatProperty(propertyName, texturePath, globalProperty);
    }
  }

  public virtual void ChangeMatColorAlphaProperty(
    string propertyName,
    float startVale,
    float endValue,
    float duration,
    Ease easeType)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeMatAlphaProperty(propertyName, startVale, endValue, duration, easeType);
    }
  }

  public virtual void ChangeChildMatProperty(string childName, string propertyName, float value)
  {
    List<SkinRender> skinRenderList;
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0 || !this.m_SkinRenderDic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    skinRenderList[this.Lod0Level].ChangeMatProperty(propertyName, value);
  }

  public virtual void ChangeChildMatProperty(
    string childName,
    string propertyName,
    float value,
    float duration,
    Ease easeType)
  {
    List<SkinRender> skinRenderList;
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0 || !this.m_SkinRenderDic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    skinRenderList[this.Lod0Level].ChangeMatProperty(propertyName, value, duration, easeType);
  }

  public virtual void ChangeChildMatProperty(
    string childName,
    string propertyName,
    float startValue,
    float endValue,
    float duration,
    Ease easeType)
  {
    List<SkinRender> skinRenderList;
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0 || !this.m_SkinRenderDic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    skinRenderList[this.Lod0Level].ChangeMatProperty(propertyName, startValue, endValue, duration, easeType);
  }

  public virtual void ChangeChildMatProperty(string childName, string propertyName, Color color)
  {
    List<SkinRender> skinRenderList;
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0 || !this.m_SkinRenderDic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    skinRenderList[this.Lod0Level].ChangeMatProperty(propertyName, color);
  }

  public virtual void ChangeChildMatProperty(
    string childName,
    string propertyName,
    Color color,
    float duration,
    Ease easeType)
  {
    List<SkinRender> skinRenderList;
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0 || !this.m_SkinRenderDic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    skinRenderList[this.Lod0Level].ChangeMatProperty(propertyName, color, duration, easeType);
  }

  public virtual void ChangeChildMatProperty(
    string childName,
    string propertyName,
    Color startColor,
    Color endColor,
    float duration,
    Ease easeType)
  {
    List<SkinRender> skinRenderList;
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0 || !this.m_SkinRenderDic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    skinRenderList[this.Lod0Level].ChangeMatProperty(propertyName, startColor, endColor, duration, easeType);
  }

  public virtual void ChangeChildMatColorAlphaProperty(
    string childName,
    string propertyName,
    float startVale,
    float endValue,
    float duration,
    Ease easeType)
  {
    List<SkinRender> skinRenderList;
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0 || !this.m_SkinRenderDic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    skinRenderList[this.Lod0Level].ChangeMatProperty(propertyName, startVale, endValue, duration, easeType);
  }

  public virtual void ChangeMatProperty(string propertyName, int value)
  {
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        skinRenderList2[this.Lod0Level].ChangeMatProperty(propertyName, value);
    }
  }

  public bool HurtBoxBeHitRim(string childName, Color end1, float end2, ref Sequence sequence)
  {
    List<SkinRender> skinRenderList;
    if (this.m_SkinRenderDic == null || !this.m_SkinRenderDic.TryGetValue(childName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return false;
    skinRenderList[this.Lod0Level].HurtBoxBeHitRim(end1, end2, ref sequence);
    return true;
  }

  public bool TryGetMatPropertyColor(string name, out Color color)
  {
    color = Color.black;
    if (this.m_SkinRenderDic == null || this.m_SkinRenderDic.Count == 0)
      return false;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
        {
          if (skinRender.TryGetMatPropertyColor(name, out color))
            return true;
        }
      }
    }
    return false;
  }

  public bool TryGetMatAdvPropertyColor(
    int areaID,
    out int channelVal,
    out int channelSubVal,
    out int channelBlendVal,
    out float colorNormalVal,
    out float colorOffsetVal,
    out Color colorA,
    out Color colorB,
    out Color colorC)
  {
    channelVal = channelSubVal = channelBlendVal = 0;
    colorNormalVal = colorOffsetVal = 0.0f;
    colorA = colorB = colorC = Color.white;
    string channelName;
    string channelSubName;
    string colorNormalName;
    string colorOffsetName;
    string colorAName;
    string colorBName;
    string colorCName;
    string blendName;
    if (!CharacterFrameColorMgr.GetAreaAdvancePropertyNames(areaID, out channelName, out channelSubName, out colorNormalName, out colorOffsetName, out colorAName, out colorBName, out colorCName, out blendName))
      return false;
    int id1 = ShaderPropertyIDCache.GetID(channelName);
    int id2 = ShaderPropertyIDCache.GetID(channelSubName);
    int id3 = ShaderPropertyIDCache.GetID(colorNormalName);
    int id4 = ShaderPropertyIDCache.GetID(colorOffsetName);
    int id5 = ShaderPropertyIDCache.GetID(blendName);
    bool advPropertyColor = false;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in this.m_SkinRenderDic)
    {
      string str;
      List<SkinRender> skinRenderList1;
      keyValuePair.Deconstruct(out str, out skinRenderList1);
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if (!LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
      {
        foreach (SkinRender skinRender in skinRenderList2)
        {
          if (channelVal == 0 && skinRender.HasProperty(id1))
          {
            advPropertyColor = true;
            channelVal = skinRender.GetInt(id1);
          }
          if (channelSubVal == 0 && skinRender.HasProperty(id2))
            channelSubVal = skinRender.GetInt(id2);
          if ((double) colorNormalVal == 0.0 && skinRender.HasProperty(id3))
            colorNormalVal = skinRender.GetFloat(id3);
          if ((double) colorOffsetVal == 0.0 && skinRender.HasProperty(id4))
            colorOffsetVal = skinRender.GetFloat(id4);
          if (channelBlendVal == 0 && skinRender.HasProperty(id5))
            channelBlendVal = skinRender.GetInt(id5);
          if (colorA == Color.white)
            skinRender.TryGetMatPropertyColor(colorAName, out colorA);
          if (colorB == Color.white)
            skinRender.TryGetMatPropertyColor(colorBName, out colorB);
          if (colorC == Color.white)
            skinRender.TryGetMatPropertyColor(colorCName, out colorC);
        }
      }
    }
    return advPropertyColor;
  }

  public virtual void SetMaterialProperty(
    string rendererName,
    string propertyName,
    object value,
    int materialIndex = 0)
  {
    List<SkinRender> skinRenderList;
    if (string.IsNullOrEmpty(rendererName) || string.IsNullOrEmpty(propertyName) || this.m_SkinRenderDic == null || !this.m_SkinRenderDic.TryGetValue(rendererName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    foreach (SkinRender skinRender in skinRenderList)
      skinRender.SetMaterialProperty(propertyName, value, materialIndex);
  }

  public virtual void SetMaterialColor(
    string rendererName,
    string propertyName,
    Color color,
    float intensity = 1f,
    int materialIndex = 0)
  {
    List<SkinRender> skinRenderList;
    if (string.IsNullOrEmpty(rendererName) || string.IsNullOrEmpty(propertyName) || this.m_SkinRenderDic == null || !this.m_SkinRenderDic.TryGetValue(rendererName, out skinRenderList) || LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList))
      return;
    Color color1 = color;
    if ((double) intensity != 1.0)
    {
      float num = Mathf.Pow(2f, intensity);
      color1 = new Color(color.r * num, color.g * num, color.b * num, color.a);
    }
    foreach (SkinRender skinRender in skinRenderList)
      skinRender.SetMaterialProperty(propertyName, (object) color1, materialIndex);
  }

  public virtual bool FindAndAddRenderer(string childName)
  {
    if (string.IsNullOrEmpty(childName) || (UnityEngine.Object) this._parent == (UnityEngine.Object) null)
      return false;
    Transform transform = this._parent.Find(childName);
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      return false;
    Renderer component = transform.GetComponent<Renderer>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return false;
    if (this.m_SkinRenderDic == null)
      this.m_SkinRenderDic = new Dictionary<string, List<SkinRender>>();
    SkinRender skinRender = new SkinRender(component);
    List<SkinRender> skinRenderList;
    if (this.m_SkinRenderDic.TryGetValue(childName, out skinRenderList))
    {
      skinRenderList.Add(skinRender);
    }
    else
    {
      skinRenderList = new List<SkinRender>() { skinRender };
      this.m_SkinRenderDic.Add(childName, skinRenderList);
    }
    if (this.m_InitialEnabledStates == null)
      this.m_InitialEnabledStates = new Dictionary<string, Dictionary<int, bool>>();
    Dictionary<int, bool> dictionary;
    if (!this.m_InitialEnabledStates.TryGetValue(childName, out dictionary))
    {
      dictionary = new Dictionary<int, bool>();
      this.m_InitialEnabledStates[childName] = dictionary;
    }
    dictionary[skinRenderList.Count - 1] = skinRender.Enable;
    return true;
  }

  public static bool SetMaterialPropertyForBeUnit(
    BeUnit beUnit,
    string childName,
    string propertyName,
    object value,
    int materialIndex = 0)
  {
    if (beUnit == null || (UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null || string.IsNullOrEmpty(propertyName))
      return false;
    SkinRendererGroup skinRenderGroup = beUnit.beObject.skinRenderGroup;
    if (skinRenderGroup == null)
      return false;
    if (!string.IsNullOrEmpty(childName))
    {
      if ((skinRenderGroup.m_SkinRenderDic == null || !skinRenderGroup.m_SkinRenderDic.ContainsKey(childName) || skinRenderGroup.m_SkinRenderDic[childName] == null || skinRenderGroup.m_SkinRenderDic[childName].Count == 0) && !skinRenderGroup.FindAndAddRenderer(childName))
        return false;
      skinRenderGroup.SetMaterialProperty(childName, propertyName, value, materialIndex);
      return true;
    }
    if (skinRenderGroup.m_SkinRenderDic == null || skinRenderGroup.m_SkinRenderDic.Count == 0)
      return false;
    bool flag = false;
    foreach (string key in skinRenderGroup.m_SkinRenderDic.Keys)
    {
      skinRenderGroup.SetMaterialProperty(key, propertyName, value, materialIndex);
      flag = true;
    }
    return flag;
  }

  public static bool SetMaterialColorForBeUnit(
    BeUnit beUnit,
    string childName,
    string propertyName,
    Color color,
    float intensity = 1f,
    int materialIndex = 0,
    bool applyColor = true)
  {
    if (beUnit == null || (UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null || string.IsNullOrEmpty(propertyName))
      return false;
    SkinRendererGroup skinRenderGroup = beUnit.beObject.skinRenderGroup;
    if (skinRenderGroup == null)
      return false;
    if (childName == "Weapon" && skinRenderGroup is CharacterSkinRendererGroup skinRendererGroup)
    {
      if (skinRendererGroup.WeaponSkinRenderDic == null || skinRendererGroup.WeaponSkinRenderDic.Count == 0)
        return false;
      bool flag = false;
      if (applyColor)
      {
        Color color1 = color;
        if ((double) intensity != 1.0)
        {
          float num = Mathf.Pow(2f, intensity);
          color1 = new Color(color.r * num, color.g * num, color.b * num, color.a);
        }
        foreach (List<SkinRender> skinRenderList in skinRendererGroup.WeaponSkinRenderDic.Values)
        {
          if (skinRenderList != null && skinRenderList.Count != 0)
          {
            foreach (SkinRender skinRender in skinRenderList)
            {
              skinRender.SetMaterialProperty(propertyName, (object) color1, materialIndex);
              flag = true;
            }
          }
        }
      }
      else
      {
        foreach (List<SkinRender> skinRenderList in skinRendererGroup.WeaponSkinRenderDic.Values)
        {
          if (skinRenderList != null && skinRenderList.Count != 0)
          {
            foreach (SkinRender skinRender in skinRenderList)
            {
              Color color2;
              if (skinRender.TryGetOriginalMatPropertyColor(propertyName, out color2))
              {
                skinRender.SetMaterialColorWithIntensity(propertyName, color2, intensity, materialIndex);
                flag = true;
              }
            }
          }
        }
      }
      return flag;
    }
    if (!string.IsNullOrEmpty(childName))
    {
      if ((skinRenderGroup.m_SkinRenderDic == null || !skinRenderGroup.m_SkinRenderDic.ContainsKey(childName) || skinRenderGroup.m_SkinRenderDic[childName] == null || skinRenderGroup.m_SkinRenderDic[childName].Count == 0) && !skinRenderGroup.FindAndAddRenderer(childName))
        return false;
      if (applyColor)
      {
        skinRenderGroup.SetMaterialColor(childName, propertyName, color, intensity, materialIndex);
        return true;
      }
      bool flag = false;
      List<SkinRender> skinRenderList = skinRenderGroup.m_SkinRenderDic[childName];
      if (skinRenderList != null)
      {
        foreach (SkinRender skinRender in skinRenderList)
        {
          Color color3;
          if (skinRender != null && skinRender.TryGetOriginalMatPropertyColor(propertyName, out color3))
          {
            skinRender.SetMaterialColorWithIntensity(propertyName, color3, intensity, materialIndex);
            flag = true;
          }
        }
      }
      return flag;
    }
    if (skinRenderGroup.m_SkinRenderDic == null || skinRenderGroup.m_SkinRenderDic.Count == 0)
      return false;
    bool flag1 = false;
    foreach (string key in skinRenderGroup.m_SkinRenderDic.Keys)
    {
      if (applyColor)
      {
        skinRenderGroup.SetMaterialColor(key, propertyName, color, intensity, materialIndex);
        flag1 = true;
      }
      else
      {
        List<SkinRender> skinRenderList = skinRenderGroup.m_SkinRenderDic[key];
        if (skinRenderList != null && skinRenderList.Count != 0)
        {
          foreach (SkinRender skinRender in skinRenderList)
          {
            Color color4;
            if (skinRender != null && skinRender.TryGetOriginalMatPropertyColor(propertyName, out color4))
            {
              skinRender.SetMaterialColorWithIntensity(propertyName, color4, intensity, materialIndex);
              flag1 = true;
            }
          }
        }
      }
    }
    return flag1;
  }

  public virtual void BatchBeHitRim(
    Dictionary<string, List<SkinRender>> skinRenderDic,
    List<string> rendererNames = null)
  {
    if (skinRenderDic == null || skinRenderDic.Count == 0)
      return;
    double num1 = 0.30000001192092896;
    float fadeInDuration = (float) (num1 / 2.0);
    float fadeOutDuration = (float) (num1 / 2.0);
    Color materialRimColor = GameConfigUtilities.CharacterHitMaterialRimColor;
    int num2 = 0;
    string str1;
    List<SkinRender> skinRenderList1;
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in skinRenderDic)
    {
      keyValuePair.Deconstruct(out str1, out skinRenderList1);
      string str2 = str1;
      List<SkinRender> skinRenderList2 = skinRenderList1;
      if ((rendererNames == null || rendererNames.Contains(str2)) && !LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList2))
        num2 += skinRenderList2.Count;
    }
    if (num2 == 0)
      return;
    this.materials.Clear();
    this.startValues.Clear();
    this.targetValues.Clear();
    this.colors.Clear();
    this.materialsToStop.Clear();
    foreach (KeyValuePair<string, List<SkinRender>> keyValuePair in skinRenderDic)
    {
      keyValuePair.Deconstruct(out str1, out skinRenderList1);
      string str3 = str1;
      List<SkinRender> skinRenderList3 = skinRenderList1;
      if ((rendererNames == null || rendererNames.Contains(str3)) && !LinqExtensions.IsNullOrEmpty<SkinRender>((IList<SkinRender>) skinRenderList3))
      {
        foreach (SkinRender skinRender in skinRenderList3)
        {
          List<MaterialData> matBalls = skinRender.GetMatBalls();
          if (matBalls != null)
          {
            foreach (MaterialData materialData in matBalls)
            {
              Material material = materialData.Material;
              if (material.HasProperty(MaterialDataManager.RimStrength))
              {
                this.materialsToStop.Add(material);
                this.materials.Add(material);
                this.startValues.Add(material.GetFloat(MaterialDataManager.RimStrength));
                this.targetValues.Add(1f);
                this.colors.Add(materialRimColor);
                material.SetColor(MaterialDataManager.RimColor, materialRimColor);
              }
            }
          }
        }
      }
    }
    if (this.materials.Count == 0)
      return;
    foreach (Material material in this.materialsToStop)
      MaterialAnimationManager.StopAnimations(material);
    MaterialAnimationManager.CreateFloatSequenceAnimation((IList<Material>) this.materials, MaterialDataManager.RimStrength, fadeInDuration, fadeOutDuration);
  }
}
