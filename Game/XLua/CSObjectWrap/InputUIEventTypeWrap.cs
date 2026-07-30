// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.InputUIEventTypeWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class InputUIEventTypeWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (InputUIEventType), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (InputUIEventType), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (InputUIEventType), L, (lua_CSFunction) null, 18, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Click", (object) InputUIEventType.Click);
    Utils.RegisterObject(L, translator, -4, "Toggle", (object) InputUIEventType.Toggle);
    Utils.RegisterObject(L, translator, -4, "Inputing", (object) InputUIEventType.Inputing);
    Utils.RegisterObject(L, translator, -4, "InputEnd", (object) InputUIEventType.InputEnd);
    Utils.RegisterObject(L, translator, -4, "InputSelect", (object) InputUIEventType.InputSelect);
    Utils.RegisterObject(L, translator, -4, "DropDown", (object) InputUIEventType.DropDown);
    Utils.RegisterObject(L, translator, -4, "Scroll", (object) InputUIEventType.Scroll);
    Utils.RegisterObject(L, translator, -4, "PressDown", (object) InputUIEventType.PressDown);
    Utils.RegisterObject(L, translator, -4, "PressUp", (object) InputUIEventType.PressUp);
    Utils.RegisterObject(L, translator, -4, "LongPress", (object) InputUIEventType.LongPress);
    Utils.RegisterObject(L, translator, -4, "BeginDrag", (object) InputUIEventType.BeginDrag);
    Utils.RegisterObject(L, translator, -4, "Drag", (object) InputUIEventType.Drag);
    Utils.RegisterObject(L, translator, -4, "EndDrag", (object) InputUIEventType.EndDrag);
    Utils.RegisterObject(L, translator, -4, "Slider", (object) InputUIEventType.Slider);
    Utils.RegisterObject(L, translator, -4, "DoubleClick", (object) InputUIEventType.DoubleClick);
    Utils.RegisterObject(L, translator, -4, "RightClick", (object) InputUIEventType.RightClick);
    Utils.RegisterObject(L, translator, -4, "HexHorizontalSelector", (object) InputUIEventType.HexHorizontalSelector);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(InputUIEventTypeWrap.__CastFrom));
    Utils.EndClassRegister(typeof (InputUIEventType), L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushInputUIEventType(L, (InputUIEventType) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Click"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.Click);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Toggle"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.Toggle);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Inputing"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.Inputing);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "InputEnd"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.InputEnd);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "InputSelect"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.InputSelect);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "DropDown"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.DropDown);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Scroll"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.Scroll);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PressDown"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.PressDown);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "PressUp"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.PressUp);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "LongPress"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.LongPress);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "BeginDrag"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.BeginDrag);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Drag"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.Drag);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "EndDrag"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.EndDrag);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Slider"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.Slider);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "DoubleClick"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.DoubleClick);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "RightClick"))
        {
          objectTranslator.PushInputUIEventType(L, InputUIEventType.RightClick);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "HexHorizontalSelector"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for InputUIEventType!");
        objectTranslator.PushInputUIEventType(L, InputUIEventType.HexHorizontalSelector);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for InputUIEventType! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
