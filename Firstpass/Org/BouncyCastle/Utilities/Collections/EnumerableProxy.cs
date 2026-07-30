// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Collections.EnumerableProxy
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Utilities.Collections;

public sealed class EnumerableProxy : IEnumerable
{
  private readonly IEnumerable inner;

  public EnumerableProxy(IEnumerable inner)
  {
    this.inner = inner != null ? inner : throw new ArgumentNullException(nameof (inner));
  }

  public IEnumerator GetEnumerator() => this.inner.GetEnumerator();
}
