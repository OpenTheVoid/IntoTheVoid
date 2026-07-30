// Decompiled with JetBrains decompiler
// Type: Spine.Unity.MaterialsTextureLoader
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.IO;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

public class MaterialsTextureLoader : TextureLoader
{
  private SpineAtlasAsset atlasAsset;

  public MaterialsTextureLoader(SpineAtlasAsset atlasAsset) => this.atlasAsset = atlasAsset;

  public void Load(AtlasPage page, string path)
  {
    string withoutExtension = Path.GetFileNameWithoutExtension(path);
    Material material1 = (Material) null;
    foreach (Material material2 in this.atlasAsset.materials)
    {
      if ((Object) material2.mainTexture == (Object) null)
      {
        Debug.LogError((object) ("Material is missing texture: " + material2.name), (Object) material2);
        return;
      }
      if (material2.mainTexture.name == withoutExtension)
      {
        material1 = material2;
        break;
      }
    }
    if ((Object) material1 == (Object) null)
    {
      Debug.LogError((object) $"Material with texture name \"{withoutExtension}\" not found for atlas asset: {this.atlasAsset.name}", (Object) this.atlasAsset);
    }
    else
    {
      page.rendererObject = (object) material1;
      if (page.width != 0 && page.height != 0)
        return;
      page.width = material1.mainTexture.width;
      page.height = material1.mainTexture.height;
    }
  }

  public void Unload(object texture)
  {
  }
}
