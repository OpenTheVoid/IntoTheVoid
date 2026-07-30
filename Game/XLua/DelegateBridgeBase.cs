// Decompiled with JetBrains decompiler
// Type: XLua.DelegateBridgeBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace XLua;

public abstract class DelegateBridgeBase : LuaBase
{
  private Type firstKey;
  private Delegate firstValue;
  private Dictionary<Type, Delegate> bindTo;
  protected int errorFuncRef;

  public DelegateBridgeBase(int reference, LuaEnv luaenv)
    : base(reference, luaenv)
  {
    this.errorFuncRef = luaenv.errorFuncRef;
  }

  public bool TryGetDelegate(Type key, out Delegate value)
  {
    if (key == this.firstKey)
    {
      value = this.firstValue;
      return true;
    }
    if (this.bindTo != null)
      return this.bindTo.TryGetValue(key, out value);
    value = (Delegate) null;
    return false;
  }

  public void AddDelegate(Type key, Delegate value)
  {
    if (key == this.firstKey)
      throw new ArgumentException("An element with the same key already exists in the dictionary.");
    if (this.firstKey == (Type) null && this.bindTo == null)
    {
      this.firstKey = key;
      this.firstValue = value;
    }
    else if (this.firstKey != (Type) null && this.bindTo == null)
    {
      this.bindTo = new Dictionary<Type, Delegate>();
      this.bindTo.Add(this.firstKey, this.firstValue);
      this.firstKey = (Type) null;
      this.firstValue = (Delegate) null;
      this.bindTo.Add(key, value);
    }
    else
      this.bindTo.Add(key, value);
  }

  public virtual Delegate GetDelegateByType(Type type) => (Delegate) null;
}
