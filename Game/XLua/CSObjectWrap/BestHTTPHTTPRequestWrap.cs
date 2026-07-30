// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.BestHTTPHTTPRequestWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BestHTTP;
using BestHTTP.Authentication;
using BestHTTP.Cookies;
using BestHTTP.Forms;
using Org.BouncyCastle.Crypto.Tls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class BestHTTPHTTPRequestWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (HTTPRequest);
    Utils.BeginObjectRegister(type, L, translator, 0, 24, 41, 30);
    Utils.RegisterFunc(L, -3, "AddField", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_AddField));
    Utils.RegisterFunc(L, -3, "AddBinaryData", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_AddBinaryData));
    Utils.RegisterFunc(L, -3, "SetFields", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_SetFields));
    Utils.RegisterFunc(L, -3, "SetForm", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_SetForm));
    Utils.RegisterFunc(L, -3, "ClearForm", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_ClearForm));
    Utils.RegisterFunc(L, -3, "AddHeader", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_AddHeader));
    Utils.RegisterFunc(L, -3, "SetHeader", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_SetHeader));
    Utils.RegisterFunc(L, -3, "RemoveHeader", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_RemoveHeader));
    Utils.RegisterFunc(L, -3, "HasHeader", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_HasHeader));
    Utils.RegisterFunc(L, -3, "GetFirstHeaderValue", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_GetFirstHeaderValue));
    Utils.RegisterFunc(L, -3, "GetHeaderValues", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_GetHeaderValues));
    Utils.RegisterFunc(L, -3, "RemoveHeaders", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_RemoveHeaders));
    Utils.RegisterFunc(L, -3, "SetRangeHeader", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_SetRangeHeader));
    Utils.RegisterFunc(L, -3, "EnumerateHeaders", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_EnumerateHeaders));
    Utils.RegisterFunc(L, -3, "DumpHeaders", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_DumpHeaders));
    Utils.RegisterFunc(L, -3, "Send", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_Send));
    Utils.RegisterFunc(L, -3, "Abort", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_Abort));
    Utils.RegisterFunc(L, -3, "Clear", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_Clear));
    Utils.RegisterFunc(L, -3, "MoveNext", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_MoveNext));
    Utils.RegisterFunc(L, -3, "Reset", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_Reset));
    Utils.RegisterFunc(L, -3, "Dispose", new lua_CSFunction(BestHTTPHTTPRequestWrap._m_Dispose));
    Utils.RegisterFunc(L, -3, "CustomCertificationValidator", new lua_CSFunction(BestHTTPHTTPRequestWrap._e_CustomCertificationValidator));
    Utils.RegisterFunc(L, -3, "OnBeforeRedirection", new lua_CSFunction(BestHTTPHTTPRequestWrap._e_OnBeforeRedirection));
    Utils.RegisterFunc(L, -3, "OnBeforeHeaderSend", new lua_CSFunction(BestHTTPHTTPRequestWrap._e_OnBeforeHeaderSend));
    Utils.RegisterFunc(L, -2, "Uri", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_Uri));
    Utils.RegisterFunc(L, -2, "MethodType", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_MethodType));
    Utils.RegisterFunc(L, -2, "RawData", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_RawData));
    Utils.RegisterFunc(L, -2, "UploadStream", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_UploadStream));
    Utils.RegisterFunc(L, -2, "DisposeUploadStream", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_DisposeUploadStream));
    Utils.RegisterFunc(L, -2, "UseUploadStreamLength", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_UseUploadStreamLength));
    Utils.RegisterFunc(L, -2, "IsKeepAlive", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_IsKeepAlive));
    Utils.RegisterFunc(L, -2, "DisableCache", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_DisableCache));
    Utils.RegisterFunc(L, -2, "UseStreaming", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_UseStreaming));
    Utils.RegisterFunc(L, -2, "StreamFragmentSize", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_StreamFragmentSize));
    Utils.RegisterFunc(L, -2, "Callback", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_Callback));
    Utils.RegisterFunc(L, -2, "DisableRetry", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_DisableRetry));
    Utils.RegisterFunc(L, -2, "IsRedirected", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_IsRedirected));
    Utils.RegisterFunc(L, -2, "RedirectUri", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_RedirectUri));
    Utils.RegisterFunc(L, -2, "CurrentUri", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_CurrentUri));
    Utils.RegisterFunc(L, -2, "Response", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_Response));
    Utils.RegisterFunc(L, -2, "ProxyResponse", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_ProxyResponse));
    Utils.RegisterFunc(L, -2, "Exception", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_Exception));
    Utils.RegisterFunc(L, -2, "Tag", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_Tag));
    Utils.RegisterFunc(L, -2, "Credentials", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_Credentials));
    Utils.RegisterFunc(L, -2, "HasProxy", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_HasProxy));
    Utils.RegisterFunc(L, -2, "Proxy", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_Proxy));
    Utils.RegisterFunc(L, -2, "MaxRedirects", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_MaxRedirects));
    Utils.RegisterFunc(L, -2, "UseAlternateSSL", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_UseAlternateSSL));
    Utils.RegisterFunc(L, -2, "IsCookiesEnabled", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_IsCookiesEnabled));
    Utils.RegisterFunc(L, -2, "Cookies", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_Cookies));
    Utils.RegisterFunc(L, -2, "FormUsage", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_FormUsage));
    Utils.RegisterFunc(L, -2, "State", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_State));
    Utils.RegisterFunc(L, -2, "RedirectCount", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_RedirectCount));
    Utils.RegisterFunc(L, -2, "ConnectTimeout", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_ConnectTimeout));
    Utils.RegisterFunc(L, -2, "Timeout", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_Timeout));
    Utils.RegisterFunc(L, -2, "EnableTimoutForStreaming", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_EnableTimoutForStreaming));
    Utils.RegisterFunc(L, -2, "EnableSafeReadOnUnknownContentLength", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_EnableSafeReadOnUnknownContentLength));
    Utils.RegisterFunc(L, -2, "Priority", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_Priority));
    Utils.RegisterFunc(L, -2, "CustomCertificateVerifyer", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_CustomCertificateVerifyer));
    Utils.RegisterFunc(L, -2, "CustomClientCredentialsProvider", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_CustomClientCredentialsProvider));
    Utils.RegisterFunc(L, -2, "ProtocolHandler", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_ProtocolHandler));
    Utils.RegisterFunc(L, -2, "Current", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_Current));
    Utils.RegisterFunc(L, -2, "OnUploadProgress", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_OnUploadProgress));
    Utils.RegisterFunc(L, -2, "OnProgress", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_OnProgress));
    Utils.RegisterFunc(L, -2, "OnUpgraded", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_OnUpgraded));
    Utils.RegisterFunc(L, -1, "MethodType", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_MethodType));
    Utils.RegisterFunc(L, -1, "RawData", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_RawData));
    Utils.RegisterFunc(L, -1, "UploadStream", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_UploadStream));
    Utils.RegisterFunc(L, -1, "DisposeUploadStream", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_DisposeUploadStream));
    Utils.RegisterFunc(L, -1, "UseUploadStreamLength", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_UseUploadStreamLength));
    Utils.RegisterFunc(L, -1, "IsKeepAlive", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_IsKeepAlive));
    Utils.RegisterFunc(L, -1, "DisableCache", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_DisableCache));
    Utils.RegisterFunc(L, -1, "UseStreaming", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_UseStreaming));
    Utils.RegisterFunc(L, -1, "StreamFragmentSize", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_StreamFragmentSize));
    Utils.RegisterFunc(L, -1, "Callback", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_Callback));
    Utils.RegisterFunc(L, -1, "DisableRetry", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_DisableRetry));
    Utils.RegisterFunc(L, -1, "Tag", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_Tag));
    Utils.RegisterFunc(L, -1, "Credentials", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_Credentials));
    Utils.RegisterFunc(L, -1, "Proxy", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_Proxy));
    Utils.RegisterFunc(L, -1, "MaxRedirects", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_MaxRedirects));
    Utils.RegisterFunc(L, -1, "UseAlternateSSL", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_UseAlternateSSL));
    Utils.RegisterFunc(L, -1, "IsCookiesEnabled", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_IsCookiesEnabled));
    Utils.RegisterFunc(L, -1, "Cookies", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_Cookies));
    Utils.RegisterFunc(L, -1, "FormUsage", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_FormUsage));
    Utils.RegisterFunc(L, -1, "ConnectTimeout", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_ConnectTimeout));
    Utils.RegisterFunc(L, -1, "Timeout", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_Timeout));
    Utils.RegisterFunc(L, -1, "EnableTimoutForStreaming", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_EnableTimoutForStreaming));
    Utils.RegisterFunc(L, -1, "EnableSafeReadOnUnknownContentLength", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_EnableSafeReadOnUnknownContentLength));
    Utils.RegisterFunc(L, -1, "Priority", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_Priority));
    Utils.RegisterFunc(L, -1, "CustomCertificateVerifyer", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_CustomCertificateVerifyer));
    Utils.RegisterFunc(L, -1, "CustomClientCredentialsProvider", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_CustomClientCredentialsProvider));
    Utils.RegisterFunc(L, -1, "ProtocolHandler", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_ProtocolHandler));
    Utils.RegisterFunc(L, -1, "OnUploadProgress", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_OnUploadProgress));
    Utils.RegisterFunc(L, -1, "OnProgress", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_OnProgress));
    Utils.RegisterFunc(L, -1, "OnUpgraded", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_OnUpgraded));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(BestHTTPHTTPRequestWrap.__CreateInstance), 3, 1, 1);
    Utils.RegisterObject(L, translator, -4, "EOL", (object) HTTPRequest.EOL);
    Utils.RegisterObject(L, translator, -4, "MethodNames", (object) HTTPRequest.MethodNames);
    Utils.RegisterFunc(L, -2, "UploadChunkSize", new lua_CSFunction(BestHTTPHTTPRequestWrap._g_get_UploadChunkSize));
    Utils.RegisterFunc(L, -1, "UploadChunkSize", new lua_CSFunction(BestHTTPHTTPRequestWrap._s_set_UploadChunkSize));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && objectTranslator.Assignable<Uri>(L, 2))
      {
        HTTPRequest o = new HTTPRequest((Uri) objectTranslator.GetObject(L, 2, typeof (Uri)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && objectTranslator.Assignable<Uri>(L, 2) && objectTranslator.Assignable<OnRequestFinishedDelegate>(L, 3))
      {
        HTTPRequest o = new HTTPRequest((Uri) objectTranslator.GetObject(L, 2, typeof (Uri)), objectTranslator.GetDelegate<OnRequestFinishedDelegate>(L, 3));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 4 && objectTranslator.Assignable<Uri>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<OnRequestFinishedDelegate>(L, 4))
      {
        Uri uri = (Uri) objectTranslator.GetObject(L, 2, typeof (Uri));
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        OnRequestFinishedDelegate finishedDelegate = objectTranslator.GetDelegate<OnRequestFinishedDelegate>(L, 4);
        int num = flag ? 1 : 0;
        OnRequestFinishedDelegate callback = finishedDelegate;
        HTTPRequest o = new HTTPRequest(uri, num != 0, callback);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 5 && objectTranslator.Assignable<Uri>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<OnRequestFinishedDelegate>(L, 5))
      {
        Uri uri = (Uri) objectTranslator.GetObject(L, 2, typeof (Uri));
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        OnRequestFinishedDelegate finishedDelegate = objectTranslator.GetDelegate<OnRequestFinishedDelegate>(L, 5);
        int num1 = flag1 ? 1 : 0;
        int num2 = flag2 ? 1 : 0;
        OnRequestFinishedDelegate callback = finishedDelegate;
        HTTPRequest o = new HTTPRequest(uri, num1 != 0, num2 != 0, callback);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && objectTranslator.Assignable<Uri>(L, 2) && objectTranslator.Assignable<HTTPMethods>(L, 3))
      {
        Uri uri = (Uri) objectTranslator.GetObject(L, 2, typeof (Uri));
        HTTPMethods val;
        objectTranslator.Get(L, 3, out val);
        int methodType = (int) val;
        HTTPRequest o = new HTTPRequest(uri, (HTTPMethods) methodType);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 4 && objectTranslator.Assignable<Uri>(L, 2) && objectTranslator.Assignable<HTTPMethods>(L, 3) && objectTranslator.Assignable<OnRequestFinishedDelegate>(L, 4))
      {
        Uri uri = (Uri) objectTranslator.GetObject(L, 2, typeof (Uri));
        HTTPMethods val;
        objectTranslator.Get(L, 3, out val);
        OnRequestFinishedDelegate finishedDelegate = objectTranslator.GetDelegate<OnRequestFinishedDelegate>(L, 4);
        int methodType = (int) val;
        OnRequestFinishedDelegate callback = finishedDelegate;
        HTTPRequest o = new HTTPRequest(uri, (HTTPMethods) methodType, callback);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 5 && objectTranslator.Assignable<Uri>(L, 2) && objectTranslator.Assignable<HTTPMethods>(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<OnRequestFinishedDelegate>(L, 5))
      {
        Uri uri = (Uri) objectTranslator.GetObject(L, 2, typeof (Uri));
        HTTPMethods val;
        objectTranslator.Get(L, 3, out val);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        OnRequestFinishedDelegate finishedDelegate = objectTranslator.GetDelegate<OnRequestFinishedDelegate>(L, 5);
        int methodType = (int) val;
        int num = flag ? 1 : 0;
        OnRequestFinishedDelegate callback = finishedDelegate;
        HTTPRequest o = new HTTPRequest(uri, (HTTPMethods) methodType, num != 0, callback);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 6)
      {
        if (objectTranslator.Assignable<Uri>(L, 2))
        {
          if (objectTranslator.Assignable<HTTPMethods>(L, 3))
          {
            if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                if (objectTranslator.Assignable<OnRequestFinishedDelegate>(L, 6))
                {
                  Uri uri = (Uri) objectTranslator.GetObject(L, 2, typeof (Uri));
                  HTTPMethods val;
                  objectTranslator.Get(L, 3, out val);
                  bool flag3 = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
                  bool flag4 = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
                  OnRequestFinishedDelegate finishedDelegate = objectTranslator.GetDelegate<OnRequestFinishedDelegate>(L, 6);
                  int methodType = (int) val;
                  int num3 = flag3 ? 1 : 0;
                  int num4 = flag4 ? 1 : 0;
                  OnRequestFinishedDelegate callback = finishedDelegate;
                  HTTPRequest o = new HTTPRequest(uri, (HTTPMethods) methodType, num3 != 0, num4 != 0, callback);
                  objectTranslator.Push(L, (object) o);
                  return 1;
                }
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BestHTTP.HTTPRequest constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddField(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        string fieldName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        csObj.AddField(fieldName, str);
        return 0;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_10;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
            goto label_10;
        }
        if (objectTranslator.Assignable<Encoding>(L, 4))
        {
          string fieldName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
          string str = XLua.LuaDLL.Lua.lua_tostring(L, 3);
          Encoding e = (Encoding) objectTranslator.GetObject(L, 4, typeof (Encoding));
          csObj.AddField(fieldName, str, e);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BestHTTP.HTTPRequest.AddField!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddBinaryData(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        string fieldName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        byte[] content = XLua.LuaDLL.Lua.lua_tobytes(L, 3);
        csObj.AddBinaryData(fieldName, content);
        return 0;
      }
      if (num == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 4) || XLua.LuaDLL.Lua.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
      {
        string fieldName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        byte[] content = XLua.LuaDLL.Lua.lua_tobytes(L, 3);
        string fileName = XLua.LuaDLL.Lua.lua_tostring(L, 4);
        csObj.AddBinaryData(fieldName, content, fileName);
        return 0;
      }
      if (num == 5)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_15;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
            goto label_15;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 4))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 4) != LuaTypes.LUA_TSTRING)
            goto label_15;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 5))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 5) != LuaTypes.LUA_TSTRING)
            goto label_15;
        }
        string fieldName = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        byte[] content = XLua.LuaDLL.Lua.lua_tobytes(L, 3);
        string fileName = XLua.LuaDLL.Lua.lua_tostring(L, 4);
        string mimeType = XLua.LuaDLL.Lua.lua_tostring(L, 5);
        csObj.AddBinaryData(fieldName, content, fileName, mimeType);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_15:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BestHTTP.HTTPRequest.AddBinaryData!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFields(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).SetFields((WWWForm) objectTranslator.GetObject(L, 2, typeof (WWWForm)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetForm(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).SetForm((HTTPFormBase) objectTranslator.GetObject(L, 2, typeof (HTTPFormBase)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearForm(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearForm();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddHeader(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
      string name = str1;
      string str3 = str2;
      csObj.AddHeader(name, str3);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetHeader(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
      string name = str1;
      string str3 = str2;
      csObj.SetHeader(name, str3);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveHeader(IntPtr L)
  {
    try
    {
      bool stackPos = ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveHeader(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasHeader(IntPtr L)
  {
    try
    {
      bool stackPos = ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasHeader(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFirstHeaderValue(IntPtr L)
  {
    try
    {
      string firstHeaderValue = ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetFirstHeaderValue(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, firstHeaderValue);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHeaderValues(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<string> headerValues = ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).GetHeaderValues(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) headerValues);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveHeaders(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveHeaders();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRangeHeader(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int firstBytePos = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.SetRangeHeader(firstBytePos);
        return 0;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            int firstBytePos = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            int lastBytePos = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            csObj.SetRangeHeader(firstBytePos, lastBytePos);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BestHTTP.HTTPRequest.SetRangeHeader!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnumerateHeaders(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<OnHeaderEnumerationDelegate>(L, 2))
      {
        OnHeaderEnumerationDelegate callback = objectTranslator.GetDelegate<OnHeaderEnumerationDelegate>(L, 2);
        csObj.EnumerateHeaders(callback);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<OnHeaderEnumerationDelegate>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            OnHeaderEnumerationDelegate callback = objectTranslator.GetDelegate<OnHeaderEnumerationDelegate>(L, 2);
            bool callBeforeSendCallback = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            csObj.EnumerateHeaders(callback, callBeforeSendCallback);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BestHTTP.HTTPRequest.EnumerateHeaders!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DumpHeaders(IntPtr L)
  {
    try
    {
      string str = ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DumpHeaders();
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Send(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest o = ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).Send();
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Abort(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Abort();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clear(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MoveNext(IntPtr L)
  {
    try
    {
      bool stackPos = ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MoveNext();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Reset(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Dispose(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Uri(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Uri);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MethodType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushBestHTTPHTTPMethods(L, csObj.MethodType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RawData(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.RawData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UploadStream(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.UploadStream);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DisposeUploadStream(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.DisposeUploadStream);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UseUploadStreamLength(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.UseUploadStreamLength);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsKeepAlive(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsKeepAlive);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DisableCache(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.DisableCache);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UseStreaming(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.UseStreaming);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StreamFragmentSize(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.StreamFragmentSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Callback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Callback);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DisableRetry(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.DisableRetry);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsRedirected(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsRedirected);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RedirectUri(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RedirectUri);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CurrentUri(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CurrentUri);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Response(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Response);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ProxyResponse(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ProxyResponse);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Exception(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Exception);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Tag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, csObj.Tag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Credentials(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Credentials);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HasProxy(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.HasProxy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Proxy(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Proxy);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxRedirects(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxRedirects);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UseAlternateSSL(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.UseAlternateSSL);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsCookiesEnabled(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsCookiesEnabled);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Cookies(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Cookies);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FormUsage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FormUsage);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_State(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushBestHTTPHTTPRequestStates(L, csObj.State);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RedirectCount(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RedirectCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ConnectTimeout(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ConnectTimeout);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Timeout(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Timeout);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnableTimoutForStreaming(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.EnableTimoutForStreaming);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnableSafeReadOnUnknownContentLength(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.EnableSafeReadOnUnknownContentLength);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Priority(IntPtr L)
  {
    try
    {
      HTTPRequest csObj = (HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Priority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CustomCertificateVerifyer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, (object) csObj.CustomCertificateVerifyer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CustomClientCredentialsProvider(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, (object) csObj.CustomClientCredentialsProvider);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ProtocolHandler(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ProtocolHandler);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Current(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, csObj.Current);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UploadChunkSize(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, HTTPRequest.UploadChunkSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OnUploadProgress(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OnUploadProgress);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OnProgress(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OnProgress);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OnUpgraded(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OnUpgraded);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MethodType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      HTTPMethods val;
      objectTranslator.Get(L, 2, out val);
      csObj.MethodType = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_RawData(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RawData = XLua.LuaDLL.Lua.lua_tobytes(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UploadStream(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).UploadStream = (Stream) objectTranslator.GetObject(L, 2, typeof (Stream));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DisposeUploadStream(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisposeUploadStream = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UseUploadStreamLength(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UseUploadStreamLength = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsKeepAlive(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsKeepAlive = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DisableCache(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisableCache = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UseStreaming(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UseStreaming = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_StreamFragmentSize(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StreamFragmentSize = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Callback(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).Callback = objectTranslator.GetDelegate<OnRequestFinishedDelegate>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_DisableRetry(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DisableRetry = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Tag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).Tag = objectTranslator.GetObject(L, 2, typeof (object));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Credentials(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).Credentials = (Credentials) objectTranslator.GetObject(L, 2, typeof (Credentials));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Proxy(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).Proxy = (HTTPProxy) objectTranslator.GetObject(L, 2, typeof (HTTPProxy));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MaxRedirects(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MaxRedirects = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UseAlternateSSL(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UseAlternateSSL = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IsCookiesEnabled(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsCookiesEnabled = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Cookies(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).Cookies = (List<Cookie>) objectTranslator.GetObject(L, 2, typeof (List<Cookie>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_FormUsage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      HTTPFormUsage v;
      objectTranslator.Get<HTTPFormUsage>(L, 2, out v);
      csObj.FormUsage = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ConnectTimeout(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      TimeSpan v;
      objectTranslator.Get<TimeSpan>(L, 2, out v);
      csObj.ConnectTimeout = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Timeout(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      TimeSpan v;
      objectTranslator.Get<TimeSpan>(L, 2, out v);
      csObj.Timeout = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EnableTimoutForStreaming(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnableTimoutForStreaming = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EnableSafeReadOnUnknownContentLength(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnableSafeReadOnUnknownContentLength = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Priority(IntPtr L)
  {
    try
    {
      ((HTTPRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Priority = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CustomCertificateVerifyer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).CustomCertificateVerifyer = (ICertificateVerifyer) objectTranslator.GetObject(L, 2, typeof (ICertificateVerifyer));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CustomClientCredentialsProvider(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).CustomClientCredentialsProvider = (IClientCredentialsProvider) objectTranslator.GetObject(L, 2, typeof (IClientCredentialsProvider));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ProtocolHandler(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      SupportedProtocols v;
      objectTranslator.Get<SupportedProtocols>(L, 2, out v);
      csObj.ProtocolHandler = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UploadChunkSize(IntPtr L)
  {
    try
    {
      HTTPRequest.UploadChunkSize = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_OnUploadProgress(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).OnUploadProgress = objectTranslator.GetDelegate<OnUploadProgressDelegate>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_OnProgress(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).OnProgress = objectTranslator.GetDelegate<OnDownloadProgressDelegate>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_OnUpgraded(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((HTTPRequest) objectTranslator.FastGetCSObj(L, 1)).OnUpgraded = objectTranslator.GetDelegate<OnRequestFinishedDelegate>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_CustomCertificationValidator(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      Func<HTTPRequest, X509Certificate, X509Chain, bool> func = objectTranslator.GetDelegate<Func<HTTPRequest, X509Certificate, X509Chain, bool>>(L, 3);
      if (func == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#3 need System.Func<BestHTTP.HTTPRequest, System.Security.Cryptography.X509Certificates.X509Certificate, System.Security.Cryptography.X509Certificates.X509Chain, bool>!");
      if (num == 3)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "+"))
        {
          csObj.CustomCertificationValidator += func;
          return 0;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "-"))
        {
          csObj.CustomCertificationValidator -= func;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BestHTTP.HTTPRequest.CustomCertificationValidator!");
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OnBeforeRedirection(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      OnBeforeRedirectionDelegate redirectionDelegate = objectTranslator.GetDelegate<OnBeforeRedirectionDelegate>(L, 3);
      if (redirectionDelegate == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#3 need BestHTTP.OnBeforeRedirectionDelegate!");
      if (num == 3)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "+"))
        {
          csObj.OnBeforeRedirection += redirectionDelegate;
          return 0;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "-"))
        {
          csObj.OnBeforeRedirection -= redirectionDelegate;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BestHTTP.HTTPRequest.OnBeforeRedirection!");
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OnBeforeHeaderSend(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      HTTPRequest csObj = (HTTPRequest) objectTranslator.FastGetCSObj(L, 1);
      OnBeforeHeaderSendDelegate headerSendDelegate = objectTranslator.GetDelegate<OnBeforeHeaderSendDelegate>(L, 3);
      if (headerSendDelegate == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#3 need BestHTTP.OnBeforeHeaderSendDelegate!");
      if (num == 3)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "+"))
        {
          csObj.OnBeforeHeaderSend += headerSendDelegate;
          return 0;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "-"))
        {
          csObj.OnBeforeHeaderSend -= headerSendDelegate;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BestHTTP.HTTPRequest.OnBeforeHeaderSend!");
    return 0;
  }
}
