// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.Vector3_Array2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace UnityEngine.UI.Extensions;

[Serializable]
public struct Vector3_Array2D
{
  [SerializeField]
  public Vector3[] array;

  public Vector3 this[int _idx]
  {
    get => this.array[_idx];
    set => this.array[_idx] = value;
  }
}
