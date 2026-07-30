// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TMProTextMeshProWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TMProTextMeshProWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (TextMeshPro);
    Utils.BeginObjectRegister(type, L, translator, 0, 17, 8, 4);
    Utils.RegisterFunc(L, -3, "SetMask", new lua_CSFunction(TMProTextMeshProWrap._m_SetMask));
    Utils.RegisterFunc(L, -3, "SetVerticesDirty", new lua_CSFunction(TMProTextMeshProWrap._m_SetVerticesDirty));
    Utils.RegisterFunc(L, -3, "SetLayoutDirty", new lua_CSFunction(TMProTextMeshProWrap._m_SetLayoutDirty));
    Utils.RegisterFunc(L, -3, "SetMaterialDirty", new lua_CSFunction(TMProTextMeshProWrap._m_SetMaterialDirty));
    Utils.RegisterFunc(L, -3, "SetAllDirty", new lua_CSFunction(TMProTextMeshProWrap._m_SetAllDirty));
    Utils.RegisterFunc(L, -3, "Rebuild", new lua_CSFunction(TMProTextMeshProWrap._m_Rebuild));
    Utils.RegisterFunc(L, -3, "UpdateMeshPadding", new lua_CSFunction(TMProTextMeshProWrap._m_UpdateMeshPadding));
    Utils.RegisterFunc(L, -3, "ForceMeshUpdate", new lua_CSFunction(TMProTextMeshProWrap._m_ForceMeshUpdate));
    Utils.RegisterFunc(L, -3, "GetTextInfo", new lua_CSFunction(TMProTextMeshProWrap._m_GetTextInfo));
    Utils.RegisterFunc(L, -3, "ClearMesh", new lua_CSFunction(TMProTextMeshProWrap._m_ClearMesh));
    Utils.RegisterFunc(L, -3, "UpdateGeometry", new lua_CSFunction(TMProTextMeshProWrap._m_UpdateGeometry));
    Utils.RegisterFunc(L, -3, "UpdateVertexData", new lua_CSFunction(TMProTextMeshProWrap._m_UpdateVertexData));
    Utils.RegisterFunc(L, -3, "UpdateFontAsset", new lua_CSFunction(TMProTextMeshProWrap._m_UpdateFontAsset));
    Utils.RegisterFunc(L, -3, "CalculateLayoutInputHorizontal", new lua_CSFunction(TMProTextMeshProWrap._m_CalculateLayoutInputHorizontal));
    Utils.RegisterFunc(L, -3, "CalculateLayoutInputVertical", new lua_CSFunction(TMProTextMeshProWrap._m_CalculateLayoutInputVertical));
    Utils.RegisterFunc(L, -3, "ComputeMarginSize", new lua_CSFunction(TMProTextMeshProWrap._m_ComputeMarginSize));
    Utils.RegisterFunc(L, -3, "OnPreRenderText", new lua_CSFunction(TMProTextMeshProWrap._e_OnPreRenderText));
    Utils.RegisterFunc(L, -2, "sortingLayerID", new lua_CSFunction(TMProTextMeshProWrap._g_get_sortingLayerID));
    Utils.RegisterFunc(L, -2, "sortingOrder", new lua_CSFunction(TMProTextMeshProWrap._g_get_sortingOrder));
    Utils.RegisterFunc(L, -2, "autoSizeTextContainer", new lua_CSFunction(TMProTextMeshProWrap._g_get_autoSizeTextContainer));
    Utils.RegisterFunc(L, -2, "transform", new lua_CSFunction(TMProTextMeshProWrap._g_get_transform));
    Utils.RegisterFunc(L, -2, "renderer", new lua_CSFunction(TMProTextMeshProWrap._g_get_renderer));
    Utils.RegisterFunc(L, -2, "mesh", new lua_CSFunction(TMProTextMeshProWrap._g_get_mesh));
    Utils.RegisterFunc(L, -2, "meshFilter", new lua_CSFunction(TMProTextMeshProWrap._g_get_meshFilter));
    Utils.RegisterFunc(L, -2, "maskType", new lua_CSFunction(TMProTextMeshProWrap._g_get_maskType));
    Utils.RegisterFunc(L, -1, "sortingLayerID", new lua_CSFunction(TMProTextMeshProWrap._s_set_sortingLayerID));
    Utils.RegisterFunc(L, -1, "sortingOrder", new lua_CSFunction(TMProTextMeshProWrap._s_set_sortingOrder));
    Utils.RegisterFunc(L, -1, "autoSizeTextContainer", new lua_CSFunction(TMProTextMeshProWrap._s_set_autoSizeTextContainer));
    Utils.RegisterFunc(L, -1, "maskType", new lua_CSFunction(TMProTextMeshProWrap._s_set_maskType));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TMProTextMeshProWrap.__CreateInstance), 1, 0, 0);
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
        TextMeshPro o = new TextMeshPro();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TextMeshPro constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetMask(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TextMeshPro csObj = (TextMeshPro) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<MaskingTypes>(L, 2) && objectTranslator.Assignable<Vector4>(L, 3))
      {
        MaskingTypes v;
        objectTranslator.Get<MaskingTypes>(L, 2, out v);
        Vector4 val;
        objectTranslator.Get(L, 3, out val);
        csObj.SetMask(v, val);
        return 0;
      }
      if (num == 5)
      {
        if (objectTranslator.Assignable<MaskingTypes>(L, 2))
        {
          if (objectTranslator.Assignable<Vector4>(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                MaskingTypes v;
                objectTranslator.Get<MaskingTypes>(L, 2, out v);
                Vector4 val;
                objectTranslator.Get(L, 3, out val);
                float softnessX = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                float softnessY = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                csObj.SetMask(v, val, softnessX, softnessY);
                return 0;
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TextMeshPro.SetMask!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetVerticesDirty(IntPtr L)
  {
    try
    {
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetVerticesDirty();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayoutDirty(IntPtr L)
  {
    try
    {
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayoutDirty();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetMaterialDirty(IntPtr L)
  {
    try
    {
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetMaterialDirty();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAllDirty(IntPtr L)
  {
    try
    {
      ((Graphic) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAllDirty();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Rebuild(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TextMeshPro csObj = (TextMeshPro) objectTranslator.FastGetCSObj(L, 1);
      CanvasUpdate v;
      objectTranslator.Get<CanvasUpdate>(L, 2, out v);
      csObj.Rebuild(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateMeshPadding(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateMeshPadding();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ForceMeshUpdate(IntPtr L)
  {
    try
    {
      TextMeshPro csObj = (TextMeshPro) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        bool ignoreActiveState = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        bool forceTextReparsing = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.ForceMeshUpdate(ignoreActiveState, forceTextReparsing);
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool ignoreActiveState = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        csObj.ForceMeshUpdate(ignoreActiveState, false);
        return 0;
      }
      if (num == 1)
      {
        csObj.ForceMeshUpdate(false, false);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TextMeshPro.ForceMeshUpdate!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTextInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_TextInfo textInfo = ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).GetTextInfo(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) textInfo);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearMesh(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearMesh(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateGeometry(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).UpdateGeometry((Mesh) objectTranslator.GetObject(L, 2, typeof (Mesh)), XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateVertexData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TextMeshPro csObj = (TextMeshPro) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.UpdateVertexData();
          return 0;
        case 2:
          if (objectTranslator.Assignable<TMP_VertexDataUpdateFlags>(L, 2))
          {
            TMP_VertexDataUpdateFlags v;
            objectTranslator.Get<TMP_VertexDataUpdateFlags>(L, 2, out v);
            csObj.UpdateVertexData(v);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TextMeshPro.UpdateVertexData!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateFontAsset(IntPtr L)
  {
    try
    {
      ((TextMeshPro) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateFontAsset();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateLayoutInputHorizontal(IntPtr L)
  {
    try
    {
      ((TextMeshPro) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputHorizontal();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateLayoutInputVertical(IntPtr L)
  {
    try
    {
      ((TextMeshPro) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputVertical();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ComputeMarginSize(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ComputeMarginSize();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sortingLayerID(IntPtr L)
  {
    try
    {
      TextMeshPro csObj = (TextMeshPro) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.sortingLayerID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_sortingOrder(IntPtr L)
  {
    try
    {
      TextMeshPro csObj = (TextMeshPro) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.sortingOrder);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_autoSizeTextContainer(IntPtr L)
  {
    try
    {
      TextMeshPro csObj = (TextMeshPro) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.autoSizeTextContainer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_transform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TextMeshPro csObj = (TextMeshPro) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.transform);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TextMeshPro csObj = (TextMeshPro) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.renderer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mesh(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TextMeshPro csObj = (TextMeshPro) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mesh);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_meshFilter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TextMeshPro csObj = (TextMeshPro) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.meshFilter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maskType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TextMeshPro csObj = (TextMeshPro) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.maskType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sortingLayerID(IntPtr L)
  {
    try
    {
      ((TextMeshPro) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sortingLayerID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_sortingOrder(IntPtr L)
  {
    try
    {
      ((TextMeshPro) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).sortingOrder = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_autoSizeTextContainer(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoSizeTextContainer = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_maskType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TextMeshPro csObj = (TextMeshPro) objectTranslator.FastGetCSObj(L, 1);
      MaskingTypes v;
      objectTranslator.Get<MaskingTypes>(L, 2, out v);
      csObj.maskType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OnPreRenderText(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      TextMeshPro csObj = (TextMeshPro) objectTranslator.FastGetCSObj(L, 1);
      Action<TMP_TextInfo> action = objectTranslator.GetDelegate<Action<TMP_TextInfo>>(L, 3);
      if (action == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#3 need System.Action<TMPro.TMP_TextInfo>!");
      if (num == 3)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "+"))
        {
          csObj.OnPreRenderText += action;
          return 0;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 2, "-"))
        {
          csObj.OnPreRenderText -= action;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TextMeshPro.OnPreRenderText!");
    return 0;
  }
}
