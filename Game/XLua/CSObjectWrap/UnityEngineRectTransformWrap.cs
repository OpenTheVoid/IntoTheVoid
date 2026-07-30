// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineRectTransformWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineRectTransformWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (RectTransform);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 39, 10, 8);
    XLua.Utils.RegisterFunc(L, -3, "ForceUpdateRectTransforms", new lua_CSFunction(UnityEngineRectTransformWrap._m_ForceUpdateRectTransforms));
    XLua.Utils.RegisterFunc(L, -3, "GetLocalCorners", new lua_CSFunction(UnityEngineRectTransformWrap._m_GetLocalCorners));
    XLua.Utils.RegisterFunc(L, -3, "GetWorldCorners", new lua_CSFunction(UnityEngineRectTransformWrap._m_GetWorldCorners));
    XLua.Utils.RegisterFunc(L, -3, "SetInsetAndSizeFromParentEdge", new lua_CSFunction(UnityEngineRectTransformWrap._m_SetInsetAndSizeFromParentEdge));
    XLua.Utils.RegisterFunc(L, -3, "SetSizeWithCurrentAnchors", new lua_CSFunction(UnityEngineRectTransformWrap._m_SetSizeWithCurrentAnchors));
    XLua.Utils.RegisterFunc(L, -3, "SetRTPivot", new lua_CSFunction(UnityEngineRectTransformWrap._m_SetRTPivot));
    XLua.Utils.RegisterFunc(L, -3, "SetRTAnchors", new lua_CSFunction(UnityEngineRectTransformWrap._m_SetRTAnchors));
    XLua.Utils.RegisterFunc(L, -3, "SetSizeDelta", new lua_CSFunction(UnityEngineRectTransformWrap._m_SetSizeDelta));
    XLua.Utils.RegisterFunc(L, -3, "SetPivot", new lua_CSFunction(UnityEngineRectTransformWrap._m_SetPivot));
    XLua.Utils.RegisterFunc(L, -3, "SetRTOffsetMin", new lua_CSFunction(UnityEngineRectTransformWrap._m_SetRTOffsetMin));
    XLua.Utils.RegisterFunc(L, -3, "SetRTOffsetMax", new lua_CSFunction(UnityEngineRectTransformWrap._m_SetRTOffsetMax));
    XLua.Utils.RegisterFunc(L, -3, "GetRTOffsetMax", new lua_CSFunction(UnityEngineRectTransformWrap._m_GetRTOffsetMax));
    XLua.Utils.RegisterFunc(L, -3, "GetRTOffsetMin", new lua_CSFunction(UnityEngineRectTransformWrap._m_GetRTOffsetMin));
    XLua.Utils.RegisterFunc(L, -3, "GetRTAnchorMax", new lua_CSFunction(UnityEngineRectTransformWrap._m_GetRTAnchorMax));
    XLua.Utils.RegisterFunc(L, -3, "GetRTAnchorMin", new lua_CSFunction(UnityEngineRectTransformWrap._m_GetRTAnchorMin));
    XLua.Utils.RegisterFunc(L, -3, "ChangeToCenterPivot", new lua_CSFunction(UnityEngineRectTransformWrap._m_ChangeToCenterPivot));
    XLua.Utils.RegisterFunc(L, -3, "CalculateNormalizedPosition", new lua_CSFunction(UnityEngineRectTransformWrap._m_CalculateNormalizedPosition));
    XLua.Utils.RegisterFunc(L, -3, "GetUIScaleSize", new lua_CSFunction(UnityEngineRectTransformWrap._m_GetUIScaleSize));
    XLua.Utils.RegisterFunc(L, -3, "ChangeRTPivotWithKeepPos", new lua_CSFunction(UnityEngineRectTransformWrap._m_ChangeRTPivotWithKeepPos));
    XLua.Utils.RegisterFunc(L, -3, "CalculateBestAnchor", new lua_CSFunction(UnityEngineRectTransformWrap._m_CalculateBestAnchor));
    XLua.Utils.RegisterFunc(L, -3, "AreaInRect", new lua_CSFunction(UnityEngineRectTransformWrap._m_AreaInRect));
    XLua.Utils.RegisterFunc(L, -3, "TargetLocalPosAreaInRect", new lua_CSFunction(UnityEngineRectTransformWrap._m_TargetLocalPosAreaInRect));
    XLua.Utils.RegisterFunc(L, -3, "ClampUIPosInParentRect", new lua_CSFunction(UnityEngineRectTransformWrap._m_ClampUIPosInParentRect));
    XLua.Utils.RegisterFunc(L, -3, "DOAnchorPos", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOAnchorPos));
    XLua.Utils.RegisterFunc(L, -3, "DOAnchorPosX", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOAnchorPosX));
    XLua.Utils.RegisterFunc(L, -3, "DOAnchorPosY", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOAnchorPosY));
    XLua.Utils.RegisterFunc(L, -3, "DOAnchorPos3D", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOAnchorPos3D));
    XLua.Utils.RegisterFunc(L, -3, "DOAnchorPos3DX", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOAnchorPos3DX));
    XLua.Utils.RegisterFunc(L, -3, "DOAnchorPos3DY", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOAnchorPos3DY));
    XLua.Utils.RegisterFunc(L, -3, "DOAnchorPos3DZ", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOAnchorPos3DZ));
    XLua.Utils.RegisterFunc(L, -3, "DOAnchorMax", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOAnchorMax));
    XLua.Utils.RegisterFunc(L, -3, "DOAnchorMin", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOAnchorMin));
    XLua.Utils.RegisterFunc(L, -3, "DOPivot", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOPivot));
    XLua.Utils.RegisterFunc(L, -3, "DOPivotX", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOPivotX));
    XLua.Utils.RegisterFunc(L, -3, "DOPivotY", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOPivotY));
    XLua.Utils.RegisterFunc(L, -3, "DOSizeDelta", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOSizeDelta));
    XLua.Utils.RegisterFunc(L, -3, "DOPunchAnchorPos", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOPunchAnchorPos));
    XLua.Utils.RegisterFunc(L, -3, "DOShakeAnchorPos", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOShakeAnchorPos));
    XLua.Utils.RegisterFunc(L, -3, "DOJumpAnchorPos", new lua_CSFunction(UnityEngineRectTransformWrap._m_DOJumpAnchorPos));
    XLua.Utils.RegisterFunc(L, -2, "rect", new lua_CSFunction(UnityEngineRectTransformWrap._g_get_rect));
    XLua.Utils.RegisterFunc(L, -2, "anchorMin", new lua_CSFunction(UnityEngineRectTransformWrap._g_get_anchorMin));
    XLua.Utils.RegisterFunc(L, -2, "anchorMax", new lua_CSFunction(UnityEngineRectTransformWrap._g_get_anchorMax));
    XLua.Utils.RegisterFunc(L, -2, "anchoredPosition", new lua_CSFunction(UnityEngineRectTransformWrap._g_get_anchoredPosition));
    XLua.Utils.RegisterFunc(L, -2, "sizeDelta", new lua_CSFunction(UnityEngineRectTransformWrap._g_get_sizeDelta));
    XLua.Utils.RegisterFunc(L, -2, "pivot", new lua_CSFunction(UnityEngineRectTransformWrap._g_get_pivot));
    XLua.Utils.RegisterFunc(L, -2, "anchoredPosition3D", new lua_CSFunction(UnityEngineRectTransformWrap._g_get_anchoredPosition3D));
    XLua.Utils.RegisterFunc(L, -2, "offsetMin", new lua_CSFunction(UnityEngineRectTransformWrap._g_get_offsetMin));
    XLua.Utils.RegisterFunc(L, -2, "offsetMax", new lua_CSFunction(UnityEngineRectTransformWrap._g_get_offsetMax));
    XLua.Utils.RegisterFunc(L, -2, "drivenByObject", new lua_CSFunction(UnityEngineRectTransformWrap._g_get_drivenByObject));
    XLua.Utils.RegisterFunc(L, -1, "anchorMin", new lua_CSFunction(UnityEngineRectTransformWrap._s_set_anchorMin));
    XLua.Utils.RegisterFunc(L, -1, "anchorMax", new lua_CSFunction(UnityEngineRectTransformWrap._s_set_anchorMax));
    XLua.Utils.RegisterFunc(L, -1, "anchoredPosition", new lua_CSFunction(UnityEngineRectTransformWrap._s_set_anchoredPosition));
    XLua.Utils.RegisterFunc(L, -1, "sizeDelta", new lua_CSFunction(UnityEngineRectTransformWrap._s_set_sizeDelta));
    XLua.Utils.RegisterFunc(L, -1, "pivot", new lua_CSFunction(UnityEngineRectTransformWrap._s_set_pivot));
    XLua.Utils.RegisterFunc(L, -1, "anchoredPosition3D", new lua_CSFunction(UnityEngineRectTransformWrap._s_set_anchoredPosition3D));
    XLua.Utils.RegisterFunc(L, -1, "offsetMin", new lua_CSFunction(UnityEngineRectTransformWrap._s_set_offsetMin));
    XLua.Utils.RegisterFunc(L, -1, "offsetMax", new lua_CSFunction(UnityEngineRectTransformWrap._s_set_offsetMax));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineRectTransformWrap.__CreateInstance), 2, 0, 0);
    XLua.Utils.RegisterFunc(L, -4, "reapplyDrivenProperties", new lua_CSFunction(UnityEngineRectTransformWrap._e_reapplyDrivenProperties));
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        RectTransform o = new RectTransform();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ForceUpdateRectTransforms(IntPtr L)
  {
    try
    {
      ((RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceUpdateRectTransforms();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLocalCorners(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((RectTransform) objectTranslator.FastGetCSObj(L, 1)).GetLocalCorners((Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[])));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWorldCorners(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((RectTransform) objectTranslator.FastGetCSObj(L, 1)).GetWorldCorners((Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[])));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetInsetAndSizeFromParentEdge(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      RectTransform.Edge v;
      objectTranslator.Get<RectTransform.Edge>(L, 2, out v);
      float inset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float size = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      csObj.SetInsetAndSizeFromParentEdge(v, inset, size);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSizeWithCurrentAnchors(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      RectTransform.Axis v;
      objectTranslator.Get<RectTransform.Axis>(L, 2, out v);
      float size = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      csObj.SetSizeWithCurrentAnchors(v, size);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRTPivot(IntPtr L)
  {
    try
    {
      RectTransform csObj = (RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double pivotX = (double) num1;
      double pivotY = (double) num2;
      csObj.SetRTPivot((float) pivotX, (float) pivotY);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRTAnchors(IntPtr L)
  {
    try
    {
      RectTransform csObj = (RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      double min_x = (double) num1;
      double min_y = (double) num2;
      double max_x = (double) num3;
      double max_y = (double) num4;
      csObj.SetRTAnchors((float) min_x, (float) min_y, (float) max_x, (float) max_y);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSizeDelta(IntPtr L)
  {
    try
    {
      RectTransform csObj = (RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double x = (double) num1;
      double y = (double) num2;
      csObj.SetSizeDelta((float) x, (float) y);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPivot(IntPtr L)
  {
    try
    {
      RectTransform csObj = (RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double x = (double) num1;
      double y = (double) num2;
      csObj.SetPivot((float) x, (float) y);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRTOffsetMin(IntPtr L)
  {
    try
    {
      RectTransform csObj = (RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double min_x = (double) num1;
      double min_y = (double) num2;
      csObj.SetRTOffsetMin((float) min_x, (float) min_y);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRTOffsetMax(IntPtr L)
  {
    try
    {
      RectTransform csObj = (RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double min_x = (double) num1;
      double min_y = (double) num2;
      csObj.SetRTOffsetMax((float) min_x, (float) min_y);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRTOffsetMax(IntPtr L)
  {
    try
    {
      float max_x;
      float max_y;
      ((RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRTOffsetMax(out max_x, out max_y);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) max_x);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) max_y);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRTOffsetMin(IntPtr L)
  {
    try
    {
      float min_x;
      float min_y;
      ((RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRTOffsetMin(out min_x, out min_y);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) min_x);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) min_y);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRTAnchorMax(IntPtr L)
  {
    try
    {
      float max_x;
      float max_y;
      ((RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRTAnchorMax(out max_x, out max_y);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) max_x);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) max_y);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRTAnchorMin(IntPtr L)
  {
    try
    {
      float min_x;
      float min_y;
      ((RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRTAnchorMin(out min_x, out min_y);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) min_x);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) min_y);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeToCenterPivot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 11 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 9) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 10) && objectTranslator.Assignable<Vector2?>(L, 11))
      {
        float scale = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float xPivot = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float yPivot = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float anchorsMinX = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float anchorsMinY = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        float anchorsMaxX = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 7);
        float anchorsMaxY = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 8);
        float xPos = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 9);
        float yPos = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 10);
        Vector2? v;
        objectTranslator.Get<Vector2?>(L, 11, out v);
        csObj.ChangeToCenterPivot(scale, xPivot, yPivot, anchorsMinX, anchorsMinY, anchorsMaxX, anchorsMaxY, xPos, yPos, v);
        return 0;
      }
      if (num == 10)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
                {
                  if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
                  {
                    if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8))
                    {
                      if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 9))
                      {
                        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 10))
                        {
                          float scale = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
                          float xPivot = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                          float yPivot = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                          float anchorsMinX = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                          float anchorsMinY = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
                          float anchorsMaxX = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 7);
                          float anchorsMaxY = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 8);
                          float xPos = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 9);
                          float yPos = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 10);
                          csObj.ChangeToCenterPivot(scale, xPivot, yPivot, anchorsMinX, anchorsMinY, anchorsMaxX, anchorsMaxY, xPos, yPos);
                          return 0;
                        }
                      }
                    }
                  }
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.ChangeToCenterPivot!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateNormalizedPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      float xPivot = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float yPivot = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float anchorsMinX = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float anchorsMinY = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      float anchorsMaxX = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
      float anchorsMaxY = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 7);
      float xPos = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 8);
      float yPos = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 9);
      Vector2 val;
      objectTranslator.Get(L, 10, out val);
      Vector2 normalizedPosition = csObj.CalculateNormalizedPosition(xPivot, yPivot, anchorsMinX, anchorsMinY, anchorsMaxX, anchorsMaxY, xPos, yPos, val);
      objectTranslator.PushUnityEngineVector2(L, normalizedPosition);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUIScaleSize(IntPtr L)
  {
    try
    {
      float w;
      float h;
      ((RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetUIScaleSize(out w, out h);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) w);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) h);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeRTPivotWithKeepPos(IntPtr L)
  {
    try
    {
      RectTransform csObj = (RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double newPivotX = (double) num1;
      double newPivotY = (double) num2;
      csObj.ChangeRTPivotWithKeepPos((float) newPivotX, (float) newPivotY);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateBestAnchor(IntPtr L)
  {
    try
    {
      float anchorX;
      float anchorY;
      ((RectTransform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateBestAnchor(XLua.LuaDLL.Lua.lua_toboolean(L, 2), out anchorX, out anchorY);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) anchorX);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) anchorY);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AreaInRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((RectTransform) objectTranslator.FastGetCSObj(L, 1)).AreaInRect((RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TargetLocalPosAreaInRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((RectTransform) objectTranslator.FastGetCSObj(L, 1)).TargetLocalPosAreaInRect((RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform)), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClampUIPosInParentRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((RectTransform) objectTranslator.FastGetCSObj(L, 1)).ClampUIPosInParentRect((RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform)), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOAnchorPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOAnchorPos(val, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector2 val;
            objectTranslator.Get(L, 2, out val);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOAnchorPos(val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOAnchorPos!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOAnchorPosX(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOAnchorPosX(endValue, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOAnchorPosX(endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOAnchorPosX!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOAnchorPosY(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOAnchorPosY(endValue, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOAnchorPosY(endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOAnchorPosY!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOAnchorPos3D(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.DOAnchorPos3D(val, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector3 val;
            objectTranslator.Get(L, 2, out val);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.DOAnchorPos3D(val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOAnchorPos3D!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOAnchorPos3DX(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.DOAnchorPos3DX(endValue, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.DOAnchorPos3DX(endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOAnchorPos3DX!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOAnchorPos3DY(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.DOAnchorPos3DY(endValue, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.DOAnchorPos3DY(endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOAnchorPos3DY!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOAnchorPos3DZ(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.DOAnchorPos3DZ(endValue, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector3, Vector3, VectorOptions> o = csObj.DOAnchorPos3DZ(endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOAnchorPos3DZ!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOAnchorMax(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOAnchorMax(val, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector2 val;
            objectTranslator.Get(L, 2, out val);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOAnchorMax(val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOAnchorMax!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOAnchorMin(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOAnchorMin(val, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector2 val;
            objectTranslator.Get(L, 2, out val);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOAnchorMin(val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOAnchorMin!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPivot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOPivot(val, duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPivotX(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double endValue = (double) num1;
      double duration = (double) num2;
      TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOPivotX((float) endValue, (float) duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPivotY(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double endValue = (double) num1;
      double duration = (double) num2;
      TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOPivotY((float) endValue, (float) duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOSizeDelta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOSizeDelta(val, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector2 val;
            objectTranslator.Get(L, 2, out val);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector2, Vector2, VectorOptions> o = csObj.DOSizeDelta(val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOSizeDelta!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPunchAnchorPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float elasticity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Tweener o = csObj.DOPunchAnchorPos(val, duration, vibrato, elasticity, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float elasticity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = csObj.DOPunchAnchorPos(val, duration, vibrato, elasticity);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = csObj.DOPunchAnchorPos(val, duration, vibrato);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector2 val;
            objectTranslator.Get(L, 2, out val);
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            Tweener o = csObj.DOPunchAnchorPos(val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOPunchAnchorPos!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOShakeAnchorPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        bool fadeOut = XLua.LuaDLL.Lua.lua_toboolean(L, 7);
        Tweener o = csObj.DOShakeAnchorPos(duration, strength, vibrato, randomness, snapping, fadeOut);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Tweener o = csObj.DOShakeAnchorPos(duration, strength, vibrato, randomness, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = csObj.DOShakeAnchorPos(duration, strength, vibrato, randomness);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = csObj.DOShakeAnchorPos(duration, strength, vibrato);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Tweener o = csObj.DOShakeAnchorPos(duration, strength);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Tweener o = csObj.DOShakeAnchorPos(duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        bool fadeOut = XLua.LuaDLL.Lua.lua_toboolean(L, 7);
        Tweener o = csObj.DOShakeAnchorPos(duration, val, vibrato, randomness, snapping, fadeOut);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Tweener o = csObj.DOShakeAnchorPos(duration, val, vibrato, randomness, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = csObj.DOShakeAnchorPos(duration, val, vibrato, randomness);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = csObj.DOShakeAnchorPos(duration, val, vibrato);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<Vector2>(L, 3))
          {
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            Vector2 val;
            objectTranslator.Get(L, 3, out val);
            Tweener o = csObj.DOShakeAnchorPos(duration, val);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOShakeAnchorPos!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOJumpAnchorPos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && objectTranslator.Assignable<Vector2>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        Vector2 val;
        objectTranslator.Get(L, 2, out val);
        float jumpPower = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int numJumps = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Sequence o = csObj.DOJumpAnchorPos(val, jumpPower, numJumps, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5)
      {
        if (objectTranslator.Assignable<Vector2>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                Vector2 val;
                objectTranslator.Get(L, 2, out val);
                float jumpPower = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                int numJumps = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                Sequence o = csObj.DOJumpAnchorPos(val, jumpPower, numJumps, duration);
                objectTranslator.Push(L, (object) o);
                return 1;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.DOJumpAnchorPos!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.rect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_anchorMin(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.anchorMin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_anchorMax(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.anchorMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_anchoredPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.anchoredPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sizeDelta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.sizeDelta);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pivot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.pivot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_anchoredPosition3D(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.anchoredPosition3D);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_offsetMin(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.offsetMin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_offsetMax(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.offsetMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_drivenByObject(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.drivenByObject);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_anchorMin(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.anchorMin = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_anchorMax(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.anchorMax = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_anchoredPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.anchoredPosition = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sizeDelta(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.sizeDelta = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_pivot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.pivot = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_anchoredPosition3D(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.anchoredPosition3D = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_offsetMin(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.offsetMin = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_offsetMax(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform csObj = (RectTransform) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.offsetMax = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_reapplyDrivenProperties(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      IntPtr L1 = L;
      RectTransform.ReapplyDrivenProperties drivenProperties = objectTranslator.GetDelegate<RectTransform.ReapplyDrivenProperties>(L1, 2);
      if (drivenProperties == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#2 need UnityEngine.RectTransform.ReapplyDrivenProperties!");
      if (num == 2 && XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "+"))
      {
        RectTransform.reapplyDrivenProperties += drivenProperties;
        return 0;
      }
      if (num == 2)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "-"))
        {
          RectTransform.reapplyDrivenProperties -= drivenProperties;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.RectTransform.reapplyDrivenProperties!");
  }
}
