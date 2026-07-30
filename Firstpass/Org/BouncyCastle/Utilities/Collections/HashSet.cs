// Decompiled with JetBrains decompiler
// Type: Org.BouncyCastle.Utilities.Collections.HashSet
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;

#nullable disable
namespace Org.BouncyCastle.Utilities.Collections;

public class HashSet : ISet, ICollection, IEnumerable
{
  private readonly IDictionary impl = Platform.CreateHashtable();

  public HashSet()
  {
  }

  public HashSet(IEnumerable s)
  {
    foreach (object o in s)
      this.Add(o);
  }

  public virtual void Add(object o) => this.impl[o] = (object) null;

  public virtual void AddAll(IEnumerable e)
  {
    foreach (object o in e)
      this.Add(o);
  }

  public virtual void Clear() => this.impl.Clear();

  public virtual bool Contains(object o) => this.impl.Contains(o);

  public virtual void CopyTo(Array array, int index) => this.impl.Keys.CopyTo(array, index);

  public virtual int Count => this.impl.Count;

  public virtual IEnumerator GetEnumerator() => this.impl.Keys.GetEnumerator();

  public virtual bool IsEmpty => this.impl.Count == 0;

  public virtual bool IsFixedSize => this.impl.IsFixedSize;

  public virtual bool IsReadOnly => this.impl.IsReadOnly;

  public virtual bool IsSynchronized => this.impl.IsSynchronized;

  public virtual void Remove(object o) => this.impl.Remove(o);

  public virtual void RemoveAll(IEnumerable e)
  {
    foreach (object o in e)
      this.Remove(o);
  }

  public virtual object SyncRoot => this.impl.SyncRoot;
}
