// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Collections.EmptyEnumerable
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Utilities.Collections;

public sealed class EmptyEnumerable : IEnumerable
{
  public static readonly IEnumerable Instance = (IEnumerable) new EmptyEnumerable();

  private EmptyEnumerable()
  {
  }

  public IEnumerator GetEnumerator() => EmptyEnumerator.Instance;
}
