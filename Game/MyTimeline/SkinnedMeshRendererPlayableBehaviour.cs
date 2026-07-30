// Decompiled with JetBrains decompiler
// Type: MyTimeline.SkinnedMeshRendererPlayableBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

#nullable disable
namespace MyTimeline;

[Serializable]
public class SkinnedMeshRendererPlayableBehaviour : PlayableBehaviour
{
  public Transform PrefabRoot;
  public SkinQuality skinQuality;
  public bool updateWhenOffscreen;
  public Transform rootBone;
  public ShadowCastingMode shadowCastingMode = ShadowCastingMode.On;
  public bool staticShadowCaster;
  public LightProbeUsage lightProbeUsage = LightProbeUsage.BlendProbes;
  public Transform probeAnchor;
  public bool dynamicOcclusion;
  public uint renderingLayerMask;
  [Tooltip("材质在文件夹中的路径")]
  public List<string> materialPaths = new List<string>();
  public string rootBonePath;
  public string probeAnchorPath;
  private List<Material> _materials;

  public override void OnPlayableCreate(Playable playable)
  {
  }

  public override void OnPlayableDestroy(Playable playable)
  {
  }

  public Transform GetRootBoneTransform()
  {
    return (UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null || string.IsNullOrEmpty(this.rootBonePath) ? this.rootBone : this.PrefabRoot.FindTransform(this.rootBonePath);
  }

  public Transform GetProbeAnchorTransform()
  {
    return (UnityEngine.Object) this.PrefabRoot == (UnityEngine.Object) null || string.IsNullOrEmpty(this.probeAnchorPath) ? this.probeAnchor : this.PrefabRoot.FindTransform(this.probeAnchorPath);
  }

  public List<Material> GetMaterials() => this._materials;

  private void LoadMaterials()
  {
    this._materials = new List<Material>();
    if (this.materialPaths.Count <= 0)
      return;
    foreach (string materialPath in this.materialPaths)
    {
      if (!string.IsNullOrEmpty(materialPath))
        ResourceManager.LoadAsset<Material>(materialPath, (CallBack<Material>) (material => this._materials.Add(material)));
    }
  }

  private void UnloadMaterials()
  {
    List<Material> materials = this._materials;
    if (materials == null || materials.Count <= 0)
      return;
    foreach (Material material in this._materials)
    {
      if ((UnityEngine.Object) material != (UnityEngine.Object) null)
        Resources.UnloadAsset((UnityEngine.Object) material);
    }
    this._materials.Clear();
    this._materials = (List<Material>) null;
  }

  public void UpdateAllObjectPaths()
  {
  }

  public void ResetMaterialPaths() => this.materialPaths?.Clear();

  public void AddMaterialPath(Material material)
  {
    if ((UnityEngine.Object) material == (UnityEngine.Object) null)
      return;
    this.materialPaths.Add(string.Empty);
  }
}
