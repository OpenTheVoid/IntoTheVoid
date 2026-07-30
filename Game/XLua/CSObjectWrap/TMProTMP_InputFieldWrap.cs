// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TMProTMP_InputFieldWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TMProTMP_InputFieldWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (TMP_InputField);
    Utils.BeginObjectRegister(type, L, translator, 0, 28, 55, 45);
    Utils.RegisterFunc(L, -3, "SetTextWithoutNotify", new lua_CSFunction(TMProTMP_InputFieldWrap._m_SetTextWithoutNotify));
    Utils.RegisterFunc(L, -3, "MoveTextEnd", new lua_CSFunction(TMProTMP_InputFieldWrap._m_MoveTextEnd));
    Utils.RegisterFunc(L, -3, "MoveTextStart", new lua_CSFunction(TMProTMP_InputFieldWrap._m_MoveTextStart));
    Utils.RegisterFunc(L, -3, "MoveToEndOfLine", new lua_CSFunction(TMProTMP_InputFieldWrap._m_MoveToEndOfLine));
    Utils.RegisterFunc(L, -3, "MoveToStartOfLine", new lua_CSFunction(TMProTMP_InputFieldWrap._m_MoveToStartOfLine));
    Utils.RegisterFunc(L, -3, "OnBeginDrag", new lua_CSFunction(TMProTMP_InputFieldWrap._m_OnBeginDrag));
    Utils.RegisterFunc(L, -3, "OnDrag", new lua_CSFunction(TMProTMP_InputFieldWrap._m_OnDrag));
    Utils.RegisterFunc(L, -3, "OnEndDrag", new lua_CSFunction(TMProTMP_InputFieldWrap._m_OnEndDrag));
    Utils.RegisterFunc(L, -3, "OnPointerDown", new lua_CSFunction(TMProTMP_InputFieldWrap._m_OnPointerDown));
    Utils.RegisterFunc(L, -3, "ProcessEvent", new lua_CSFunction(TMProTMP_InputFieldWrap._m_ProcessEvent));
    Utils.RegisterFunc(L, -3, "OnUpdateSelected", new lua_CSFunction(TMProTMP_InputFieldWrap._m_OnUpdateSelected));
    Utils.RegisterFunc(L, -3, "OnScroll", new lua_CSFunction(TMProTMP_InputFieldWrap._m_OnScroll));
    Utils.RegisterFunc(L, -3, "ForceLabelUpdate", new lua_CSFunction(TMProTMP_InputFieldWrap._m_ForceLabelUpdate));
    Utils.RegisterFunc(L, -3, "Rebuild", new lua_CSFunction(TMProTMP_InputFieldWrap._m_Rebuild));
    Utils.RegisterFunc(L, -3, "LayoutComplete", new lua_CSFunction(TMProTMP_InputFieldWrap._m_LayoutComplete));
    Utils.RegisterFunc(L, -3, "GraphicUpdateComplete", new lua_CSFunction(TMProTMP_InputFieldWrap._m_GraphicUpdateComplete));
    Utils.RegisterFunc(L, -3, "ActivateInputField", new lua_CSFunction(TMProTMP_InputFieldWrap._m_ActivateInputField));
    Utils.RegisterFunc(L, -3, "OnSelect", new lua_CSFunction(TMProTMP_InputFieldWrap._m_OnSelect));
    Utils.RegisterFunc(L, -3, "OnPointerClick", new lua_CSFunction(TMProTMP_InputFieldWrap._m_OnPointerClick));
    Utils.RegisterFunc(L, -3, "OnControlClick", new lua_CSFunction(TMProTMP_InputFieldWrap._m_OnControlClick));
    Utils.RegisterFunc(L, -3, "ReleaseSelection", new lua_CSFunction(TMProTMP_InputFieldWrap._m_ReleaseSelection));
    Utils.RegisterFunc(L, -3, "DeactivateInputField", new lua_CSFunction(TMProTMP_InputFieldWrap._m_DeactivateInputField));
    Utils.RegisterFunc(L, -3, "OnDeselect", new lua_CSFunction(TMProTMP_InputFieldWrap._m_OnDeselect));
    Utils.RegisterFunc(L, -3, "OnSubmit", new lua_CSFunction(TMProTMP_InputFieldWrap._m_OnSubmit));
    Utils.RegisterFunc(L, -3, "CalculateLayoutInputHorizontal", new lua_CSFunction(TMProTMP_InputFieldWrap._m_CalculateLayoutInputHorizontal));
    Utils.RegisterFunc(L, -3, "CalculateLayoutInputVertical", new lua_CSFunction(TMProTMP_InputFieldWrap._m_CalculateLayoutInputVertical));
    Utils.RegisterFunc(L, -3, "SetGlobalPointSize", new lua_CSFunction(TMProTMP_InputFieldWrap._m_SetGlobalPointSize));
    Utils.RegisterFunc(L, -3, "SetGlobalFontAsset", new lua_CSFunction(TMProTMP_InputFieldWrap._m_SetGlobalFontAsset));
    Utils.RegisterFunc(L, -2, "shouldHideMobileInput", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_shouldHideMobileInput));
    Utils.RegisterFunc(L, -2, "shouldHideSoftKeyboard", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_shouldHideSoftKeyboard));
    Utils.RegisterFunc(L, -2, "text", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_text));
    Utils.RegisterFunc(L, -2, "isFocused", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_isFocused));
    Utils.RegisterFunc(L, -2, "caretBlinkRate", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_caretBlinkRate));
    Utils.RegisterFunc(L, -2, "caretWidth", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_caretWidth));
    Utils.RegisterFunc(L, -2, "textViewport", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_textViewport));
    Utils.RegisterFunc(L, -2, "textComponent", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_textComponent));
    Utils.RegisterFunc(L, -2, "placeholder", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_placeholder));
    Utils.RegisterFunc(L, -2, "verticalScrollbar", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_verticalScrollbar));
    Utils.RegisterFunc(L, -2, "scrollSensitivity", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_scrollSensitivity));
    Utils.RegisterFunc(L, -2, "caretColor", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_caretColor));
    Utils.RegisterFunc(L, -2, "customCaretColor", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_customCaretColor));
    Utils.RegisterFunc(L, -2, "selectionColor", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_selectionColor));
    Utils.RegisterFunc(L, -2, "onEndEdit", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_onEndEdit));
    Utils.RegisterFunc(L, -2, "onSubmit", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_onSubmit));
    Utils.RegisterFunc(L, -2, "onSelect", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_onSelect));
    Utils.RegisterFunc(L, -2, "onDeselect", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_onDeselect));
    Utils.RegisterFunc(L, -2, "onTextSelection", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_onTextSelection));
    Utils.RegisterFunc(L, -2, "onEndTextSelection", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_onEndTextSelection));
    Utils.RegisterFunc(L, -2, "onValueChanged", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_onValueChanged));
    Utils.RegisterFunc(L, -2, "onTouchScreenKeyboardStatusChanged", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_onTouchScreenKeyboardStatusChanged));
    Utils.RegisterFunc(L, -2, "onValidateInput", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_onValidateInput));
    Utils.RegisterFunc(L, -2, "characterLimit", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_characterLimit));
    Utils.RegisterFunc(L, -2, "pointSize", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_pointSize));
    Utils.RegisterFunc(L, -2, "fontAsset", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_fontAsset));
    Utils.RegisterFunc(L, -2, "onFocusSelectAll", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_onFocusSelectAll));
    Utils.RegisterFunc(L, -2, "resetOnDeActivation", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_resetOnDeActivation));
    Utils.RegisterFunc(L, -2, "restoreOriginalTextOnEscape", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_restoreOriginalTextOnEscape));
    Utils.RegisterFunc(L, -2, "isRichTextEditingAllowed", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_isRichTextEditingAllowed));
    Utils.RegisterFunc(L, -2, "contentType", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_contentType));
    Utils.RegisterFunc(L, -2, "lineType", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_lineType));
    Utils.RegisterFunc(L, -2, "lineLimit", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_lineLimit));
    Utils.RegisterFunc(L, -2, "inputType", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_inputType));
    Utils.RegisterFunc(L, -2, "keyboardType", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_keyboardType));
    Utils.RegisterFunc(L, -2, "characterValidation", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_characterValidation));
    Utils.RegisterFunc(L, -2, "inputValidator", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_inputValidator));
    Utils.RegisterFunc(L, -2, "readOnly", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_readOnly));
    Utils.RegisterFunc(L, -2, "richText", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_richText));
    Utils.RegisterFunc(L, -2, "multiLine", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_multiLine));
    Utils.RegisterFunc(L, -2, "asteriskChar", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_asteriskChar));
    Utils.RegisterFunc(L, -2, "wasCanceled", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_wasCanceled));
    Utils.RegisterFunc(L, -2, "caretPosition", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_caretPosition));
    Utils.RegisterFunc(L, -2, "selectionAnchorPosition", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_selectionAnchorPosition));
    Utils.RegisterFunc(L, -2, "selectionFocusPosition", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_selectionFocusPosition));
    Utils.RegisterFunc(L, -2, "stringPosition", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_stringPosition));
    Utils.RegisterFunc(L, -2, "selectionStringAnchorPosition", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_selectionStringAnchorPosition));
    Utils.RegisterFunc(L, -2, "selectionStringFocusPosition", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_selectionStringFocusPosition));
    Utils.RegisterFunc(L, -2, "minWidth", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_minWidth));
    Utils.RegisterFunc(L, -2, "preferredWidth", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_preferredWidth));
    Utils.RegisterFunc(L, -2, "flexibleWidth", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_flexibleWidth));
    Utils.RegisterFunc(L, -2, "minHeight", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_minHeight));
    Utils.RegisterFunc(L, -2, "preferredHeight", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_preferredHeight));
    Utils.RegisterFunc(L, -2, "flexibleHeight", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_flexibleHeight));
    Utils.RegisterFunc(L, -2, "layoutPriority", new lua_CSFunction(TMProTMP_InputFieldWrap._g_get_layoutPriority));
    Utils.RegisterFunc(L, -1, "shouldHideMobileInput", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_shouldHideMobileInput));
    Utils.RegisterFunc(L, -1, "shouldHideSoftKeyboard", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_shouldHideSoftKeyboard));
    Utils.RegisterFunc(L, -1, "text", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_text));
    Utils.RegisterFunc(L, -1, "caretBlinkRate", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_caretBlinkRate));
    Utils.RegisterFunc(L, -1, "caretWidth", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_caretWidth));
    Utils.RegisterFunc(L, -1, "textViewport", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_textViewport));
    Utils.RegisterFunc(L, -1, "textComponent", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_textComponent));
    Utils.RegisterFunc(L, -1, "placeholder", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_placeholder));
    Utils.RegisterFunc(L, -1, "verticalScrollbar", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_verticalScrollbar));
    Utils.RegisterFunc(L, -1, "scrollSensitivity", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_scrollSensitivity));
    Utils.RegisterFunc(L, -1, "caretColor", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_caretColor));
    Utils.RegisterFunc(L, -1, "customCaretColor", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_customCaretColor));
    Utils.RegisterFunc(L, -1, "selectionColor", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_selectionColor));
    Utils.RegisterFunc(L, -1, "onEndEdit", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_onEndEdit));
    Utils.RegisterFunc(L, -1, "onSubmit", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_onSubmit));
    Utils.RegisterFunc(L, -1, "onSelect", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_onSelect));
    Utils.RegisterFunc(L, -1, "onDeselect", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_onDeselect));
    Utils.RegisterFunc(L, -1, "onTextSelection", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_onTextSelection));
    Utils.RegisterFunc(L, -1, "onEndTextSelection", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_onEndTextSelection));
    Utils.RegisterFunc(L, -1, "onValueChanged", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_onValueChanged));
    Utils.RegisterFunc(L, -1, "onTouchScreenKeyboardStatusChanged", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_onTouchScreenKeyboardStatusChanged));
    Utils.RegisterFunc(L, -1, "onValidateInput", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_onValidateInput));
    Utils.RegisterFunc(L, -1, "characterLimit", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_characterLimit));
    Utils.RegisterFunc(L, -1, "pointSize", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_pointSize));
    Utils.RegisterFunc(L, -1, "fontAsset", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_fontAsset));
    Utils.RegisterFunc(L, -1, "onFocusSelectAll", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_onFocusSelectAll));
    Utils.RegisterFunc(L, -1, "resetOnDeActivation", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_resetOnDeActivation));
    Utils.RegisterFunc(L, -1, "restoreOriginalTextOnEscape", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_restoreOriginalTextOnEscape));
    Utils.RegisterFunc(L, -1, "isRichTextEditingAllowed", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_isRichTextEditingAllowed));
    Utils.RegisterFunc(L, -1, "contentType", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_contentType));
    Utils.RegisterFunc(L, -1, "lineType", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_lineType));
    Utils.RegisterFunc(L, -1, "lineLimit", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_lineLimit));
    Utils.RegisterFunc(L, -1, "inputType", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_inputType));
    Utils.RegisterFunc(L, -1, "keyboardType", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_keyboardType));
    Utils.RegisterFunc(L, -1, "characterValidation", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_characterValidation));
    Utils.RegisterFunc(L, -1, "inputValidator", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_inputValidator));
    Utils.RegisterFunc(L, -1, "readOnly", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_readOnly));
    Utils.RegisterFunc(L, -1, "richText", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_richText));
    Utils.RegisterFunc(L, -1, "asteriskChar", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_asteriskChar));
    Utils.RegisterFunc(L, -1, "caretPosition", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_caretPosition));
    Utils.RegisterFunc(L, -1, "selectionAnchorPosition", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_selectionAnchorPosition));
    Utils.RegisterFunc(L, -1, "selectionFocusPosition", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_selectionFocusPosition));
    Utils.RegisterFunc(L, -1, "stringPosition", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_stringPosition));
    Utils.RegisterFunc(L, -1, "selectionStringAnchorPosition", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_selectionStringAnchorPosition));
    Utils.RegisterFunc(L, -1, "selectionStringFocusPosition", new lua_CSFunction(TMProTMP_InputFieldWrap._s_set_selectionStringFocusPosition));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TMProTMP_InputFieldWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "TMPro.TMP_InputField does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTextWithoutNotify(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetTextWithoutNotify(XLua.LuaDLL.Lua.lua_tostring(L, 2));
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MoveTextEnd(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MoveTextStart(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MoveToEndOfLine(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
      bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
      int num1 = flag1 ? 1 : 0;
      int num2 = flag2 ? 1 : 0;
      csObj.MoveToEndOfLine(num1 != 0, num2 != 0);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MoveToStartOfLine(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
      bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
      int num1 = flag1 ? 1 : 0;
      int num2 = flag2 ? 1 : 0;
      csObj.MoveToStartOfLine(num1 != 0, num2 != 0);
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).OnBeginDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).OnDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).OnEndDrag((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).ProcessEvent((Event) objectTranslator.GetObject(L, 2, typeof (Event)));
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).OnUpdateSelected((BaseEventData) objectTranslator.GetObject(L, 2, typeof (BaseEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnScroll(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).OnScroll((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceLabelUpdate();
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LayoutComplete();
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GraphicUpdateComplete();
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ActivateInputField();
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).OnPointerClick((PointerEventData) objectTranslator.GetObject(L, 2, typeof (PointerEventData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnControlClick(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnControlClick();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReleaseSelection(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReleaseSelection();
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool clearSelection = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        csObj.DeactivateInputField(clearSelection);
        return 0;
      }
      if (num == 1)
      {
        csObj.DeactivateInputField();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TMP_InputField.DeactivateInputField!");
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).OnSubmit((BaseEventData) objectTranslator.GetObject(L, 2, typeof (BaseEventData)));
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputHorizontal();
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateLayoutInputVertical();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGlobalPointSize(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGlobalPointSize((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGlobalFontAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).SetGlobalFontAsset((TMP_FontAsset) objectTranslator.GetObject(L, 2, typeof (TMP_FontAsset)));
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.shouldHideMobileInput);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_shouldHideSoftKeyboard(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.shouldHideSoftKeyboard);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.caretWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_textViewport(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.textViewport);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.placeholder);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_verticalScrollbar(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.verticalScrollbar);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_scrollSensitivity(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.scrollSensitivity);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onSubmit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onSelect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onSelect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onDeselect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onDeselect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onTextSelection(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onTextSelection);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onEndTextSelection(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onEndTextSelection);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onValueChanged);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onTouchScreenKeyboardStatusChanged(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onTouchScreenKeyboardStatusChanged);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.characterLimit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pointSize(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.pointSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fontAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.fontAsset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onFocusSelectAll(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.onFocusSelectAll);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_resetOnDeActivation(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.resetOnDeActivation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_restoreOriginalTextOnEscape(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.restoreOriginalTextOnEscape);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isRichTextEditingAllowed(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isRichTextEditingAllowed);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.lineType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lineLimit(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.lineLimit);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.inputType);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.characterValidation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_inputValidator(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.inputValidator);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.readOnly);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_richText(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.richText);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.selectionFocusPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_stringPosition(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.stringPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_selectionStringAnchorPosition(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.selectionStringAnchorPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_selectionStringFocusPosition(IntPtr L)
  {
    try
    {
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.selectionStringFocusPosition);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).shouldHideMobileInput = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_shouldHideSoftKeyboard(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).shouldHideSoftKeyboard = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).text = XLua.LuaDLL.Lua.lua_tostring(L, 2);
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).caretBlinkRate = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).caretWidth = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_textViewport(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).textViewport = (RectTransform) objectTranslator.GetObject(L, 2, typeof (RectTransform));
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).textComponent = (TMP_Text) objectTranslator.GetObject(L, 2, typeof (TMP_Text));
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).placeholder = (Graphic) objectTranslator.GetObject(L, 2, typeof (Graphic));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_verticalScrollbar(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).verticalScrollbar = (Scrollbar) objectTranslator.GetObject(L, 2, typeof (Scrollbar));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_scrollSensitivity(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).scrollSensitivity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).customCaretColor = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).onEndEdit = (TMP_InputField.SubmitEvent) objectTranslator.GetObject(L, 2, typeof (TMP_InputField.SubmitEvent));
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).onSubmit = (TMP_InputField.SubmitEvent) objectTranslator.GetObject(L, 2, typeof (TMP_InputField.SubmitEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onSelect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).onSelect = (TMP_InputField.SelectionEvent) objectTranslator.GetObject(L, 2, typeof (TMP_InputField.SelectionEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onDeselect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).onDeselect = (TMP_InputField.SelectionEvent) objectTranslator.GetObject(L, 2, typeof (TMP_InputField.SelectionEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onTextSelection(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).onTextSelection = (TMP_InputField.TextSelectionEvent) objectTranslator.GetObject(L, 2, typeof (TMP_InputField.TextSelectionEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onEndTextSelection(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).onEndTextSelection = (TMP_InputField.TextSelectionEvent) objectTranslator.GetObject(L, 2, typeof (TMP_InputField.TextSelectionEvent));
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).onValueChanged = (TMP_InputField.OnChangeEvent) objectTranslator.GetObject(L, 2, typeof (TMP_InputField.OnChangeEvent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onTouchScreenKeyboardStatusChanged(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).onTouchScreenKeyboardStatusChanged = (TMP_InputField.TouchScreenKeyboardEvent) objectTranslator.GetObject(L, 2, typeof (TMP_InputField.TouchScreenKeyboardEvent));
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
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).onValidateInput = objectTranslator.GetDelegate<TMP_InputField.OnValidateInput>(L, 2);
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).characterLimit = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_pointSize(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pointSize = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fontAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).fontAsset = (TMP_FontAsset) objectTranslator.GetObject(L, 2, typeof (TMP_FontAsset));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onFocusSelectAll(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).onFocusSelectAll = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_resetOnDeActivation(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).resetOnDeActivation = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_restoreOriginalTextOnEscape(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).restoreOriginalTextOnEscape = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isRichTextEditingAllowed(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isRichTextEditingAllowed = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      TMP_InputField.ContentType v;
      objectTranslator.Get<TMP_InputField.ContentType>(L, 2, out v);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      TMP_InputField.LineType v;
      objectTranslator.Get<TMP_InputField.LineType>(L, 2, out v);
      csObj.lineType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_lineLimit(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lineLimit = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      TMP_InputField.InputType v;
      objectTranslator.Get<TMP_InputField.InputType>(L, 2, out v);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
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
      TMP_InputField csObj = (TMP_InputField) objectTranslator.FastGetCSObj(L, 1);
      TMP_InputField.CharacterValidation v;
      objectTranslator.Get<TMP_InputField.CharacterValidation>(L, 2, out v);
      csObj.characterValidation = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_inputValidator(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_InputField) objectTranslator.FastGetCSObj(L, 1)).inputValidator = (TMP_InputValidator) objectTranslator.GetObject(L, 2, typeof (TMP_InputValidator));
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).readOnly = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_richText(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).richText = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).asteriskChar = (char) XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).caretPosition = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selectionAnchorPosition = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selectionFocusPosition = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_stringPosition(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stringPosition = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_selectionStringAnchorPosition(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selectionStringAnchorPosition = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_selectionStringFocusPosition(IntPtr L)
  {
    try
    {
      ((TMP_InputField) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selectionStringFocusPosition = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
