// Decompiled with JetBrains decompiler
// Type: XLua.LuaTable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using XLua.LuaDLL;

#nullable disable
namespace XLua;

public class LuaTable(int reference, LuaEnv luaenv) : LuaBase(reference, luaenv)
{
  public void Get<TKey, TValue>(TKey key, out TValue value)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int stackPos = Lua.lua_gettop(l);
    Lua.lua_getref(l, this.luaReference);
    translator.PushByType<TKey>(l, key);
    if (Lua.xlua_pgettable(l, -2) != 0)
    {
      string str = Lua.lua_tostring(l, -1);
      Lua.lua_settop(l, stackPos);
      throw new Exception($"get field [{key?.ToString()}] error:{str}");
    }
    int num = (int) Lua.lua_type(l, -1);
    Type type = typeof (TValue);
    if (num == 0 && type.IsValueType())
      throw new InvalidCastException("can not assign nil to " + type.GetFriendlyName());
    try
    {
      translator.Get<TValue>(l, -1, out value);
    }
    catch (Exception ex)
    {
      throw ex;
    }
    finally
    {
      Lua.lua_settop(l, stackPos);
    }
  }

  public bool ContainsKey<TKey>(TKey key)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int stackPos = Lua.lua_gettop(l);
    Lua.lua_getref(l, this.luaReference);
    IntPtr L = l;
    TKey v = key;
    translator.PushByType<TKey>(L, v);
    if (Lua.xlua_pgettable(l, -2) != 0)
    {
      string str = Lua.lua_tostring(l, -1);
      Lua.lua_settop(l, stackPos);
      throw new Exception($"get field [{key?.ToString()}] error:{str}");
    }
    int num = Lua.lua_type(l, -1) != 0 ? 1 : 0;
    Lua.lua_settop(l, stackPos);
    return num != 0;
  }

  public void Set<TKey, TValue>(TKey key, TValue value)
  {
    IntPtr l = this.luaEnv.L;
    int num = Lua.lua_gettop(l);
    ObjectTranslator translator = this.luaEnv.translator;
    Lua.lua_getref(l, this.luaReference);
    translator.PushByType<TKey>(l, key);
    translator.PushByType<TValue>(l, value);
    if (Lua.xlua_psettable(l, -3) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    Lua.lua_settop(l, num);
  }

  public T GetInPath<T>(string path)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = Lua.lua_gettop(l);
    Lua.lua_getref(l, this.luaReference);
    if (Lua.xlua_pgettable_bypath(l, -1, path) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    if (Lua.lua_type(l, -1) == LuaTypes.LUA_TNIL && typeof (T).IsValueType())
      throw new InvalidCastException("can not assign nil to " + typeof (T).GetFriendlyName());
    T v;
    try
    {
      translator.Get<T>(l, -1, out v);
    }
    catch (Exception ex)
    {
      throw ex;
    }
    finally
    {
      Lua.lua_settop(l, num);
    }
    return v;
  }

  public void SetInPath<T>(string path, T val)
  {
    IntPtr l = this.luaEnv.L;
    int num = Lua.lua_gettop(l);
    Lua.lua_getref(l, this.luaReference);
    this.luaEnv.translator.PushByType<T>(l, val);
    if (Lua.xlua_psettable_bypath(l, -2, path) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    Lua.lua_settop(l, num);
  }

  [Obsolete("use no boxing version: GetInPath/SetInPath Get/Set instead!")]
  public object this[string field]
  {
    get => this.GetInPath<object>(field);
    set => this.SetInPath<object>(field, value);
  }

  [Obsolete("use no boxing version: GetInPath/SetInPath Get/Set instead!")]
  public object this[object field]
  {
    get => this.Get<object>(field);
    set => this.Set<object, object>(field, value);
  }

  public void ForEach<TKey, TValue>(Action<TKey, TValue> action)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int stackPos = Lua.lua_gettop(l);
    try
    {
      Lua.lua_getref(l, this.luaReference);
      Lua.lua_pushnil(l);
      while (Lua.lua_next(l, -2) != 0)
      {
        if (translator.Assignable<TKey>(l, -2))
        {
          TKey v1;
          translator.Get<TKey>(l, -2, out v1);
          TValue v2;
          translator.Get<TValue>(l, -1, out v2);
          action(v1, v2);
        }
        Lua.lua_pop(l, 1);
      }
    }
    finally
    {
      Lua.lua_settop(l, stackPos);
    }
  }

  public int Length
  {
    get
    {
      IntPtr l = this.luaEnv.L;
      int stackPos = Lua.lua_gettop(l);
      Lua.lua_getref(l, this.luaReference);
      int length = (int) Lua.xlua_objlen(l, -1);
      Lua.lua_settop(l, stackPos);
      return length;
    }
  }

  public IEnumerable GetKeys()
  {
    LuaTable luaTable = this;
    IntPtr L = luaTable.luaEnv.L;
    ObjectTranslator translator = luaTable.luaEnv.translator;
    int oldTop = Lua.lua_gettop(L);
    Lua.lua_getref(L, luaTable.luaReference);
    Lua.lua_pushnil(L);
    while (Lua.lua_next(L, -2) != 0)
    {
      yield return translator.GetObject(L, -2);
      Lua.lua_pop(L, 1);
    }
    Lua.lua_settop(L, oldTop);
  }

  public IEnumerable<T> GetKeys<T>()
  {
    LuaTable luaTable = this;
    IntPtr L = luaTable.luaEnv.L;
    ObjectTranslator translator = luaTable.luaEnv.translator;
    int oldTop = Lua.lua_gettop(L);
    Lua.lua_getref(L, luaTable.luaReference);
    Lua.lua_pushnil(L);
    while (Lua.lua_next(L, -2) != 0)
    {
      if (translator.Assignable<T>(L, -2))
      {
        T v;
        translator.Get<T>(L, -2, out v);
        yield return v;
      }
      Lua.lua_pop(L, 1);
    }
    Lua.lua_settop(L, oldTop);
  }

  [Obsolete("use no boxing version: Get<TKey, TValue> !")]
  public T Get<T>(object key)
  {
    T obj;
    this.Get<object, T>(key, out obj);
    return obj;
  }

  public TValue Get<TKey, TValue>(TKey key)
  {
    TValue obj;
    this.Get<TKey, TValue>(key, out obj);
    return obj;
  }

  public TValue Get<TValue>(string key)
  {
    TValue obj;
    this.Get<string, TValue>(key, out obj);
    return obj;
  }

  public void SetMetaTable(LuaTable metaTable)
  {
    this.push(this.luaEnv.L);
    metaTable.push(this.luaEnv.L);
    Lua.lua_setmetatable(this.luaEnv.L, -2);
    Lua.lua_pop(this.luaEnv.L, 1);
  }

  public T Cast<T>()
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    this.push(l);
    IntPtr L = l;
    Type type = typeof (T);
    T obj = (T) translator.GetObject(L, -1, type);
    Lua.lua_pop(this.luaEnv.L, 1);
    return obj;
  }

  internal override void push(IntPtr L) => Lua.lua_getref(L, this.luaReference);

  public override string ToString() => "table :" + this.luaReference.ToString();
}
