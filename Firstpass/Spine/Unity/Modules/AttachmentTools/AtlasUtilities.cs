// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Modules.AttachmentTools.AtlasUtilities
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
namespace Spine.Unity.Modules.AttachmentTools;

public static class AtlasUtilities
{
  internal const TextureFormat SpineTextureFormat = TextureFormat.RGBA32;
  internal const float DefaultMipmapBias = -0.5f;
  internal const bool UseMipMaps = false;
  internal const float DefaultScale = 0.01f;
  private const int NonrenderingRegion = -1;
  private static Dictionary<AtlasRegion, Texture2D> CachedRegionTextures = new Dictionary<AtlasRegion, Texture2D>();
  private static List<Texture2D> CachedRegionTexturesList = new List<Texture2D>();

  public static AtlasRegion ToAtlasRegion(
    this Texture2D t,
    Material materialPropertySource,
    float scale = 0.01f)
  {
    return t.ToAtlasRegion(materialPropertySource.shader, scale, materialPropertySource);
  }

  public static AtlasRegion ToAtlasRegion(
    this Texture2D t,
    Shader shader,
    float scale = 0.01f,
    Material materialPropertySource = null)
  {
    Material m = new Material(shader);
    if ((UnityEngine.Object) materialPropertySource != (UnityEngine.Object) null)
    {
      m.CopyPropertiesFromMaterial(materialPropertySource);
      m.shaderKeywords = materialPropertySource.shaderKeywords;
    }
    m.mainTexture = (Texture) t;
    AtlasPage spineAtlasPage = m.ToSpineAtlasPage();
    float width = (float) t.width;
    float height = (float) t.height;
    AtlasRegion atlasRegion = new AtlasRegion();
    atlasRegion.name = t.name;
    atlasRegion.index = -1;
    atlasRegion.rotate = false;
    Vector2 zero = Vector2.zero;
    Vector2 vector2 = new Vector2(width, height) * scale;
    atlasRegion.width = (int) width;
    atlasRegion.originalWidth = (int) width;
    atlasRegion.height = (int) height;
    atlasRegion.originalHeight = (int) height;
    atlasRegion.offsetX = width * (0.5f - AtlasUtilities.InverseLerp(zero.x, vector2.x, 0.0f));
    atlasRegion.offsetY = height * (0.5f - AtlasUtilities.InverseLerp(zero.y, vector2.y, 0.0f));
    atlasRegion.u = 0.0f;
    atlasRegion.v = 1f;
    atlasRegion.u2 = 1f;
    atlasRegion.v2 = 0.0f;
    atlasRegion.x = 0;
    atlasRegion.y = 0;
    atlasRegion.page = spineAtlasPage;
    return atlasRegion;
  }

  public static AtlasRegion ToAtlasRegionPMAClone(
    this Texture2D t,
    Material materialPropertySource,
    TextureFormat textureFormat = TextureFormat.RGBA32,
    bool mipmaps = false)
  {
    return t.ToAtlasRegionPMAClone(materialPropertySource.shader, textureFormat, mipmaps, materialPropertySource);
  }

  public static AtlasRegion ToAtlasRegionPMAClone(
    this Texture2D t,
    Shader shader,
    TextureFormat textureFormat = TextureFormat.RGBA32,
    bool mipmaps = false,
    Material materialPropertySource = null)
  {
    Material m = new Material(shader);
    if ((UnityEngine.Object) materialPropertySource != (UnityEngine.Object) null)
    {
      m.CopyPropertiesFromMaterial(materialPropertySource);
      m.shaderKeywords = materialPropertySource.shaderKeywords;
    }
    Texture2D clone = t.GetClone(textureFormat, mipmaps);
    clone.ApplyPMA();
    clone.name = t.name + "-pma-";
    m.name = t.name + shader.name;
    m.mainTexture = (Texture) clone;
    AtlasPage spineAtlasPage = m.ToSpineAtlasPage();
    AtlasRegion atlasRegion = clone.ToAtlasRegion(shader);
    atlasRegion.page = spineAtlasPage;
    return atlasRegion;
  }

