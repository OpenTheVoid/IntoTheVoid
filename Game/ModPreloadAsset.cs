// Decompiled with JetBrains decompiler
// Type: ModPreloadAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "ModPreloadAsset", menuName = "CODEROR/ModPreloadAsset")]
public class ModPreloadAsset : SerializedScriptableObject
{
  public Dictionary<int, ModPreloadAsset.ModPreloadData> modPreloadDic = new Dictionary<int, ModPreloadAsset.ModPreloadData>();

  [Serializable]
  public class ModPreloadData
  {
    public Dictionary<int, int> commonEntityDic = new Dictionary<int, int>();
    public Dictionary<int, int> entityDic = new Dictionary<int, int>();
    public Dictionary<int, int> resDic = new Dictionary<int, int>();
  }
}
