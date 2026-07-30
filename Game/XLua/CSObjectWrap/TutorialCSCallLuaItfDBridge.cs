// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TutorialCSCallLuaItfDBridge
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Tutorial;
using XLua.LuaDLL;

#nullable disable
namespace XLua.CSObjectWrap;

public class TutorialCSCallLuaItfDBridge(int reference, LuaEnv luaenv) : LuaBase(reference, luaenv), CSCallLua.ItfD
{
  public static LuaBase __Create(int reference, LuaEnv luaenv)
  {
    return (LuaBase) new TutorialCSCallLuaItfDBridge(reference, luaenv);
  }

  int CSCallLua.ItfD.add(int a, int b)
  {
    IntPtr l = this.luaEnv.L;
    int errfunc = Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    Lua.lua_getref(l, this.luaReference);
    Lua.xlua_pushasciistring(l, "add");
    if (Lua.xlua_pgettable(l, -2) != 0)
      this.luaEnv.ThrowExceptionFromError(errfunc - 1);
    if (!Lua.lua_isfunction(l, -1))
    {
      Lua.xlua_pushasciistring(l, "no such function add");
      this.luaEnv.ThrowExceptionFromError(errfunc - 1);
    }
    Lua.lua_pushvalue(l, -2);
    Lua.lua_remove(l, -3);
    Lua.xlua_pushinteger(l, a);
    Lua.xlua_pushinteger(l, b);
    if (Lua.lua_pcall(l, 3, 1, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(errfunc - 1);
    int num = Lua.xlua_tointeger(l, errfunc + 1);
    Lua.lua_settop(l, errfunc - 1);
    return num;
  }

  int CSCallLua.ItfD.f1
  {
    get
    {
      IntPtr l = this.luaEnv.L;
      int oldTop = Lua.lua_gettop(l);
      Lua.lua_getref(l, this.luaReference);
      Lua.xlua_pushasciistring(l, "f1");
      if (Lua.xlua_pgettable(l, -2) != 0)
        this.luaEnv.ThrowExceptionFromError(oldTop);
      int f1 = Lua.xlua_tointeger(l, -1);
      Lua.lua_pop(l, 2);
      return f1;
    }
    set
    {
      IntPtr l = this.luaEnv.L;
      int oldTop = Lua.lua_gettop(l);
      Lua.lua_getref(l, this.luaReference);
      Lua.xlua_pushasciistring(l, "f1");
      Lua.xlua_pushinteger(l, value);
      if (Lua.xlua_psettable(l, -3) != 0)
        this.luaEnv.ThrowExceptionFromError(oldTop);
      Lua.lua_pop(l, 1);
    }
  }

  int CSCallLua.ItfD.f2
  {
    get
    {
      IntPtr l = this.luaEnv.L;
      int oldTop = Lua.lua_gettop(l);
      Lua.lua_getref(l, this.luaReference);
      Lua.xlua_pushasciistring(l, "f2");
      if (Lua.xlua_pgettable(l, -2) != 0)
        this.luaEnv.ThrowExceptionFromError(oldTop);
      int f2 = Lua.xlua_tointeger(l, -1);
      Lua.lua_pop(l, 2);
      return f2;
    }
    set
    {
      IntPtr l = this.luaEnv.L;
      int oldTop = Lua.lua_gettop(l);
      Lua.lua_getref(l, this.luaReference);
      Lua.xlua_pushasciistring(l, "f2");
      Lua.xlua_pushinteger(l, value);
      if (Lua.xlua_psettable(l, -3) != 0)
        this.luaEnv.ThrowExceptionFromError(oldTop);
      Lua.lua_pop(l, 1);
    }
  }
}
