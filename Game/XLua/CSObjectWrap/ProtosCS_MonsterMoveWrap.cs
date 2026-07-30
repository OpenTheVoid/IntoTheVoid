// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosCS_MonsterMoveWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosCS_MonsterMoveWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (CS_MonsterMove);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 11, 11);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosCS_MonsterMoveWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosCS_MonsterMoveWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosCS_MonsterMoveWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosCS_MonsterMoveWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosCS_MonsterMoveWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosCS_MonsterMoveWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosCS_MonsterMoveWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "NetworkedId", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_NetworkedId));
    Utils.RegisterFunc(L, -2, "X", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_X));
    Utils.RegisterFunc(L, -2, "Y", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_Y));
    Utils.RegisterFunc(L, -2, "Z", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_Z));
    Utils.RegisterFunc(L, -2, "Rx", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_Rx));
    Utils.RegisterFunc(L, -2, "Ry", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_Ry));
    Utils.RegisterFunc(L, -2, "Rz", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_Rz));
    Utils.RegisterFunc(L, -2, "RichAiSpeed", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_RichAiSpeed));
    Utils.RegisterFunc(L, -2, "RichAiDestX", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_RichAiDestX));
    Utils.RegisterFunc(L, -2, "RichAiDestY", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_RichAiDestY));
    Utils.RegisterFunc(L, -2, "RichAiDestZ", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_RichAiDestZ));
    Utils.RegisterFunc(L, -1, "NetworkedId", new lua_CSFunction(ProtosCS_MonsterMoveWrap._s_set_NetworkedId));
    Utils.RegisterFunc(L, -1, "X", new lua_CSFunction(ProtosCS_MonsterMoveWrap._s_set_X));
    Utils.RegisterFunc(L, -1, "Y", new lua_CSFunction(ProtosCS_MonsterMoveWrap._s_set_Y));
    Utils.RegisterFunc(L, -1, "Z", new lua_CSFunction(ProtosCS_MonsterMoveWrap._s_set_Z));
    Utils.RegisterFunc(L, -1, "Rx", new lua_CSFunction(ProtosCS_MonsterMoveWrap._s_set_Rx));
    Utils.RegisterFunc(L, -1, "Ry", new lua_CSFunction(ProtosCS_MonsterMoveWrap._s_set_Ry));
    Utils.RegisterFunc(L, -1, "Rz", new lua_CSFunction(ProtosCS_MonsterMoveWrap._s_set_Rz));
    Utils.RegisterFunc(L, -1, "RichAiSpeed", new lua_CSFunction(ProtosCS_MonsterMoveWrap._s_set_RichAiSpeed));
    Utils.RegisterFunc(L, -1, "RichAiDestX", new lua_CSFunction(ProtosCS_MonsterMoveWrap._s_set_RichAiDestX));
    Utils.RegisterFunc(L, -1, "RichAiDestY", new lua_CSFunction(ProtosCS_MonsterMoveWrap._s_set_RichAiDestY));
    Utils.RegisterFunc(L, -1, "RichAiDestZ", new lua_CSFunction(ProtosCS_MonsterMoveWrap._s_set_RichAiDestZ));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosCS_MonsterMoveWrap.__CreateInstance), 12, 2, 0);
    Utils.RegisterObject(L, translator, -4, "NetworkedIdFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "XFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "YFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "ZFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "RxFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "RyFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "RzFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "RichAiSpeedFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "RichAiDestXFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "RichAiDestYFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "RichAiDestZFieldNumber", (object) 11);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosCS_MonsterMoveWrap._g_get_Descriptor));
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
        CS_MonsterMove o = new CS_MonsterMove();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<CS_MonsterMove>(L, 2))
        {
          CS_MonsterMove o = new CS_MonsterMove((CS_MonsterMove) objectTranslator.GetObject(L, 2, typeof (CS_MonsterMove)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_MonsterMove constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_MonsterMove o = ((CS_MonsterMove) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      CS_MonsterMove csObj = (CS_MonsterMove) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<CS_MonsterMove>(L, 2))
        {
          CS_MonsterMove other = (CS_MonsterMove) objectTranslator.GetObject(L, 2, typeof (CS_MonsterMove));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_MonsterMove.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((CS_MonsterMove) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      CS_MonsterMove csObj = (CS_MonsterMove) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<CS_MonsterMove>(L, 2))
      {
        CS_MonsterMove other = (CS_MonsterMove) objectTranslator.GetObject(L, 2, typeof (CS_MonsterMove));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_MonsterMove.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) CS_MonsterMove.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) CS_MonsterMove.Descriptor);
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
      CS_MonsterMove csObj = (CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NetworkedId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_X(IntPtr L)
  {
    try
    {
      CS_MonsterMove csObj = (CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.X);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Y(IntPtr L)
  {
    try
    {
      CS_MonsterMove csObj = (CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Y);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Z(IntPtr L)
  {
    try
    {
      CS_MonsterMove csObj = (CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Z);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Rx(IntPtr L)
  {
    try
    {
      CS_MonsterMove csObj = (CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Rx);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Ry(IntPtr L)
  {
    try
    {
      CS_MonsterMove csObj = (CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Ry);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Rz(IntPtr L)
  {
    try
    {
      CS_MonsterMove csObj = (CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.Rz);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RichAiSpeed(IntPtr L)
  {
    try
    {
      CS_MonsterMove csObj = (CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RichAiSpeed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RichAiDestX(IntPtr L)
  {
    try
    {
      CS_MonsterMove csObj = (CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RichAiDestX);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RichAiDestY(IntPtr L)
  {
    try
    {
      CS_MonsterMove csObj = (CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RichAiDestY);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RichAiDestZ(IntPtr L)
  {
    try
    {
      CS_MonsterMove csObj = (CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RichAiDestZ);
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
      ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NetworkedId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_X(IntPtr L)
  {
    try
    {
      ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).X = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Y(IntPtr L)
  {
    try
    {
      ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Z(IntPtr L)
  {
    try
    {
      ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Rx(IntPtr L)
  {
    try
    {
      ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Rx = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Ry(IntPtr L)
  {
    try
    {
      ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Ry = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Rz(IntPtr L)
  {
    try
    {
      ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Rz = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RichAiSpeed(IntPtr L)
  {
    try
    {
      ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RichAiSpeed = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RichAiDestX(IntPtr L)
  {
    try
    {
      ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RichAiDestX = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RichAiDestY(IntPtr L)
  {
    try
    {
      ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RichAiDestY = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RichAiDestZ(IntPtr L)
  {
    try
    {
      ((CS_MonsterMove) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RichAiDestZ = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
