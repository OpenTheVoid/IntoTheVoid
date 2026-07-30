// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataFrameRivenModAttributeShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataFrameRivenModAttributeShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (FrameRivenModAttributeSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 15, 0);
    Utils.RegisterFunc(L, -3, "GetShowAttributeNameLg", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._m_GetShowAttributeNameLg));
    Utils.RegisterFunc(L, -3, "GetRichtextLg", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._m_GetRichtextLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "AttributeName", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_AttributeName));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "ShowAttributeName", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_ShowAttributeName));
    Utils.RegisterFunc(L, -2, "Sequence", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_Sequence));
    Utils.RegisterFunc(L, -2, "Group", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_Group));
    Utils.RegisterFunc(L, -2, "GroupRandom", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_GroupRandom));
    Utils.RegisterFunc(L, -2, "Random", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_Random));
    Utils.RegisterFunc(L, -2, "AttributeShowType", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_AttributeShowType));
    Utils.RegisterFunc(L, -2, "PositiveOnly", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_PositiveOnly));
    Utils.RegisterFunc(L, -2, "DecimalPlaces", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_DecimalPlaces));
    Utils.RegisterFunc(L, -2, "ModValueMultApply", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_ModValueMultApply));
    Utils.RegisterFunc(L, -2, "Frame", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_Frame));
    Utils.RegisterFunc(L, -2, "RivenIcon", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_RivenIcon));
    Utils.RegisterFunc(L, -2, "Richtext", new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap._g_get_Richtext));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataFrameRivenModAttributeShtWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        FrameRivenModAttributeSht o = new FrameRivenModAttributeSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.FrameRivenModAttributeSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowAttributeNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showAttributeNameLg = ((FrameRivenModAttributeSht) objectTranslator.FastGetCSObj(L, 1)).GetShowAttributeNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showAttributeNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRichtextLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string richtextLg = ((FrameRivenModAttributeSht) objectTranslator.FastGetCSObj(L, 1)).GetRichtextLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, richtextLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAfterSerialized(IntPtr L)
  {
    try
    {
      ((EERowData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnAfterSerialized();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ID(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttributeName(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataAttributeType(L, csObj.AttributeName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Name(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowAttributeName(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowAttributeName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Sequence(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Sequence);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Group(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Group);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GroupRandom(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GroupRandom);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Random(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Random);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttributeShowType(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AttributeShowType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PositiveOnly(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PositiveOnly);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DecimalPlaces(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DecimalPlaces);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModValueMultApply(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModValueMultApply);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Frame(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Frame);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RivenIcon(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RivenIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Richtext(IntPtr L)
  {
    try
    {
      FrameRivenModAttributeSht csObj = (FrameRivenModAttributeSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Richtext);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
