// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineMaterialWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineMaterialWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Material);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 73, 12, 11);
    XLua.Utils.RegisterFunc(L, -3, "HasProperty", new lua_CSFunction(UnityEngineMaterialWrap._m_HasProperty));
    XLua.Utils.RegisterFunc(L, -3, "HasFloat", new lua_CSFunction(UnityEngineMaterialWrap._m_HasFloat));
    XLua.Utils.RegisterFunc(L, -3, "HasInt", new lua_CSFunction(UnityEngineMaterialWrap._m_HasInt));
    XLua.Utils.RegisterFunc(L, -3, "HasInteger", new lua_CSFunction(UnityEngineMaterialWrap._m_HasInteger));
    XLua.Utils.RegisterFunc(L, -3, "HasTexture", new lua_CSFunction(UnityEngineMaterialWrap._m_HasTexture));
    XLua.Utils.RegisterFunc(L, -3, "HasMatrix", new lua_CSFunction(UnityEngineMaterialWrap._m_HasMatrix));
    XLua.Utils.RegisterFunc(L, -3, "HasVector", new lua_CSFunction(UnityEngineMaterialWrap._m_HasVector));
    XLua.Utils.RegisterFunc(L, -3, "HasColor", new lua_CSFunction(UnityEngineMaterialWrap._m_HasColor));
    XLua.Utils.RegisterFunc(L, -3, "HasBuffer", new lua_CSFunction(UnityEngineMaterialWrap._m_HasBuffer));
    XLua.Utils.RegisterFunc(L, -3, "HasConstantBuffer", new lua_CSFunction(UnityEngineMaterialWrap._m_HasConstantBuffer));
    XLua.Utils.RegisterFunc(L, -3, "EnableKeyword", new lua_CSFunction(UnityEngineMaterialWrap._m_EnableKeyword));
    XLua.Utils.RegisterFunc(L, -3, "DisableKeyword", new lua_CSFunction(UnityEngineMaterialWrap._m_DisableKeyword));
    XLua.Utils.RegisterFunc(L, -3, "IsKeywordEnabled", new lua_CSFunction(UnityEngineMaterialWrap._m_IsKeywordEnabled));
    XLua.Utils.RegisterFunc(L, -3, "SetKeyword", new lua_CSFunction(UnityEngineMaterialWrap._m_SetKeyword));
    XLua.Utils.RegisterFunc(L, -3, "SetShaderPassEnabled", new lua_CSFunction(UnityEngineMaterialWrap._m_SetShaderPassEnabled));
    XLua.Utils.RegisterFunc(L, -3, "GetShaderPassEnabled", new lua_CSFunction(UnityEngineMaterialWrap._m_GetShaderPassEnabled));
    XLua.Utils.RegisterFunc(L, -3, "GetPassName", new lua_CSFunction(UnityEngineMaterialWrap._m_GetPassName));
    XLua.Utils.RegisterFunc(L, -3, "FindPass", new lua_CSFunction(UnityEngineMaterialWrap._m_FindPass));
    XLua.Utils.RegisterFunc(L, -3, "SetOverrideTag", new lua_CSFunction(UnityEngineMaterialWrap._m_SetOverrideTag));
    XLua.Utils.RegisterFunc(L, -3, "GetTag", new lua_CSFunction(UnityEngineMaterialWrap._m_GetTag));
    XLua.Utils.RegisterFunc(L, -3, "Lerp", new lua_CSFunction(UnityEngineMaterialWrap._m_Lerp));
    XLua.Utils.RegisterFunc(L, -3, "SetPass", new lua_CSFunction(UnityEngineMaterialWrap._m_SetPass));
    XLua.Utils.RegisterFunc(L, -3, "CopyPropertiesFromMaterial", new lua_CSFunction(UnityEngineMaterialWrap._m_CopyPropertiesFromMaterial));
    XLua.Utils.RegisterFunc(L, -3, "ComputeCRC", new lua_CSFunction(UnityEngineMaterialWrap._m_ComputeCRC));
    XLua.Utils.RegisterFunc(L, -3, "GetTexturePropertyNames", new lua_CSFunction(UnityEngineMaterialWrap._m_GetTexturePropertyNames));
    XLua.Utils.RegisterFunc(L, -3, "GetTexturePropertyNameIDs", new lua_CSFunction(UnityEngineMaterialWrap._m_GetTexturePropertyNameIDs));
    XLua.Utils.RegisterFunc(L, -3, "SetInt", new lua_CSFunction(UnityEngineMaterialWrap._m_SetInt));
    XLua.Utils.RegisterFunc(L, -3, "SetFloat", new lua_CSFunction(UnityEngineMaterialWrap._m_SetFloat));
    XLua.Utils.RegisterFunc(L, -3, "SetInteger", new lua_CSFunction(UnityEngineMaterialWrap._m_SetInteger));
    XLua.Utils.RegisterFunc(L, -3, "SetColor", new lua_CSFunction(UnityEngineMaterialWrap._m_SetColor));
    XLua.Utils.RegisterFunc(L, -3, "SetVector", new lua_CSFunction(UnityEngineMaterialWrap._m_SetVector));
    XLua.Utils.RegisterFunc(L, -3, "SetMatrix", new lua_CSFunction(UnityEngineMaterialWrap._m_SetMatrix));
    XLua.Utils.RegisterFunc(L, -3, "SetTexture", new lua_CSFunction(UnityEngineMaterialWrap._m_SetTexture));
    XLua.Utils.RegisterFunc(L, -3, "SetBuffer", new lua_CSFunction(UnityEngineMaterialWrap._m_SetBuffer));
    XLua.Utils.RegisterFunc(L, -3, "SetConstantBuffer", new lua_CSFunction(UnityEngineMaterialWrap._m_SetConstantBuffer));
    XLua.Utils.RegisterFunc(L, -3, "SetFloatArray", new lua_CSFunction(UnityEngineMaterialWrap._m_SetFloatArray));
    XLua.Utils.RegisterFunc(L, -3, "SetColorArray", new lua_CSFunction(UnityEngineMaterialWrap._m_SetColorArray));
    XLua.Utils.RegisterFunc(L, -3, "SetVectorArray", new lua_CSFunction(UnityEngineMaterialWrap._m_SetVectorArray));
    XLua.Utils.RegisterFunc(L, -3, "SetMatrixArray", new lua_CSFunction(UnityEngineMaterialWrap._m_SetMatrixArray));
    XLua.Utils.RegisterFunc(L, -3, "GetInt", new lua_CSFunction(UnityEngineMaterialWrap._m_GetInt));
    XLua.Utils.RegisterFunc(L, -3, "GetFloat", new lua_CSFunction(UnityEngineMaterialWrap._m_GetFloat));
    XLua.Utils.RegisterFunc(L, -3, "GetInteger", new lua_CSFunction(UnityEngineMaterialWrap._m_GetInteger));
    XLua.Utils.RegisterFunc(L, -3, "GetColor", new lua_CSFunction(UnityEngineMaterialWrap._m_GetColor));
    XLua.Utils.RegisterFunc(L, -3, "GetVector", new lua_CSFunction(UnityEngineMaterialWrap._m_GetVector));
    XLua.Utils.RegisterFunc(L, -3, "GetMatrix", new lua_CSFunction(UnityEngineMaterialWrap._m_GetMatrix));
    XLua.Utils.RegisterFunc(L, -3, "GetTexture", new lua_CSFunction(UnityEngineMaterialWrap._m_GetTexture));
    XLua.Utils.RegisterFunc(L, -3, "GetFloatArray", new lua_CSFunction(UnityEngineMaterialWrap._m_GetFloatArray));
    XLua.Utils.RegisterFunc(L, -3, "GetColorArray", new lua_CSFunction(UnityEngineMaterialWrap._m_GetColorArray));
    XLua.Utils.RegisterFunc(L, -3, "GetVectorArray", new lua_CSFunction(UnityEngineMaterialWrap._m_GetVectorArray));
    XLua.Utils.RegisterFunc(L, -3, "GetMatrixArray", new lua_CSFunction(UnityEngineMaterialWrap._m_GetMatrixArray));
    XLua.Utils.RegisterFunc(L, -3, "SetTextureOffset", new lua_CSFunction(UnityEngineMaterialWrap._m_SetTextureOffset));
    XLua.Utils.RegisterFunc(L, -3, "SetTextureScale", new lua_CSFunction(UnityEngineMaterialWrap._m_SetTextureScale));
    XLua.Utils.RegisterFunc(L, -3, "GetTextureOffset", new lua_CSFunction(UnityEngineMaterialWrap._m_GetTextureOffset));
    XLua.Utils.RegisterFunc(L, -3, "GetTextureScale", new lua_CSFunction(UnityEngineMaterialWrap._m_GetTextureScale));
    XLua.Utils.RegisterFunc(L, -3, "DOColor", new lua_CSFunction(UnityEngineMaterialWrap._m_DOColor));
    XLua.Utils.RegisterFunc(L, -3, "DOFade", new lua_CSFunction(UnityEngineMaterialWrap._m_DOFade));
    XLua.Utils.RegisterFunc(L, -3, "DOFloat", new lua_CSFunction(UnityEngineMaterialWrap._m_DOFloat));
    XLua.Utils.RegisterFunc(L, -3, "DOOffset", new lua_CSFunction(UnityEngineMaterialWrap._m_DOOffset));
    XLua.Utils.RegisterFunc(L, -3, "DOTiling", new lua_CSFunction(UnityEngineMaterialWrap._m_DOTiling));
    XLua.Utils.RegisterFunc(L, -3, "DOVector", new lua_CSFunction(UnityEngineMaterialWrap._m_DOVector));
    XLua.Utils.RegisterFunc(L, -3, "DOBlendableColor", new lua_CSFunction(UnityEngineMaterialWrap._m_DOBlendableColor));
    XLua.Utils.RegisterFunc(L, -3, "DOComplete", new lua_CSFunction(UnityEngineMaterialWrap._m_DOComplete));
    XLua.Utils.RegisterFunc(L, -3, "DOKill", new lua_CSFunction(UnityEngineMaterialWrap._m_DOKill));
    XLua.Utils.RegisterFunc(L, -3, "DOFlip", new lua_CSFunction(UnityEngineMaterialWrap._m_DOFlip));
    XLua.Utils.RegisterFunc(L, -3, "DOGoto", new lua_CSFunction(UnityEngineMaterialWrap._m_DOGoto));
    XLua.Utils.RegisterFunc(L, -3, "DOPause", new lua_CSFunction(UnityEngineMaterialWrap._m_DOPause));
    XLua.Utils.RegisterFunc(L, -3, "DOPlay", new lua_CSFunction(UnityEngineMaterialWrap._m_DOPlay));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayBackwards", new lua_CSFunction(UnityEngineMaterialWrap._m_DOPlayBackwards));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayForward", new lua_CSFunction(UnityEngineMaterialWrap._m_DOPlayForward));
    XLua.Utils.RegisterFunc(L, -3, "DORestart", new lua_CSFunction(UnityEngineMaterialWrap._m_DORestart));
    XLua.Utils.RegisterFunc(L, -3, "DORewind", new lua_CSFunction(UnityEngineMaterialWrap._m_DORewind));
    XLua.Utils.RegisterFunc(L, -3, "DOSmoothRewind", new lua_CSFunction(UnityEngineMaterialWrap._m_DOSmoothRewind));
    XLua.Utils.RegisterFunc(L, -3, "DOTogglePause", new lua_CSFunction(UnityEngineMaterialWrap._m_DOTogglePause));
    XLua.Utils.RegisterFunc(L, -2, "shader", new lua_CSFunction(UnityEngineMaterialWrap._g_get_shader));
    XLua.Utils.RegisterFunc(L, -2, "color", new lua_CSFunction(UnityEngineMaterialWrap._g_get_color));
    XLua.Utils.RegisterFunc(L, -2, "mainTexture", new lua_CSFunction(UnityEngineMaterialWrap._g_get_mainTexture));
    XLua.Utils.RegisterFunc(L, -2, "mainTextureOffset", new lua_CSFunction(UnityEngineMaterialWrap._g_get_mainTextureOffset));
    XLua.Utils.RegisterFunc(L, -2, "mainTextureScale", new lua_CSFunction(UnityEngineMaterialWrap._g_get_mainTextureScale));
    XLua.Utils.RegisterFunc(L, -2, "renderQueue", new lua_CSFunction(UnityEngineMaterialWrap._g_get_renderQueue));
    XLua.Utils.RegisterFunc(L, -2, "enabledKeywords", new lua_CSFunction(UnityEngineMaterialWrap._g_get_enabledKeywords));
    XLua.Utils.RegisterFunc(L, -2, "globalIlluminationFlags", new lua_CSFunction(UnityEngineMaterialWrap._g_get_globalIlluminationFlags));
    XLua.Utils.RegisterFunc(L, -2, "doubleSidedGI", new lua_CSFunction(UnityEngineMaterialWrap._g_get_doubleSidedGI));
    XLua.Utils.RegisterFunc(L, -2, "enableInstancing", new lua_CSFunction(UnityEngineMaterialWrap._g_get_enableInstancing));
    XLua.Utils.RegisterFunc(L, -2, "passCount", new lua_CSFunction(UnityEngineMaterialWrap._g_get_passCount));
    XLua.Utils.RegisterFunc(L, -2, "shaderKeywords", new lua_CSFunction(UnityEngineMaterialWrap._g_get_shaderKeywords));
    XLua.Utils.RegisterFunc(L, -1, "shader", new lua_CSFunction(UnityEngineMaterialWrap._s_set_shader));
    XLua.Utils.RegisterFunc(L, -1, "color", new lua_CSFunction(UnityEngineMaterialWrap._s_set_color));
    XLua.Utils.RegisterFunc(L, -1, "mainTexture", new lua_CSFunction(UnityEngineMaterialWrap._s_set_mainTexture));
    XLua.Utils.RegisterFunc(L, -1, "mainTextureOffset", new lua_CSFunction(UnityEngineMaterialWrap._s_set_mainTextureOffset));
    XLua.Utils.RegisterFunc(L, -1, "mainTextureScale", new lua_CSFunction(UnityEngineMaterialWrap._s_set_mainTextureScale));
    XLua.Utils.RegisterFunc(L, -1, "renderQueue", new lua_CSFunction(UnityEngineMaterialWrap._s_set_renderQueue));
    XLua.Utils.RegisterFunc(L, -1, "enabledKeywords", new lua_CSFunction(UnityEngineMaterialWrap._s_set_enabledKeywords));
    XLua.Utils.RegisterFunc(L, -1, "globalIlluminationFlags", new lua_CSFunction(UnityEngineMaterialWrap._s_set_globalIlluminationFlags));
    XLua.Utils.RegisterFunc(L, -1, "doubleSidedGI", new lua_CSFunction(UnityEngineMaterialWrap._s_set_doubleSidedGI));
    XLua.Utils.RegisterFunc(L, -1, "enableInstancing", new lua_CSFunction(UnityEngineMaterialWrap._s_set_enableInstancing));
    XLua.Utils.RegisterFunc(L, -1, "shaderKeywords", new lua_CSFunction(UnityEngineMaterialWrap._s_set_shaderKeywords));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineMaterialWrap.__CreateInstance), 1, 0, 0);
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && objectTranslator.Assignable<Shader>(L, 2))
      {
        Material o = new Material((Shader) objectTranslator.GetObject(L, 2, typeof (Shader)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<Material>(L, 2))
        {
          Material o = new Material((Material) objectTranslator.GetObject(L, 2, typeof (Material)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasProperty(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool stackPos = csObj.HasProperty(nameID);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.HasProperty(name);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.HasProperty!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasFloat(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool stackPos = csObj.HasFloat(nameID);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.HasFloat(name);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.HasFloat!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasInt(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool stackPos = csObj.HasInt(nameID);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.HasInt(name);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.HasInt!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasInteger(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool stackPos = csObj.HasInteger(nameID);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.HasInteger(name);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.HasInteger!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasTexture(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool stackPos = csObj.HasTexture(nameID);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.HasTexture(name);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.HasTexture!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasMatrix(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool stackPos = csObj.HasMatrix(nameID);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.HasMatrix(name);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.HasMatrix!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasVector(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool stackPos = csObj.HasVector(nameID);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.HasVector(name);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.HasVector!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasColor(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool stackPos = csObj.HasColor(nameID);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.HasColor(name);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.HasColor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasBuffer(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool stackPos = csObj.HasBuffer(nameID);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.HasBuffer(name);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.HasBuffer!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasConstantBuffer(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool stackPos = csObj.HasConstantBuffer(nameID);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.HasConstantBuffer(name);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.HasConstantBuffer!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnableKeyword(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string keyword = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.EnableKeyword(keyword);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<LocalKeyword>(L, 2))
        {
          LocalKeyword v;
          objectTranslator.Get<LocalKeyword>(L, 2, out v);
          csObj.EnableKeyword(ref v);
          objectTranslator.Push(L, (object) v);
          objectTranslator.Update(L, 2, (object) v);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.EnableKeyword!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DisableKeyword(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string keyword = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.DisableKeyword(keyword);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<LocalKeyword>(L, 2))
        {
          LocalKeyword v;
          objectTranslator.Get<LocalKeyword>(L, 2, out v);
          csObj.DisableKeyword(ref v);
          objectTranslator.Push(L, (object) v);
          objectTranslator.Update(L, 2, (object) v);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DisableKeyword!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsKeywordEnabled(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string keyword = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool stackPos = csObj.IsKeywordEnabled(keyword);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<LocalKeyword>(L, 2))
        {
          LocalKeyword v;
          objectTranslator.Get<LocalKeyword>(L, 2, out v);
          bool stackPos = csObj.IsKeywordEnabled(ref v);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          objectTranslator.Push(L, (object) v);
          objectTranslator.Update(L, 2, (object) v);
          return 2;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.IsKeywordEnabled!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetKeyword(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      LocalKeyword v;
      objectTranslator.Get<LocalKeyword>(L, 2, out v);
      bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
      csObj.SetKeyword(ref v, flag);
      objectTranslator.Push(L, (object) v);
      objectTranslator.Update(L, 2, (object) v);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetShaderPassEnabled(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
      string passName = str;
      int num = flag ? 1 : 0;
      csObj.SetShaderPassEnabled(passName, num != 0);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShaderPassEnabled(IntPtr L)
  {
    try
    {
      bool shaderPassEnabled = ((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetShaderPassEnabled(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, shaderPassEnabled);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPassName(IntPtr L)
  {
    try
    {
      string passName = ((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPassName(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, passName);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindPass(IntPtr L)
  {
    try
    {
      int pass = ((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FindPass(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, pass);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetOverrideTag(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
      string tag = str1;
      string val = str2;
      csObj.SetOverrideTag(tag, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTag(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string tag1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool searchFallbacks = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        string tag2 = csObj.GetTag(tag1, searchFallbacks);
        XLua.LuaDLL.Lua.lua_pushstring(L, tag2);
        return 1;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_10;
        }
        if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 4))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 4) != LuaTypes.LUA_TSTRING)
              goto label_10;
          }
          string tag3 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          bool searchFallbacks = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
          string defaultValue = XLua.LuaDLL.Lua.lua_tostring(L, 4);
          string tag4 = csObj.GetTag(tag3, searchFallbacks, defaultValue);
          XLua.LuaDLL.Lua.lua_pushstring(L, tag4);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetTag!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Lerp(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Material) objectTranslator.FastGetCSObj(L, 1)).Lerp((Material) objectTranslator.GetObject(L, 2, typeof (Material)), (Material) objectTranslator.GetObject(L, 3, typeof (Material)), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPass(IntPtr L)
  {
    try
    {
      bool stackPos = ((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetPass(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CopyPropertiesFromMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Material) objectTranslator.FastGetCSObj(L, 1)).CopyPropertiesFromMaterial((Material) objectTranslator.GetObject(L, 2, typeof (Material)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ComputeCRC(IntPtr L)
  {
    try
    {
      int crc = ((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ComputeCRC();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, crc);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTexturePropertyNames(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          string[] texturePropertyNames = csObj.GetTexturePropertyNames();
          objectTranslator.Push(L, (object) texturePropertyNames);
          return 1;
        case 2:
          if (objectTranslator.Assignable<List<string>>(L, 2))
          {
            List<string> outNames = (List<string>) objectTranslator.GetObject(L, 2, typeof (List<string>));
            csObj.GetTexturePropertyNames(outNames);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetTexturePropertyNames!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTexturePropertyNameIDs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          int[] texturePropertyNameIds = csObj.GetTexturePropertyNameIDs();
          objectTranslator.Push(L, (object) texturePropertyNameIds);
          return 1;
        case 2:
          if (objectTranslator.Assignable<List<int>>(L, 2))
          {
            List<int> outNames = (List<int>) objectTranslator.GetObject(L, 2, typeof (List<int>));
            csObj.GetTexturePropertyNameIDs(outNames);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetTexturePropertyNameIDs!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetInt(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.SetInt(nameID, num2);
        return 0;
      }
      if (num1 == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
          csObj.SetInt(name, num3);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetInt!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFloat(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.SetFloat(nameID, num2);
        return 0;
      }
      if (num1 == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
          csObj.SetFloat(name, num3);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetFloat!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetInteger(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.SetInteger(nameID, num2);
        return 0;
      }
      if (num1 == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
          csObj.SetInteger(name, num3);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetInteger!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Color>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Color val;
        objectTranslator.Get(L, 3, out val);
        csObj.SetColor(nameID, val);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<Color>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          Color val;
          objectTranslator.Get(L, 3, out val);
          csObj.SetColor(name, val);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetColor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetVector(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector4>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector4 val;
        objectTranslator.Get(L, 3, out val);
        csObj.SetVector(nameID, val);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<Vector4>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          Vector4 val;
          objectTranslator.Get(L, 3, out val);
          csObj.SetVector(name, val);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetVector!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetMatrix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Matrix4x4>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Matrix4x4 v;
        objectTranslator.Get<Matrix4x4>(L, 3, out v);
        csObj.SetMatrix(nameID, v);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<Matrix4x4>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          Matrix4x4 v;
          objectTranslator.Get<Matrix4x4>(L, 3, out v);
          csObj.SetMatrix(name, v);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetMatrix!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTexture(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Texture>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Texture texture = (Texture) objectTranslator.GetObject(L, 3, typeof (Texture));
        csObj.SetTexture(nameID, texture);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Texture>(L, 3))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Texture texture = (Texture) objectTranslator.GetObject(L, 3, typeof (Texture));
        csObj.SetTexture(name, texture);
        return 0;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<RenderTexture>(L, 3) && objectTranslator.Assignable<RenderTextureSubElement>(L, 4))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        RenderTexture renderTexture = (RenderTexture) objectTranslator.GetObject(L, 3, typeof (RenderTexture));
        RenderTextureSubElement v;
        objectTranslator.Get<RenderTextureSubElement>(L, 4, out v);
        csObj.SetTexture(nameID, renderTexture, v);
        return 0;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_13;
        }
        if (objectTranslator.Assignable<RenderTexture>(L, 3))
        {
          if (objectTranslator.Assignable<RenderTextureSubElement>(L, 4))
          {
            string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
            RenderTexture renderTexture = (RenderTexture) objectTranslator.GetObject(L, 3, typeof (RenderTexture));
            RenderTextureSubElement v;
            objectTranslator.Get<RenderTextureSubElement>(L, 4, out v);
            csObj.SetTexture(name, renderTexture, v);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_13:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetTexture!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetBuffer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<ComputeBuffer>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        ComputeBuffer computeBuffer = (ComputeBuffer) objectTranslator.GetObject(L, 3, typeof (ComputeBuffer));
        csObj.SetBuffer(nameID, computeBuffer);
        return 0;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<GraphicsBuffer>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        GraphicsBuffer graphicsBuffer = (GraphicsBuffer) objectTranslator.GetObject(L, 3, typeof (GraphicsBuffer));
        csObj.SetBuffer(nameID, graphicsBuffer);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ComputeBuffer>(L, 3))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        ComputeBuffer computeBuffer = (ComputeBuffer) objectTranslator.GetObject(L, 3, typeof (ComputeBuffer));
        csObj.SetBuffer(name, computeBuffer);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<GraphicsBuffer>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          GraphicsBuffer graphicsBuffer = (GraphicsBuffer) objectTranslator.GetObject(L, 3, typeof (GraphicsBuffer));
          csObj.SetBuffer(name, graphicsBuffer);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetBuffer!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetConstantBuffer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<ComputeBuffer>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        ComputeBuffer computeBuffer = (ComputeBuffer) objectTranslator.GetObject(L, 3, typeof (ComputeBuffer));
        int offset = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int size = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        csObj.SetConstantBuffer(nameID, computeBuffer, offset, size);
        return 0;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<GraphicsBuffer>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        GraphicsBuffer graphicsBuffer = (GraphicsBuffer) objectTranslator.GetObject(L, 3, typeof (GraphicsBuffer));
        int offset = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int size = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        csObj.SetConstantBuffer(nameID, graphicsBuffer, offset, size);
        return 0;
      }
      if (num == 5 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ComputeBuffer>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        ComputeBuffer computeBuffer = (ComputeBuffer) objectTranslator.GetObject(L, 3, typeof (ComputeBuffer));
        int offset = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int size = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        csObj.SetConstantBuffer(name, computeBuffer, offset, size);
        return 0;
      }
      if (num == 5)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_14;
        }
        if (objectTranslator.Assignable<GraphicsBuffer>(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
            {
              string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
              GraphicsBuffer graphicsBuffer = (GraphicsBuffer) objectTranslator.GetObject(L, 3, typeof (GraphicsBuffer));
              int offset = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
              int size = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
              csObj.SetConstantBuffer(name, graphicsBuffer, offset, size);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_14:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetConstantBuffer!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFloatArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<List<float>>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        List<float> values = (List<float>) objectTranslator.GetObject(L, 3, typeof (List<float>));
        csObj.SetFloatArray(nameID, values);
        return 0;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<float[]>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float[] values = (float[]) objectTranslator.GetObject(L, 3, typeof (float[]));
        csObj.SetFloatArray(nameID, values);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<List<float>>(L, 3))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        List<float> values = (List<float>) objectTranslator.GetObject(L, 3, typeof (List<float>));
        csObj.SetFloatArray(name, values);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<float[]>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          float[] values = (float[]) objectTranslator.GetObject(L, 3, typeof (float[]));
          csObj.SetFloatArray(name, values);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetFloatArray!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetColorArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<List<Color>>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        List<Color> values = (List<Color>) objectTranslator.GetObject(L, 3, typeof (List<Color>));
        csObj.SetColorArray(nameID, values);
        return 0;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Color[]>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Color[] values = (Color[]) objectTranslator.GetObject(L, 3, typeof (Color[]));
        csObj.SetColorArray(nameID, values);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<List<Color>>(L, 3))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        List<Color> values = (List<Color>) objectTranslator.GetObject(L, 3, typeof (List<Color>));
        csObj.SetColorArray(name, values);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<Color[]>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          Color[] values = (Color[]) objectTranslator.GetObject(L, 3, typeof (Color[]));
          csObj.SetColorArray(name, values);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetColorArray!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetVectorArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<List<Vector4>>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        List<Vector4> values = (List<Vector4>) objectTranslator.GetObject(L, 3, typeof (List<Vector4>));
        csObj.SetVectorArray(nameID, values);
        return 0;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector4[]>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector4[] values = (Vector4[]) objectTranslator.GetObject(L, 3, typeof (Vector4[]));
        csObj.SetVectorArray(nameID, values);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<List<Vector4>>(L, 3))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        List<Vector4> values = (List<Vector4>) objectTranslator.GetObject(L, 3, typeof (List<Vector4>));
        csObj.SetVectorArray(name, values);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<Vector4[]>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          Vector4[] values = (Vector4[]) objectTranslator.GetObject(L, 3, typeof (Vector4[]));
          csObj.SetVectorArray(name, values);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetVectorArray!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetMatrixArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<List<Matrix4x4>>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        List<Matrix4x4> values = (List<Matrix4x4>) objectTranslator.GetObject(L, 3, typeof (List<Matrix4x4>));
        csObj.SetMatrixArray(nameID, values);
        return 0;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Matrix4x4[]>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Matrix4x4[] values = (Matrix4x4[]) objectTranslator.GetObject(L, 3, typeof (Matrix4x4[]));
        csObj.SetMatrixArray(nameID, values);
        return 0;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<List<Matrix4x4>>(L, 3))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        List<Matrix4x4> values = (List<Matrix4x4>) objectTranslator.GetObject(L, 3, typeof (List<Matrix4x4>));
        csObj.SetMatrixArray(name, values);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<Matrix4x4[]>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          Matrix4x4[] values = (Matrix4x4[]) objectTranslator.GetObject(L, 3, typeof (Matrix4x4[]));
          csObj.SetMatrixArray(name, values);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetMatrixArray!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetInt(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num2 = csObj.GetInt(nameID);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int num3 = csObj.GetInt(name);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetInt!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFloat(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float stackPos = csObj.GetFloat(nameID);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float stackPos = csObj.GetFloat(name);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetFloat!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetInteger(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int integer = csObj.GetInteger(nameID);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, integer);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int integer = csObj.GetInteger(name);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, integer);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetInteger!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Color color = csObj.GetColor(nameID);
        objectTranslator.PushUnityEngineColor(L, color);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Color color = csObj.GetColor(name);
        objectTranslator.PushUnityEngineColor(L, color);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetColor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetVector(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector4 vector = csObj.GetVector(nameID);
        objectTranslator.PushUnityEngineVector4(L, vector);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Vector4 vector = csObj.GetVector(name);
        objectTranslator.PushUnityEngineVector4(L, vector);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetVector!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMatrix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Matrix4x4 matrix = csObj.GetMatrix(nameID);
        objectTranslator.Push(L, (object) matrix);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Matrix4x4 matrix = csObj.GetMatrix(name);
        objectTranslator.Push(L, (object) matrix);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetMatrix!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTexture(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Texture texture = csObj.GetTexture(nameID);
        objectTranslator.Push(L, (object) texture);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Texture texture = csObj.GetTexture(name);
        objectTranslator.Push(L, (object) texture);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetTexture!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFloatArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        float[] floatArray = csObj.GetFloatArray(nameID);
        objectTranslator.Push(L, (object) floatArray);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float[] floatArray = csObj.GetFloatArray(name);
        objectTranslator.Push(L, (object) floatArray);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<List<float>>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        List<float> values = (List<float>) objectTranslator.GetObject(L, 3, typeof (List<float>));
        csObj.GetFloatArray(nameID, values);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<List<float>>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          List<float> values = (List<float>) objectTranslator.GetObject(L, 3, typeof (List<float>));
          csObj.GetFloatArray(name, values);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetFloatArray!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetColorArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Color[] colorArray = csObj.GetColorArray(nameID);
        objectTranslator.Push(L, (object) colorArray);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Color[] colorArray = csObj.GetColorArray(name);
        objectTranslator.Push(L, (object) colorArray);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<List<Color>>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        List<Color> values = (List<Color>) objectTranslator.GetObject(L, 3, typeof (List<Color>));
        csObj.GetColorArray(nameID, values);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<List<Color>>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          List<Color> values = (List<Color>) objectTranslator.GetObject(L, 3, typeof (List<Color>));
          csObj.GetColorArray(name, values);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetColorArray!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetVectorArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector4[] vectorArray = csObj.GetVectorArray(nameID);
        objectTranslator.Push(L, (object) vectorArray);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Vector4[] vectorArray = csObj.GetVectorArray(name);
        objectTranslator.Push(L, (object) vectorArray);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<List<Vector4>>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        List<Vector4> values = (List<Vector4>) objectTranslator.GetObject(L, 3, typeof (List<Vector4>));
        csObj.GetVectorArray(nameID, values);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<List<Vector4>>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          List<Vector4> values = (List<Vector4>) objectTranslator.GetObject(L, 3, typeof (List<Vector4>));
          csObj.GetVectorArray(name, values);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetVectorArray!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMatrixArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Matrix4x4[] matrixArray = csObj.GetMatrixArray(nameID);
        objectTranslator.Push(L, (object) matrixArray);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Matrix4x4[] matrixArray = csObj.GetMatrixArray(name);
        objectTranslator.Push(L, (object) matrixArray);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<List<Matrix4x4>>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        List<Matrix4x4> values = (List<Matrix4x4>) objectTranslator.GetObject(L, 3, typeof (List<Matrix4x4>));
        csObj.GetMatrixArray(nameID, values);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_12;
        }
        if (objectTranslator.Assignable<List<Matrix4x4>>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          List<Matrix4x4> values = (List<Matrix4x4>) objectTranslator.GetObject(L, 3, typeof (List<Matrix4x4>));
          csObj.GetMatrixArray(name, values);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetMatrixArray!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTextureOffset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector2>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        csObj.SetTextureOffset(nameID, val);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<Vector2>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          Vector2 val;
          objectTranslator.Get(L, 3, out val);
          csObj.SetTextureOffset(name, val);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetTextureOffset!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTextureScale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector2>(L, 3))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        csObj.SetTextureScale(nameID, val);
        return 0;
      }
      if (num == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<Vector2>(L, 3))
        {
          string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          Vector2 val;
          objectTranslator.Get(L, 3, out val);
          csObj.SetTextureScale(name, val);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.SetTextureScale!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTextureOffset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector2 textureOffset = csObj.GetTextureOffset(nameID);
        objectTranslator.PushUnityEngineVector2(L, textureOffset);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Vector2 textureOffset = csObj.GetTextureOffset(name);
        objectTranslator.PushUnityEngineVector2(L, textureOffset);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetTextureOffset!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTextureScale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int nameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector2 textureScale = csObj.GetTextureScale(nameID);
        objectTranslator.PushUnityEngineVector2(L, textureScale);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        string name = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Vector2 textureScale = csObj.GetTextureScale(name);
        objectTranslator.PushUnityEngineVector2(L, textureScale);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.GetTextureScale!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<Color>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Color val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        TweenerCore<Color, Color, ColorOptions> o = ShortcutExtensions.DOColor(csObj, val, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Color>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Color val;
        objectTranslator.Get(L, 2, out val);
        int propertyID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        TweenerCore<Color, Color, ColorOptions> o = ShortcutExtensions.DOColor(csObj, val, propertyID, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<Color>(L, 2))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
              goto label_11;
          }
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            Color val;
            objectTranslator.Get(L, 2, out val);
            string property = XLua.LuaDLL.Lua.lua_tostring(L, 3);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
            TweenerCore<Color, Color, ColorOptions> o = ShortcutExtensions.DOColor(csObj, val, property, duration);
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DOColor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOFade(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        TweenerCore<Color, Color, ColorOptions> o = ShortcutExtensions.DOFade(csObj, endValue, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        int propertyID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        TweenerCore<Color, Color, ColorOptions> o = ShortcutExtensions.DOFade(csObj, endValue, propertyID, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
              goto label_11;
          }
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            string property = XLua.LuaDLL.Lua.lua_tostring(L, 3);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
            TweenerCore<Color, Color, ColorOptions> o = ShortcutExtensions.DOFade(csObj, endValue, property, duration);
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DOFade!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOFloat(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        int propertyID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        TweenerCore<float, float, FloatOptions> o = ShortcutExtensions.DOFloat(csObj, endValue, propertyID, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
              goto label_9;
          }
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            string property = XLua.LuaDLL.Lua.lua_tostring(L, 3);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
            TweenerCore<float, float, FloatOptions> o = ShortcutExtensions.DOFloat(csObj, endValue, property, duration);
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DOFloat!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOOffset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        TweenerCore<Vector2, Vector2, VectorOptions> o = ShortcutExtensions.DOOffset(csObj, val, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
              goto label_9;
          }
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            Vector2 val;
            objectTranslator.Get(L, 2, out val);
            string property = XLua.LuaDLL.Lua.lua_tostring(L, 3);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
            TweenerCore<Vector2, Vector2, VectorOptions> o = ShortcutExtensions.DOOffset(csObj, val, property, duration);
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DOOffset!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOTiling(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        TweenerCore<Vector2, Vector2, VectorOptions> o = ShortcutExtensions.DOTiling(csObj, val, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
              goto label_9;
          }
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            Vector2 val;
            objectTranslator.Get(L, 2, out val);
            string property = XLua.LuaDLL.Lua.lua_tostring(L, 3);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
            TweenerCore<Vector2, Vector2, VectorOptions> o = ShortcutExtensions.DOTiling(csObj, val, property, duration);
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DOTiling!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOVector(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector4>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector4 val;
        objectTranslator.Get(L, 2, out val);
        int propertyID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        TweenerCore<Vector4, Vector4, VectorOptions> o = ShortcutExtensions.DOVector(csObj, val, propertyID, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<Vector4>(L, 2))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
              goto label_9;
          }
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            Vector4 val;
            objectTranslator.Get(L, 2, out val);
            string property = XLua.LuaDLL.Lua.lua_tostring(L, 3);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
            TweenerCore<Vector4, Vector4, VectorOptions> o = ShortcutExtensions.DOVector(csObj, val, property, duration);
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DOVector!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOBlendableColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<Color>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Color val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Tweener o = ShortcutExtensions.DOBlendableColor(csObj, val, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Color>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Color val;
        objectTranslator.Get(L, 2, out val);
        int propertyID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Tweener o = ShortcutExtensions.DOBlendableColor(csObj, val, propertyID, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<Color>(L, 2))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
              goto label_11;
          }
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            Color val;
            objectTranslator.Get(L, 2, out val);
            string property = XLua.LuaDLL.Lua.lua_tostring(L, 3);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
            Tweener o = ShortcutExtensions.DOBlendableColor(csObj, val, property, duration);
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DOBlendableColor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOComplete(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool withCallbacks = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        int num2 = ShortcutExtensions.DOComplete(csObj, withCallbacks);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1)
      {
        int num3 = ShortcutExtensions.DOComplete(csObj);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DOComplete!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOKill(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool complete = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        int num2 = ShortcutExtensions.DOKill(csObj, complete);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1)
      {
        int num3 = ShortcutExtensions.DOKill(csObj);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DOKill!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOFlip(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOFlip((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOGoto(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float to = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        bool andPlay = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        int num2 = ShortcutExtensions.DOGoto(csObj, to, andPlay);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          float to = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
          int num3 = ShortcutExtensions.DOGoto(csObj, to);
          XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DOGoto!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPause(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOPause((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlay(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOPlay((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayBackwards(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOPlayBackwards((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayForward(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOPlayForward((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORestart(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool includeDelay = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        int num2 = ShortcutExtensions.DORestart(csObj, includeDelay);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1)
      {
        int num3 = ShortcutExtensions.DORestart(csObj);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DORestart!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORewind(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool includeDelay = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        int num2 = ShortcutExtensions.DORewind(csObj, includeDelay);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1)
      {
        int num3 = ShortcutExtensions.DORewind(csObj);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Material.DORewind!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOSmoothRewind(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOSmoothRewind((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOTogglePause(IntPtr L)
  {
    try
    {
      int num = ShortcutExtensions.DOTogglePause((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shader(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.shader);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_color(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineColor(L, csObj.color);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mainTexture(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mainTexture);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mainTextureOffset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.mainTextureOffset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mainTextureScale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.mainTextureScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderQueue(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.renderQueue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_enabledKeywords(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.enabledKeywords);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_globalIlluminationFlags(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.globalIlluminationFlags);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_doubleSidedGI(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.doubleSidedGI);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_enableInstancing(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.enableInstancing);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_passCount(IntPtr L)
  {
    try
    {
      Material csObj = (Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.passCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shaderKeywords(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.shaderKeywords);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shader(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Material) objectTranslator.FastGetCSObj(L, 1)).shader = (Shader) objectTranslator.GetObject(L, 2, typeof (Shader));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_color(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      csObj.color = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_mainTexture(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Material) objectTranslator.FastGetCSObj(L, 1)).mainTexture = (Texture) objectTranslator.GetObject(L, 2, typeof (Texture));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_mainTextureOffset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.mainTextureOffset = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_mainTextureScale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.mainTextureScale = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_renderQueue(IntPtr L)
  {
    try
    {
      ((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).renderQueue = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_enabledKeywords(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Material) objectTranslator.FastGetCSObj(L, 1)).enabledKeywords = (LocalKeyword[]) objectTranslator.GetObject(L, 2, typeof (LocalKeyword[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_globalIlluminationFlags(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Material csObj = (Material) objectTranslator.FastGetCSObj(L, 1);
      MaterialGlobalIlluminationFlags v;
      objectTranslator.Get<MaterialGlobalIlluminationFlags>(L, 2, out v);
      csObj.globalIlluminationFlags = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_doubleSidedGI(IntPtr L)
  {
    try
    {
      ((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).doubleSidedGI = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_enableInstancing(IntPtr L)
  {
    try
    {
      ((Material) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableInstancing = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shaderKeywords(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Material) objectTranslator.FastGetCSObj(L, 1)).shaderKeywords = (string[]) objectTranslator.GetObject(L, 2, typeof (string[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
