// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIInputFieldWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIInputFieldWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (InputField);
    Utils.BeginObjectRegister(type, L, translator, 0, 21, 36, 25);
    Utils.RegisterFunc(L, -3, "SetTextWithoutNotify", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_SetTextWithoutNotify));
    Utils.RegisterFunc(L, -3, "MoveTextEnd", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_MoveTextEnd));
    Utils.RegisterFunc(L, -3, "MoveTextStart", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_MoveTextStart));
    Utils.RegisterFunc(L, -3, "OnBeginDrag", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_OnBeginDrag));
    Utils.RegisterFunc(L, -3, "OnDrag", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_OnDrag));
    Utils.RegisterFunc(L, -3, "OnEndDrag", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_OnEndDrag));
    Utils.RegisterFunc(L, -3, "OnPointerDown", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_OnPointerDown));
    Utils.RegisterFunc(L, -3, "ProcessEvent", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_ProcessEvent));
    Utils.RegisterFunc(L, -3, "OnUpdateSelected", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_OnUpdateSelected));
    Utils.RegisterFunc(L, -3, "ForceLabelUpdate", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_ForceLabelUpdate));
    Utils.RegisterFunc(L, -3, "Rebuild", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_Rebuild));
    Utils.RegisterFunc(L, -3, "LayoutComplete", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_LayoutComplete));
    Utils.RegisterFunc(L, -3, "GraphicUpdateComplete", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_GraphicUpdateComplete));
    Utils.RegisterFunc(L, -3, "ActivateInputField", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_ActivateInputField));
    Utils.RegisterFunc(L, -3, "OnSelect", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_OnSelect));
    Utils.RegisterFunc(L, -3, "OnPointerClick", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_OnPointerClick));
    Utils.RegisterFunc(L, -3, "DeactivateInputField", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_DeactivateInputField));
    Utils.RegisterFunc(L, -3, "OnDeselect", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_OnDeselect));
    Utils.RegisterFunc(L, -3, "OnSubmit", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_OnSubmit));
    Utils.RegisterFunc(L, -3, "CalculateLayoutInputHorizontal", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_CalculateLayoutInputHorizontal));
    Utils.RegisterFunc(L, -3, "CalculateLayoutInputVertical", new lua_CSFunction(UnityEngineUIInputFieldWrap._m_CalculateLayoutInputVertical));
    Utils.RegisterFunc(L, -2, "shouldHideMobileInput", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_shouldHideMobileInput));
    Utils.RegisterFunc(L, -2, "shouldActivateOnSelect", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_shouldActivateOnSelect));
    Utils.RegisterFunc(L, -2, "text", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_text));
    Utils.RegisterFunc(L, -2, "isFocused", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_isFocused));
    Utils.RegisterFunc(L, -2, "caretBlinkRate", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_caretBlinkRate));
    Utils.RegisterFunc(L, -2, "caretWidth", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_caretWidth));
    Utils.RegisterFunc(L, -2, "textComponent", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_textComponent));
    Utils.RegisterFunc(L, -2, "placeholder", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_placeholder));
    Utils.RegisterFunc(L, -2, "caretColor", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_caretColor));
    Utils.RegisterFunc(L, -2, "customCaretColor", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_customCaretColor));
    Utils.RegisterFunc(L, -2, "selectionColor", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_selectionColor));
    Utils.RegisterFunc(L, -2, "onEndEdit", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_onEndEdit));
    Utils.RegisterFunc(L, -2, "onSubmit", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_onSubmit));
    Utils.RegisterFunc(L, -2, "onValueChanged", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_onValueChanged));
    Utils.RegisterFunc(L, -2, "onValidateInput", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_onValidateInput));
    Utils.RegisterFunc(L, -2, "characterLimit", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_characterLimit));
    Utils.RegisterFunc(L, -2, "contentType", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_contentType));
    Utils.RegisterFunc(L, -2, "lineType", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_lineType));
    Utils.RegisterFunc(L, -2, "inputType", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_inputType));
    Utils.RegisterFunc(L, -2, "touchScreenKeyboard", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_touchScreenKeyboard));
    Utils.RegisterFunc(L, -2, "keyboardType", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_keyboardType));
    Utils.RegisterFunc(L, -2, "characterValidation", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_characterValidation));
    Utils.RegisterFunc(L, -2, "readOnly", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_readOnly));
    Utils.RegisterFunc(L, -2, "multiLine", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_multiLine));
    Utils.RegisterFunc(L, -2, "asteriskChar", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_asteriskChar));
    Utils.RegisterFunc(L, -2, "wasCanceled", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_wasCanceled));
    Utils.RegisterFunc(L, -2, "caretPosition", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_caretPosition));
    Utils.RegisterFunc(L, -2, "selectionAnchorPosition", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_selectionAnchorPosition));
    Utils.RegisterFunc(L, -2, "selectionFocusPosition", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_selectionFocusPosition));
    Utils.RegisterFunc(L, -2, "minWidth", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_minWidth));
    Utils.RegisterFunc(L, -2, "preferredWidth", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_preferredWidth));
    Utils.RegisterFunc(L, -2, "flexibleWidth", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_flexibleWidth));
    Utils.RegisterFunc(L, -2, "minHeight", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_minHeight));
    Utils.RegisterFunc(L, -2, "preferredHeight", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_preferredHeight));
    Utils.RegisterFunc(L, -2, "flexibleHeight", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_flexibleHeight));
    Utils.RegisterFunc(L, -2, "layoutPriority", new lua_CSFunction(UnityEngineUIInputFieldWrap._g_get_layoutPriority));
    Utils.RegisterFunc(L, -1, "shouldHideMobileInput", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_shouldHideMobileInput));
    Utils.RegisterFunc(L, -1, "shouldActivateOnSelect", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_shouldActivateOnSelect));
    Utils.RegisterFunc(L, -1, "text", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_text));
    Utils.RegisterFunc(L, -1, "caretBlinkRate", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_caretBlinkRate));
    Utils.RegisterFunc(L, -1, "caretWidth", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_caretWidth));
    Utils.RegisterFunc(L, -1, "textComponent", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_textComponent));
    Utils.RegisterFunc(L, -1, "placeholder", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_placeholder));
    Utils.RegisterFunc(L, -1, "caretColor", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_caretColor));
    Utils.RegisterFunc(L, -1, "customCaretColor", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_customCaretColor));
    Utils.RegisterFunc(L, -1, "selectionColor", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_selectionColor));
    Utils.RegisterFunc(L, -1, "onEndEdit", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_onEndEdit));
    Utils.RegisterFunc(L, -1, "onSubmit", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_onSubmit));
    Utils.RegisterFunc(L, -1, "onValueChanged", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_onValueChanged));
    Utils.RegisterFunc(L, -1, "onValidateInput", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_onValidateInput));
    Utils.RegisterFunc(L, -1, "characterLimit", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_characterLimit));
    Utils.RegisterFunc(L, -1, "contentType", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_contentType));
    Utils.RegisterFunc(L, -1, "lineType", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_lineType));
    Utils.RegisterFunc(L, -1, "inputType", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_inputType));
    Utils.RegisterFunc(L, -1, "keyboardType", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_keyboardType));
    Utils.RegisterFunc(L, -1, "characterValidation", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_characterValidation));
    Utils.RegisterFunc(L, -1, "readOnly", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_readOnly));
    Utils.RegisterFunc(L, -1, "asteriskChar", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_asteriskChar));
    Utils.RegisterFunc(L, -1, "caretPosition", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_caretPosition));
    Utils.RegisterFunc(L, -1, "selectionAnchorPosition", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_selectionAnchorPosition));
    Utils.RegisterFunc(L, -1, "selectionFocusPosition", new lua_CSFunction(UnityEngineUIInputFieldWrap._s_set_selectionFocusPosition));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIInputFieldWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.InputField does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTextWithoutNotify(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetTextWithoutNotify(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MoveTextEnd(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MoveTextEnd(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MoveTextStart(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MoveTextStart(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBeginDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).OnBeginDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).OnDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnEndDrag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).OnEndDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPointerDown(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Selectable) objectTranslator.FastGetCSObj(L, 1)).OnPointerDown((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ProcessEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).ProcessEvent((Event) objectTranslator.GetObject(L, 2, typeof (Event)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnUpdateSelected(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).OnUpdateSelected((BaseEventData) objectTranslator.GetObject(L, 2, typeof (BaseEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ForceLabelUpdate(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceLabelUpdate();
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
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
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
  private static int _m_LayoutComplete(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LayoutComplete();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GraphicUpdateComplete(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GraphicUpdateComplete();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ActivateInputField(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ActivateInputField();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSelect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Selectable) objectTranslator.FastGetCSObj(L, 1)).OnSelect((BaseEventData) objectTranslator.GetObject(L, 2, typeof (BaseEventData)));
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
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).OnPointerClick((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DeactivateInputField(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DeactivateInputField();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDeselect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Selectable) objectTranslator.FastGetCSObj(L, 1)).OnDeselect((BaseEventData) objectTranslator.GetObject(L, 2, typeof (BaseEventData)));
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
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).OnSubmit((BaseEventData) objectTranslator.GetObject(L, 2, typeof (BaseEventData)));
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
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputHorizontal();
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
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputVertical();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shouldHideMobileInput(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.shouldHideMobileInput);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shouldActivateOnSelect(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.shouldActivateOnSelect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_text(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.text);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isFocused(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isFocused);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_caretBlinkRate(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.caretBlinkRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_caretWidth(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.caretWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_textComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.textComponent);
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
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.placeholder);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_caretColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineColor(L, csObj.caretColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_customCaretColor(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.customCaretColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_selectionColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineColor(L, csObj.selectionColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onEndEdit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onEndEdit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onSubmit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onSubmit);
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
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onValueChanged);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onValidateInput(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onValidateInput);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_characterLimit(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.characterLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_contentType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.contentType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lineType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.lineType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_inputType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.inputType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_touchScreenKeyboard(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.touchScreenKeyboard);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_keyboardType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.keyboardType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_characterValidation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.characterValidation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_readOnly(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.readOnly);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_multiLine(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.multiLine);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_asteriskChar(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) csObj.asteriskChar);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_wasCanceled(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.wasCanceled);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_caretPosition(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.caretPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_selectionAnchorPosition(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.selectionAnchorPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_selectionFocusPosition(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.selectionFocusPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minWidth(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_preferredWidth(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.preferredWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flexibleWidth(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.flexibleWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minHeight(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_preferredHeight(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.preferredHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flexibleHeight(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.flexibleHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_layoutPriority(IntPtr L)
  {
    try
    {
      InputField csObj = (InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.layoutPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shouldHideMobileInput(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).shouldHideMobileInput = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shouldActivateOnSelect(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).shouldActivateOnSelect = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_text(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).text = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_caretBlinkRate(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).caretBlinkRate = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_caretWidth(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).caretWidth = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_textComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).textComponent = (Text) objectTranslator.GetObject(L, 2, typeof (Text));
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
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).placeholder = (Graphic) objectTranslator.GetObject(L, 2, typeof (Graphic));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_caretColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      csObj.caretColor = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_customCaretColor(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).customCaretColor = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_selectionColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      csObj.selectionColor = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onEndEdit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).onEndEdit = (InputField.EndEditEvent) objectTranslator.GetObject(L, 2, typeof (InputField.EndEditEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onSubmit(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).onSubmit = (InputField.SubmitEvent) objectTranslator.GetObject(L, 2, typeof (InputField.SubmitEvent));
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
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).onValueChanged = (InputField.OnChangeEvent) objectTranslator.GetObject(L, 2, typeof (InputField.OnChangeEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onValidateInput(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((InputField) objectTranslator.FastGetCSObj(L, 1)).onValidateInput = objectTranslator.GetDelegate<InputField.OnValidateInput>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_characterLimit(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).characterLimit = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_contentType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      InputField.ContentType v;
      objectTranslator.Get<InputField.ContentType>(L, 2, out v);
      csObj.contentType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_lineType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      InputField.LineType v;
      objectTranslator.Get<InputField.LineType>(L, 2, out v);
      csObj.lineType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_inputType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      InputField.InputType v;
      objectTranslator.Get<InputField.InputType>(L, 2, out v);
      csObj.inputType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_keyboardType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      TouchScreenKeyboardType v;
      objectTranslator.Get<TouchScreenKeyboardType>(L, 2, out v);
      csObj.keyboardType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_characterValidation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InputField csObj = (InputField) objectTranslator.FastGetCSObj(L, 1);
      InputField.CharacterValidation v;
      objectTranslator.Get<InputField.CharacterValidation>(L, 2, out v);
      csObj.characterValidation = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_readOnly(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).readOnly = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_asteriskChar(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).asteriskChar = (char) XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_caretPosition(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).caretPosition = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_selectionAnchorPosition(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selectionAnchorPosition = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_selectionFocusPosition(IntPtr L)
  {
    try
    {
      ((InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selectionFocusPosition = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
