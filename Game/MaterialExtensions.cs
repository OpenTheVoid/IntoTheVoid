// Decompiled with JetBrains decompiler
// Type: MaterialExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public static class MaterialExtensions
{
  public static bool SetIntCached(this Material material, string propertyName, int value)
  {
    int id = ShaderPropertyIDCache.GetID(propertyName);
    if (!material.HasProperty(id))
      return false;
    material.SetInt(id, value);
    return true;
  }

  public static bool SetFloatCached(this Material material, string propertyName, float value)
  {
    int id = ShaderPropertyIDCache.GetID(propertyName);
    if (!material.HasProperty(id))
      return false;
    material.SetFloat(id, value);
    return true;
  }

  public static bool SetVectorCached(this Material material, string propertyName, Vector4 value)
  {
    int id = ShaderPropertyIDCache.GetID(propertyName);
    if (!material.HasProperty(id))
      return false;
    material.SetVector(id, value);
    return true;
  }

  public static bool SetColorCached(this Material material, string propertyName, Color value)
  {
    int id = ShaderPropertyIDCache.GetID(propertyName);
    if (!material.HasProperty(id))
      return false;
    material.SetColor(id, value);
    return true;
  }

  public static bool SetTextureCached(this Material material, string propertyName, Texture value)
  {
    int id = ShaderPropertyIDCache.GetID(propertyName);
    if (!material.HasProperty(id))
      return false;
    material.SetTexture(id, value);
    return true;
  }

  public static bool TryGetIntCached(this Material material, string propertyName, out int value)
  {
    int id = ShaderPropertyIDCache.GetID(propertyName);
    if (material.HasProperty(id))
    {
      value = material.GetInt(id);
      return true;
    }
    value = 0;
    return false;
  }

  public static bool TryGetFloatCached(
    this Material material,
    string propertyName,
    out float value)
  {
    int id = ShaderPropertyIDCache.GetID(propertyName);
    if (material.HasProperty(id))
    {
      value = material.GetFloat(id);
      return true;
    }
    value = 0.0f;
    return false;
  }

  public static bool TryGetVectorCached(
    this Material material,
    string propertyName,
    out Vector4 value)
  {
    int id = ShaderPropertyIDCache.GetID(propertyName);
    if (material.HasProperty(id))
    {
      value = material.GetVector(id);
      return true;
    }
    value = Vector4.zero;
    return false;
  }

  public static bool TryGetColorCached(
    this Material material,
    string propertyName,
    out Color value)
  {
    int id = ShaderPropertyIDCache.GetID(propertyName);
    if (material.HasProperty(id))
    {
      value = material.GetColor(id);
      return true;
    }
    value = Color.white;
    return false;
  }

  public static bool TryGetTextureCached(
    this Material material,
    string propertyName,
    out Texture value)
  {
    int id = ShaderPropertyIDCache.GetID(propertyName);
    if (material.HasProperty(id))
    {
      value = material.GetTexture(id);
      return true;
    }
    value = (Texture) null;
    return false;
  }
}
