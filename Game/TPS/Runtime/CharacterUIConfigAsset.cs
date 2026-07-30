// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterUIConfigAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CharacterUIConfigAsset : SerializedScriptableObject
{
  [OdinSerialize]
  [NonSerialized]
  public Dictionary<int, CharacterUIConfigAsset.ConfigData> SkinDataDict;

  public bool GetConfigLightRotData(int frameID, int index, out Vector3 rot)
  {
    rot = Vector3.zero;
    CharacterUIConfigAsset.ConfigData configData;
    if (this.SkinDataDict == null || !this.SkinDataDict.TryGetValue(frameID, out configData))
      return false;
    if (configData == null || configData.LightRotData == null || index >= configData.LightRotData.Length)
    {
      LogManager.LogError($"[CharacterUIConfigAsset] =》战甲={frameID}的配置数据有问题");
      return false;
    }
    rot = configData.LightRotData[index];
    return true;
  }

  [Serializable]
  public class ConfigData
  {
    [OdinSerialize]
    [NonSerialized]
    public Vector3[] LightRotData = new Vector3[3];
  }
}
