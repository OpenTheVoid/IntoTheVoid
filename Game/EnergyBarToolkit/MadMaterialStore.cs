// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadMaterialStore
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadMaterialStore : MonoBehaviour
{
  private Dictionary<MadMaterialStore.MaterialKey, Material> materials = new Dictionary<MadMaterialStore.MaterialKey, Material>();
  private int nextVariation = 1;

  private void OnDestroy()
  {
    foreach (Object @object in this.materials.Values)
      Object.DestroyImmediate(@object);
  }

  public Material CreateUnique(Texture texture, string shaderName, out int variation)
  {
    variation = this.nextVariation++;
    return this.CreateMaterial(texture, shaderName, variation);
  }

  public Material MaterialFor(Texture texture, string shaderName)
  {
    return this.MaterialFor(texture, shaderName, 0);
  }

  public Material MaterialFor(Texture texture, string shaderName, int variation)
  {
    if ((Object) texture == (Object) null)
    {
      Debug.LogError((object) "null texture", (Object) this);
      return (Material) null;
    }
    if (shaderName == null)
    {
      Debug.LogError((object) "null shader name", (Object) this);
      return (Material) null;
    }
    MadMaterialStore.MaterialKey key = new MadMaterialStore.MaterialKey(texture, shaderName, variation);
    return this.materials.ContainsKey(key) ? this.materials[key] : this.CreateMaterial(texture, shaderName, 0);
  }

  private Material CreateMaterial(Texture texture, string shaderName, int variation)
  {
    MadMaterialStore.MaterialKey key = new MadMaterialStore.MaterialKey(texture, shaderName, variation);
    Shader shader = Shader.Find(shaderName);
    if ((Object) shader == (Object) null)
    {
      Debug.LogError((object) ("Shader not found: " + shaderName));
      return (Material) null;
    }
    Material material = new Material(shader);
    material.mainTexture = texture;
    material.hideFlags = HideFlags.DontSave;
    this.materials.Add(key, material);
    return material;
  }

  private class MaterialKey
  {
    private Texture texture;
    private string shaderName;
    private int variation;

    public MaterialKey(Texture texture, string shaderName, int variation)
    {
      this.texture = texture;
      this.shaderName = shaderName;
      this.variation = variation;
    }

    public override bool Equals(object obj)
    {
      if (obj == null || !(obj is MadMaterialStore.MaterialKey))
        return false;
      MadMaterialStore.MaterialKey materialKey = obj as MadMaterialStore.MaterialKey;
      return (Object) this.texture == (Object) materialKey.texture && this.shaderName == materialKey.shaderName && this.variation == materialKey.variation;
    }

    public override int GetHashCode()
    {
      return ((17 * 23 + this.texture.GetHashCode()) * 23 + this.shaderName.GetHashCode()) * 23 + this.variation.GetHashCode();
    }
  }
}
