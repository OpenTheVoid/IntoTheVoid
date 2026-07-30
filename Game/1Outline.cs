// Decompiled with JetBrains decompiler
// Type: Outline
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
[DisallowMultipleComponent]
public class Outline : MonoBehaviour
{
  private static readonly HashSet<Mesh> registeredMeshes = new HashSet<Mesh>();
  [SerializeField]
  private Outline.Mode outlineMode;
  [SerializeField]
  private Color outlineColor = Color.white;
  [SerializeField]
  [Range(0.0f, 10f)]
  private float outlineWidth = 2f;
  [Header("Optional")]
  [SerializeField]
  [Tooltip("Precompute enabled: Per-vertex calculations are performed in the editor and serialized with the object. Precompute disabled: Per-vertex calculations are performed at runtime in Awake(). This may cause a pause for large meshes.")]
  private bool precomputeOutline;
  private bool needsUpdate;
  private bool needsShow;
  private Material outlineFillMaterial;
  private Material outlineMaskMaterial;
  private Renderer[] renderers;
  private bool showState;

  public Outline.Mode OutlineMode
  {
    get => this.outlineMode;
    set
    {
      this.outlineMode = value;
      this.needsUpdate = true;
    }
  }

  public Color OutlineColor
  {
    get => this.outlineColor;
    set
    {
      this.outlineColor = value;
      this.needsUpdate = true;
    }
  }

  public float OutlineWidth
  {
    get => this.outlineWidth;
    set
    {
      this.outlineWidth = value;
      this.needsUpdate = true;
    }
  }

  private void Start()
  {
    this.renderers = this.GetComponentsInChildren<Renderer>();
    this.outlineMaskMaterial = UnityEngine.Object.Instantiate<Material>(Resources.Load<Material>("Materials/OutlineMask"));
    this.outlineFillMaterial = UnityEngine.Object.Instantiate<Material>(Resources.Load<Material>("Materials/OutlineFill"));
    this.outlineMaskMaterial.name = "OutlineMask (Instance)";
    this.outlineFillMaterial.name = "OutlineFill (Instance)";
    this.needsUpdate = true;
    foreach (Renderer renderer in this.renderers)
    {
      List<Material> list = ((IEnumerable<Material>) renderer.sharedMaterials).ToList<Material>();
      list.Add(this.outlineMaskMaterial);
      list.Add(this.outlineFillMaterial);
      renderer.materials = list.ToArray();
    }
  }

  private void Update()
  {
    if (!this.needsUpdate)
      return;
    this.needsUpdate = false;
    this.UpdateMaterialProperties();
  }

  private void OnDestroy()
  {
    if (this.renderers != null)
    {
      foreach (Renderer renderer in this.renderers)
      {
        List<Material> list = ((IEnumerable<Material>) renderer.sharedMaterials).ToList<Material>();
        list.Remove(this.outlineMaskMaterial);
        list.Remove(this.outlineFillMaterial);
        renderer.materials = list.ToArray();
      }
    }
    if ((UnityEngine.Object) this.outlineMaskMaterial != (UnityEngine.Object) null)
      UnityEngine.Object.Destroy((UnityEngine.Object) this.outlineMaskMaterial);
    if (!((UnityEngine.Object) this.outlineFillMaterial != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) this.outlineFillMaterial);
  }

  private void OnValidate()
  {
  }

  public void ShowOutLine(bool show)
  {
    this.needsShow = show != this.showState;
    if (!this.needsShow)
      return;
    this.showState = show;
    this.ShowOrHideOnOutLine(this.showState);
  }

  private void ShowOrHideOnOutLine(bool show)
  {
    this.enabled = this.showState;
    if (show)
    {
      if (this.renderers == null)
        return;
      foreach (Renderer renderer in this.renderers)
      {
        List<Material> list = ((IEnumerable<Material>) renderer.sharedMaterials).ToList<Material>();
        if (!list.Contains(this.outlineMaskMaterial))
          list.Add(this.outlineMaskMaterial);
        if (!list.Contains(this.outlineFillMaterial))
          list.Add(this.outlineFillMaterial);
        renderer.materials = list.ToArray();
      }
    }
    else
    {
      if (this.renderers == null)
        return;
      foreach (Renderer renderer in this.renderers)
      {
        List<Material> list = ((IEnumerable<Material>) renderer.sharedMaterials).ToList<Material>();
        list.Remove(this.outlineMaskMaterial);
        list.Remove(this.outlineFillMaterial);
        renderer.materials = list.ToArray();
      }
    }
  }

  private void CombineSubmeshes(Mesh mesh, Material[] materials)
  {
    if (mesh.subMeshCount == 1 || mesh.subMeshCount > materials.Length)
      return;
    ++mesh.subMeshCount;
    mesh.SetTriangles(mesh.triangles, mesh.subMeshCount - 1);
  }

  private void UpdateMaterialProperties()
  {
    this.outlineFillMaterial.SetColor("_OutlineColor", this.outlineColor);
    switch (this.outlineMode)
    {
      case Outline.Mode.OutlineAll:
        this.outlineMaskMaterial.SetFloat("_ZTest", 8f);
        this.outlineFillMaterial.SetFloat("_ZTest", 8f);
        this.outlineFillMaterial.SetFloat("_OutlineWidth", this.outlineWidth);
        break;
      case Outline.Mode.OutlineVisible:
        this.outlineMaskMaterial.SetFloat("_ZTest", 8f);
        this.outlineFillMaterial.SetFloat("_ZTest", 4f);
        this.outlineFillMaterial.SetFloat("_OutlineWidth", this.outlineWidth);
        break;
      case Outline.Mode.OutlineHidden:
        this.outlineMaskMaterial.SetFloat("_ZTest", 8f);
        this.outlineFillMaterial.SetFloat("_ZTest", 5f);
        this.outlineFillMaterial.SetFloat("_OutlineWidth", this.outlineWidth);
        break;
      case Outline.Mode.OutlineAndSilhouette:
        this.outlineMaskMaterial.SetFloat("_ZTest", 4f);
        this.outlineFillMaterial.SetFloat("_ZTest", 8f);
        this.outlineFillMaterial.SetFloat("_OutlineWidth", this.outlineWidth);
        break;
      case Outline.Mode.SilhouetteOnly:
        this.outlineMaskMaterial.SetFloat("_ZTest", 4f);
        this.outlineFillMaterial.SetFloat("_ZTest", 5f);
        this.outlineFillMaterial.SetFloat("_OutlineWidth", 0.0f);
        break;
    }
  }

  public enum Mode
  {
    OutlineAll,
    OutlineVisible,
    OutlineHidden,
    OutlineAndSilhouette,
    SilhouetteOnly,
  }

  [Serializable]
  private class ListVector3
  {
    public List<Vector3> data;
  }
}
