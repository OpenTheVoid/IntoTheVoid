// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataResourceTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataResourceTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (ResourceType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (ResourceType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (ResourceType), L, (lua_CSFunction) null, 18, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) ResourceType.Null);
    Utils.RegisterObject(L, translator, -4, "Effect", (object) ResourceType.Effect);
    Utils.RegisterObject(L, translator, -4, "Model", (object) ResourceType.Model);
    Utils.RegisterObject(L, translator, -4, "UI", (object) ResourceType.UI);
    Utils.RegisterObject(L, translator, -4, "Behavior", (object) ResourceType.Behavior);
    Utils.RegisterObject(L, translator, -4, "Shake", (object) ResourceType.Shake);
    Utils.RegisterObject(L, translator, -4, "Audio", (object) ResourceType.Audio);
    Utils.RegisterObject(L, translator, -4, "Surface", (object) ResourceType.Surface);
    Utils.RegisterObject(L, translator, -4, "Scene", (object) ResourceType.Scene);
    Utils.RegisterObject(L, translator, -4, "VideoClip", (object) ResourceType.VideoClip);
    Utils.RegisterObject(L, translator, -4, "Material", (object) ResourceType.Material);
    Utils.RegisterObject(L, translator, -4, "Cutscene", (object) ResourceType.Cutscene);
    Utils.RegisterObject(L, translator, -4, "Cinemachine", (object) ResourceType.Cinemachine);
    Utils.RegisterObject(L, translator, -4, "PuzzleLevel", (object) ResourceType.PuzzleLevel);
    Utils.RegisterObject(L, translator, -4, "Timeline", (object) ResourceType.Timeline);
    Utils.RegisterObject(L, translator, -4, "Furniture", (object) ResourceType.Furniture);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) ResourceType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataResourceTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (ResourceType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataResourceType(L, (ResourceType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Effect"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Effect);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Model"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Model);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "UI"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.UI);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Behavior"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Behavior);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Shake"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Shake);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Audio"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Audio);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Surface"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Surface);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Scene"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Scene);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "VideoClip"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.VideoClip);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Material"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Material);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cutscene"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Cutscene);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Cinemachine"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Cinemachine);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PuzzleLevel"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.PuzzleLevel);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Timeline"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Timeline);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Furniture"))
        {
          objectTranslator.PushTPSDataResourceType(L, ResourceType.Furniture);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.ResourceType!");
        objectTranslator.PushTPSDataResourceType(L, ResourceType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.ResourceType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
