// Decompiled with JetBrains decompiler
// Type: TerrainShadowsOnly
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
[ExecuteAlways]
public class TerrainShadowsOnly : MonoBehaviour
{
  private Terrain[] terrains;
  public bool renderProjectionOnly;
  private Renderer[] _renderers;

  private void OnEnable() => this.terrains = this.GetComponentsInChildren<Terrain>();

  private void Update() => this.SetTerrainRenderState();

  private void SetTerrainRenderState()
  {
    foreach (Terrain terrain in this.terrains)
    {
      if (this.renderProjectionOnly)
      {
        Material material = new Material(Shader.Find("URP/MYCutCharacterShader"));
        terrain.materialTemplate = material;
        material.DisableKeyword("_MODE_OUTLINEONLY");
        material.DisableKeyword("_MODE_COLOR");
        material.DisableKeyword("_MODE_DIFFUSEONLY");
        material.DisableKeyword("_MODE_TOONWITHSHADOW");
        material.DisableKeyword("_MODE_RIMLIGHT");
        material.DisableKeyword("_MODE_RIMLIGHTREVERSE");
        material.EnableKeyword("_MODE_SHADOWONLY");
        material.DisableKeyword("_MODE_TOONCOLOR");
      }
      else
      {
        Material material = new Material(Shader.Find("Universal Render Pipeline/Terrain/Lit"));
        terrain.materialTemplate = material;
      }
    }
  }
}
