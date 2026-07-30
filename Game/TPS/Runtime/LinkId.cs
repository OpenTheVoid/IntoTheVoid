// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LinkId
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public abstract class LinkId : IReference
{
  [SerializeField]
  private int dataId;
  [SerializeField]
  private int index;
  [SerializeField]
  private int value;

  public int DataId
  {
    get => this.dataId;
    set => this.dataId = value;
  }

  public int Index
  {
    get => this.index;
    set => this.index = value;
  }

  public int Value
  {
    get => this.value;
    set => this.value = value;
  }

  public int GetID() => this.Value;

  public void Clear()
  {
  }
}
