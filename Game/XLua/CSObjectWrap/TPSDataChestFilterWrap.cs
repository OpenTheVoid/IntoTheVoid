// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataChestFilterWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataChestFilterWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ChestFilter), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ChestFilter), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ChestFilter), L, (lua_CSFunction) null, 15, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ChestFilter.Null);
    Utils.RegisterObject(L, translator, -4, "Common", (object) ChestFilter.Common);
    Utils.RegisterObject(L, translator, -4, "Quest", (object) ChestFilter.Quest);
    Utils.RegisterObject(L, translator, -4, "Event", (object) ChestFilter.Event);
    Utils.RegisterObject(L, translator, -4, "Special", (object) ChestFilter.Special);
    Utils.RegisterObject(L, translator, -4, "Current", (object) ChestFilter.Current);
    Utils.RegisterObject(L, translator, -4, "Past", (object) ChestFilter.Past);
    Utils.RegisterObject(L, translator, -4, "WenTai", (object) ChestFilter.WenTai);
    Utils.RegisterObject(L, translator, -4, "DiGui", (object) ChestFilter.DiGui);
    Utils.RegisterObject(L, translator, -4, "HuiGui", (object) ChestFilter.HuiGui);
    Utils.RegisterObject(L, translator, -4, "ChaoLiu", (object) ChestFilter.ChaoLiu);
    Utils.RegisterObject(L, translator, -4, "BinJian", (object) ChestFilter.BinJian);
    Utils.RegisterObject(L, translator, -4, "DiShan", (object) ChestFilter.DiShan);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ChestFilter.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataChestFilterWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ChestFilter), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataChestFilter(L, (ChestFilter) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Common"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.Common);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Quest"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.Quest);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Event"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.Event);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Special"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.Special);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Current"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.Current);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Past"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.Past);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WenTai"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.WenTai);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "DiGui"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.DiGui);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HuiGui"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.HuiGui);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ChaoLiu"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.ChaoLiu);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BinJian"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.BinJian);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "DiShan"))
        {
          objectTranslator.PushTPSDataChestFilter(L, ChestFilter.DiShan);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ChestFilter!");
        objectTranslator.PushTPSDataChestFilter(L, ChestFilter.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ChestFilter! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
