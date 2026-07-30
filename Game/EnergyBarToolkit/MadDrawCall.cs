// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadDrawCall
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
[RequireComponent(typeof (MeshFilter), typeof (MeshRenderer))]
public class MadDrawCall : MonoBehaviour
{
  public Mesh mesh;

  private void OnEnable()
  {
    MeshFilter component = this.transform.GetComponent<MeshFilter>();
    if ((Object) this.mesh == (Object) null)
    {
      this.mesh = new Mesh();
      this.mesh.hideFlags = HideFlags.DontSave;
      component.mesh = this.mesh;
    }
    this.mesh.MarkDynamic();
  }

  private void Update()
  {
  }

  private void OnDestroy()
  {
    if (Application.isEditor)
      Object.DestroyImmediate((Object) this.mesh);
    else
      Object.Destroy((Object) this.mesh);
  }

  public void SetMaterial(Material material)
  {
    Renderer component = this.GetComponent<Renderer>();
    if (this.GetComponent<Renderer>().sharedMaterials.Length != 1)
      component.sharedMaterials = new Material[1]
      {
        material
      };
    else
      component.sharedMaterial = material;
  }

  public void SetMaterials(Material[] materials)
  {
    Material[] sharedMaterials = this.GetComponent<Renderer>().sharedMaterials;
    if (sharedMaterials.Length != materials.Length)
    {
      this.GetComponent<Renderer>().sharedMaterials = materials;
    }
    else
    {
      for (int index = 0; index < sharedMaterials.Length; ++index)
      {
        if ((Object) sharedMaterials[index] != (Object) materials[index])
        {
          this.GetComponent<Renderer>().sharedMaterials = materials;
          break;
        }
      }
    }
  }

  public void Destroy()
  {
    MadGameObject.SetActive(this.gameObject, false);
    MadGameObject.SafeDestroy((Object) this.gameObject);
  }

  public static MadDrawCall Create()
  {
    GameObject gameObject = new GameObject("_draw_call");
    gameObject.hideFlags = HideFlags.HideAndDontSave;
    gameObject.AddComponent<MadDrawCall>();
    return gameObject.GetComponent<MadDrawCall>();
  }
}
