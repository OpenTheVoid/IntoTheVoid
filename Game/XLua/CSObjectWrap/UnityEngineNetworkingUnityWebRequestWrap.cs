// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineNetworkingUnityWebRequestWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineNetworkingUnityWebRequestWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (UnityWebRequest);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 21, 12);
    Utils.RegisterFunc(L, -3, "Dispose", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_Dispose));
    Utils.RegisterFunc(L, -3, "SendWebRequest", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_SendWebRequest));
    Utils.RegisterFunc(L, -3, "Abort", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_Abort));
    Utils.RegisterFunc(L, -3, "GetRequestHeader", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_GetRequestHeader));
    Utils.RegisterFunc(L, -3, "SetRequestHeader", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_SetRequestHeader));
    Utils.RegisterFunc(L, -3, "GetResponseHeader", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_GetResponseHeader));
    Utils.RegisterFunc(L, -3, "GetResponseHeaders", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_GetResponseHeaders));
    Utils.RegisterFunc(L, -2, "disposeCertificateHandlerOnDispose", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_disposeCertificateHandlerOnDispose));
    Utils.RegisterFunc(L, -2, "disposeDownloadHandlerOnDispose", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_disposeDownloadHandlerOnDispose));
    Utils.RegisterFunc(L, -2, "disposeUploadHandlerOnDispose", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_disposeUploadHandlerOnDispose));
    Utils.RegisterFunc(L, -2, "method", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_method));
    Utils.RegisterFunc(L, -2, "error", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_error));
    Utils.RegisterFunc(L, -2, "useHttpContinue", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_useHttpContinue));
    Utils.RegisterFunc(L, -2, "url", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_url));
    Utils.RegisterFunc(L, -2, "uri", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_uri));
    Utils.RegisterFunc(L, -2, "responseCode", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_responseCode));
    Utils.RegisterFunc(L, -2, "uploadProgress", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_uploadProgress));
    Utils.RegisterFunc(L, -2, "isModifiable", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_isModifiable));
    Utils.RegisterFunc(L, -2, "isDone", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_isDone));
    Utils.RegisterFunc(L, -2, "result", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_result));
    Utils.RegisterFunc(L, -2, "downloadProgress", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_downloadProgress));
    Utils.RegisterFunc(L, -2, "uploadedBytes", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_uploadedBytes));
    Utils.RegisterFunc(L, -2, "downloadedBytes", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_downloadedBytes));
    Utils.RegisterFunc(L, -2, "redirectLimit", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_redirectLimit));
    Utils.RegisterFunc(L, -2, "uploadHandler", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_uploadHandler));
    Utils.RegisterFunc(L, -2, "downloadHandler", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_downloadHandler));
    Utils.RegisterFunc(L, -2, "certificateHandler", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_certificateHandler));
    Utils.RegisterFunc(L, -2, "timeout", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._g_get_timeout));
    Utils.RegisterFunc(L, -1, "disposeCertificateHandlerOnDispose", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._s_set_disposeCertificateHandlerOnDispose));
    Utils.RegisterFunc(L, -1, "disposeDownloadHandlerOnDispose", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._s_set_disposeDownloadHandlerOnDispose));
    Utils.RegisterFunc(L, -1, "disposeUploadHandlerOnDispose", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._s_set_disposeUploadHandlerOnDispose));
    Utils.RegisterFunc(L, -1, "method", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._s_set_method));
    Utils.RegisterFunc(L, -1, "useHttpContinue", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._s_set_useHttpContinue));
    Utils.RegisterFunc(L, -1, "url", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._s_set_url));
    Utils.RegisterFunc(L, -1, "uri", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._s_set_uri));
    Utils.RegisterFunc(L, -1, "redirectLimit", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._s_set_redirectLimit));
    Utils.RegisterFunc(L, -1, "uploadHandler", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._s_set_uploadHandler));
    Utils.RegisterFunc(L, -1, "downloadHandler", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._s_set_downloadHandler));
    Utils.RegisterFunc(L, -1, "certificateHandler", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._s_set_certificateHandler));
    Utils.RegisterFunc(L, -1, "timeout", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._s_set_timeout));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap.__CreateInstance), 18, 0, 0);
    Utils.RegisterFunc(L, -4, "ClearCookieCache", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_ClearCookieCache_xlua_st_));
    Utils.RegisterFunc(L, -4, "Get", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_Get_xlua_st_));
    Utils.RegisterFunc(L, -4, "Delete", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_Delete_xlua_st_));
    Utils.RegisterFunc(L, -4, "Head", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_Head_xlua_st_));
    Utils.RegisterFunc(L, -4, "Put", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_Put_xlua_st_));
    Utils.RegisterFunc(L, -4, "Post", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_Post_xlua_st_));
    Utils.RegisterFunc(L, -4, "EscapeURL", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_EscapeURL_xlua_st_));
    Utils.RegisterFunc(L, -4, "UnEscapeURL", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_UnEscapeURL_xlua_st_));
    Utils.RegisterFunc(L, -4, "SerializeFormSections", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_SerializeFormSections_xlua_st_));
    Utils.RegisterFunc(L, -4, "GenerateBoundary", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_GenerateBoundary_xlua_st_));
    Utils.RegisterFunc(L, -4, "SerializeSimpleForm", new lua_CSFunction(UnityEngineNetworkingUnityWebRequestWrap._m_SerializeSimpleForm_xlua_st_));
    Utils.RegisterObject(L, translator, -4, "kHttpVerbGET", (object) "GET");
    Utils.RegisterObject(L, translator, -4, "kHttpVerbHEAD", (object) "HEAD");
    Utils.RegisterObject(L, translator, -4, "kHttpVerbPOST", (object) "POST");
    Utils.RegisterObject(L, translator, -4, "kHttpVerbPUT", (object) "PUT");
    Utils.RegisterObject(L, translator, -4, "kHttpVerbCREATE", (object) "CREATE");
    Utils.RegisterObject(L, translator, -4, "kHttpVerbDELETE", (object) "DELETE");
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
        UnityWebRequest o = new UnityWebRequest();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        UnityWebRequest o = new UnityWebRequest(XLua.LuaDLL.Lua.lua_tostring(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && objectTranslator.Assignable<Uri>(L, 2))
      {
        UnityWebRequest o = new UnityWebRequest((Uri) objectTranslator.GetObject(L, 2, typeof (Uri)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        UnityWebRequest o = new UnityWebRequest(XLua.LuaDLL.Lua.lua_tostring(L, 2), XLua.LuaDLL.Lua.lua_tostring(L, 3));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 3 && objectTranslator.Assignable<Uri>(L, 2) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        UnityWebRequest o = new UnityWebRequest((Uri) objectTranslator.GetObject(L, 2, typeof (Uri)), XLua.LuaDLL.Lua.lua_tostring(L, 3));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 5 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<DownloadHandler>(L, 4) && objectTranslator.Assignable<UploadHandler>(L, 5))
      {
        string url = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        DownloadHandler downloadHandler1 = (DownloadHandler) objectTranslator.GetObject(L, 4, typeof (DownloadHandler));
        UploadHandler uploadHandler1 = (UploadHandler) objectTranslator.GetObject(L, 5, typeof (UploadHandler));
        string method = str;
        DownloadHandler downloadHandler2 = downloadHandler1;
        UploadHandler uploadHandler2 = uploadHandler1;
        UnityWebRequest o = new UnityWebRequest(url, method, downloadHandler2, uploadHandler2);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 5)
      {
        if (objectTranslator.Assignable<Uri>(L, 2))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
              goto label_20;
          }
          if (objectTranslator.Assignable<DownloadHandler>(L, 4))
          {
            if (objectTranslator.Assignable<UploadHandler>(L, 5))
            {
              Uri uri = (Uri) objectTranslator.GetObject(L, 2, typeof (Uri));
              string str = XLua.LuaDLL.Lua.lua_tostring(L, 3);
              DownloadHandler downloadHandler3 = (DownloadHandler) objectTranslator.GetObject(L, 4, typeof (DownloadHandler));
              UploadHandler uploadHandler3 = (UploadHandler) objectTranslator.GetObject(L, 5, typeof (UploadHandler));
              string method = str;
              DownloadHandler downloadHandler4 = downloadHandler3;
              UploadHandler uploadHandler4 = uploadHandler3;
              UnityWebRequest o = new UnityWebRequest(uri, method, downloadHandler4, uploadHandler4);
              objectTranslator.Push(L, (object) o);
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
label_20:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Networking.UnityWebRequest constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearCookieCache_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 0:
          UnityWebRequest.ClearCookieCache();
          return 0;
        case 1:
          if (objectTranslator.Assignable<Uri>(L, 1))
          {
            UnityWebRequest.ClearCookieCache((Uri) objectTranslator.GetObject(L, 1, typeof (Uri)));
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Networking.UnityWebRequest.ClearCookieCache!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Dispose(IntPtr L)
  {
    try
    {
      ((UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SendWebRequest(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnityWebRequestAsyncOperation o = ((UnityWebRequest) objectTranslator.FastGetCSObj(L, 1)).SendWebRequest();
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
      ((UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Abort();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRequestHeader(IntPtr L)
  {
    try
    {
      string requestHeader = ((UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRequestHeader(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, requestHeader);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRequestHeader(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
      string name = str1;
      string str3 = str2;
      csObj.SetRequestHeader(name, str3);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetResponseHeader(IntPtr L)
  {
    try
    {
      string responseHeader = ((UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetResponseHeader(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, responseHeader);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetResponseHeaders(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<string, string> responseHeaders = ((UnityWebRequest) objectTranslator.FastGetCSObj(L, 1)).GetResponseHeaders();
      objectTranslator.Push(L, (object) responseHeaders);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Get_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        UnityWebRequest o = UnityWebRequest.Get(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<Uri>(L, 1))
        {
          UnityWebRequest o = UnityWebRequest.Get((Uri) objectTranslator.GetObject(L, 1, typeof (Uri)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Networking.UnityWebRequest.Get!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Delete_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        UnityWebRequest o = UnityWebRequest.Delete(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<Uri>(L, 1))
        {
          UnityWebRequest o = UnityWebRequest.Delete((Uri) objectTranslator.GetObject(L, 1, typeof (Uri)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Networking.UnityWebRequest.Delete!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Head_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        UnityWebRequest o = UnityWebRequest.Head(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<Uri>(L, 1))
        {
          UnityWebRequest o = UnityWebRequest.Head((Uri) objectTranslator.GetObject(L, 1, typeof (Uri)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Networking.UnityWebRequest.Head!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Put_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        UnityWebRequest o = UnityWebRequest.Put(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.lua_tobytes(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<Uri>(L, 1) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        UnityWebRequest o = UnityWebRequest.Put((Uri) objectTranslator.GetObject(L, 1, typeof (Uri)), XLua.LuaDLL.Lua.lua_tobytes(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        UnityWebRequest o = UnityWebRequest.Put(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.lua_tostring(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Uri>(L, 1))
        {
          if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
          {
            if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
              goto label_12;
          }
          UnityWebRequest o = UnityWebRequest.Put((Uri) objectTranslator.GetObject(L, 1, typeof (Uri)), XLua.LuaDLL.Lua.lua_tostring(L, 2));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_12:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Networking.UnityWebRequest.Put!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Post_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        UnityWebRequest o = UnityWebRequest.Post(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.lua_tostring(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<Uri>(L, 1) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        UnityWebRequest o = UnityWebRequest.Post((Uri) objectTranslator.GetObject(L, 1, typeof (Uri)), XLua.LuaDLL.Lua.lua_tostring(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<WWWForm>(L, 2))
      {
        UnityWebRequest o = UnityWebRequest.Post(XLua.LuaDLL.Lua.lua_tostring(L, 1), (WWWForm) objectTranslator.GetObject(L, 2, typeof (WWWForm)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<Uri>(L, 1) && objectTranslator.Assignable<WWWForm>(L, 2))
      {
        UnityWebRequest o = UnityWebRequest.Post((Uri) objectTranslator.GetObject(L, 1, typeof (Uri)), (WWWForm) objectTranslator.GetObject(L, 2, typeof (WWWForm)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<List<IMultipartFormSection>>(L, 2))
      {
        UnityWebRequest o = UnityWebRequest.Post(XLua.LuaDLL.Lua.lua_tostring(L, 1), (List<IMultipartFormSection>) objectTranslator.GetObject(L, 2, typeof (List<IMultipartFormSection>)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<Uri>(L, 1) && objectTranslator.Assignable<List<IMultipartFormSection>>(L, 2))
      {
        UnityWebRequest o = UnityWebRequest.Post((Uri) objectTranslator.GetObject(L, 1, typeof (Uri)), (List<IMultipartFormSection>) objectTranslator.GetObject(L, 2, typeof (List<IMultipartFormSection>)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Dictionary<string, string>>(L, 2))
      {
        UnityWebRequest o = UnityWebRequest.Post(XLua.LuaDLL.Lua.lua_tostring(L, 1), (Dictionary<string, string>) objectTranslator.GetObject(L, 2, typeof (Dictionary<string, string>)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<Uri>(L, 1) && objectTranslator.Assignable<Dictionary<string, string>>(L, 2))
      {
        UnityWebRequest o = UnityWebRequest.Post((Uri) objectTranslator.GetObject(L, 1, typeof (Uri)), (Dictionary<string, string>) objectTranslator.GetObject(L, 2, typeof (Dictionary<string, string>)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<List<IMultipartFormSection>>(L, 2) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
      {
        string uri = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        List<IMultipartFormSection> multipartFormSectionList = (List<IMultipartFormSection>) objectTranslator.GetObject(L, 2, typeof (List<IMultipartFormSection>));
        byte[] numArray = XLua.LuaDLL.Lua.lua_tobytes(L, 3);
        List<IMultipartFormSection> multipartFormSections = multipartFormSectionList;
        byte[] boundary = numArray;
        UnityWebRequest o = UnityWebRequest.Post(uri, multipartFormSections, boundary);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Uri>(L, 1))
        {
          if (objectTranslator.Assignable<List<IMultipartFormSection>>(L, 2))
          {
            if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
            {
              if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
                goto label_25;
            }
            Uri uri = (Uri) objectTranslator.GetObject(L, 1, typeof (Uri));
            List<IMultipartFormSection> multipartFormSectionList = (List<IMultipartFormSection>) objectTranslator.GetObject(L, 2, typeof (List<IMultipartFormSection>));
            byte[] numArray = XLua.LuaDLL.Lua.lua_tobytes(L, 3);
            List<IMultipartFormSection> multipartFormSections = multipartFormSectionList;
            byte[] boundary = numArray;
            UnityWebRequest o = UnityWebRequest.Post(uri, multipartFormSections, boundary);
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
label_25:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Networking.UnityWebRequest.Post!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EscapeURL_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        string str = UnityWebRequest.EscapeURL(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<Encoding>(L, 2))
        {
          string str = UnityWebRequest.EscapeURL(XLua.LuaDLL.Lua.lua_tostring(L, 1), (Encoding) objectTranslator.GetObject(L, 2, typeof (Encoding)));
          XLua.LuaDLL.Lua.lua_pushstring(L, str);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Networking.UnityWebRequest.EscapeURL!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnEscapeURL_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        string str = UnityWebRequest.UnEscapeURL(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        XLua.LuaDLL.Lua.lua_pushstring(L, str);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_8;
        }
        if (objectTranslator.Assignable<Encoding>(L, 2))
        {
          string str = UnityWebRequest.UnEscapeURL(XLua.LuaDLL.Lua.lua_tostring(L, 1), (Encoding) objectTranslator.GetObject(L, 2, typeof (Encoding)));
          XLua.LuaDLL.Lua.lua_pushstring(L, str);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_8:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Networking.UnityWebRequest.UnEscapeURL!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SerializeFormSections_xlua_st_(IntPtr L)
  {
    try
    {
      byte[] str = UnityWebRequest.SerializeFormSections((List<IMultipartFormSection>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (List<IMultipartFormSection>)), XLua.LuaDLL.Lua.lua_tobytes(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GenerateBoundary_xlua_st_(IntPtr L)
  {
    try
    {
      byte[] boundary = UnityWebRequest.GenerateBoundary();
      XLua.LuaDLL.Lua.lua_pushstring(L, boundary);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SerializeSimpleForm_xlua_st_(IntPtr L)
  {
    try
    {
      byte[] str = UnityWebRequest.SerializeSimpleForm((Dictionary<string, string>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (Dictionary<string, string>)));
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_disposeCertificateHandlerOnDispose(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.disposeCertificateHandlerOnDispose);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_disposeDownloadHandlerOnDispose(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.disposeDownloadHandlerOnDispose);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_disposeUploadHandlerOnDispose(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.disposeUploadHandlerOnDispose);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_method(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.method);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_error(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.error);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useHttpContinue(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.useHttpContinue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_url(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.url);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_uri(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnityWebRequest csObj = (UnityWebRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.uri);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_responseCode(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushint64(L, csObj.responseCode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_uploadProgress(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.uploadProgress);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isModifiable(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isModifiable);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isDone(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isDone);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_result(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnityWebRequest csObj = (UnityWebRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.result);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_downloadProgress(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.downloadProgress);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_uploadedBytes(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushuint64(L, csObj.uploadedBytes);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_downloadedBytes(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushuint64(L, csObj.downloadedBytes);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_redirectLimit(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.redirectLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_uploadHandler(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnityWebRequest csObj = (UnityWebRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.uploadHandler);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_downloadHandler(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnityWebRequest csObj = (UnityWebRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.downloadHandler);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_certificateHandler(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UnityWebRequest csObj = (UnityWebRequest) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.certificateHandler);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_timeout(IntPtr L)
  {
    try
    {
      UnityWebRequest csObj = (UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.timeout);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_disposeCertificateHandlerOnDispose(IntPtr L)
  {
    try
    {
      ((UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).disposeCertificateHandlerOnDispose = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_disposeDownloadHandlerOnDispose(IntPtr L)
  {
    try
    {
      ((UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).disposeDownloadHandlerOnDispose = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_disposeUploadHandlerOnDispose(IntPtr L)
  {
    try
    {
      ((UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).disposeUploadHandlerOnDispose = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_method(IntPtr L)
  {
    try
    {
      ((UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).method = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useHttpContinue(IntPtr L)
  {
    try
    {
      ((UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useHttpContinue = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_url(IntPtr L)
  {
    try
    {
      ((UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).url = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_uri(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UnityWebRequest) objectTranslator.FastGetCSObj(L, 1)).uri = (Uri) objectTranslator.GetObject(L, 2, typeof (Uri));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_redirectLimit(IntPtr L)
  {
    try
    {
      ((UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).redirectLimit = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_uploadHandler(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UnityWebRequest) objectTranslator.FastGetCSObj(L, 1)).uploadHandler = (UploadHandler) objectTranslator.GetObject(L, 2, typeof (UploadHandler));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_downloadHandler(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UnityWebRequest) objectTranslator.FastGetCSObj(L, 1)).downloadHandler = (DownloadHandler) objectTranslator.GetObject(L, 2, typeof (DownloadHandler));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_certificateHandler(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((UnityWebRequest) objectTranslator.FastGetCSObj(L, 1)).certificateHandler = (CertificateHandler) objectTranslator.GetObject(L, 2, typeof (CertificateHandler));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_timeout(IntPtr L)
  {
    try
    {
      ((UnityWebRequest) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).timeout = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
