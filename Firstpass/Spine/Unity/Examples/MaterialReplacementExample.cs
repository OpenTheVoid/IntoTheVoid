// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.MaterialReplacementExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class MaterialReplacementExample : MonoBehaviour
{
  public Material originalMaterial;
  public Material replacementMaterial;
  public bool replacementEnabled = true;
  public SkeletonAnimation skeletonAnimation;
  [Space]
  public string phasePropertyName = "_FillPhase";
  [Range(0.0f, 1f)]
  public float phase = 1f;
  private bool previousEnabled;
  private MaterialPropertyBlock mpb;

  private void Start()
  {
    this.previousEnabled = this.replacementEnabled;
    this.SetReplacementEnabled(this.replacementEnabled);
    this.mpb = new MaterialPropertyBlock();
  }

  private void Update()
  {
    this.mpb.SetFloat(this.phasePropertyName, this.phase);
    this.GetComponent<MeshRenderer>().SetPropertyBlock(this.mpb);
    if (this.previousEnabled != this.replacementEnabled)
      this.SetReplacementEnabled(this.replacementEnabled);
    this.previousEnabled = this.replacementEnabled;
  }

  private void SetReplacementEnabled(bool active)
  {
    if (this.replacementEnabled)
      this.skeletonAnimation.CustomMaterialOverride[this.originalMaterial] = this.replacementMaterial;
    else
      this.skeletonAnimation.CustomMaterialOverride.Remove(this.originalMaterial);
  }
}
