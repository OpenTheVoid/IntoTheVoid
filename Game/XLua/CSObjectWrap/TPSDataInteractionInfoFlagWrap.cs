// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataInteractionInfoFlagWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataInteractionInfoFlagWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (InteractionInfoFlag), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (InteractionInfoFlag), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (InteractionInfoFlag), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) InteractionInfoFlag.Null);
    Utils.RegisterObject(L, translator, -4, "Hp", (object) InteractionInfoFlag.Hp);
    Utils.RegisterObject(L, translator, -4, "Name", (object) InteractionInfoFlag.Name);
    Utils.RegisterObject(L, translator, -4, "TargetA", (object) InteractionInfoFlag.TargetA);
    Utils.RegisterObject(L, translator, -4, "TargetB", (object) InteractionInfoFlag.TargetB);
    Utils.RegisterObject(L, translator, -4, "TargetC", (object) InteractionInfoFlag.TargetC);
    Utils.RegisterObject(L, translator, -4, "TargetD", (object) InteractionInfoFlag.TargetD);
    Utils.RegisterObject(L, translator, -4, "Process", (object) InteractionInfoFlag.Process);
    Utils.RegisterObject(L, translator, -4, "LowPower", (object) InteractionInfoFlag.LowPower);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataInteractionInfoFlagWrap.__CastFrom));
    Utils.EndClassRegister(typeof (InteractionInfoFlag), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataInteractionInfoFlag(L, (InteractionInfoFlag) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataInteractionInfoFlag(L, InteractionInfoFlag.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Hp"))
        {
          objectTranslator.PushTPSDataInteractionInfoFlag(L, InteractionInfoFlag.Hp);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Name"))
        {
          objectTranslator.PushTPSDataInteractionInfoFlag(L, InteractionInfoFlag.Name);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TargetA"))
        {
          objectTranslator.PushTPSDataInteractionInfoFlag(L, InteractionInfoFlag.TargetA);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TargetB"))
        {
          objectTranslator.PushTPSDataInteractionInfoFlag(L, InteractionInfoFlag.TargetB);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TargetC"))
        {
          objectTranslator.PushTPSDataInteractionInfoFlag(L, InteractionInfoFlag.TargetC);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TargetD"))
        {
          objectTranslator.PushTPSDataInteractionInfoFlag(L, InteractionInfoFlag.TargetD);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Process"))
        {
          objectTranslator.PushTPSDataInteractionInfoFlag(L, InteractionInfoFlag.Process);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LowPower"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.InteractionInfoFlag!");
        objectTranslator.PushTPSDataInteractionInfoFlag(L, InteractionInfoFlag.LowPower);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.InteractionInfoFlag! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
