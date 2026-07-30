// Decompiled with JetBrains decompiler
// Type: RootMotion.FinalIK.VRIKLODController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.FinalIK;

public class VRIKLODController : MonoBehaviour
{
  public Renderer LODRenderer;
  public float LODDistance = 15f;
  public bool allowCulled = true;
  private VRIK ik;

  private void Start() => this.ik = this.GetComponent<VRIK>();

  private void Update() => this.ik.solver.LOD = this.GetLODLevel();

  private int GetLODLevel()
  {
    if (this.allowCulled)
    {
      if ((Object) this.LODRenderer == (Object) null)
        return 0;
      if (!this.LODRenderer.isVisible)
        return 2;
    }
    return (double) (this.ik.transform.position - Camera.main.transform.position).sqrMagnitude > (double) this.LODDistance * (double) this.LODDistance ? 1 : 0;
  }
}
