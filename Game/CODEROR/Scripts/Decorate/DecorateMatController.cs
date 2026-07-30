// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Decorate.DecorateMatController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Decorate;

public class DecorateMatController
{
  private Dictionary<Renderer, Material[]> _originalMaterials = new Dictionary<Renderer, Material[]>();
  private Dictionary<Renderer, List<Material>> _activeEffects = new Dictionary<Renderer, List<Material>>();

  public void AddEffect(Renderer renderer, Material effectMat)
  {
    if (!this._originalMaterials.ContainsKey(renderer))
    {
      this._originalMaterials[renderer] = renderer.sharedMaterials;
      this._activeEffects[renderer] = new List<Material>();
    }
    List<Material> materialList = new List<Material>((IEnumerable<Material>) renderer.sharedMaterials);
    if (materialList.Exists((Predicate<Material>) (m => (bool) (UnityEngine.Object) m && m.name == effectMat.name)))
      return;
    materialList.Add(effectMat);
    renderer.sharedMaterials = materialList.ToArray();
    this._activeEffects[renderer].Add(effectMat);
  }

  public void SetOutLineColor(Color color)
  {
    foreach (List<Material> materialList in this._activeEffects.Values)
    {
      int index = 0;
      for (int count = materialList.Count; index < count; ++index)
      {
        if (materialList[index].name == "DecorateOutline")
        {
          materialList[index].SetColor("_OutlineColor", color);
          break;
        }
      }
    }
  }

  public void RemoveEffect(Renderer renderer, Material effectMat)
  {
    if (!this._activeEffects.ContainsKey(renderer))
      return;
    this._activeEffects[renderer].RemoveAll((Predicate<Material>) (m => (bool) (UnityEngine.Object) m && m.name == effectMat.name));
    if (this._activeEffects[renderer].Count == 0)
    {
      renderer.sharedMaterials = this._originalMaterials[renderer];
      this._originalMaterials.Remove(renderer);
      this._activeEffects.Remove(renderer);
    }
    else
    {
      List<Material> materialList = new List<Material>((IEnumerable<Material>) this._originalMaterials[renderer]);
      materialList.AddRange((IEnumerable<Material>) this._activeEffects[renderer]);
      renderer.sharedMaterials = materialList.ToArray();
    }
  }
}
