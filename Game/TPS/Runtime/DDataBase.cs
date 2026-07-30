// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DDataBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.OdinInspector;
using System;

#nullable disable
namespace TPS.RunTime;

public abstract class DDataBase : SerializedScriptableObject, IReference
{
  [NonSerialized]
  private int loadCount;
  public int id;

  public abstract void LoadSheet();

  public virtual void Clear()
  {
  }

  public void Use() => ++this.loadCount;

  public int LoadCount => this.loadCount;
}