  public static AtlasPage ToSpineAtlasPage(this Material m)
  {
    AtlasPage spineAtlasPage = new AtlasPage()
    {
      rendererObject = (object) m,
      name = m.name
    };
    Texture mainTexture = m.mainTexture;
    if ((UnityEngine.Object) mainTexture != (UnityEngine.Object) null)
    {
      spineAtlasPage.width = mainTexture.width;
      spineAtlasPage.height = mainTexture.height;
    }
    return spineAtlasPage;
  }

  public static AtlasRegion ToAtlasRegion(this Sprite s, AtlasPage page)
  {
    if (page == null)
      throw new ArgumentNullException(nameof (page), "page cannot be null. AtlasPage determines which texture region belongs and how it should be rendered. You can use material.ToSpineAtlasPage() to get a shareable AtlasPage from a Material, or use the sprite.ToAtlasRegion(material) overload.");
    AtlasRegion atlasRegion = s.ToAtlasRegion();
    atlasRegion.page = page;
    return atlasRegion;
  }

  public static AtlasRegion ToAtlasRegion(this Sprite s, Material material)
  {
    AtlasRegion atlasRegion = s.ToAtlasRegion();
    atlasRegion.page = material.ToSpineAtlasPage();
    return atlasRegion;
  }

  public static AtlasRegion ToAtlasRegionPMAClone(
    this Sprite s,
    Material materialPropertySource,
    TextureFormat textureFormat = TextureFormat.RGBA32,
    bool mipmaps = false)
  {
    return s.ToAtlasRegionPMAClone(materialPropertySource.shader, textureFormat, mipmaps, materialPropertySource);
  }

  public static AtlasRegion ToAtlasRegionPMAClone(
    this Sprite s,
    Shader shader,
    TextureFormat textureFormat = TextureFormat.RGBA32,
    bool mipmaps = false,
    Material materialPropertySource = null)
  {
    Material m = new Material(shader);
    if ((UnityEngine.Object) materialPropertySource != (UnityEngine.Object) null)
    {
      m.CopyPropertiesFromMaterial(materialPropertySource);
      m.shaderKeywords = materialPropertySource.shaderKeywords;
    }
    Texture2D texture = s.ToTexture(textureFormat, mipmaps);
    texture.ApplyPMA();
    texture.name = s.name + "-pma-";
    m.name = texture.name + shader.name;
    m.mainTexture = (Texture) texture;
    AtlasPage spineAtlasPage = m.ToSpineAtlasPage();
    AtlasRegion atlasRegion = s.ToAtlasRegion(true);
    atlasRegion.page = spineAtlasPage;
    return atlasRegion;
  }

  internal static AtlasRegion ToAtlasRegion(this Sprite s, bool isolatedTexture = false)
  {
    AtlasRegion atlasRegion = new AtlasRegion();
    atlasRegion.name = s.name;
    atlasRegion.index = -1;
    atlasRegion.rotate = s.packed && s.packingRotation != 0;
    Bounds bounds = s.bounds;
    Vector2 min = (Vector2) bounds.min;
    Vector2 max = (Vector2) bounds.max;
    Rect rect = s.rect.SpineUnityFlipRect(s.texture.height);
    atlasRegion.width = (int) rect.width;
    atlasRegion.originalWidth = (int) rect.width;
    atlasRegion.height = (int) rect.height;
    atlasRegion.originalHeight = (int) rect.height;
    atlasRegion.offsetX = rect.width * (0.5f - AtlasUtilities.InverseLerp(min.x, max.x, 0.0f));
    atlasRegion.offsetY = rect.height * (0.5f - AtlasUtilities.InverseLerp(min.y, max.y, 0.0f));
    if (isolatedTexture)
    {
      atlasRegion.u = 0.0f;
      atlasRegion.v = 1f;
      atlasRegion.u2 = 1f;
      atlasRegion.v2 = 0.0f;
      atlasRegion.x = 0;
      atlasRegion.y = 0;
    }
    else
    {
      Texture2D texture = s.texture;
      Rect uvRect = AtlasUtilities.TextureRectToUVRect(s.textureRect, texture.width, texture.height);
      atlasRegion.u = uvRect.xMin;
      atlasRegion.v = uvRect.yMax;
      atlasRegion.u2 = uvRect.xMax;
      atlasRegion.v2 = uvRect.yMin;
      atlasRegion.x = (int) rect.x;
      atlasRegion.y = (int) rect.y;
    }
    return atlasRegion;
  }

