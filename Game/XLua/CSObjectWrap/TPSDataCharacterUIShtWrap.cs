// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCharacterUIShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCharacterUIShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (CharacterUISht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 58, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataCharacterUIShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "ShowInk", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_ShowInk));
    Utils.RegisterFunc(L, -2, "ShowChar", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_ShowChar));
    Utils.RegisterFunc(L, -2, "ShowRole", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_ShowRole));
    Utils.RegisterFunc(L, -2, "ShowRoleClipName", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_ShowRoleClipName));
    Utils.RegisterFunc(L, -2, "ShowAction", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_ShowAction));
    Utils.RegisterFunc(L, -2, "ShowTeam", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_ShowTeam));
    Utils.RegisterFunc(L, -2, "TeamAni_1", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_TeamAni_1));
    Utils.RegisterFunc(L, -2, "TeamAni_2", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_TeamAni_2));
    Utils.RegisterFunc(L, -2, "TeamAni_3", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_TeamAni_3));
    Utils.RegisterFunc(L, -2, "TeamAni_4", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_TeamAni_4));
    Utils.RegisterFunc(L, -2, "ShowModel", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_ShowModel));
    Utils.RegisterFunc(L, -2, "RoleCam", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_RoleCam));
    Utils.RegisterFunc(L, -2, "RoleStats", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_RoleStats));
    Utils.RegisterFunc(L, -2, "RoleWeapon", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_RoleWeapon));
    Utils.RegisterFunc(L, -2, "RoleFrame", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_RoleFrame));
    Utils.RegisterFunc(L, -2, "RoleFX_Point", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_RoleFX_Point));
    Utils.RegisterFunc(L, -2, "RoleFX", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_RoleFX));
    Utils.RegisterFunc(L, -2, "EndingPose_OffsetPos", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_EndingPose_OffsetPos));
    Utils.RegisterFunc(L, -2, "StartAnim", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_StartAnim));
    Utils.RegisterFunc(L, -2, "FX_Timeline", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_FX_Timeline));
    Utils.RegisterFunc(L, -2, "FX_Team", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_FX_Team));
    Utils.RegisterFunc(L, -2, "Pos_A1", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_A1));
    Utils.RegisterFunc(L, -2, "Pos_A4", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_A4));
    Utils.RegisterFunc(L, -2, "Pos_R", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_R));
    Utils.RegisterFunc(L, -2, "Pos_Jump", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_Jump));
    Utils.RegisterFunc(L, -2, "Pos_T1", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_T1));
    Utils.RegisterFunc(L, -2, "Pos_T2", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_T2));
    Utils.RegisterFunc(L, -2, "Pos_QTE1", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_QTE1));
    Utils.RegisterFunc(L, -2, "Pos_QTE2", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_QTE2));
    Utils.RegisterFunc(L, -2, "Pos_QTE3", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_QTE3));
    Utils.RegisterFunc(L, -2, "Pos_QTE4", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_QTE4));
    Utils.RegisterFunc(L, -2, "Pos_QTE5", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_QTE5));
    Utils.RegisterFunc(L, -2, "Pos_QTE6", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_QTE6));
    Utils.RegisterFunc(L, -2, "Pos_QTE7", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_QTE7));
    Utils.RegisterFunc(L, -2, "Pos_QTE8", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Pos_QTE8));
    Utils.RegisterFunc(L, -2, "Ammo_Pos", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Ammo_Pos));
    Utils.RegisterFunc(L, -2, "AmmoPrefab", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_AmmoPrefab));
    Utils.RegisterFunc(L, -2, "Width", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Width));
    Utils.RegisterFunc(L, -2, "Height", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_Height));
    Utils.RegisterFunc(L, -2, "ObjectPox_X", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_ObjectPox_X));
    Utils.RegisterFunc(L, -2, "ObjectPox_Y", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_ObjectPox_Y));
    Utils.RegisterFunc(L, -2, "ObjectPox_Z", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_ObjectPox_Z));
    Utils.RegisterFunc(L, -2, "TargetOffset_X", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_TargetOffset_X));
    Utils.RegisterFunc(L, -2, "TargetOffset_Y", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_TargetOffset_Y));
    Utils.RegisterFunc(L, -2, "TargetScale", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_TargetScale));
    Utils.RegisterFunc(L, -2, "CameraFov", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_CameraFov));
    Utils.RegisterFunc(L, -2, "CameraDistance", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_CameraDistance));
    Utils.RegisterFunc(L, -2, "World_Pos_X", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_World_Pos_X));
    Utils.RegisterFunc(L, -2, "World_Pos_Y", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_World_Pos_Y));
    Utils.RegisterFunc(L, -2, "World_Pos_Z", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_World_Pos_Z));
    Utils.RegisterFunc(L, -2, "World_Rot_X", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_World_Rot_X));
    Utils.RegisterFunc(L, -2, "World_Rot_Y", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_World_Rot_Y));
    Utils.RegisterFunc(L, -2, "World_Rot_Z", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_World_Rot_Z));
    Utils.RegisterFunc(L, -2, "World_Sca_X", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_World_Sca_X));
    Utils.RegisterFunc(L, -2, "World_Sca_Y", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_World_Sca_Y));
    Utils.RegisterFunc(L, -2, "World_Sca_Z", new lua_CSFunction(TPSDataCharacterUIShtWrap._g_get_World_Sca_Z));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataCharacterUIShtWrap.__CreateInstance), 1, 0, 0);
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
        CharacterUISht o = new CharacterUISht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.CharacterUISht constructor!");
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
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowInk(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowInk);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowChar(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowChar);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowRole(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowRole);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowRoleClipName(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowRoleClipName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowAction(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowAction);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowTeam(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowTeam);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TeamAni_1(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.TeamAni_1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TeamAni_2(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.TeamAni_2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TeamAni_3(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.TeamAni_3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TeamAni_4(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.TeamAni_4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowModel(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowModel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoleCam(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RoleCam);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoleStats(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RoleStats);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoleWeapon(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RoleWeapon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoleFrame(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RoleFrame);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoleFX_Point(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.RoleFX_Point);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoleFX(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RoleFX);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EndingPose_OffsetPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EndingPose_OffsetPos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StartAnim(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StartAnim);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FX_Timeline(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FX_Timeline);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FX_Team(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FX_Team);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_A1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_A1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_A4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_A4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_R(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_R);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_Jump(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_Jump);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_T1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_T1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_T2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_T2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_QTE1(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_QTE1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_QTE2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_QTE2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_QTE3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_QTE3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_QTE4(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_QTE4);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_QTE5(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_QTE5);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_QTE6(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_QTE6);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_QTE7(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_QTE7);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos_QTE8(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos_QTE8);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Ammo_Pos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterUISht csObj = (CharacterUISht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Ammo_Pos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AmmoPrefab(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AmmoPrefab);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Width(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Width);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Height(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Height);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ObjectPox_X(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ObjectPox_X);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ObjectPox_Y(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ObjectPox_Y);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ObjectPox_Z(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ObjectPox_Z);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TargetOffset_X(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.TargetOffset_X);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TargetOffset_Y(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.TargetOffset_Y);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TargetScale(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.TargetScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CameraFov(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CameraFov);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CameraDistance(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.CameraDistance);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_World_Pos_X(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.World_Pos_X);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_World_Pos_Y(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.World_Pos_Y);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_World_Pos_Z(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.World_Pos_Z);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_World_Rot_X(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.World_Rot_X);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_World_Rot_Y(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.World_Rot_Y);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_World_Rot_Z(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.World_Rot_Z);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_World_Sca_X(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.World_Sca_X);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_World_Sca_Y(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.World_Sca_Y);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_World_Sca_Z(IntPtr L)
  {
    try
    {
      CharacterUISht csObj = (CharacterUISht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.World_Sca_Z);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
