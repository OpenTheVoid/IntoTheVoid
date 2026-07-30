// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataTimelineTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataTimelineTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (TimelineType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (TimelineType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (TimelineType), L, (lua_CSFunction) null, 10, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) TimelineType.Null);
    Utils.RegisterObject(L, translator, -4, "Start", (object) TimelineType.Start);
    Utils.RegisterObject(L, translator, -4, "End", (object) TimelineType.End);
    Utils.RegisterObject(L, translator, -4, "Dialogue", (object) TimelineType.Dialogue);
    Utils.RegisterObject(L, translator, -4, "Story", (object) TimelineType.Story);
    Utils.RegisterObject(L, translator, -4, "ShowCharactor", (object) TimelineType.ShowCharactor);
    Utils.RegisterObject(L, translator, -4, "EnemyAppear", (object) TimelineType.EnemyAppear);
    Utils.RegisterObject(L, translator, -4, "CameraMove", (object) TimelineType.CameraMove);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) TimelineType.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataTimelineTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (TimelineType), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataTimelineType(L, (TimelineType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataTimelineType(L, TimelineType.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Start"))
        {
          objectTranslator.PushTPSDataTimelineType(L, TimelineType.Start);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "End"))
        {
          objectTranslator.PushTPSDataTimelineType(L, TimelineType.End);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Dialogue"))
        {
          objectTranslator.PushTPSDataTimelineType(L, TimelineType.Dialogue);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Story"))
        {
          objectTranslator.PushTPSDataTimelineType(L, TimelineType.Story);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "ShowCharactor"))
        {
          objectTranslator.PushTPSDataTimelineType(L, TimelineType.ShowCharactor);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EnemyAppear"))
        {
          objectTranslator.PushTPSDataTimelineType(L, TimelineType.EnemyAppear);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "CameraMove"))
        {
          objectTranslator.PushTPSDataTimelineType(L, TimelineType.CameraMove);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.TimelineType!");
        objectTranslator.PushTPSDataTimelineType(L, TimelineType.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.TimelineType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