  public static void GetRepackedAttachments(
    List<Attachment> sourceAttachments,
    List<Attachment> outputAttachments,
    Material materialPropertySource,
    out Material outputMaterial,
    out Texture2D outputTexture,
    int maxAtlasSize = 1024 /*0x0400*/,
    int padding = 2,
    TextureFormat textureFormat = TextureFormat.RGBA32,
    bool mipmaps = false,
    string newAssetName = "Repacked Attachments",
    bool clearCache = false,
    bool useOriginalNonrenderables = true)
  {
    if (sourceAttachments == null)
      throw new ArgumentNullException(nameof (sourceAttachments));
    if (outputAttachments == null)
      throw new ArgumentNullException(nameof (outputAttachments));
    Dictionary<AtlasRegion, int> dictionary = new Dictionary<AtlasRegion, int>();
    List<int> intList = new List<int>();
    List<Texture2D> texture2DList = new List<Texture2D>();
    List<AtlasRegion> atlasRegionList1 = new List<AtlasRegion>();
    outputAttachments.Clear();
    outputAttachments.AddRange((IEnumerable<Attachment>) sourceAttachments);
    int num1 = 0;
    int index1 = 0;
    for (int count = sourceAttachments.Count; index1 < count; ++index1)
    {
      Attachment sourceAttachment = sourceAttachments[index1];
      if (AtlasUtilities.IsRenderable(sourceAttachment))
      {
        Attachment clone = sourceAttachment.GetClone(true);
        AtlasRegion region = clone.GetRegion();
        int num2;
        if (dictionary.TryGetValue(region, out num2))
        {
          intList.Add(num2);
        }
        else
        {
          atlasRegionList1.Add(region);
          texture2DList.Add(region.ToTexture());
          dictionary.Add(region, num1);
          intList.Add(num1);
          ++num1;
        }
        outputAttachments[index1] = clone;
      }
      else
      {
        outputAttachments[index1] = useOriginalNonrenderables ? sourceAttachment : sourceAttachment.GetClone(true);
        intList.Add(-1);
      }
    }
    Texture2D texture2D = new Texture2D(maxAtlasSize, maxAtlasSize, textureFormat, mipmaps);
    texture2D.mipMapBias = -0.5f;
    texture2D.name = newAssetName;
    if (texture2DList.Count > 0)
      texture2D.anisoLevel = texture2DList[0].anisoLevel;
    Rect[] rectArray = texture2D.PackTextures(texture2DList.ToArray(), padding, maxAtlasSize);
    Material m = new Material((UnityEngine.Object) materialPropertySource == (UnityEngine.Object) null ? Shader.Find("Spine/Skeleton") : materialPropertySource.shader);
    if ((UnityEngine.Object) materialPropertySource != (UnityEngine.Object) null)
    {
      m.CopyPropertiesFromMaterial(materialPropertySource);
      m.shaderKeywords = materialPropertySource.shaderKeywords;
    }
    m.name = newAssetName;
    m.mainTexture = (Texture) texture2D;
    AtlasPage spineAtlasPage = m.ToSpineAtlasPage();
    spineAtlasPage.name = newAssetName;
    List<AtlasRegion> atlasRegionList2 = new List<AtlasRegion>();
    int index2 = 0;
    for (int count = atlasRegionList1.Count; index2 < count; ++index2)
    {
      AtlasRegion atlasRegion1 = atlasRegionList1[index2];
      AtlasRegion atlasRegion2 = AtlasUtilities.UVRectToAtlasRegion(rectArray[index2], atlasRegion1.name, spineAtlasPage, atlasRegion1.offsetX, atlasRegion1.offsetY, atlasRegion1.rotate);
      atlasRegionList2.Add(atlasRegion2);
    }
    int index3 = 0;
    for (int count = outputAttachments.Count; index3 < count; ++index3)
    {
      Attachment outputAttachment = outputAttachments[index3];
      if (AtlasUtilities.IsRenderable(outputAttachment))
        outputAttachment.SetRegion(atlasRegionList2[intList[index3]]);
    }
    if (clearCache)
      AtlasUtilities.ClearCache();
    outputTexture = texture2D;
    outputMaterial = m;
  }

