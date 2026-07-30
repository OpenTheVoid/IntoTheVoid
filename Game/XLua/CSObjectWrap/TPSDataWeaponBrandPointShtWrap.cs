// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataWeaponBrandPointShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataWeaponBrandPointShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (WeaponBrandPointSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 29, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "WeaponBrand", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_WeaponBrand));
    Utils.RegisterFunc(L, -2, "PointNum", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_PointNum));
    Utils.RegisterFunc(L, -2, "Point1", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point1));
    Utils.RegisterFunc(L, -2, "AttributeShowType1", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_AttributeShowType1));
    Utils.RegisterFunc(L, -2, "ModValueMultApply1", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_ModValueMultApply1));
    Utils.RegisterFunc(L, -2, "Point1Val", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point1Val));
    Utils.RegisterFunc(L, -2, "Point1Consume", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point1Consume));
    Utils.RegisterFunc(L, -2, "Point2", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point2));
    Utils.RegisterFunc(L, -2, "AttributeShowType2", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_AttributeShowType2));
    Utils.RegisterFunc(L, -2, "ModValueMultApply2", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_ModValueMultApply2));
    Utils.RegisterFunc(L, -2, "Point2Val", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point2Val));
    Utils.RegisterFunc(L, -2, "Point2Consume", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point2Consume));
    Utils.RegisterFunc(L, -2, "Point3", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point3));
    Utils.RegisterFunc(L, -2, "AttributeShowType3", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_AttributeShowType3));
    Utils.RegisterFunc(L, -2, "ModValueMultApply3", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_ModValueMultApply3));
    Utils.RegisterFunc(L, -2, "Point3Val", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point3Val));
    Utils.RegisterFunc(L, -2, "Point3Consume", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point3Consume));
    Utils.RegisterFunc(L, -2, "Point4", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point4));
    Utils.RegisterFunc(L, -2, "AttributeShowType4", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_AttributeShowType4));
    Utils.RegisterFunc(L, -2, "ModValueMultApply4", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_ModValueMultApply4));
    Utils.RegisterFunc(L, -2, "Point4Val", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point4Val));
    Utils.RegisterFunc(L, -2, "Point4Consume", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point4Consume));
    Utils.RegisterFunc(L, -2, "Point5", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point5));
    Utils.RegisterFunc(L, -2, "AttributeShowType5", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_AttributeShowType5));
    Utils.RegisterFunc(L, -2, "ModValueMultApply5", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_ModValueMultApply5));
    Utils.RegisterFunc(L, -2, "Point5Val", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point5Val));
    Utils.RegisterFunc(L, -2, "Point5Consume", new lua_CSFunction(TPSDataWeaponBrandPointShtWrap._g_get_Point5Consume));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataWeaponBrandPointShtWrap.__CreateInstance), 1, 0, 0);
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
        WeaponBrandPointSht o = new WeaponBrandPointSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.WeaponBrandPointSht constructor!");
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
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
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
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponBrand(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataBrandType(L, csObj.WeaponBrand);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PointNum(IntPtr L)
  {
    try
    {
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PointNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Point1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttributeShowType1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AttributeShowType1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModValueMultApply1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModValueMultApply1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point1Val(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Point1Val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point1Consume(IntPtr L)
  {
    try
    {
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Point1Consume);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Point2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttributeShowType2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AttributeShowType2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModValueMultApply2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModValueMultApply2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point2Val(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Point2Val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point2Consume(IntPtr L)
  {
    try
    {
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Point2Consume);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Point3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttributeShowType3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AttributeShowType3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModValueMultApply3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModValueMultApply3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point3Val(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Point3Val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point3Consume(IntPtr L)
  {
    try
    {
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Point3Consume);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Point4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttributeShowType4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AttributeShowType4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModValueMultApply4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModValueMultApply4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point4Val(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Point4Val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point4Consume(IntPtr L)
  {
    try
    {
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Point4Consume);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point5(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Point5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttributeShowType5(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AttributeShowType5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ModValueMultApply5(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ModValueMultApply5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point5Val(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Point5Val);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Point5Consume(IntPtr L)
  {
    try
    {
      WeaponBrandPointSht csObj = (WeaponBrandPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Point5Consume);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
