// Decompiled with JetBrains decompiler
// Type: MeshMateriaCacheData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class MeshMateriaCacheData : MonoBehaviour
{
  private Renderer meshRenderer;
  private List<Material> matLists;
  private Dictionary<Material, Dictionary<int, int>> matOriIntDic;
  private bool isDestroyed;
  private List<int> validIndex;

  private void OnEnable() => this.isDestroyed = false;

  public void SetValidIndex(List<int> indexList)
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) indexList))
    {
      this.validIndex = (List<int>) null;
    }
    else
    {
      if (this.validIndex == null)
        this.validIndex = IPool<int>.Get();
      this.validIndex.Clear();
      this.validIndex.AddRange((IEnumerable<int>) indexList);
    }
  }

  public bool GetValidMats(out List<Material> mats)
  {
    mats = (List<Material>) null;
    List<Material> allMats = this.GetAllMats();
    if (LinqExtensions.IsNullOrEmpty<Material>((IList<Material>) allMats))
      return false;
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) this.validIndex))
    {
      mats = allMats;
      return false;
    }
    mats = IPool<Material>.Get();
    mats.Clear();
    for (int index1 = 0; index1 < this.validIndex.Count; ++index1)
    {
      int index2 = this.validIndex[index1];
      if (index2 >= 0 && index2 < allMats.Count)
      {
        Material material = allMats[index2];
        if (!mats.Contains(material))
          mats.Add(material);
      }
    }
    if (!LinqExtensions.IsNullOrEmpty<Material>((IList<Material>) mats))
      return true;
    IPool<Material>.Release(mats);
    mats = (List<Material>) null;
    return false;
  }

  public List<Material> GetAllMats()
  {
    if ((Object) this.meshRenderer == (Object) null || LinqExtensions.IsNullOrEmpty<Material>((IList<Material>) this.matLists))
      this.ResetMats();
    if (this.meshRenderer.sharedMaterials.Length != this.matLists.Count)
      this.ResetMats();
    return this.matLists;
  }

  public void RecordIntTypeOriginalProperties(int singPro, params int[] pros)
  {
    List<Material> allMats = this.GetAllMats();
    if (LinqExtensions.IsNullOrEmpty<Material>((IList<Material>) allMats))
      return;
    this.matOriIntDic = this.matOriIntDic ?? new Dictionary<Material, Dictionary<int, int>>();
    if (pros == null || pros.Length == 0)
      return;
    foreach (Material key in allMats)
    {
      if (key.HasProperty(singPro))
      {
        Dictionary<int, int> dictionary;
        if (!this.matOriIntDic.TryGetValue(key, out dictionary))
        {
          dictionary = new Dictionary<int, int>();
          this.matOriIntDic[key] = dictionary;
        }
        foreach (int pro in pros)
        {
          if (!dictionary.ContainsKey(pro))
          {
            int renderQueue;
            if (pro == -1)
              renderQueue = key.renderQueue;
            else if (key.HasProperty(pro))
              renderQueue = key.GetInt(pro);
            else
              continue;
            this.matOriIntDic[key][pro] = renderQueue;
          }
        }
      }
    }
  }

  public bool GetOriginalCacheIntProperty(Material mat, int propertyID, out int result)
  {
    result = 0;
    Dictionary<Material, Dictionary<int, int>> matOriIntDic = this.matOriIntDic;
    Dictionary<int, int> dictionary;
    // ISSUE: explicit non-virtual call
    return (matOriIntDic != null ? ((matOriIntDic.Count) > 0 ? 1 : 0) : 0) != 0 && this.matOriIntDic.TryGetValue(mat, out dictionary) && dictionary.TryGetValue(propertyID, out result);
  }

  public void ResetOriMatPro()
  {
    Dictionary<Material, Dictionary<int, int>> matOriIntDic = this.matOriIntDic;
    // ISSUE: explicit non-virtual call
    if ((matOriIntDic != null ? ((matOriIntDic.Count) > 0 ? 1 : 0) : 0) == 0)
      return;
    foreach (KeyValuePair<Material, Dictionary<int, int>> keyValuePair1 in this.matOriIntDic)
    {
      Material key = keyValuePair1.Key;
      if ((Object) key != (Object) null)
      {
        Dictionary<int, int> dictionary = keyValuePair1.Value;
        // ISSUE: explicit non-virtual call
        if ((dictionary != null ? ((dictionary.Count) > 0 ? 1 : 0) : 0) != 0)
        {
          foreach (KeyValuePair<int, int> keyValuePair2 in keyValuePair1.Value)
          {
            if (keyValuePair2.Key == -1)
              key.renderQueue = keyValuePair2.Value;
            else
              key.SetInt(keyValuePair2.Key, keyValuePair2.Value);
          }
        }
      }
    }
  }

  private void OnDestroy()
  {
    this.isDestroyed = true;
    this.matLists?.Clear();
    this.matLists = (List<Material>) null;
    this.matOriIntDic?.Clear();
    this.matOriIntDic = (Dictionary<Material, Dictionary<int, int>>) null;
    if (this.validIndex == null)
      return;
    IPool<int>.Release(this.validIndex);
  }

  public void ResetMats()
  {
    if (this.isDestroyed)
      return;
    this.meshRenderer = this.GetComponent<Renderer>();
    if (!(bool) (Object) this.meshRenderer)
      return;
    this.matLists = this.matLists ?? new List<Material>();
    this.matLists.Clear();
    foreach (Material material in this.meshRenderer.materials)
      this.matLists.Add(material);
  }
}