  public static Skin GetRepackedSkin(
    this Skin o,
    string newName,
    Material materialPropertySource,
    out Material outputMaterial,
    out Texture2D outputTexture,
    int maxAtlasSize = 1024 /*0x0400*/,
    int padding = 2,
    TextureFormat textureFormat = TextureFormat.RGBA32,
    bool mipmaps = false,
    bool useOriginalNonrenderables = true)
  {
    return o.GetRepackedSkin(newName, materialPropertySource.shader, out outputMaterial, out outputTexture, maxAtlasSize, padding, textureFormat, mipmaps, materialPropertySource, useOriginalNonrenderables);
  }

  public static Skin GetRepackedSkin(
    this Skin o,
    string newName,
    Shader shader,
    out Material outputMaterial,
    out Texture2D outputTexture,
    int maxAtlasSize = 1024 /*0x0400*/,
    int padding = 2,
    TextureFormat textureFormat = TextureFormat.RGBA32,
    bool mipmaps = false,
    Material materialPropertySource = null,
    bool clearCache = false,
    bool useOriginalNonrenderables = true)
  {
    Dictionary<Skin.AttachmentKeyTuple, Attachment> dictionary1 = o != null ? o.Attachments : throw new NullReferenceException("Skin was null");
    Skin repackedSkin = new Skin(newName);
    Dictionary<AtlasRegion, int> dictionary2 = new Dictionary<AtlasRegion, int>();
    List<int> intList = new List<int>();
    List<Attachment> attachmentList = new List<Attachment>();
    List<Texture2D> texture2DList = new List<Texture2D>();
    List<AtlasRegion> atlasRegionList1 = new List<AtlasRegion>();
    int num1 = 0;
    foreach (KeyValuePair<Skin.AttachmentKeyTuple, Attachment> keyValuePair in dictionary1)
    {
      Skin.AttachmentKeyTuple key = keyValuePair.Key;
      Attachment attachment = keyValuePair.Value;
      if (AtlasUtilities.IsRenderable(attachment))
      {
        Attachment clone = attachment.GetClone(true);
        AtlasRegion region = clone.GetRegion();
        int num2;
        if (dictionary2.TryGetValue(region, out num2))
        {
          intList.Add(num2);
        }
        else
        {
          atlasRegionList1.Add(region);
          texture2DList.Add(region.ToTexture());
          dictionary2.Add(region, num1);
          intList.Add(num1);
          ++num1;
        }
        attachmentList.Add(clone);
        repackedSkin.AddAttachment(key.slotIndex, key.name, clone);
      }
      else
        repackedSkin.AddAttachment(key.slotIndex, key.name, useOriginalNonrenderables ? attachment : attachment.GetClone(true));
    }
    Texture2D texture2D = new Texture2D(maxAtlasSize, maxAtlasSize, textureFormat, mipmaps);
    texture2D.mipMapBias = -0.5f;
    texture2D.anisoLevel = texture2DList[0].anisoLevel;
    texture2D.name = newName;
    Rect[] rectArray = texture2D.PackTextures(texture2DList.ToArray(), padding, maxAtlasSize);
    Material m = new Material(shader);
    if ((UnityEngine.Object) materialPropertySource != (UnityEngine.Object) null)
    {
      m.CopyPropertiesFromMaterial(materialPropertySource);
      m.shaderKeywords = materialPropertySource.shaderKeywords;
    }
    m.name = newName;
    m.mainTexture = (Texture) texture2D;
    AtlasPage spineAtlasPage = m.ToSpineAtlasPage();
    spineAtlasPage.name = newName;
    List<AtlasRegion> atlasRegionList2 = new List<AtlasRegion>();
    int index1 = 0;
    for (int count = atlasRegionList1.Count; index1 < count; ++index1)
    {
      AtlasRegion atlasRegion1 = atlasRegionList1[index1];
      AtlasRegion atlasRegion2 = AtlasUtilities.UVRectToAtlasRegion(rectArray[index1], atlasRegion1.name, spineAtlasPage, atlasRegion1.offsetX, atlasRegion1.offsetY, atlasRegion1.rotate);
      atlasRegionList2.Add(atlasRegion2);
    }
    int index2 = 0;
    for (int count = attachmentList.Count; index2 < count; ++index2)
    {
      Attachment attachment = attachmentList[index2];
      if (AtlasUtilities.IsRenderable(attachment))
        attachment.SetRegion(atlasRegionList2[intList[index2]]);
    }
    if (clearCache)
      AtlasUtilities.ClearCache();
    outputTexture = texture2D;
    outputMaterial = m;
    return repackedSkin;
  }

