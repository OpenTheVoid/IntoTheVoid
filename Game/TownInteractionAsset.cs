// Decompiled with JetBrains decompiler
// Type: TownInteractionAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class TownInteractionAsset : SerializedScriptableObject
{
  [Space]
  public int ShowName;
  [Space]
  public int townID;
  public int maxInteractionCount = 9;
  [Space]
  public Dictionary<int, TownInteractionAsset.InteractionPosData> interactionPosDataList = new Dictionary<int, TownInteractionAsset.InteractionPosData>();

  [Serializable]
  public class InteractionPosData
  {
    [Space]
    public List<TownInteractionAsset.PosData> fixPosList = new List<TownInteractionAsset.PosData>();
    [Space]
    public List<TownInteractionAsset.PosData> randomPosList = new List<TownInteractionAsset.PosData>();
  }

  [Serializable]
  public class PosData
  {
    public string spawnPos;
    public string teleportPos;
  }
}
