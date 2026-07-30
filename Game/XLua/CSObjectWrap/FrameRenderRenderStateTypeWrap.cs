// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.FrameRenderRenderStateTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Frame.Render;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class FrameRenderRenderStateTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (RenderStateType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (RenderStateType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (RenderStateType), L, (lua_CSFunction) null, 17, 0, 0);
    Utils.RegisterObject(L, translator, -4, "MainState", (object) RenderStateType.MainState);
    Utils.RegisterObject(L, translator, -4, "WindowState", (object) RenderStateType.WindowState);
    Utils.RegisterObject(L, translator, -4, "TeamChooseState", (object) RenderStateType.TeamChooseState);
    Utils.RegisterObject(L, translator, -4, "MapState", (object) RenderStateType.MapState);
    Utils.RegisterObject(L, translator, -4, "FightingState", (object) RenderStateType.FightingState);
    Utils.RegisterObject(L, translator, -4, "FightEndState", (object) RenderStateType.FightEndState);
    Utils.RegisterObject(L, translator, -4, "JustPanelState", (object) RenderStateType.JustPanelState);
    Utils.RegisterObject(L, translator, -4, "MainMenuState", (object) RenderStateType.MainMenuState);
    Utils.RegisterObject(L, translator, -4, "SkyCameraDisplayState", (object) RenderStateType.SkyCameraDisplayState);
    Utils.RegisterObject(L, translator, -4, "CraftState", (object) RenderStateType.CraftState);
    Utils.RegisterObject(L, translator, -4, "WeaponRackState", (object) RenderStateType.WeaponRackState);
    Utils.RegisterObject(L, translator, -4, "WindAnimatorTranslate", (object) RenderStateType.WindAnimatorTranslate);
    Utils.RegisterObject(L, translator, -4, "FullDialogue", (object) RenderStateType.FullDialogue);
    Utils.RegisterObject(L, translator, -4, "TimelineDialogue", (object) RenderStateType.TimelineDialogue);
    Utils.RegisterObject(L, translator, -4, "ShopDisplayState", (object) RenderStateType.ShopDisplayState);
    Utils.RegisterObject(L, translator, -4, "Count", (object) RenderStateType.TimelineDialogue);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(FrameRenderRenderStateTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (RenderStateType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushFrameRenderRenderStateType(L, (RenderStateType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MainState"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.MainState);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WindowState"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.WindowState);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TeamChooseState"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.TeamChooseState);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MapState"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.MapState);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FightingState"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.FightingState);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FightEndState"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.FightEndState);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "JustPanelState"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.JustPanelState);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MainMenuState"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.MainMenuState);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "SkyCameraDisplayState"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.SkyCameraDisplayState);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CraftState"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.CraftState);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WeaponRackState"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.WeaponRackState);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "WindAnimatorTranslate"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.WindAnimatorTranslate);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "FullDialogue"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.FullDialogue);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "TimelineDialogue"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.TimelineDialogue);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ShopDisplayState"))
        {
          objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.ShopDisplayState);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Count"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for Frame.Render.RenderStateType!");
        objectTranslator.PushFrameRenderRenderStateType(L, RenderStateType.TimelineDialogue);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for Frame.Render.RenderStateType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
