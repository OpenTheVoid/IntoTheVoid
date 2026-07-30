// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DataBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public abstract class DataBase
{
  protected int id { get; set; }

  private Vector3 position { get; set; } = Vector3.zero;

  private Quaternion rotation { get; set; } = Quaternion.identity;

  public int Id => this.id;

  public Vector3 Position
  {
    get => this.position;
    set => this.position = value;
  }

  public Quaternion Rotation
  {
    get => this.rotation;
    set => this.rotation = value;
  }
}
