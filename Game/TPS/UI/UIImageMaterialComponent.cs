// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIImageMaterialComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;
using UnityEngine.UI;
using XLua;

#nullable disable
namespace TPS.UI;

[LuaCallCSharp(GenFlag.No)]
public class UIImageMaterialComponent : MonoBehaviour
{
  private readonly Dictionary<int, Material> _materials = new Dictionary<int, Material>();

  public void SetImageMaterial(Image image, int resID, Action<Material> loaded = null)
  {
    if (resID <= 0 || !(bool) (UnityEngine.Object) image || this._materials == null)
      return;
    Material material;
    if (this._materials.TryGetValue(resID, out material))
    {
      image.material = material;
      Action<Material> action = loaded;
      if (action == null)
        return;
      action(material);
    }
    else
      this.LoadMaterial(resID, (Action<Material>) (asset =>
      {
        image.material = asset;
        Action<Material> action = loaded;
        if (action == null)
          return;
        action(asset);
      }));
  }

  public void ClearImageMaterial(Image image)
  {
    if (!(bool) (UnityEngine.Object) image)
      return;
    image.material = (Material) null;
  }

  public void LoadMaterial(int resID, Action<Material> loaded = null)
  {
    if (resID <= 0 || this._materials == null)
      return;
    string empty = string.Empty;
    if (!ResourceSheetMananger.GetPath(resID, ref empty))
      return;
    ResourceManager.LoadAsset<Material>(AssetPathUtility.GetMaterialAsset(empty), (CallBack<Material>) (material =>
    {
      Action<Material> action = loaded;
      if (action != null)
        action(material);
      this._materials.Add(resID, material);
    }));
  }

  public void UnloadMaterial(int resID)
  {
    Material asset;
    if (this._materials == null || !this._materials.TryGetValue(resID, out asset) || !(bool) (UnityEngine.Object) asset)
      return;
    ResourceManager.UnloadAsset((object) asset);
  }

  public void UnloadAllMaterials()
  {
    if (this._materials == null)
      return;
    foreach (KeyValuePair<int, Material> material in this._materials)
    {
      if ((UnityEngine.Object) material.Value != (UnityEngine.Object) null)
        ResourceManager.UnloadAsset((object) material.Value);
    }
    this._materials.Clear();
  }

  public void OnDestroy() => this.UnloadAllMaterials();
}
