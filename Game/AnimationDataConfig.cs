// Decompiled with JetBrains decompiler
// Type: AnimationDataConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "AnimAssetClassData", menuName = "AnimAssetClassData")]
public class AnimationDataConfig : ScriptableObject
{
  public List<AnimationData> playerData;
  public List<AnimationData> enemyData;
}
