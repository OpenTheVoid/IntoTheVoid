// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataLandMarkTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataLandMarkTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (LandMarkType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (LandMarkType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (LandMarkType), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) LandMarkType.Null);
    Utils.RegisterObject(L, translator, -4, "TheDeadLandMark", (object) LandMarkType.TheDeadLandMark);
    Utils.RegisterObject(L, translator, -4, "HorseYearLaPaSiKa", (object) LandMarkType.HorseYearLaPaSiKa);
    Utils.RegisterObject(L, translator, -4, "HorseYearJinSha", (object) LandMarkType.HorseYearJinSha);
    Utils.RegisterObject(L, translator, -4, "HorseYearAoShi", (object) LandMarkType.HorseYearAoShi);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) LandMarkType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataLandMarkTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (LandMarkType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataLandMarkType(L, (LandMarkType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataLandMarkType(L, LandMarkType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TheDeadLandMark"))
        {
          objectTranslator.PushTPSDataLandMarkType(L, LandMarkType.TheDeadLandMark);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HorseYearLaPaSiKa"))
        {
          objectTranslator.PushTPSDataLandMarkType(L, LandMarkType.HorseYearLaPaSiKa);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HorseYearJinSha"))
        {
          objectTranslator.PushTPSDataLandMarkType(L, LandMarkType.HorseYearJinSha);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HorseYearAoShi"))
        {
          objectTranslator.PushTPSDataLandMarkType(L, LandMarkType.HorseYearAoShi);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.LandMarkType!");
        objectTranslator.PushTPSDataLandMarkType(L, LandMarkType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.LandMarkType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
