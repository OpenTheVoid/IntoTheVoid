// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LockPickingAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class LockPickingAsset : SerializedScriptableObject
{
  public int ID;
  public int TimeLimit;
  public int Speed;
  public List<LockPickingArc> Arcs = new List<LockPickingArc>();
  public List<ElementType> elementOrder;
}
