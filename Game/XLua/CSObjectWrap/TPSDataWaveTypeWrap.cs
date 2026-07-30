// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataWaveTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataWaveTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (WaveType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (WaveType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (WaveType), L, (lua_CSFunction) null, 8, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) WaveType.Null);
    Utils.RegisterObject(L, translator, -4, "SingleRound", (object) WaveType.SingleRound);
    Utils.RegisterObject(L, translator, -4, "LoopRound", (object) WaveType.LoopRound);
    Utils.RegisterObject(L, translator, -4, "LoopRoundCount", (object) WaveType.LoopRoundCount);
    Utils.RegisterObject(L, translator, -4, "FinishCondition", (object) WaveType.FinishCondition);
    Utils.RegisterObject(L, translator, -4, "SingleLoopRound", (object) WaveType.SingleLoopRound);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) WaveType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataWaveTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (WaveType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataWaveType(L, (WaveType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataWaveType(L, WaveType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SingleRound"))
        {
          objectTranslator.PushTPSDataWaveType(L, WaveType.SingleRound);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LoopRound"))
        {
          objectTranslator.PushTPSDataWaveType(L, WaveType.LoopRound);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LoopRoundCount"))
        {
          objectTranslator.PushTPSDataWaveType(L, WaveType.LoopRoundCount);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FinishCondition"))
        {
          objectTranslator.PushTPSDataWaveType(L, WaveType.FinishCondition);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SingleLoopRound"))
        {
          objectTranslator.PushTPSDataWaveType(L, WaveType.SingleLoopRound);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.WaveType!");
        objectTranslator.PushTPSDataWaveType(L, WaveType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.WaveType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
