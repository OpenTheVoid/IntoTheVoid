// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaFrameworkGameSettingAttributeUIStyleEnumWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSLuaFramework.GameSettingAttribute;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaFrameworkGameSettingAttributeUIStyleEnumWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (UIStyleEnum), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (UIStyleEnum), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (UIStyleEnum), L, (lua_CSFunction) null, 5, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Choice", (object) UIStyleEnum.Choice);
    Utils.RegisterObject(L, translator, -4, "Slider", (object) UIStyleEnum.Slider);
    Utils.RegisterObject(L, translator, -4, "Switch", (object) UIStyleEnum.Switch);
    Utils.RegisterObject(L, translator, -4, "Custom", (object) UIStyleEnum.Custom);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeUIStyleEnumWrap.__CastFrom));
    Utils.EndClassRegister(typeof (UIStyleEnum), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSLuaFrameworkGameSettingAttributeUIStyleEnum(L, (UIStyleEnum) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Choice"))
        {
          objectTranslator.PushTPSLuaFrameworkGameSettingAttributeUIStyleEnum(L, UIStyleEnum.Choice);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Slider"))
        {
          objectTranslator.PushTPSLuaFrameworkGameSettingAttributeUIStyleEnum(L, UIStyleEnum.Slider);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Switch"))
        {
          objectTranslator.PushTPSLuaFrameworkGameSettingAttributeUIStyleEnum(L, UIStyleEnum.Switch);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Custom"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSLuaFramework.GameSettingAttribute.UIStyleEnum!");
        objectTranslator.PushTPSLuaFrameworkGameSettingAttributeUIStyleEnum(L, UIStyleEnum.Custom);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSLuaFramework.GameSettingAttribute.UIStyleEnum! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