  public static Sprite ToSprite(this AtlasRegion ar, float pixelsPerUnit = 100f)
  {
    return Sprite.Create(ar.GetMainTexture(), ar.GetUnityRect(), new Vector2(0.5f, 0.5f), pixelsPerUnit);
  }

  public static void ClearCache()
  {
    foreach (UnityEngine.Object cachedRegionTextures in AtlasUtilities.CachedRegionTexturesList)
      UnityEngine.Object.Destroy(cachedRegionTextures);
    AtlasUtilities.CachedRegionTextures.Clear();
    AtlasUtilities.CachedRegionTexturesList.Clear();
  }

  public static Texture2D ToTexture(this AtlasRegion ar, TextureFormat textureFormat = TextureFormat.RGBA32, bool mipmaps = false)
  {
    Texture2D destination;
    AtlasUtilities.CachedRegionTextures.TryGetValue(ar, out destination);
    if ((UnityEngine.Object) destination == (UnityEngine.Object) null)
    {
      Texture2D mainTexture = ar.GetMainTexture();
      Rect unityRect = ar.GetUnityRect(mainTexture.height);
      Texture2D texture2D = new Texture2D((int) unityRect.width, (int) unityRect.height, textureFormat, mipmaps);
      texture2D.name = ar.name;
      destination = texture2D;
      AtlasUtilities.CopyTexture(mainTexture, unityRect, destination);
      AtlasUtilities.CachedRegionTextures.Add(ar, destination);
      AtlasUtilities.CachedRegionTexturesList.Add(destination);
    }
    return destination;
  }

  private static Texture2D ToTexture(this Sprite s, TextureFormat textureFormat = TextureFormat.RGBA32, bool mipmaps = false)
  {
    Texture2D texture1 = s.texture;
    Rect textureRect = s.textureRect;
    Texture2D texture2 = new Texture2D((int) textureRect.width, (int) textureRect.height, textureFormat, mipmaps);
    Rect sourceRect = textureRect;
    Texture2D destination = texture2;
    AtlasUtilities.CopyTexture(texture1, sourceRect, destination);
    return texture2;
  }

  private static Texture2D GetClone(this Texture2D t, TextureFormat textureFormat = TextureFormat.RGBA32, bool mipmaps = false)
  {
    Texture2D destination = new Texture2D(t.width, t.height, textureFormat, mipmaps);
    AtlasUtilities.CopyTexture(t, new Rect(0.0f, 0.0f, (float) t.width, (float) t.height), destination);
    return destination;
  }

