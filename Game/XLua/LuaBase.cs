// Decompiled with JetBrains decompiler
// Type: XLua.LuaBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua.LuaDLL;

#nullable disable
namespace XLua;

public abstract class LuaBase : IDisposable
{
  protected bool disposed;
  protected readonly int luaReference;
  protected readonly LuaEnv luaEnv;

  public LuaBase(int reference, LuaEnv luaenv)
  {
    this.luaReference = reference;
    this.luaEnv = luaenv;
  }

  ~LuaBase() => this.Dispose(false);

  public void Dispose()
  {
    this.Dispose(true);
    GC.SuppressFinalize((object) this);
  }

  public virtual void Dispose(bool disposeManagedResources)
  {
    if (this.disposed)
      return;
    if (this.luaReference != 0)
    {
      bool is_delegate = this is DelegateBridgeBase;
      if (disposeManagedResources)
        this.luaEnv.translator.ReleaseLuaBase(this.luaEnv.L, this.luaReference, is_delegate);
      else
        this.luaEnv.equeueGCAction(new LuaEnv.GCAction()
        {
          Reference = this.luaReference,
          IsDelegate = is_delegate
        });
    }
    this.disposed = true;
  }

  public override bool Equals(object o)
  {
    if (o == null || !(this.GetType() == o.GetType()))
      return false;
    LuaBase luaBase = (LuaBase) o;
    IntPtr l = this.luaEnv.L;
    if (l != luaBase.luaEnv.L)
      return false;
    int stackPos = Lua.lua_gettop(l);
    Lua.lua_getref(l, luaBase.luaReference);
    Lua.lua_getref(l, this.luaReference);
    int num = Lua.lua_rawequal(l, -1, -2);
    Lua.lua_settop(l, stackPos);
    return num != 0;
  }

  public override int GetHashCode()
  {
    Lua.lua_getref(this.luaEnv.L, this.luaReference);
    IntPtr num = Lua.lua_topointer(this.luaEnv.L, -1);
    Lua.lua_pop(this.luaEnv.L, 1);
    return num.ToInt32();
  }

  internal virtual void push(IntPtr L) => Lua.lua_getref(L, this.luaReference);
}
