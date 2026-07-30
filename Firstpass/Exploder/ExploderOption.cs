// Decompiled with JetBrains decompiler
// Type: Exploder.ExploderOption
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Exploder;

public class ExploderOption : MonoBehaviour
{
  public bool Plane2D;
  public Color CrossSectionVertexColor = Color.white;
  public Vector4 CrossSectionUV = new Vector4(0.0f, 0.0f, 1f, 1f);
  public bool SplitMeshIslands;
  public bool UseLocalForce;
  public float Force = 30f;
  public Material FragmentMaterial;

  public void DuplicateSettings(ExploderOption options)
  {
    options.Plane2D = this.Plane2D;
    options.CrossSectionVertexColor = this.CrossSectionVertexColor;
    options.CrossSectionUV = this.CrossSectionUV;
    options.SplitMeshIslands = this.SplitMeshIslands;
    options.UseLocalForce = this.UseLocalForce;
    options.Force = this.Force;
    options.FragmentMaterial = this.FragmentMaterial;
  }
}
