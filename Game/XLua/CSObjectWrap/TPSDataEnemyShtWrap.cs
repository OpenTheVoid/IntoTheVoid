// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataEnemyShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataEnemyShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (EnemySht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 25, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataEnemyShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "Prefab", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_Prefab));
    Utils.RegisterFunc(L, -2, "AttachPoints", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_AttachPoints));
    Utils.RegisterFunc(L, -2, "Skills", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_Skills));
    Utils.RegisterFunc(L, -2, "SkillCD", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_SkillCD));
    Utils.RegisterFunc(L, -2, "AASkeleton", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_AASkeleton));
    Utils.RegisterFunc(L, -2, "HpUIHigh", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_HpUIHigh));
    Utils.RegisterFunc(L, -2, "HpUILong", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_HpUILong));
    Utils.RegisterFunc(L, -2, "MiniMapIcon", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_MiniMapIcon));
    Utils.RegisterFunc(L, -2, "BaseThreat", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_BaseThreat));
    Utils.RegisterFunc(L, -2, "Threat", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_Threat));
    Utils.RegisterFunc(L, -2, "Fly", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_Fly));
    Utils.RegisterFunc(L, -2, "Volume", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_Volume));
    Utils.RegisterFunc(L, -2, "LogDefault", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_LogDefault));
    Utils.RegisterFunc(L, -2, "Sequence", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_Sequence));
    Utils.RegisterFunc(L, -2, "EnmMaterial", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_EnmMaterial));
    Utils.RegisterFunc(L, -2, "CampEnmType", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_CampEnmType));
    Utils.RegisterFunc(L, -2, "LinkItemID", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_LinkItemID));
    Utils.RegisterFunc(L, -2, "WeaknessBG", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_WeaknessBG));
    Utils.RegisterFunc(L, -2, "LinkEnemyLevelID", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_LinkEnemyLevelID));
    Utils.RegisterFunc(L, -2, "LinkCityID", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_LinkCityID));
    Utils.RegisterFunc(L, -2, "CampType", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_CampType));
    Utils.RegisterFunc(L, -2, "Element", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_Element));
    Utils.RegisterFunc(L, -2, "HitSkeleton", new lua_CSFunction(TPSDataEnemyShtWrap._g_get_HitSkeleton));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataEnemyShtWrap.__CreateInstance), 1, 0, 0);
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
        EnemySht o = new EnemySht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.EnemySht constructor!");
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
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Prefab(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Prefab);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttachPoints(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemySht csObj = (EnemySht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AttachPoints);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Skills(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemySht csObj = (EnemySht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Skills);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillCD(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemySht csObj = (EnemySht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SkillCD);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AASkeleton(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemySht csObj = (EnemySht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AASkeleton);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HpUIHigh(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HpUIHigh);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HpUILong(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HpUILong);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MiniMapIcon(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MiniMapIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BaseThreat(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BaseThreat);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Threat(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Threat);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Fly(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Fly);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Volume(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Volume);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LogDefault(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LogDefault);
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
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Sequence);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnmMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemySht csObj = (EnemySht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataMaterialType(L, csObj.EnmMaterial);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CampEnmType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemySht csObj = (EnemySht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataCampEnmType(L, csObj.CampEnmType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkItemID(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaknessBG(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeaknessBG);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkEnemyLevelID(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkEnemyLevelID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkCityID(IntPtr L)
  {
    try
    {
      EnemySht csObj = (EnemySht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkCityID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CampType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemySht csObj = (EnemySht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataCampType(L, csObj.CampType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Element(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemySht csObj = (EnemySht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataElementFlag(L, csObj.Element);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HitSkeleton(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EnemySht csObj = (EnemySht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataPointType(L, csObj.HitSkeleton);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
