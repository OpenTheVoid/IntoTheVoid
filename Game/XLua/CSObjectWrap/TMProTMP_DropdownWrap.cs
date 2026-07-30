// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TMProTMP_DropdownWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TMProTMP_DropdownWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (TMP_Dropdown);
    Utils.BeginObjectRegister(type, L, translator, 0, 9, 11, 10);
    Utils.RegisterFunc(L, -3, "SetValueWithoutNotify", new lua_CSFunction(TMProTMP_DropdownWrap._m_SetValueWithoutNotify));
    Utils.RegisterFunc(L, -3, "RefreshShownValue", new lua_CSFunction(TMProTMP_DropdownWrap._m_RefreshShownValue));
    Utils.RegisterFunc(L, -3, "AddOptions", new lua_CSFunction(TMProTMP_DropdownWrap._m_AddOptions));
    Utils.RegisterFunc(L, -3, "ClearOptions", new lua_CSFunction(TMProTMP_DropdownWrap._m_ClearOptions));
    Utils.RegisterFunc(L, -3, "OnPointerClick", new lua_CSFunction(TMProTMP_DropdownWrap._m_OnPointerClick));
    Utils.RegisterFunc(L, -3, "OnSubmit", new lua_CSFunction(TMProTMP_DropdownWrap._m_OnSubmit));
    Utils.RegisterFunc(L, -3, "OnCancel", new lua_CSFunction(TMProTMP_DropdownWrap._m_OnCancel));
    Utils.RegisterFunc(L, -3, "Show", new lua_CSFunction(TMProTMP_DropdownWrap._m_Show));
    Utils.RegisterFunc(L, -3, "Hide", new lua_CSFunction(TMProTMP_DropdownWrap._m_Hide));
    Utils.RegisterFunc(L, -2, "template", new lua_CSFunction(TMProTMP_DropdownWrap._g_get_template));
    Utils.RegisterFunc(L, -2, "captionText", new lua_CSFunction(TMProTMP_DropdownWrap._g_get_captionText));
    Utils.RegisterFunc(L, -2, "captionImage", new lua_CSFunction(TMProTMP_DropdownWrap._g_get_captionImage));
    Utils.RegisterFunc(L, -2, "placeholder", new lua_CSFunction(TMProTMP_DropdownWrap._g_get_placeholder));
    Utils.RegisterFunc(L, -2, "itemText", new lua_CSFunction(TMProTMP_DropdownWrap._g_get_itemText));
    Utils.RegisterFunc(L, -2, "itemImage", new lua_CSFunction(TMProTMP_DropdownWrap._g_get_itemImage));
    Utils.RegisterFunc(L, -2, "options", new lua_CSFunction(TMProTMP_DropdownWrap._g_get_options));
    Utils.RegisterFunc(L, -2, "onValueChanged", new lua_CSFunction(TMProTMP_DropdownWrap._g_get_onValueChanged));
    Utils.RegisterFunc(L, -2, "alphaFadeSpeed", new lua_CSFunction(TMProTMP_DropdownWrap._g_get_alphaFadeSpeed));
    Utils.RegisterFunc(L, -2, "value", new lua_CSFunction(TMProTMP_DropdownWrap._g_get_value));
    Utils.RegisterFunc(L, -2, "IsExpanded", new lua_CSFunction(TMProTMP_DropdownWrap._g_get_IsExpanded));
    Utils.RegisterFunc(L, -1, "template", new lua_CSFunction(TMProTMP_DropdownWrap._s_set_template));
    Utils.RegisterFunc(L, -1, "captionText", new lua_CSFunction(TMProTMP_DropdownWrap._s_set_captionText));
    Utils.RegisterFunc(L, -1, "captionImage", new lua_CSFunction(TMProTMP_DropdownWrap._s_set_captionImage));
    Utils.RegisterFunc(L, -1, "placeholder", new lua_CSFunction(TMProTMP_DropdownWrap._s_set_placeholder));
    Utils.RegisterFunc(L, -1, "itemText", new lua_CSFunction(TMProTMP_DropdownWrap._s_set_itemText));
    Utils.RegisterFunc(L, -1, "itemImage", new lua_CSFunction(TMProTMP_DropdownWrap._s_set_itemImage));
    Utils.RegisterFunc(L, -1, "options", new lua_CSFunction(TMProTMP_DropdownWrap._s_set_options));
    Utils.RegisterFunc(L, -1, "onValueChanged", new lua_CSFunction(TMProTMP_DropdownWrap._s_set_onValueChanged));
    Utils.RegisterFunc(L, -1, "alphaFadeSpeed", new lua_CSFunction(TMProTMP_DropdownWrap._s_set_alphaFadeSpeed));
    Utils.RegisterFunc(L, -1, "value", new lua_CSFunction(TMProTMP_DropdownWrap._s_set_value));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TMProTMP_DropdownWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "TMPro.TMP_Dropdown does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetValueWithoutNotify(IntPtr L)
  {
    try
    {
      ((TMP_Dropdown) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetValueWithoutNotify(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RefreshShownValue(IntPtr L)
  {
    try
    {
      ((TMP_Dropdown) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshShownValue();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddOptions(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Dropdown csObj = (TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<List<TMP_Dropdown.OptionData>>(L, 2))
      {
        List<TMP_Dropdown.OptionData> options = (List<TMP_Dropdown.OptionData>) objectTranslator.GetObject(L, 2, typeof (List<TMP_Dropdown.OptionData>));
        csObj.AddOptions(options);
        return 0;
      }
      if (num == 2 && objectTranslator.Assignable<List<string>>(L, 2))
      {
        List<string> options = (List<string>) objectTranslator.GetObject(L, 2, typeof (List<string>));
        csObj.AddOptions(options);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<List<Sprite>>(L, 2))
        {
          List<Sprite> options = (List<Sprite>) objectTranslator.GetObject(L, 2, typeof (List<Sprite>));
          csObj.AddOptions(options);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TMP_Dropdown.AddOptions!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearOptions(IntPtr L)
  {
    try
    {
      ((TMP_Dropdown) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearOptions();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerClick(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1)).OnPointerClick((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSubmit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1)).OnSubmit((BaseEventData) objectTranslator.GetObject(L, 2, typeof (BaseEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnCancel(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1)).OnCancel((BaseEventData) objectTranslator.GetObject(L, 2, typeof (BaseEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Show(IntPtr L)
  {
    try
    {
      ((TMP_Dropdown) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Show();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Hide(IntPtr L)
  {
    try
    {
      ((TMP_Dropdown) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Hide();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_template(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Dropdown csObj = (TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.template);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_captionText(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Dropdown csObj = (TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.captionText);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_captionImage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Dropdown csObj = (TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.captionImage);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_placeholder(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Dropdown csObj = (TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.placeholder);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_itemText(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Dropdown csObj = (TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.itemText);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_itemImage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Dropdown csObj = (TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.itemImage);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_options(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Dropdown csObj = (TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.options);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onValueChanged(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Dropdown csObj = (TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onValueChanged);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_alphaFadeSpeed(IntPtr L)
  {
    try
    {
      TMP_Dropdown csObj = (TMP_Dropdown) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.alphaFadeSpeed);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_value(IntPtr L)
  {
    try
    {
      TMP_Dropdown csObj = (TMP_Dropdown) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.value);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsExpanded(IntPtr L)
  {
    try
    {
      TMP_Dropdown csObj = (TMP_Dropdown) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.IsExpanded);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_template(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1)).template = (RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_captionText(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1)).captionText = (TMP_Text) objectTranslator.GetObject(L, 2, typeof (TMP_Text));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_captionImage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1)).captionImage = (Image) objectTranslator.GetObject(L, 2, typeof (Image));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_placeholder(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1)).placeholder = (Graphic) objectTranslator.GetObject(L, 2, typeof (Graphic));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_itemText(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1)).itemText = (TMP_Text) objectTranslator.GetObject(L, 2, typeof (TMP_Text));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_itemImage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1)).itemImage = (Image) objectTranslator.GetObject(L, 2, typeof (Image));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_options(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1)).options = (List<TMP_Dropdown.OptionData>) objectTranslator.GetObject(L, 2, typeof (List<TMP_Dropdown.OptionData>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onValueChanged(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Dropdown) objectTranslator.FastGetCSObj(L, 1)).onValueChanged = (TMP_Dropdown.DropdownEvent) objectTranslator.GetObject(L, 2, typeof (TMP_Dropdown.DropdownEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_alphaFadeSpeed(IntPtr L)
  {
    try
    {
      ((TMP_Dropdown) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).alphaFadeSpeed = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_value(IntPtr L)
  {
    try
    {
      ((TMP_Dropdown) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).value = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
