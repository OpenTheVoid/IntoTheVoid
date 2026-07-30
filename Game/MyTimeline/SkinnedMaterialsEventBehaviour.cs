// Decompiled with JetBrains decompiler
// Type: MyTimeline.SkinnedMaterialsEventBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace MyTimeline;

public class SkinnedMaterialsEventBehaviour : PlayableBehaviour
{
  public SkinnedMeshRenderer SkinnedMeshRenderer;
  public FaceTransForm FaceTransForm;
  public Dictionary<int, Material> Materials;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    if (!(bool) (Object) this.SkinnedMeshRenderer)
      return;
    Dictionary<int, Material> materials1 = this.Materials;
    if (materials1 == null || materials1.Count <= 0)
      return;
    Material[] materials2 = this.SkinnedMeshRenderer.materials;
    foreach (KeyValuePair<int, Material> material in this.Materials)
    {
      if (material.Key >= 0 && material.Key < materials2.Length && (bool) (Object) materials2[material.Key] && (bool) (Object) material.Value)
        materials2[material.Key] = material.Value;
    }
    this.SkinnedMeshRenderer.materials = materials2;
    if (!(bool) (Object) this.FaceTransForm)
      return;
    this.FaceTransForm.ResetMaterial();
  }
}
