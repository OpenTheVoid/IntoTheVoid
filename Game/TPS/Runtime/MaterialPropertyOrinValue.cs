// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MaterialPropertyOrinValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class MaterialPropertyOrinValue
{
  private Material _material;
  private Dictionary<int, float> _materialFloatDic;
  private Dictionary<int, int> _materialIntDic;
  private Dictionary<int, Color> _materialColorDic;
  private Dictionary<int, Texture> _materialTextureDic;

  public void Init(Material material)
  {
    this._material = material;
    this._materialFloatDic = IDictionaryPool<int, float>.Get();
    this._materialColorDic = IDictionaryPool<int, Color>.Get();
    this._materialTextureDic = IDictionaryPool<int, Texture>.Get();
    this._materialIntDic = IDictionaryPool<int, int>.Get();
  }

  public Material GetMaterial() => this._material;

  public void UnInit()
  {
    IDictionaryPool<int, float>.Release(this._materialFloatDic);
    this._materialFloatDic = (Dictionary<int, float>) null;
    IDictionaryPool<int, Color>.Release(this._materialColorDic);
    this._materialColorDic = (Dictionary<int, Color>) null;
    IDictionaryPool<int, Texture>.Release(this._materialTextureDic);
    this._materialTextureDic = (Dictionary<int, Texture>) null;
    IDictionaryPool<int, int>.Release(this._materialIntDic);
    this._materialIntDic = (Dictionary<int, int>) null;
  }

  public void Clean()
  {
    this._materialFloatDic?.Clear();
    this._materialColorDic?.Clear();
    this._materialTextureDic?.Clear();
    this._materialIntDic?.Clear();
  }

  public void SaveFloat(int nameID)
  {
    if (this._materialFloatDic.ContainsKey(nameID))
      return;
    this._materialFloatDic.Add(nameID, this._material.GetFloat(nameID));
  }

  public void SaveInt(int nameID)
  {
    if (this._materialIntDic.ContainsKey(nameID))
      return;
    this._materialIntDic.Add(nameID, this._material.GetInt(nameID));
  }

  public float GetFloat(int nameID)
  {
    float num1;
    if (this._materialFloatDic.TryGetValue(nameID, out num1))
      return num1;
    if (!((Object) this._material != (Object) null) || !this._material.HasProperty(nameID))
      return 0.0f;
    float num2 = this._material.GetFloat(nameID);
    this._materialFloatDic[nameID] = num2;
    return num2;
  }

  public void SaveColor(int nameID)
  {
    if (this._materialColorDic.ContainsKey(nameID))
      return;
    this._materialColorDic.Add(nameID, this._material.GetColor(nameID));
  }

  public Color GetColor(int nameID)
  {
    Color color1;
    if (this._materialColorDic.TryGetValue(nameID, out color1))
      return color1;
    if (!((Object) this._material != (Object) null) || !this._material.HasProperty(nameID))
      return Color.white;
    Color color2 = this._material.GetColor(nameID);
    this._materialColorDic[nameID] = color2;
    return color2;
  }

  public void SaveTexture(int nameID)
  {
    if (this._materialTextureDic.ContainsKey(nameID))
      return;
    this._materialTextureDic.Add(nameID, this._material.GetTexture(nameID));
  }

  public Texture GetTexture(int nameID)
  {
    Texture texture1;
    if (this._materialTextureDic.TryGetValue(nameID, out texture1))
      return texture1;
    if (!((Object) this._material != (Object) null) || !this._material.HasProperty(nameID))
      return (Texture) null;
    Texture texture2 = this._material.GetTexture(nameID);
    this._materialTextureDic[nameID] = texture2;
    return texture2;
  }

  public void ResetMatProperty(Material material)
  {
    if ((Object) material == (Object) null)
      return;
    if (this._materialFloatDic != null)
    {
      foreach (KeyValuePair<int, float> keyValuePair in this._materialFloatDic)
      {
        if (material.HasProperty(keyValuePair.Key))
          material.SetFloat(keyValuePair.Key, keyValuePair.Value);
      }
    }
    if (this._materialColorDic != null)
    {
      foreach (KeyValuePair<int, Color> keyValuePair in this._materialColorDic)
      {
        if (material.HasProperty(keyValuePair.Key))
          material.SetColor(keyValuePair.Key, keyValuePair.Value);
      }
    }
    if (this._materialTextureDic == null)
      return;
    foreach (KeyValuePair<int, Texture> keyValuePair in this._materialTextureDic)
    {
      if (material.HasProperty(keyValuePair.Key))
        material.SetTexture(keyValuePair.Key, keyValuePair.Value);
    }
  }
}
