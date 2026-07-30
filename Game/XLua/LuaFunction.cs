// Decompiled with JetBrains decompiler
// Type: XLua.LuaFunction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua.LuaDLL;

#nullable disable
namespace XLua;

public class LuaFunction(int reference, LuaEnv luaenv) : LuaBase(reference, luaenv)
{
  public void Action<T>(T a)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = Lua.lua_gettop(l);
    int errfunc = Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    Lua.lua_getref(l, this.luaReference);
    IntPtr L = l;
    T v = a;
    translator.PushByType<T>(L, v);
    if (Lua.lua_pcall(l, 1, 0, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    Lua.lua_settop(l, num);
  }

  public TResult Func<T, TResult>(T a)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = Lua.lua_gettop(l);
    int errfunc = Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    Lua.lua_getref(l, this.luaReference);
    translator.PushByType<T>(l, a);
    if (Lua.lua_pcall(l, 1, 1, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    TResult v;
    try
    {
      translator.Get<TResult>(l, -1, out v);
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

  public void Action<T1, T2>(T1 a1, T2 a2)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = Lua.lua_gettop(l);
    int errfunc = Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    Lua.lua_getref(l, this.luaReference);
    translator.PushByType<T1>(l, a1);
    translator.PushByType<T2>(l, a2);
    if (Lua.lua_pcall(l, 2, 0, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    Lua.lua_settop(l, num);
  }

  public TResult Func<T1, T2, TResult>(T1 a1, T2 a2)
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = Lua.lua_gettop(l);
    int errfunc = Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    Lua.lua_getref(l, this.luaReference);
    translator.PushByType<T1>(l, a1);
    translator.PushByType<T2>(l, a2);
    if (Lua.lua_pcall(l, 2, 1, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    TResult v;
    try
    {
      translator.Get<TResult>(l, -1, out v);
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

  public object[] Call(object[] args, Type[] returnTypes)
  {
    int nArgs = 0;
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int oldTop = Lua.lua_gettop(l);
    int num = Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    Lua.lua_getref(l, this.luaReference);
    if (args != null)
    {
      nArgs = args.Length;
      for (int index = 0; index < args.Length; ++index)
        translator.PushAny(l, args[index]);
    }
    if (Lua.lua_pcall(l, nArgs, -1, num) != 0)
      this.luaEnv.ThrowExceptionFromError(oldTop);
    Lua.lua_remove(l, num);
    return returnTypes != null ? translator.popValues(l, oldTop, returnTypes) : translator.popValues(l, oldTop);
  }

  public object[] Call(params object[] args) => this.Call(args, (Type[]) null);

  public T Cast<T>()
  {
    if (!typeof (T).IsSubclassOf(typeof (Delegate)))
      throw new InvalidOperationException(typeof (T).Name + " is not a delegate type");
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    this.push(l);
    IntPtr L = l;
    Type type = typeof (T);
    T obj = (T) translator.GetObject(L, -1, type);
    Lua.lua_pop(this.luaEnv.L, 1);
    return obj;
  }

  public void SetEnv(LuaTable env)
  {
    IntPtr l = this.luaEnv.L;
    int stackPos = Lua.lua_gettop(l);
    this.push(l);
    env.push(l);
    Lua.lua_setfenv(l, -2);
    Lua.lua_settop(l, stackPos);
  }

  internal override void push(IntPtr L) => Lua.lua_getref(L, this.luaReference);

  public override string ToString() => "function :" + this.luaReference.ToString();

  public TResult Func<TResult>()
  {
    IntPtr l = this.luaEnv.L;
    ObjectTranslator translator = this.luaEnv.translator;
    int num = Lua.lua_gettop(l);
    int errfunc = Lua.load_error_func(l, this.luaEnv.errorFuncRef);
    Lua.lua_getref(l, this.luaReference);
    if (Lua.lua_pcall(l, 0, 1, errfunc) != 0)
      this.luaEnv.ThrowExceptionFromError(num);
    TResult v;
    try
    {
      translator.Get<TResult>(l, -1, out v);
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
}
