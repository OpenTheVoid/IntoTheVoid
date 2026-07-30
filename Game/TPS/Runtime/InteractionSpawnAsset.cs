// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InteractionSpawnAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public struct InteractionSpawnAsset
{
  public int EntityId;
  public int InteractionId;
  public int Id4BindNetworkedUnit;
  public Vector3 Position;
  public Vector3 Euler;
  public bool HighPriorityObject;

  public string InteractionName() => "";
}
