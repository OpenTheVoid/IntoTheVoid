// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.SystemCollectionsIEnumeratorBridge
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using XLua.LuaDLL;

#nullable disable
namespace XLua.CSObjectWrap;

public class SystemCollectionsIEnumeratorBridge(int reference, LuaEnv luaenv) : LuaBase(reference, luaenv), IEnumerator
{
  public static LuaBase __Create(int reference, LuaEnv luaenv)
  {
    return (LuaBase) new SystemCollectionsIEnumeratorBridge(reference, luaenv);
  }

  bool IEnumerator.MoveNext()
  {
    IntPtr l = this.luaEnv.L;
    int errfunc = Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    Lua.lua_getref(l, this.luaReference);
    Lua.xlua_pushasciistring(l, "MoveNext");
    if (Lua.xlua_pgettable(l, -2) != 0)
      this.luaEnv.ThrowExceptionFromError(errfunc - 1);
    if (!Lua.lua_isfunction(l, -1))
    {
      Lua.xlua_pushasciistring(l, "no such function MoveNext");
      this.luaEnv.ThrowExceptionFromError(errfunc - 1);
    }
    Lua.lua_pushvalue(l, -2);
    Lua.lua_remove(l, -3);
    if (Lua.lua_pcall(l, 1, 1, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(errfunc - 1);
    int num = Lua.lua_toboolean(l, errfunc + 1) ? 1 : 0;
    Lua.lua_settop(l, errfunc - 1);
    return num != 0;
  }

  void IEnumerator.Reset()
  {
    IntPtr l = this.luaEnv.L;
    int errfunc = Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    Lua.lua_getref(l, this.luaReference);
    Lua.xlua_pushasciistring(l, "Reset");
    if (Lua.xlua_pgettable(l, -2) != 0)
      this.luaEnv.ThrowExceptionFromError(errfunc - 1);
    if (!Lua.lua_isfunction(l, -1))
    {
      Lua.xlua_pushasciistring(l, "no such function Reset");
      this.luaEnv.ThrowExceptionFromError(errfunc - 1);
    }
    Lua.lua_pushvalue(l, -2);
    Lua.lua_remove(l, -3);
    if (Lua.lua_pcall(l, 1, 0, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(errfunc - 1);
    Lua.lua_settop(l, errfunc - 1);
  }

  object IEnumerator.Current
  {
    get
    {
      IntPtr l = this.luaEnv.L;
      int oldTop = Lua.lua_gettop(l);
      ObjectTranslator translator = this.luaEnv.translator;
      Lua.lua_getref(l, this.luaReference);
      Lua.xlua_pushasciistring(l, "Current");
      if (Lua.xlua_pgettable(l, -2) != 0)
        this.luaEnv.ThrowExceptionFromError(oldTop);
      IntPtr L = l;
      Type type = typeof (object);
      object current = translator.GetObject(L, -1, type);
      Lua.lua_pop(l, 2);
      return current;
    }
  }
}
