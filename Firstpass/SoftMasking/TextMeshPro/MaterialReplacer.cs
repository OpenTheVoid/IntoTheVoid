// Decompiled with JetBrains decompiler
// Type: SoftMasking.TextMeshPro.MaterialReplacer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace SoftMasking.TextMeshPro;

[GlobalMaterialReplacer]
public class MaterialReplacer : IMaterialReplacer
{
  public int order => 10;

  public Material Replace(Material material)
  {
    if ((bool) (Object) material && (bool) (Object) material.shader && material.shader.name.StartsWith("TextMeshPro/"))
    {
      Shader shader = Shader.Find("Soft Mask/" + material.shader.name);
      if ((bool) (Object) shader)
      {
        Material material1 = new Material(shader);
        material1.CopyPropertiesFromMaterial(material);
        return material1;
      }
    }
    return (Material) null;
  }
}
