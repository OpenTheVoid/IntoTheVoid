// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SpineAtlasAsset
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
namespace Spine.Unity;

[CreateAssetMenu(fileName = "New Spine Atlas Asset", menuName = "Spine/Spine Atlas Asset")]
public class SpineAtlasAsset : AtlasAssetBase
{
  public TextAsset atlasFile;
  public Material[] materials;
  protected Atlas atlas;

  public override bool IsLoaded => this.atlas != null;

  public override IEnumerable<Material> Materials => (IEnumerable<Material>) this.materials;

  public override int MaterialCount => this.materials != null ? this.materials.Length : 0;

  public override Material PrimaryMaterial => this.materials[0];

  public static SpineAtlasAsset CreateRuntimeInstance(
    TextAsset atlasText,
    Material[] materials,
    bool initialize)
  {
    SpineAtlasAsset instance = ScriptableObject.CreateInstance<SpineAtlasAsset>();
    instance.Reset();
    instance.atlasFile = atlasText;
    instance.materials = materials;
    if (initialize)
      instance.GetAtlas();
    return instance;
  }

  public static SpineAtlasAsset CreateRuntimeInstance(
    TextAsset atlasText,
    Texture2D[] textures,
    Material materialPropertySource,
    bool initialize)
  {
    string[] strArray = atlasText.text.Replace("\r", "").Split('\n', StringSplitOptions.None);
    List<string> stringList = new List<string>();
    for (int index = 0; index < strArray.Length - 1; ++index)
    {
      if (strArray[index].Trim().Length == 0)
        stringList.Add(strArray[index + 1].Trim().Replace(".png", ""));
    }
    Material[] materials = new Material[stringList.Count];
    int index1 = 0;
    for (int count = stringList.Count; index1 < count; ++index1)
    {
      Material material = (Material) null;
      string a = stringList[index1];
      int index2 = 0;
      for (int length = textures.Length; index2 < length; ++index2)
      {
        if (string.Equals(a, textures[index2].name, StringComparison.OrdinalIgnoreCase))
        {
          material = new Material(materialPropertySource);
          material.mainTexture = (Texture) textures[index2];
          break;
        }
      }
      materials[index1] = (UnityEngine.Object) material != (UnityEngine.Object) null ? material : throw new ArgumentException("Could not find matching atlas page in the texture array.");
    }
    return SpineAtlasAsset.CreateRuntimeInstance(atlasText, materials, initialize);
  }

  public static SpineAtlasAsset CreateRuntimeInstance(
    TextAsset atlasText,
    Texture2D[] textures,
    Shader shader,
    bool initialize)
  {
    if ((UnityEngine.Object) shader == (UnityEngine.Object) null)
      shader = Shader.Find("Spine/Skeleton");
    Material materialPropertySource = new Material(shader);
    return SpineAtlasAsset.CreateRuntimeInstance(atlasText, textures, materialPropertySource, initialize);
  }

  private void Reset() => this.Clear();

  public override void Clear() => this.atlas = (Atlas) null;

  public override Atlas GetAtlas()
  {
    if ((UnityEngine.Object) this.atlasFile == (UnityEngine.Object) null)
    {
      Debug.LogError((object) ("Atlas file not set for atlas asset: " + this.name), (UnityEngine.Object) this);
      this.Clear();
      return (Atlas) null;
    }
    if (this.materials == null || this.materials.Length == 0)
    {
      Debug.LogError((object) ("Materials not set for atlas asset: " + this.name), (UnityEngine.Object) this);
      this.Clear();
      return (Atlas) null;
    }
    if (this.atlas != null)
      return this.atlas;
    try
    {
      this.atlas = new Atlas((TextReader) new StringReader(this.atlasFile.text), "", (TextureLoader) new MaterialsTextureLoader(this));
      this.atlas.FlipV();
      return this.atlas;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"Error reading atlas file for atlas asset: {this.name}\n{ex.Message}\n{ex.StackTrace}", (UnityEngine.Object) this);
      return (Atlas) null;
    }
  }

  public Mesh GenerateMesh(string name, Mesh mesh, out Material material, float scale = 0.01f)
  {
    AtlasRegion region = this.atlas.FindRegion(name);
    material = (Material) null;
    if (region != null)
    {
      if ((UnityEngine.Object) mesh == (UnityEngine.Object) null)
      {
        mesh = new Mesh();
        mesh.name = name;
      }
      Vector3[] vector3Array = new Vector3[4];
      Vector2[] vector2Array = new Vector2[4];
      Color[] colorArray = new Color[4]
      {
        Color.white,
        Color.white,
        Color.white,
        Color.white
      };
      int[] numArray = new int[6]{ 0, 1, 2, 2, 3, 0 };
      float x1 = (float) region.width / -2f;
      float x2 = x1 * -1f;
      float y1 = (float) region.height / 2f;
      float y2 = y1 * -1f;
      vector3Array[0] = new Vector3(x1, y2, 0.0f) * scale;
      vector3Array[1] = new Vector3(x1, y1, 0.0f) * scale;
      vector3Array[2] = new Vector3(x2, y1, 0.0f) * scale;
      vector3Array[3] = new Vector3(x2, y2, 0.0f) * scale;
      float u = region.u;
      float v = region.v;
      float u2 = region.u2;
      float v2 = region.v2;
      if (!region.rotate)
      {
        vector2Array[0] = new Vector2(u, v2);
        vector2Array[1] = new Vector2(u, v);
        vector2Array[2] = new Vector2(u2, v);
        vector2Array[3] = new Vector2(u2, v2);
      }
      else
      {
        vector2Array[0] = new Vector2(u2, v2);
        vector2Array[1] = new Vector2(u, v2);
        vector2Array[2] = new Vector2(u, v);
        vector2Array[3] = new Vector2(u2, v);
      }
      mesh.triangles = new int[0];
      mesh.vertices = vector3Array;
      mesh.uv = vector2Array;
      mesh.colors = colorArray;
      mesh.triangles = numArray;
      mesh.RecalculateNormals();
      mesh.RecalculateBounds();
      material = (Material) region.page.rendererObject;
    }
    else
      mesh = (Mesh) null;
    return mesh;
  }
}
