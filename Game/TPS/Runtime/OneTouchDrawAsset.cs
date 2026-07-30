// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.OneTouchDrawAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class OneTouchDrawAsset : SerializedScriptableObject
{
  [HideInInspector]
  public int id;
  public int col;
  public int row;
  public List<(int, int)> Starts = new List<(int, int)>();
  public List<(int, int)> Ends = new List<(int, int)>();
  public List<(int, int)> XPoints = new List<(int, int)>();
  public List<(int, int)> Keys = new List<(int, int)>();
  public List<(int, int, int, int)> XLines = new List<(int, int, int, int)>();
  public List<OneTouchDrawCharge> Charges = new List<OneTouchDrawCharge>();
}
