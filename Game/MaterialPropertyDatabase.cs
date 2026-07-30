// Decompiled with JetBrains decompiler
// Type: MaterialPropertyDatabase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "MaterialPropertyDatabase", menuName = "Battle/Material Property Database")]
public class MaterialPropertyDatabase : SerializedScriptableObject
{
  [SerializeField]
  private Dictionary<string, MaterialPropertyDatabase.MaterialPropertyData> _materialNameLookup = new Dictionary<string, MaterialPropertyDatabase.MaterialPropertyData>();

  public Dictionary<string, MaterialPropertyDatabase.MaterialPropertyData> materialNameLookup
  {
    get => this._materialNameLookup;
  }

  public void AddPrefabMaterial(
    string prefabPath,
    MaterialPropertyDatabase.PrefabMaterialInfo prefabInfo)
  {
    foreach (MaterialPropertyDatabase.MaterialPropertyData material in prefabInfo.materials)
      this._materialNameLookup[material.materialName] = material;
  }

  public void AddMaterialData(
    MaterialPropertyDatabase.MaterialPropertyData matData)
  {
    this._materialNameLookup[matData.materialName] = matData;
  }

  public bool TryGetMaterialDataByName(
    string materialName,
    out MaterialPropertyDatabase.MaterialPropertyData data)
  {
    return this._materialNameLookup.TryGetValue(materialName, out data);
  }

  public bool TryGetDefaultColorByName(string materialName, string propertyName, out Color value)
  {
    MaterialPropertyDatabase.MaterialPropertyData data;
    if (this.TryGetMaterialDataByName(materialName, out data))
      return data.colorProperties.TryGetValue(propertyName, out value);
    value = Color.white;
    return false;
  }

  public bool TryGetDefaultFloatByName(string materialName, string propertyName, out float value)
  {
    MaterialPropertyDatabase.MaterialPropertyData data;
    if (this.TryGetMaterialDataByName(materialName, out data))
      return data.floatProperties.TryGetValue(propertyName, out value);
    value = 0.0f;
    return false;
  }

  [Serializable]
  public class FloatProperty
  {
    public string propertyName;
    public float value;

    public FloatProperty(string name, float val)
    {
      this.propertyName = name;
      this.value = val;
    }
  }

  [Serializable]
  public class ColorProperty
  {
    public string propertyName;
    public Color value;

    public ColorProperty(string name, Color val)
    {
      this.propertyName = name;
      this.value = val;
    }
  }

  [Serializable]
  public class VectorProperty
  {
    public string propertyName;
    public Vector4 value;

    public VectorProperty(string name, Vector4 val)
    {
      this.propertyName = name;
      this.value = val;
    }
  }

  [Serializable]
  public class MaterialPropertyData
  {
    public string materialName;
    public int materialInstanceID;
    public string shaderName;
    [SerializeField]
    private Dictionary<string, float> _floatProperties = new Dictionary<string, float>();
    [SerializeField]
    private Dictionary<string, Color> _colorProperties = new Dictionary<string, Color>();
    [SerializeField]
    private Dictionary<string, Vector4> _vectorProperties = new Dictionary<string, Vector4>();

    public Dictionary<string, float> floatProperties => this._floatProperties;

    public Dictionary<string, Color> colorProperties => this._colorProperties;

    public Dictionary<string, Vector4> vectorProperties => this._vectorProperties;

    public void SetFloat(string propertyName, float value)
    {
      this._floatProperties[propertyName] = value;
    }

    public void SetColor(string propertyName, Color value)
    {
      this._colorProperties[propertyName] = value;
    }

    public void SetVector(string propertyName, Vector4 value)
    {
      this._vectorProperties[propertyName] = value;
    }

    public bool TryGetFloat(string propertyName, out float value)
    {
      return this._floatProperties.TryGetValue(propertyName, out value);
    }

    public bool TryGetColor(string propertyName, out Color value)
    {
      return this._colorProperties.TryGetValue(propertyName, out value);
    }

    public bool TryGetVector(string propertyName, out Vector4 value)
    {
      return this._vectorProperties.TryGetValue(propertyName, out value);
    }
  }

  [Serializable]
  public class PrefabMaterialInfo
  {
    public string prefabPath;
    public string prefabName;
    public MaterialPropertyDatabase.PrefabType prefabType;
    public bool isPCPlatform;
    public List<MaterialPropertyDatabase.MaterialPropertyData> materials = new List<MaterialPropertyDatabase.MaterialPropertyData>();
  }

  public enum PrefabType
  {
    Character,
    Monster,
    Ally,
    Interactive,
    Weapon,
    Accessory,
    Effect,
    Environment,
  }
}
