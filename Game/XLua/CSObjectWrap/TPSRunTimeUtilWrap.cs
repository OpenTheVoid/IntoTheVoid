// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeUtilWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeUtilWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Util);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSRunTimeUtilWrap.__CreateInstance), 25, 0, 0);
    Utils.RegisterFunc(L, -4, "RandomColliderVolumePoint", new lua_CSFunction(TPSRunTimeUtilWrap._m_RandomColliderVolumePoint_xlua_st_));
    Utils.RegisterFunc(L, -4, "CapsuleColliderEndCaps", new lua_CSFunction(TPSRunTimeUtilWrap._m_CapsuleColliderEndCaps_xlua_st_));
    Utils.RegisterFunc(L, -4, "CalculateSphereVolume", new lua_CSFunction(TPSRunTimeUtilWrap._m_CalculateSphereVolume_xlua_st_));
    Utils.RegisterFunc(L, -4, "CalculateCylinderVolume", new lua_CSFunction(TPSRunTimeUtilWrap._m_CalculateCylinderVolume_xlua_st_));
    Utils.RegisterFunc(L, -4, "EnumIntToIndex", new lua_CSFunction(TPSRunTimeUtilWrap._m_EnumIntToIndex_xlua_st_));
    Utils.RegisterFunc(L, -4, "ReplaceString", new lua_CSFunction(TPSRunTimeUtilWrap._m_ReplaceString_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRandomFloat", new lua_CSFunction(TPSRunTimeUtilWrap._m_GetRandomFloat_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRandomArrayIndex", new lua_CSFunction(TPSRunTimeUtilWrap._m_GetRandomArrayIndex_xlua_st_));
    Utils.RegisterFunc(L, -4, "RandomIndexArray", new lua_CSFunction(TPSRunTimeUtilWrap._m_RandomIndexArray_xlua_st_));
    Utils.RegisterFunc(L, -4, "ClamArrayIndex", new lua_CSFunction(TPSRunTimeUtilWrap._m_ClamArrayIndex_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSpawnerPosByRadioArray", new lua_CSFunction(TPSRunTimeUtilWrap._m_GetSpawnerPosByRadioArray_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetClampAngle", new lua_CSFunction(TPSRunTimeUtilWrap._m_GetClampAngle_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSpawnerRandomPosInCircle", new lua_CSFunction(TPSRunTimeUtilWrap._m_GetSpawnerRandomPosInCircle_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsContain", new lua_CSFunction(TPSRunTimeUtilWrap._m_IsContain_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSpwnerPosByAngle", new lua_CSFunction(TPSRunTimeUtilWrap._m_GetSpwnerPosByAngle_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSpanPosInCircle", new lua_CSFunction(TPSRunTimeUtilWrap._m_GetSpanPosInCircle_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRandomPositionInRange", new lua_CSFunction(TPSRunTimeUtilWrap._m_GetRandomPositionInRange_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRandomPositionInSphere", new lua_CSFunction(TPSRunTimeUtilWrap._m_GetRandomPositionInSphere_xlua_st_));
    Utils.RegisterFunc(L, -4, "GenerateRandomPointsInRing", new lua_CSFunction(TPSRunTimeUtilWrap._m_GenerateRandomPointsInRing_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetChineseString", new lua_CSFunction(TPSRunTimeUtilWrap._m_GetChineseString_xlua_st_));
    Utils.RegisterFunc(L, -4, "CheckObstacleLinecast", new lua_CSFunction(TPSRunTimeUtilWrap._m_CheckObstacleLinecast_xlua_st_));
    Utils.RegisterFunc(L, -4, "CompareTwoPointDisWithMax", new lua_CSFunction(TPSRunTimeUtilWrap._m_CompareTwoPointDisWithMax_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsPossiblyVisible", new lua_CSFunction(TPSRunTimeUtilWrap._m_IsPossiblyVisible_xlua_st_));
    Utils.RegisterFunc(L, -4, "DoubleMod", new lua_CSFunction(TPSRunTimeUtilWrap._m_DoubleMod_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "TPS.RunTime.Util does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RandomColliderVolumePoint_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val = Util.RandomColliderVolumePoint((Collider) objectTranslator.GetObject(L, 1, typeof (Collider)));
      objectTranslator.PushUnityEngineVector3(L, val);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CapsuleColliderEndCaps_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<CollisionType>(L, 1) && objectTranslator.Assignable<Transform>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4))
      {
        CollisionType v;
        objectTranslator.Get<CollisionType>(L, 1, out v);
        Transform entity = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
        Vector3 val1;
        objectTranslator.Get(L, 3, out val1);
        Quaternion val2;
        objectTranslator.Get(L, 4, out val2);
        Vector3 point0;
        Vector3 point1;
        Util.CapsuleColliderEndCaps(v, entity, val1, val2, out point0, out point1);
        objectTranslator.PushUnityEngineVector3(L, point0);
        objectTranslator.PushUnityEngineVector3(L, point1);
        return 2;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<CapsuleCast>(L, 1))
        {
          if (objectTranslator.Assignable<Transform>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              if (objectTranslator.Assignable<Quaternion>(L, 4))
              {
                CapsuleCast capsuleCollider = (CapsuleCast) objectTranslator.GetObject(L, 1, typeof (CapsuleCast));
                Transform transform = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
                Vector3 val3;
                objectTranslator.Get(L, 3, out val3);
                Quaternion val4;
                objectTranslator.Get(L, 4, out val4);
                Transform entity = transform;
                Vector3 position = val3;
                Quaternion rotation = val4;
                Vector3 val5 = default;
                ref Vector3 local1 = ref val5;
                Vector3 val6 = default;
                ref Vector3 local2 = ref val6;
                Util.CapsuleColliderEndCaps(capsuleCollider, entity, position, rotation, out local1, out local2);
                objectTranslator.PushUnityEngineVector3(L, val5);
                objectTranslator.PushUnityEngineVector3(L, val6);
                return 2;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.Util.CapsuleColliderEndCaps!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateSphereVolume_xlua_st_(IntPtr L)
  {
    try
    {
      float sphereVolume = Util.CalculateSphereVolume((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) sphereVolume);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateCylinderVolume_xlua_st_(IntPtr L)
  {
    try
    {
      float cylinderVolume = Util.CalculateCylinderVolume((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) cylinderVolume);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnumIntToIndex_xlua_st_(IntPtr L)
  {
    try
    {
      int index = Util.EnumIntToIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, index);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReplaceString_xlua_st_(IntPtr L)
  {
    try
    {
      string oldStr = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
      string findStr = str1;
      string replaceStr = str2;
      string str3 = Util.ReplaceString(oldStr, findStr, replaceStr);
      XLua.LuaDLL.Lua.lua_pushstring(L, str3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRandomFloat_xlua_st_(IntPtr L)
  {
    try
    {
      float randomFloat = Util.GetRandomFloat((float[]) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (float[])));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) randomFloat);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRandomArrayIndex_xlua_st_(IntPtr L)
  {
    try
    {
      int randomArrayIndex = Util.GetRandomArrayIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, randomArrayIndex);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RandomIndexArray_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int min = num2;
      int max = num3;
      List<int> intList = Util.RandomIndexArray(num1, min, max);
      IntPtr L1 = L;
      List<int> o = intList;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClamArrayIndex_xlua_st_(IntPtr L)
  {
    try
    {
      int num = Util.ClamArrayIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSpawnerPosByRadioArray_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 7 && objectTranslator.Assignable<Transform>(L, 1) && objectTranslator.Assignable<float[]>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        Transform trans = (Transform) objectTranslator.GetObject(L, 1, typeof (Transform));
        float[] numArray = (float[]) objectTranslator.GetObject(L, 2, typeof (float[]));
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 7);
        float[] radius = numArray;
        ref Vector3 local = ref val;
        int num4 = flag1 ? 1 : 0;
        double circleCheck = (double) num2;
        double higth = (double) num3;
        int num5 = flag2 ? 1 : 0;
        bool spawnerPosByRadioArray = Util.GetSpawnerPosByRadioArray(trans, radius, ref local, num4 != 0, (float) circleCheck, (float) higth, num5 != 0);
        XLua.LuaDLL.Lua.lua_pushboolean(L, spawnerPosByRadioArray);
        objectTranslator.PushUnityEngineVector3(L, val);
        objectTranslator.UpdateUnityEngineVector3(L, 3, val);
        return 2;
      }
      if (num1 == 6 && objectTranslator.Assignable<Transform>(L, 1) && objectTranslator.Assignable<float[]>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        Transform trans = (Transform) objectTranslator.GetObject(L, 1, typeof (Transform));
        float[] numArray = (float[]) objectTranslator.GetObject(L, 2, typeof (float[]));
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        float num6 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        float[] radius = numArray;
        ref Vector3 local = ref val;
        int num8 = flag ? 1 : 0;
        double circleCheck = (double) num6;
        double higth = (double) num7;
        bool spawnerPosByRadioArray = Util.GetSpawnerPosByRadioArray(trans, radius, ref local, num8 != 0, (float) circleCheck, (float) higth);
        XLua.LuaDLL.Lua.lua_pushboolean(L, spawnerPosByRadioArray);
        objectTranslator.PushUnityEngineVector3(L, val);
        objectTranslator.UpdateUnityEngineVector3(L, 3, val);
        return 2;
      }
      if (num1 == 5 && objectTranslator.Assignable<Transform>(L, 1) && objectTranslator.Assignable<float[]>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Transform trans = (Transform) objectTranslator.GetObject(L, 1, typeof (Transform));
        float[] numArray = (float[]) objectTranslator.GetObject(L, 2, typeof (float[]));
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float[] radius = numArray;
        ref Vector3 local = ref val;
        int num10 = flag ? 1 : 0;
        double circleCheck = (double) num9;
        bool spawnerPosByRadioArray = Util.GetSpawnerPosByRadioArray(trans, radius, ref local, num10 != 0, (float) circleCheck);
        XLua.LuaDLL.Lua.lua_pushboolean(L, spawnerPosByRadioArray);
        objectTranslator.PushUnityEngineVector3(L, val);
        objectTranslator.UpdateUnityEngineVector3(L, 3, val);
        return 2;
      }
      if (num1 == 4 && objectTranslator.Assignable<Transform>(L, 1) && objectTranslator.Assignable<float[]>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Transform trans = (Transform) objectTranslator.GetObject(L, 1, typeof (Transform));
        float[] numArray = (float[]) objectTranslator.GetObject(L, 2, typeof (float[]));
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        float[] radius = numArray;
        ref Vector3 local = ref val;
        int num11 = flag ? 1 : 0;
        bool spawnerPosByRadioArray = Util.GetSpawnerPosByRadioArray(trans, radius, ref local, num11 != 0);
        XLua.LuaDLL.Lua.lua_pushboolean(L, spawnerPosByRadioArray);
        objectTranslator.PushUnityEngineVector3(L, val);
        objectTranslator.UpdateUnityEngineVector3(L, 3, val);
        return 2;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<Transform>(L, 1))
        {
          if (objectTranslator.Assignable<float[]>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              Transform trans = (Transform) objectTranslator.GetObject(L, 1, typeof (Transform));
              float[] numArray = (float[]) objectTranslator.GetObject(L, 2, typeof (float[]));
              Vector3 val;
              objectTranslator.Get(L, 3, out val);
              float[] radius = numArray;
              ref Vector3 local = ref val;
              bool spawnerPosByRadioArray = Util.GetSpawnerPosByRadioArray(trans, radius, ref local);
              XLua.LuaDLL.Lua.lua_pushboolean(L, spawnerPosByRadioArray);
              objectTranslator.PushUnityEngineVector3(L, val);
              objectTranslator.UpdateUnityEngineVector3(L, 3, val);
              return 2;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.Util.GetSpawnerPosByRadioArray!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetClampAngle_xlua_st_(IntPtr L)
  {
    try
    {
      float clampAngle = Util.GetClampAngle((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) clampAngle);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSpawnerRandomPosInCircle_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 7 && objectTranslator.Assignable<Transform>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        Transform trans = (Transform) objectTranslator.GetObject(L, 1, typeof (Transform));
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 7);
        double Radius = (double) num2;
        ref Vector3 local = ref val;
        int num5 = flag1 ? 1 : 0;
        double circleCheck = (double) num3;
        double hight = (double) num4;
        int num6 = flag2 ? 1 : 0;
        bool randomPosInCircle = Util.GetSpawnerRandomPosInCircle(trans, (float) Radius, ref local, num5 != 0, (float) circleCheck, (float) hight, num6 != 0);
        XLua.LuaDLL.Lua.lua_pushboolean(L, randomPosInCircle);
        objectTranslator.PushUnityEngineVector3(L, val);
        objectTranslator.UpdateUnityEngineVector3(L, 3, val);
        return 2;
      }
      if (num1 == 6 && objectTranslator.Assignable<Transform>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        Transform trans = (Transform) objectTranslator.GetObject(L, 1, typeof (Transform));
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        double Radius = (double) num7;
        ref Vector3 local = ref val;
        int num10 = flag ? 1 : 0;
        double circleCheck = (double) num8;
        double hight = (double) num9;
        bool randomPosInCircle = Util.GetSpawnerRandomPosInCircle(trans, (float) Radius, ref local, num10 != 0, (float) circleCheck, (float) hight);
        XLua.LuaDLL.Lua.lua_pushboolean(L, randomPosInCircle);
        objectTranslator.PushUnityEngineVector3(L, val);
        objectTranslator.UpdateUnityEngineVector3(L, 3, val);
        return 2;
      }
      if (num1 == 5 && objectTranslator.Assignable<Transform>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Transform trans = (Transform) objectTranslator.GetObject(L, 1, typeof (Transform));
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        double Radius = (double) num11;
        ref Vector3 local = ref val;
        int num13 = flag ? 1 : 0;
        double circleCheck = (double) num12;
        bool randomPosInCircle = Util.GetSpawnerRandomPosInCircle(trans, (float) Radius, ref local, num13 != 0, (float) circleCheck);
        XLua.LuaDLL.Lua.lua_pushboolean(L, randomPosInCircle);
        objectTranslator.PushUnityEngineVector3(L, val);
        objectTranslator.UpdateUnityEngineVector3(L, 3, val);
        return 2;
      }
      if (num1 == 4 && objectTranslator.Assignable<Transform>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Transform trans = (Transform) objectTranslator.GetObject(L, 1, typeof (Transform));
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        double Radius = (double) num14;
        ref Vector3 local = ref val;
        int num15 = flag ? 1 : 0;
        bool randomPosInCircle = Util.GetSpawnerRandomPosInCircle(trans, (float) Radius, ref local, num15 != 0);
        XLua.LuaDLL.Lua.lua_pushboolean(L, randomPosInCircle);
        objectTranslator.PushUnityEngineVector3(L, val);
        objectTranslator.UpdateUnityEngineVector3(L, 3, val);
        return 2;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<Transform>(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              Transform trans = (Transform) objectTranslator.GetObject(L, 1, typeof (Transform));
              float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
              Vector3 val;
              objectTranslator.Get(L, 3, out val);
              double Radius = (double) num16;
              ref Vector3 local = ref val;
              bool randomPosInCircle = Util.GetSpawnerRandomPosInCircle(trans, (float) Radius, ref local);
              XLua.LuaDLL.Lua.lua_pushboolean(L, randomPosInCircle);
              objectTranslator.PushUnityEngineVector3(L, val);
              objectTranslator.UpdateUnityEngineVector3(L, 3, val);
              return 2;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.Util.GetSpawnerRandomPosInCircle!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsContain_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      float rad = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      Collider collider = (Collider) objectTranslator.GetObject(L, 3, typeof (Collider));
      bool stackPos = Util.IsContain(val, rad, collider);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSpwnerPosByAngle_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform target = (Transform) objectTranslator.GetObject(L, 1, typeof (Transform));
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double angle = (double) num1;
      double radius = (double) num2;
      Vector3 spwnerPosByAngle = Util.GetSpwnerPosByAngle(target, (float) angle, (float) radius);
      objectTranslator.PushUnityEngineVector3(L, spwnerPosByAngle);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSpanPosInCircle_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector2[] spanPosInCircle = Util.GetSpanPosInCircle(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      IntPtr L1 = L;
      Vector2[] o = spanPosInCircle;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRandomPositionInRange_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        Vector3 val;
        objectTranslator.Get(L, 1, out val);
        float radius = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 randomPositionInRange = Util.GetRandomPositionInRange(val, radius);
        objectTranslator.PushUnityEngineVector3(L, randomPositionInRange);
        return 1;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<Vector3>(L, 1))
        {
          Vector3 val;
          objectTranslator.Get(L, 1, out val);
          Vector3 randomPositionInRange = Util.GetRandomPositionInRange(val);
          objectTranslator.PushUnityEngineVector3(L, randomPositionInRange);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.Util.GetRandomPositionInRange!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRandomPositionInSphere_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        Vector3 val;
        objectTranslator.Get(L, 1, out val);
        float radius = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 positionInSphere = Util.GetRandomPositionInSphere(val, radius);
        objectTranslator.PushUnityEngineVector3(L, positionInSphere);
        return 1;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<Vector3>(L, 1))
        {
          Vector3 val;
          objectTranslator.Get(L, 1, out val);
          Vector3 positionInSphere = Util.GetRandomPositionInSphere(val);
          objectTranslator.PushUnityEngineVector3(L, positionInSphere);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.Util.GetRandomPositionInSphere!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GenerateRandomPointsInRing_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      float minDistance = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float maxDistance = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      List<Vector3> points = (List<Vector3>) objectTranslator.GetObject(L, 5, typeof (List<Vector3>));
      Util.GenerateRandomPointsInRing(val, minDistance, maxDistance, count, ref points);
      objectTranslator.Push(L, (object) points);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetChineseString_xlua_st_(IntPtr L)
  {
    try
    {
      string chineseString = Util.GetChineseString(XLua.LuaDLL.Lua.lua_toint64(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, chineseString);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CheckObstacleLinecast_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      LayerMask v;
      objectTranslator.Get<LayerMask>(L, 3, out v);
      RaycastHit hit;
      bool stackPos = Util.CheckObstacleLinecast(val1, val2, v, out hit);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      objectTranslator.Push(L, (object) hit);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CompareTwoPointDisWithMax_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val1;
      objectTranslator.Get(L, 1, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 2, out val2);
      float maxDis = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float realDis;
      bool stackPos = Util.CompareTwoPointDisWithMax(val1, val2, maxDis, out realDis);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) realDis);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsPossiblyVisible_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && objectTranslator.Assignable<Camera>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2))
      {
        Camera camera = (Camera) objectTranslator.GetObject(L, 1, typeof (Camera));
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        Vector3 targetPos = val;
        bool stackPos = Util.IsPossiblyVisible(camera, targetPos);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<Camera>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3>(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              Camera camera = (Camera) objectTranslator.GetObject(L, 1, typeof (Camera));
              Vector3 val;
              objectTranslator.Get(L, 2, out val);
              float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
              Vector3 position = val;
              double size = (double) num2;
              bool stackPos = Util.IsPossiblyVisible(camera, position, (float) size);
              XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.Util.IsPossiblyVisible!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DoubleMod_xlua_st_(IntPtr L)
  {
    try
    {
      double stackPos = Util.DoubleMod(XLua.LuaDLL.Lua.lua_tonumber(L, 1), XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
