// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Collections.ISet
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Utilities.Collections;

public interface ISet : ICollection, IEnumerable
{
  void Add(object o);

  void AddAll(IEnumerable e);

  void Clear();

  bool Contains(object o);

  bool IsEmpty { get; }

  bool IsFixedSize { get; }

  bool IsReadOnly { get; }

  void Remove(object o);

  void RemoveAll(IEnumerable e);
}