  private static void CopyTexture(Texture2D source, Rect sourceRect, Texture2D destination)
  {
    if (SystemInfo.copyTextureSupport == CopyTextureSupport.None)
    {
      Color[] pixels = source.GetPixels((int) sourceRect.x, (int) sourceRect.y, (int) sourceRect.width, (int) sourceRect.height);
      destination.SetPixels(pixels);
      destination.Apply();
    }
    else
      Graphics.CopyTexture((Texture) source, 0, 0, (int) sourceRect.x, (int) sourceRect.y, (int) sourceRect.width, (int) sourceRect.height, (Texture) destination, 0, 0, 0, 0);
  }

  private static bool IsRenderable(Attachment a) => a is IHasRendererObject;

  private static Rect SpineUnityFlipRect(this Rect rect, int textureHeight)
  {
    rect.y = (float) textureHeight - rect.y - rect.height;
    return rect;
  }

  private static Rect GetUnityRect(this AtlasRegion region)
  {
    return region.GetSpineAtlasRect().SpineUnityFlipRect(region.page.height);
  }

  private static Rect GetUnityRect(this AtlasRegion region, int textureHeight)
  {
    return region.GetSpineAtlasRect().SpineUnityFlipRect(textureHeight);
  }

  private static Rect GetSpineAtlasRect(this AtlasRegion region, bool includeRotate = true)
  {
    return includeRotate && region.rotate ? new Rect((float) region.x, (float) region.y, (float) region.height, (float) region.width) : new Rect((float) region.x, (float) region.y, (float) region.width, (float) region.height);
  }

  private static Rect UVRectToTextureRect(Rect uvRect, int texWidth, int texHeight)
  {
    uvRect.x *= (float) texWidth;
    uvRect.width *= (float) texWidth;
    uvRect.y *= (float) texHeight;
    uvRect.height *= (float) texHeight;
    return uvRect;
  }

  private static Rect TextureRectToUVRect(Rect textureRect, int texWidth, int texHeight)
  {
    textureRect.x = Mathf.InverseLerp(0.0f, (float) texWidth, textureRect.x);
    textureRect.y = Mathf.InverseLerp(0.0f, (float) texHeight, textureRect.y);
    textureRect.width = Mathf.InverseLerp(0.0f, (float) texWidth, textureRect.width);
    textureRect.height = Mathf.InverseLerp(0.0f, (float) texHeight, textureRect.height);
    return textureRect;
  }

  private static AtlasRegion UVRectToAtlasRegion(
    Rect uvRect,
    string name,
    AtlasPage page,
    float offsetX,
    float offsetY,
    bool rotate)
  {
    Rect rect = AtlasUtilities.UVRectToTextureRect(uvRect, page.width, page.height).SpineUnityFlipRect(page.height);
    int x = (int) rect.x;
    int y = (int) rect.y;
    int num1;
    int num2;
    if (rotate)
    {
      num1 = (int) rect.height;
      num2 = (int) rect.width;
    }
    else
    {
      num1 = (int) rect.width;
      num2 = (int) rect.height;
    }
    return new AtlasRegion()
    {
      page = page,
      name = name,
      u = uvRect.xMin,
      u2 = uvRect.xMax,
      v = uvRect.yMax,
      v2 = uvRect.yMin,
      index = -1,
      width = num1,
      originalWidth = num1,
      height = num2,
      originalHeight = num2,
      offsetX = offsetX,
      offsetY = offsetY,
      x = x,
      y = y,
      rotate = rotate
    };
  }

  private static Texture2D GetMainTexture(this AtlasRegion region)
  {
    return (region.page.rendererObject as Material).mainTexture as Texture2D;
  }

  private static void ApplyPMA(this Texture2D texture, bool applyImmediately = true)
  {
    Color[] pixels = texture.GetPixels();
    int index = 0;
    for (int length = pixels.Length; index < length; ++index)
    {
      Color color = pixels[index];
      float a = color.a;
      color.r *= a;
      color.g *= a;
      color.b *= a;
      pixels[index] = color;
    }
    texture.SetPixels(pixels);
    if (!applyImmediately)
      return;
    texture.Apply();
  }

  private static float InverseLerp(float a, float b, float value)
  {
    return (float) (((double) value - (double) a) / ((double) b - (double) a));
  }
}
