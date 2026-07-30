// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosCS_InputDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosCS_InputDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (CS_InputData);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 15, 14);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosCS_InputDataWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosCS_InputDataWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosCS_InputDataWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosCS_InputDataWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosCS_InputDataWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosCS_InputDataWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosCS_InputDataWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "NetworkedId", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_NetworkedId));
    Utils.RegisterFunc(L, -2, "Hors", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_Hors));
    Utils.RegisterFunc(L, -2, "Vers", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_Vers));
    Utils.RegisterFunc(L, -2, "MouseX", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_MouseX));
    Utils.RegisterFunc(L, -2, "MouseY", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_MouseY));
    Utils.RegisterFunc(L, -2, "LookVector", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_LookVector));
    Utils.RegisterFunc(L, -2, "FirePosition", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_FirePosition));
    Utils.RegisterFunc(L, -2, "FireRotation", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_FireRotation));
    Utils.RegisterFunc(L, -2, "ButtonState", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_ButtonState));
    Utils.RegisterFunc(L, -2, "CamLocalPos", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_CamLocalPos));
    Utils.RegisterFunc(L, -2, "CamRot", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_CamRot));
    Utils.RegisterFunc(L, -2, "CrossHairDir", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_CrossHairDir));
    Utils.RegisterFunc(L, -2, "PlayerPos", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_PlayerPos));
    Utils.RegisterFunc(L, -2, "PlayerRot", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_PlayerRot));
    Utils.RegisterFunc(L, -2, "AutoFireState", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_AutoFireState));
    Utils.RegisterFunc(L, -1, "NetworkedId", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_NetworkedId));
    Utils.RegisterFunc(L, -1, "Hors", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_Hors));
    Utils.RegisterFunc(L, -1, "Vers", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_Vers));
    Utils.RegisterFunc(L, -1, "MouseX", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_MouseX));
    Utils.RegisterFunc(L, -1, "MouseY", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_MouseY));
    Utils.RegisterFunc(L, -1, "LookVector", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_LookVector));
    Utils.RegisterFunc(L, -1, "FirePosition", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_FirePosition));
    Utils.RegisterFunc(L, -1, "FireRotation", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_FireRotation));
    Utils.RegisterFunc(L, -1, "CamLocalPos", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_CamLocalPos));
    Utils.RegisterFunc(L, -1, "CamRot", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_CamRot));
    Utils.RegisterFunc(L, -1, "CrossHairDir", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_CrossHairDir));
    Utils.RegisterFunc(L, -1, "PlayerPos", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_PlayerPos));
    Utils.RegisterFunc(L, -1, "PlayerRot", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_PlayerRot));
    Utils.RegisterFunc(L, -1, "AutoFireState", new lua_CSFunction(ProtosCS_InputDataWrap._s_set_AutoFireState));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosCS_InputDataWrap.__CreateInstance), 16 /*0x10*/, 2, 0);
    Utils.RegisterObject(L, translator, -4, "NetworkedIdFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "HorsFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "VersFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "MouseXFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "MouseYFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "LookVectorFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "FirePositionFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "FireRotationFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "ButtonStateFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "CamLocalPosFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "CamRotFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "CrossHairDirFieldNumber", (object) 12);
    Utils.RegisterObject(L, translator, -4, "PlayerPosFieldNumber", (object) 13);
    Utils.RegisterObject(L, translator, -4, "PlayerRotFieldNumber", (object) 14);
    Utils.RegisterObject(L, translator, -4, "AutoFireStateFieldNumber", (object) 15);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosCS_InputDataWrap._g_get_Descriptor));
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
        CS_InputData o = new CS_InputData();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<CS_InputData>(L, 2))
        {
          CS_InputData o = new CS_InputData((CS_InputData) objectTranslator.GetObject(L, 2, typeof (CS_InputData)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_InputData constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_InputData o = ((CS_InputData) objectTranslator.FastGetCSObj(L, 1)).Clone();
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_InputData csObj = (CS_InputData) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool stackPos = csObj.Equals(obj);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<CS_InputData>(L, 2))
        {
          CS_InputData other = (CS_InputData) objectTranslator.GetObject(L, 2, typeof (CS_InputData));
          bool stackPos = csObj.Equals(other);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_InputData.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      string str = ((CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WriteTo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((CS_InputData) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateSize(IntPtr L)
  {
    try
    {
      int size = ((CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, size);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MergeFrom(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_InputData csObj = (CS_InputData) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<CS_InputData>(L, 2))
      {
        CS_InputData other = (CS_InputData) objectTranslator.GetObject(L, 2, typeof (CS_InputData));
        csObj.MergeFrom(other);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<CodedInputStream>(L, 2))
        {
          CodedInputStream input = (CodedInputStream) objectTranslator.GetObject(L, 2, typeof (CodedInputStream));
          csObj.MergeFrom(input);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_InputData.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) CS_InputData.Parser);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Descriptor(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) CS_InputData.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NetworkedId(IntPtr L)
  {
    try
    {
      CS_InputData csObj = (CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NetworkedId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Hors(IntPtr L)
  {
    try
    {
      CS_InputData csObj = (CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Hors);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Vers(IntPtr L)
  {
    try
    {
      CS_InputData csObj = (CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Vers);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MouseX(IntPtr L)
  {
    try
    {
      CS_InputData csObj = (CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MouseX);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MouseY(IntPtr L)
  {
    try
    {
      CS_InputData csObj = (CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.MouseY);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LookVector(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_InputData csObj = (CS_InputData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.LookVector);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FirePosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_InputData csObj = (CS_InputData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FirePosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FireRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_InputData csObj = (CS_InputData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FireRotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ButtonState(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_InputData csObj = (CS_InputData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ButtonState);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CamLocalPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_InputData csObj = (CS_InputData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CamLocalPos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CamRot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_InputData csObj = (CS_InputData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CamRot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CrossHairDir(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_InputData csObj = (CS_InputData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CrossHairDir);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PlayerPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_InputData csObj = (CS_InputData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PlayerPos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PlayerRot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_InputData csObj = (CS_InputData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PlayerRot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AutoFireState(IntPtr L)
  {
    try
    {
      CS_InputData csObj = (CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.AutoFireState);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_NetworkedId(IntPtr L)
  {
    try
    {
      ((CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NetworkedId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Hors(IntPtr L)
  {
    try
    {
      ((CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Hors = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Vers(IntPtr L)
  {
    try
    {
      ((CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Vers = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MouseX(IntPtr L)
  {
    try
    {
      ((CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MouseX = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MouseY(IntPtr L)
  {
    try
    {
      ((CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MouseY = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LookVector(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((CS_InputData) objectTranslator.FastGetCSObj(L, 1)).LookVector = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FirePosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((CS_InputData) objectTranslator.FastGetCSObj(L, 1)).FirePosition = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FireRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((CS_InputData) objectTranslator.FastGetCSObj(L, 1)).FireRotation = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CamLocalPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((CS_InputData) objectTranslator.FastGetCSObj(L, 1)).CamLocalPos = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CamRot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((CS_InputData) objectTranslator.FastGetCSObj(L, 1)).CamRot = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CrossHairDir(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((CS_InputData) objectTranslator.FastGetCSObj(L, 1)).CrossHairDir = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PlayerPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((CS_InputData) objectTranslator.FastGetCSObj(L, 1)).PlayerPos = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_PlayerRot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((CS_InputData) objectTranslator.FastGetCSObj(L, 1)).PlayerRot = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AutoFireState(IntPtr L)
  {
    try
    {
      ((CS_InputData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AutoFireState = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
