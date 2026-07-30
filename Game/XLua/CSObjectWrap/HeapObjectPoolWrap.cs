// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.HeapObjectPoolWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class HeapObjectPoolWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (HeapObjectPool);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(HeapObjectPoolWrap.__CreateInstance), 3, 0, 0);
    Utils.RegisterFunc(L, -4, "GetSODict", new lua_CSFunction(HeapObjectPoolWrap._m_GetSODict_xlua_st_));
    Utils.RegisterFunc(L, -4, "PutSODict", new lua_CSFunction(HeapObjectPoolWrap._m_PutSODict_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        HeapObjectPool o = new HeapObjectPool();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to HeapObjectPool constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSODict_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<string, object> soDict = HeapObjectPool.GetSODict();
      IntPtr L1 = L;
      Dictionary<string, object> o = soDict;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PutSODict_xlua_st_(IntPtr L)
  {
    try
    {
      HeapObjectPool.PutSODict((Dictionary<string, object>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (Dictionary<string, object>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
