// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPSLuaFramework.GameSettingAttribute;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (UIShowIfAttribute);
    Utils.BeginObjectRegister(type, L, translator, 0, 2, 3, 3);
    Utils.RegisterFunc(L, -3, "DevicePerformanceIsOk", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap._m_DevicePerformanceIsOk));
    Utils.RegisterFunc(L, -3, "IsOk", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap._m_IsOk));
    Utils.RegisterFunc(L, -2, "value", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap._g_get_value));
    Utils.RegisterFunc(L, -2, "values", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap._g_get_values));
    Utils.RegisterFunc(L, -2, "fieldName", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap._g_get_fieldName));
    Utils.RegisterFunc(L, -1, "value", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap._s_set_value));
    Utils.RegisterFunc(L, -1, "values", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap._s_set_values));
    Utils.RegisterFunc(L, -1, "fieldName", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap._s_set_fieldName));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap.__CreateInstance), 3, 0, 0);
    Utils.RegisterFunc(L, -4, "IsValid", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap._m_IsValid_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsPerformanceValid", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIShowIfAttributeWrap._m_IsPerformanceValid_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 3))
      {
        UIShowIfAttribute o = new UIShowIfAttribute(XLua.LuaDLL.Lua.lua_tostring(L, 2), objectTranslator.GetObject(L, 3, typeof (object)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object[]>(L, 3))
      {
        UIShowIfAttribute o = new UIShowIfAttribute(XLua.LuaDLL.Lua.lua_tostring(L, 2), (object[]) objectTranslator.GetObject(L, 3, typeof (object[])));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && objectTranslator.Assignable<UIShowIfAttribute.Platform>(L, 2))
      {
        UIShowIfAttribute.Platform v;
        objectTranslator.Get<UIShowIfAttribute.Platform>(L, 2, out v);
        UIShowIfAttribute o = new UIShowIfAttribute(v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3)
      {
        if (objectTranslator.Assignable<UIShowIfAttribute.DevicePerformanceComparer>(L, 2))
        {
          if (objectTranslator.Assignable<DevicePerformanceLevel>(L, 3))
          {
            UIShowIfAttribute.DevicePerformanceComparer v1;
            objectTranslator.Get<UIShowIfAttribute.DevicePerformanceComparer>(L, 2, out v1);
            DevicePerformanceLevel v2;
            objectTranslator.Get<DevicePerformanceLevel>(L, 3, out v2);
            UIShowIfAttribute o = new UIShowIfAttribute(v1, v2);
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSLuaFramework.GameSettingAttribute.UIShowIfAttribute constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsValid_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = UIShowIfAttribute.IsValid((UIShowIfAttribute[]) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (UIShowIfAttribute[])));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsPerformanceValid_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = UIShowIfAttribute.IsPerformanceValid((UIShowIfAttribute[]) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (UIShowIfAttribute[])));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DevicePerformanceIsOk(IntPtr L)
  {
    try
    {
      bool stackPos = ((UIShowIfAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DevicePerformanceIsOk();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsOk(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((UIShowIfAttribute) objectTranslator.FastGetCSObj(L, 1)).IsOk(objectTranslator.GetObject(L, 2, typeof (object)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_value(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIShowIfAttribute csObj = (UIShowIfAttribute) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, csObj.value);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_values(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIShowIfAttribute csObj = (UIShowIfAttribute) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.values);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fieldName(IntPtr L)
  {
    try
    {
      UIShowIfAttribute csObj = (UIShowIfAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.fieldName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_value(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UIShowIfAttribute) objectTranslator.FastGetCSObj(L, 1)).value = objectTranslator.GetObject(L, 2, typeof (object));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_values(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UIShowIfAttribute) objectTranslator.FastGetCSObj(L, 1)).values = (object[]) objectTranslator.GetObject(L, 2, typeof (object[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fieldName(IntPtr L)
  {
    try
    {
      ((UIShowIfAttribute) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fieldName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
