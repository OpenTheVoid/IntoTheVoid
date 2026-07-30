// Decompiled with JetBrains decompiler
// Type: XLua.ReferenceEqualsComparer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Runtime.CompilerServices;

#nullable disable
namespace XLua;

internal class ReferenceEqualsComparer : IEqualityComparer<object>
{
  public bool Equals(object o1, object o2) => o1 == o2;

  public int GetHashCode(object obj) => RuntimeHelpers.GetHashCode(obj);
}
