// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.Context
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class Context : IReference
{
  private int _listCountValue;
  private ContextData _current;
  private ContextData _head;
  private ContextData _tail;

  public void Clear()
  {
    this.MoveFrist();
    while (!this.IsNull())
      this.Delete();
  }

  public void Append(ContextData newNode)
  {
    if (this.IsNull())
    {
      this._head = newNode;
      this._tail = newNode;
    }
    else
    {
      this._tail.Next = newNode;
      newNode.Previous = this._tail;
      this._tail = newNode;
    }
    this._current = newNode;
    ++this._listCountValue;
  }

  public ContextData GetCurrentValue() => this._current;

  public void Delete()
  {
    if (this.IsNull())
      return;
    if (this.IsBof())
    {
      this._head = this._current.Next;
      this._current = this._head;
      --this._listCountValue;
    }
    else if (this.IsEof())
    {
      this._tail = this._current.Previous;
      this._current = this._tail;
      --this._listCountValue;
    }
    else
    {
      this._current.Previous.Next = this._current.Next;
      this._current.Next.Previous = this._current.Previous;
      this._current = this._current.Previous;
      --this._listCountValue;
    }
  }

  public bool IsEof() => this._current == this._tail;

  public bool IsBof() => this._current == this._head;

  public void MoveFrist() => this._current = this._head;

  public bool IsNull() => this._listCountValue == 0;
}
