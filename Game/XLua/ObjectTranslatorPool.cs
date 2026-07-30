// Decompiled with JetBrains decompiler
// Type: XLua.ObjectTranslatorPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using XLua.LuaDLL;

#nullable disable
namespace XLua;

public class ObjectTranslatorPool
{
  private Dictionary<IntPtr, WeakReference> translators = new Dictionary<IntPtr, WeakReference>();
  private IntPtr lastPtr;
  private ObjectTranslator lastTranslator;

  public static ObjectTranslatorPool Instance => InternalGlobals.objectTranslatorPool;

  public void Add(IntPtr L, ObjectTranslator translator)
  {
    this.lastTranslator = translator;
    IntPtr key = Lua.xlua_gl(L);
    this.lastPtr = key;
    this.translators.Add(key, new WeakReference((object) translator));
  }

  public ObjectTranslator Find(IntPtr L)
  {
    IntPtr key = Lua.xlua_gl(L);
    if (this.lastPtr == key)
      return this.lastTranslator;
    if (!this.translators.ContainsKey(key))
      return (ObjectTranslator) null;
    this.lastPtr = key;
    this.lastTranslator = this.translators[key].Target as ObjectTranslator;
    return this.lastTranslator;
  }

  public void Remove(IntPtr L)
  {
    IntPtr key = Lua.xlua_gl(L);
    if (!this.translators.ContainsKey(key))
      return;
    if (this.lastPtr == key)
    {
      this.lastPtr = new IntPtr();
      this.lastTranslator = (ObjectTranslator) null;
    }
    this.translators.Remove(key);
  }
}
