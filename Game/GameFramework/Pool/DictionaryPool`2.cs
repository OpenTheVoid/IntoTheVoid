// Decompiled with JetBrains decompiler
// Type: GameFramework.Pool.DictionaryPool`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace GameFramework.Pool;

public class DictionaryPool<T1, T2> : IReference
{
  public Dictionary<T1, T2> Value;

  public DictionaryPool() => this.Value = new Dictionary<T1, T2>();

  public void Clear() => this.Value.Clear();
}
