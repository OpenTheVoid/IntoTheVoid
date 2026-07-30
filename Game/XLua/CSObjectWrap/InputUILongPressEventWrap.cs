// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.InputUILongPressEventWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class InputUILongPressEventWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (InputUILongPressEvent);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(InputUILongPressEventWrap.__CreateInstance), 2, 0, 0);
    Utils.RegisterFunc(L, -4, "GetEventKey", new lua_CSFunction(InputUILongPressEventWrap._m_GetEventKey_xlua_st_));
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
        InputUILongPressEvent o = new InputUILongPressEvent();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to InputUILongPressEvent constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEventKey_xlua_st_(IntPtr L)
  {
    try
    {
      string eventKey = InputUILongPressEvent.GetEventKey(XLua.LuaDLL.Lua.lua_toint64(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, eventKey);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
