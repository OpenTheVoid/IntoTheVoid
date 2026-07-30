// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TMProTMP_TextWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Text;
using TMPro;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TMProTMP_TextWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (TMP_Text);
    Utils.BeginObjectRegister(type, L, translator, 0, 18, 88, 66);
    Utils.RegisterFunc(L, -3, "ForceMeshUpdate", new lua_CSFunction(TMProTMP_TextWrap._m_ForceMeshUpdate));
    Utils.RegisterFunc(L, -3, "UpdateGeometry", new lua_CSFunction(TMProTMP_TextWrap._m_UpdateGeometry));
    Utils.RegisterFunc(L, -3, "UpdateVertexData", new lua_CSFunction(TMProTMP_TextWrap._m_UpdateVertexData));
    Utils.RegisterFunc(L, -3, "SetVertices", new lua_CSFunction(TMProTMP_TextWrap._m_SetVertices));
    Utils.RegisterFunc(L, -3, "UpdateMeshPadding", new lua_CSFunction(TMProTMP_TextWrap._m_UpdateMeshPadding));
    Utils.RegisterFunc(L, -3, "CrossFadeColor", new lua_CSFunction(TMProTMP_TextWrap._m_CrossFadeColor));
    Utils.RegisterFunc(L, -3, "CrossFadeAlpha", new lua_CSFunction(TMProTMP_TextWrap._m_CrossFadeAlpha));
    Utils.RegisterFunc(L, -3, "SetText", new lua_CSFunction(TMProTMP_TextWrap._m_SetText));
    Utils.RegisterFunc(L, -3, "SetCharArray", new lua_CSFunction(TMProTMP_TextWrap._m_SetCharArray));
    Utils.RegisterFunc(L, -3, "GetPreferredValues", new lua_CSFunction(TMProTMP_TextWrap._m_GetPreferredValues));
    Utils.RegisterFunc(L, -3, "GetRenderedValues", new lua_CSFunction(TMProTMP_TextWrap._m_GetRenderedValues));
    Utils.RegisterFunc(L, -3, "GetTextInfo", new lua_CSFunction(TMProTMP_TextWrap._m_GetTextInfo));
    Utils.RegisterFunc(L, -3, "ComputeMarginSize", new lua_CSFunction(TMProTMP_TextWrap._m_ComputeMarginSize));
    Utils.RegisterFunc(L, -3, "ClearMesh", new lua_CSFunction(TMProTMP_TextWrap._m_ClearMesh));
    Utils.RegisterFunc(L, -3, "GetParsedText", new lua_CSFunction(TMProTMP_TextWrap._m_GetParsedText));
    Utils.RegisterFunc(L, -3, "RgbToLabelColor", new lua_CSFunction(TMProTMP_TextWrap._m_RgbToLabelColor));
    Utils.RegisterFunc(L, -3, "ParseTMPSpriteText", new lua_CSFunction(TMProTMP_TextWrap._m_ParseTMPSpriteText));
    Utils.RegisterFunc(L, -3, "OnPreRenderText", new lua_CSFunction(TMProTMP_TextWrap._e_OnPreRenderText));
    Utils.RegisterFunc(L, -2, "text", new lua_CSFunction(TMProTMP_TextWrap._g_get_text));
    Utils.RegisterFunc(L, -2, "textPreprocessor", new lua_CSFunction(TMProTMP_TextWrap._g_get_textPreprocessor));
    Utils.RegisterFunc(L, -2, "isRightToLeftText", new lua_CSFunction(TMProTMP_TextWrap._g_get_isRightToLeftText));
    Utils.RegisterFunc(L, -2, "font", new lua_CSFunction(TMProTMP_TextWrap._g_get_font));
    Utils.RegisterFunc(L, -2, "fontSharedMaterial", new lua_CSFunction(TMProTMP_TextWrap._g_get_fontSharedMaterial));
    Utils.RegisterFunc(L, -2, "fontSharedMaterials", new lua_CSFunction(TMProTMP_TextWrap._g_get_fontSharedMaterials));
    Utils.RegisterFunc(L, -2, "fontMaterial", new lua_CSFunction(TMProTMP_TextWrap._g_get_fontMaterial));
    Utils.RegisterFunc(L, -2, "fontMaterials", new lua_CSFunction(TMProTMP_TextWrap._g_get_fontMaterials));
    Utils.RegisterFunc(L, -2, "color", new lua_CSFunction(TMProTMP_TextWrap._g_get_color));
    Utils.RegisterFunc(L, -2, "alpha", new lua_CSFunction(TMProTMP_TextWrap._g_get_alpha));
    Utils.RegisterFunc(L, -2, "enableVertexGradient", new lua_CSFunction(TMProTMP_TextWrap._g_get_enableVertexGradient));
    Utils.RegisterFunc(L, -2, "colorGradient", new lua_CSFunction(TMProTMP_TextWrap._g_get_colorGradient));
    Utils.RegisterFunc(L, -2, "colorGradientPreset", new lua_CSFunction(TMProTMP_TextWrap._g_get_colorGradientPreset));
    Utils.RegisterFunc(L, -2, "spriteAsset", new lua_CSFunction(TMProTMP_TextWrap._g_get_spriteAsset));
    Utils.RegisterFunc(L, -2, "tintAllSprites", new lua_CSFunction(TMProTMP_TextWrap._g_get_tintAllSprites));
    Utils.RegisterFunc(L, -2, "styleSheet", new lua_CSFunction(TMProTMP_TextWrap._g_get_styleSheet));
    Utils.RegisterFunc(L, -2, "textStyle", new lua_CSFunction(TMProTMP_TextWrap._g_get_textStyle));
    Utils.RegisterFunc(L, -2, "overrideColorTags", new lua_CSFunction(TMProTMP_TextWrap._g_get_overrideColorTags));
    Utils.RegisterFunc(L, -2, "faceColor", new lua_CSFunction(TMProTMP_TextWrap._g_get_faceColor));
    Utils.RegisterFunc(L, -2, "outlineColor", new lua_CSFunction(TMProTMP_TextWrap._g_get_outlineColor));
    Utils.RegisterFunc(L, -2, "outlineWidth", new lua_CSFunction(TMProTMP_TextWrap._g_get_outlineWidth));
    Utils.RegisterFunc(L, -2, "fontSize", new lua_CSFunction(TMProTMP_TextWrap._g_get_fontSize));
    Utils.RegisterFunc(L, -2, "fontWeight", new lua_CSFunction(TMProTMP_TextWrap._g_get_fontWeight));
    Utils.RegisterFunc(L, -2, "pixelsPerUnit", new lua_CSFunction(TMProTMP_TextWrap._g_get_pixelsPerUnit));
    Utils.RegisterFunc(L, -2, "enableAutoSizing", new lua_CSFunction(TMProTMP_TextWrap._g_get_enableAutoSizing));
    Utils.RegisterFunc(L, -2, "fontSizeMin", new lua_CSFunction(TMProTMP_TextWrap._g_get_fontSizeMin));
    Utils.RegisterFunc(L, -2, "fontSizeMax", new lua_CSFunction(TMProTMP_TextWrap._g_get_fontSizeMax));
    Utils.RegisterFunc(L, -2, "fontStyle", new lua_CSFunction(TMProTMP_TextWrap._g_get_fontStyle));
    Utils.RegisterFunc(L, -2, "isUsingBold", new lua_CSFunction(TMProTMP_TextWrap._g_get_isUsingBold));
    Utils.RegisterFunc(L, -2, "horizontalAlignment", new lua_CSFunction(TMProTMP_TextWrap._g_get_horizontalAlignment));
    Utils.RegisterFunc(L, -2, "verticalAlignment", new lua_CSFunction(TMProTMP_TextWrap._g_get_verticalAlignment));
    Utils.RegisterFunc(L, -2, "alignment", new lua_CSFunction(TMProTMP_TextWrap._g_get_alignment));
    Utils.RegisterFunc(L, -2, "characterSpacing", new lua_CSFunction(TMProTMP_TextWrap._g_get_characterSpacing));
    Utils.RegisterFunc(L, -2, "wordSpacing", new lua_CSFunction(TMProTMP_TextWrap._g_get_wordSpacing));
    Utils.RegisterFunc(L, -2, "lineSpacing", new lua_CSFunction(TMProTMP_TextWrap._g_get_lineSpacing));
    Utils.RegisterFunc(L, -2, "lineSpacingAdjustment", new lua_CSFunction(TMProTMP_TextWrap._g_get_lineSpacingAdjustment));
    Utils.RegisterFunc(L, -2, "paragraphSpacing", new lua_CSFunction(TMProTMP_TextWrap._g_get_paragraphSpacing));
    Utils.RegisterFunc(L, -2, "characterWidthAdjustment", new lua_CSFunction(TMProTMP_TextWrap._g_get_characterWidthAdjustment));
    Utils.RegisterFunc(L, -2, "enableWordWrapping", new lua_CSFunction(TMProTMP_TextWrap._g_get_enableWordWrapping));
    Utils.RegisterFunc(L, -2, "wordWrappingRatios", new lua_CSFunction(TMProTMP_TextWrap._g_get_wordWrappingRatios));
    Utils.RegisterFunc(L, -2, "overflowMode", new lua_CSFunction(TMProTMP_TextWrap._g_get_overflowMode));
    Utils.RegisterFunc(L, -2, "isTextOverflowing", new lua_CSFunction(TMProTMP_TextWrap._g_get_isTextOverflowing));
    Utils.RegisterFunc(L, -2, "firstOverflowCharacterIndex", new lua_CSFunction(TMProTMP_TextWrap._g_get_firstOverflowCharacterIndex));
    Utils.RegisterFunc(L, -2, "linkedTextComponent", new lua_CSFunction(TMProTMP_TextWrap._g_get_linkedTextComponent));
    Utils.RegisterFunc(L, -2, "isTextTruncated", new lua_CSFunction(TMProTMP_TextWrap._g_get_isTextTruncated));
    Utils.RegisterFunc(L, -2, "enableKerning", new lua_CSFunction(TMProTMP_TextWrap._g_get_enableKerning));
    Utils.RegisterFunc(L, -2, "extraPadding", new lua_CSFunction(TMProTMP_TextWrap._g_get_extraPadding));
    Utils.RegisterFunc(L, -2, "richText", new lua_CSFunction(TMProTMP_TextWrap._g_get_richText));
    Utils.RegisterFunc(L, -2, "parseCtrlCharacters", new lua_CSFunction(TMProTMP_TextWrap._g_get_parseCtrlCharacters));
    Utils.RegisterFunc(L, -2, "isOverlay", new lua_CSFunction(TMProTMP_TextWrap._g_get_isOverlay));
    Utils.RegisterFunc(L, -2, "isOrthographic", new lua_CSFunction(TMProTMP_TextWrap._g_get_isOrthographic));
    Utils.RegisterFunc(L, -2, "enableCulling", new lua_CSFunction(TMProTMP_TextWrap._g_get_enableCulling));
    Utils.RegisterFunc(L, -2, "ignoreVisibility", new lua_CSFunction(TMProTMP_TextWrap._g_get_ignoreVisibility));
    Utils.RegisterFunc(L, -2, "horizontalMapping", new lua_CSFunction(TMProTMP_TextWrap._g_get_horizontalMapping));
    Utils.RegisterFunc(L, -2, "verticalMapping", new lua_CSFunction(TMProTMP_TextWrap._g_get_verticalMapping));
    Utils.RegisterFunc(L, -2, "mappingUvLineOffset", new lua_CSFunction(TMProTMP_TextWrap._g_get_mappingUvLineOffset));
    Utils.RegisterFunc(L, -2, "renderMode", new lua_CSFunction(TMProTMP_TextWrap._g_get_renderMode));
    Utils.RegisterFunc(L, -2, "geometrySortingOrder", new lua_CSFunction(TMProTMP_TextWrap._g_get_geometrySortingOrder));
    Utils.RegisterFunc(L, -2, "isTextObjectScaleStatic", new lua_CSFunction(TMProTMP_TextWrap._g_get_isTextObjectScaleStatic));
    Utils.RegisterFunc(L, -2, "vertexBufferAutoSizeReduction", new lua_CSFunction(TMProTMP_TextWrap._g_get_vertexBufferAutoSizeReduction));
    Utils.RegisterFunc(L, -2, "firstVisibleCharacter", new lua_CSFunction(TMProTMP_TextWrap._g_get_firstVisibleCharacter));
    Utils.RegisterFunc(L, -2, "maxVisibleCharacters", new lua_CSFunction(TMProTMP_TextWrap._g_get_maxVisibleCharacters));
    Utils.RegisterFunc(L, -2, "maxVisibleWords", new lua_CSFunction(TMProTMP_TextWrap._g_get_maxVisibleWords));
    Utils.RegisterFunc(L, -2, "maxVisibleLines", new lua_CSFunction(TMProTMP_TextWrap._g_get_maxVisibleLines));
    Utils.RegisterFunc(L, -2, "useMaxVisibleDescender", new lua_CSFunction(TMProTMP_TextWrap._g_get_useMaxVisibleDescender));
    Utils.RegisterFunc(L, -2, "pageToDisplay", new lua_CSFunction(TMProTMP_TextWrap._g_get_pageToDisplay));
    Utils.RegisterFunc(L, -2, "margin", new lua_CSFunction(TMProTMP_TextWrap._g_get_margin));
    Utils.RegisterFunc(L, -2, "textInfo", new lua_CSFunction(TMProTMP_TextWrap._g_get_textInfo));
    Utils.RegisterFunc(L, -2, "havePropertiesChanged", new lua_CSFunction(TMProTMP_TextWrap._g_get_havePropertiesChanged));
    Utils.RegisterFunc(L, -2, "isUsingLegacyAnimationComponent", new lua_CSFunction(TMProTMP_TextWrap._g_get_isUsingLegacyAnimationComponent));
    Utils.RegisterFunc(L, -2, "transform", new lua_CSFunction(TMProTMP_TextWrap._g_get_transform));
    Utils.RegisterFunc(L, -2, "rectTransform", new lua_CSFunction(TMProTMP_TextWrap._g_get_rectTransform));
    Utils.RegisterFunc(L, -2, "autoSizeTextContainer", new lua_CSFunction(TMProTMP_TextWrap._g_get_autoSizeTextContainer));
    Utils.RegisterFunc(L, -2, "mesh", new lua_CSFunction(TMProTMP_TextWrap._g_get_mesh));
    Utils.RegisterFunc(L, -2, "isVolumetricText", new lua_CSFunction(TMProTMP_TextWrap._g_get_isVolumetricText));
    Utils.RegisterFunc(L, -2, "bounds", new lua_CSFunction(TMProTMP_TextWrap._g_get_bounds));
    Utils.RegisterFunc(L, -2, "textBounds", new lua_CSFunction(TMProTMP_TextWrap._g_get_textBounds));
    Utils.RegisterFunc(L, -2, "flexibleHeight", new lua_CSFunction(TMProTMP_TextWrap._g_get_flexibleHeight));
    Utils.RegisterFunc(L, -2, "flexibleWidth", new lua_CSFunction(TMProTMP_TextWrap._g_get_flexibleWidth));
    Utils.RegisterFunc(L, -2, "minWidth", new lua_CSFunction(TMProTMP_TextWrap._g_get_minWidth));
    Utils.RegisterFunc(L, -2, "minHeight", new lua_CSFunction(TMProTMP_TextWrap._g_get_minHeight));
    Utils.RegisterFunc(L, -2, "maxWidth", new lua_CSFunction(TMProTMP_TextWrap._g_get_maxWidth));
    Utils.RegisterFunc(L, -2, "maxHeight", new lua_CSFunction(TMProTMP_TextWrap._g_get_maxHeight));
    Utils.RegisterFunc(L, -2, "preferredWidth", new lua_CSFunction(TMProTMP_TextWrap._g_get_preferredWidth));
    Utils.RegisterFunc(L, -2, "preferredHeight", new lua_CSFunction(TMProTMP_TextWrap._g_get_preferredHeight));
    Utils.RegisterFunc(L, -2, "renderedWidth", new lua_CSFunction(TMProTMP_TextWrap._g_get_renderedWidth));
    Utils.RegisterFunc(L, -2, "renderedHeight", new lua_CSFunction(TMProTMP_TextWrap._g_get_renderedHeight));
    Utils.RegisterFunc(L, -2, "layoutPriority", new lua_CSFunction(TMProTMP_TextWrap._g_get_layoutPriority));
    Utils.RegisterFunc(L, -1, "text", new lua_CSFunction(TMProTMP_TextWrap._s_set_text));
    Utils.RegisterFunc(L, -1, "textPreprocessor", new lua_CSFunction(TMProTMP_TextWrap._s_set_textPreprocessor));
    Utils.RegisterFunc(L, -1, "isRightToLeftText", new lua_CSFunction(TMProTMP_TextWrap._s_set_isRightToLeftText));
    Utils.RegisterFunc(L, -1, "font", new lua_CSFunction(TMProTMP_TextWrap._s_set_font));
    Utils.RegisterFunc(L, -1, "fontSharedMaterial", new lua_CSFunction(TMProTMP_TextWrap._s_set_fontSharedMaterial));
    Utils.RegisterFunc(L, -1, "fontSharedMaterials", new lua_CSFunction(TMProTMP_TextWrap._s_set_fontSharedMaterials));
    Utils.RegisterFunc(L, -1, "fontMaterial", new lua_CSFunction(TMProTMP_TextWrap._s_set_fontMaterial));
    Utils.RegisterFunc(L, -1, "fontMaterials", new lua_CSFunction(TMProTMP_TextWrap._s_set_fontMaterials));
    Utils.RegisterFunc(L, -1, "color", new lua_CSFunction(TMProTMP_TextWrap._s_set_color));
    Utils.RegisterFunc(L, -1, "alpha", new lua_CSFunction(TMProTMP_TextWrap._s_set_alpha));
    Utils.RegisterFunc(L, -1, "enableVertexGradient", new lua_CSFunction(TMProTMP_TextWrap._s_set_enableVertexGradient));
    Utils.RegisterFunc(L, -1, "colorGradient", new lua_CSFunction(TMProTMP_TextWrap._s_set_colorGradient));
    Utils.RegisterFunc(L, -1, "colorGradientPreset", new lua_CSFunction(TMProTMP_TextWrap._s_set_colorGradientPreset));
    Utils.RegisterFunc(L, -1, "spriteAsset", new lua_CSFunction(TMProTMP_TextWrap._s_set_spriteAsset));
    Utils.RegisterFunc(L, -1, "tintAllSprites", new lua_CSFunction(TMProTMP_TextWrap._s_set_tintAllSprites));
    Utils.RegisterFunc(L, -1, "styleSheet", new lua_CSFunction(TMProTMP_TextWrap._s_set_styleSheet));
    Utils.RegisterFunc(L, -1, "textStyle", new lua_CSFunction(TMProTMP_TextWrap._s_set_textStyle));
    Utils.RegisterFunc(L, -1, "overrideColorTags", new lua_CSFunction(TMProTMP_TextWrap._s_set_overrideColorTags));
    Utils.RegisterFunc(L, -1, "faceColor", new lua_CSFunction(TMProTMP_TextWrap._s_set_faceColor));
    Utils.RegisterFunc(L, -1, "outlineColor", new lua_CSFunction(TMProTMP_TextWrap._s_set_outlineColor));
    Utils.RegisterFunc(L, -1, "outlineWidth", new lua_CSFunction(TMProTMP_TextWrap._s_set_outlineWidth));
    Utils.RegisterFunc(L, -1, "fontSize", new lua_CSFunction(TMProTMP_TextWrap._s_set_fontSize));
    Utils.RegisterFunc(L, -1, "fontWeight", new lua_CSFunction(TMProTMP_TextWrap._s_set_fontWeight));
    Utils.RegisterFunc(L, -1, "enableAutoSizing", new lua_CSFunction(TMProTMP_TextWrap._s_set_enableAutoSizing));
    Utils.RegisterFunc(L, -1, "fontSizeMin", new lua_CSFunction(TMProTMP_TextWrap._s_set_fontSizeMin));
    Utils.RegisterFunc(L, -1, "fontSizeMax", new lua_CSFunction(TMProTMP_TextWrap._s_set_fontSizeMax));
    Utils.RegisterFunc(L, -1, "fontStyle", new lua_CSFunction(TMProTMP_TextWrap._s_set_fontStyle));
    Utils.RegisterFunc(L, -1, "horizontalAlignment", new lua_CSFunction(TMProTMP_TextWrap._s_set_horizontalAlignment));
    Utils.RegisterFunc(L, -1, "verticalAlignment", new lua_CSFunction(TMProTMP_TextWrap._s_set_verticalAlignment));
    Utils.RegisterFunc(L, -1, "alignment", new lua_CSFunction(TMProTMP_TextWrap._s_set_alignment));
    Utils.RegisterFunc(L, -1, "characterSpacing", new lua_CSFunction(TMProTMP_TextWrap._s_set_characterSpacing));
    Utils.RegisterFunc(L, -1, "wordSpacing", new lua_CSFunction(TMProTMP_TextWrap._s_set_wordSpacing));
    Utils.RegisterFunc(L, -1, "lineSpacing", new lua_CSFunction(TMProTMP_TextWrap._s_set_lineSpacing));
    Utils.RegisterFunc(L, -1, "lineSpacingAdjustment", new lua_CSFunction(TMProTMP_TextWrap._s_set_lineSpacingAdjustment));
    Utils.RegisterFunc(L, -1, "paragraphSpacing", new lua_CSFunction(TMProTMP_TextWrap._s_set_paragraphSpacing));
    Utils.RegisterFunc(L, -1, "characterWidthAdjustment", new lua_CSFunction(TMProTMP_TextWrap._s_set_characterWidthAdjustment));
    Utils.RegisterFunc(L, -1, "enableWordWrapping", new lua_CSFunction(TMProTMP_TextWrap._s_set_enableWordWrapping));
    Utils.RegisterFunc(L, -1, "wordWrappingRatios", new lua_CSFunction(TMProTMP_TextWrap._s_set_wordWrappingRatios));
    Utils.RegisterFunc(L, -1, "overflowMode", new lua_CSFunction(TMProTMP_TextWrap._s_set_overflowMode));
    Utils.RegisterFunc(L, -1, "linkedTextComponent", new lua_CSFunction(TMProTMP_TextWrap._s_set_linkedTextComponent));
    Utils.RegisterFunc(L, -1, "enableKerning", new lua_CSFunction(TMProTMP_TextWrap._s_set_enableKerning));
    Utils.RegisterFunc(L, -1, "extraPadding", new lua_CSFunction(TMProTMP_TextWrap._s_set_extraPadding));
    Utils.RegisterFunc(L, -1, "richText", new lua_CSFunction(TMProTMP_TextWrap._s_set_richText));
    Utils.RegisterFunc(L, -1, "parseCtrlCharacters", new lua_CSFunction(TMProTMP_TextWrap._s_set_parseCtrlCharacters));
    Utils.RegisterFunc(L, -1, "isOverlay", new lua_CSFunction(TMProTMP_TextWrap._s_set_isOverlay));
    Utils.RegisterFunc(L, -1, "isOrthographic", new lua_CSFunction(TMProTMP_TextWrap._s_set_isOrthographic));
    Utils.RegisterFunc(L, -1, "enableCulling", new lua_CSFunction(TMProTMP_TextWrap._s_set_enableCulling));
    Utils.RegisterFunc(L, -1, "ignoreVisibility", new lua_CSFunction(TMProTMP_TextWrap._s_set_ignoreVisibility));
    Utils.RegisterFunc(L, -1, "horizontalMapping", new lua_CSFunction(TMProTMP_TextWrap._s_set_horizontalMapping));
    Utils.RegisterFunc(L, -1, "verticalMapping", new lua_CSFunction(TMProTMP_TextWrap._s_set_verticalMapping));
    Utils.RegisterFunc(L, -1, "mappingUvLineOffset", new lua_CSFunction(TMProTMP_TextWrap._s_set_mappingUvLineOffset));
    Utils.RegisterFunc(L, -1, "renderMode", new lua_CSFunction(TMProTMP_TextWrap._s_set_renderMode));
    Utils.RegisterFunc(L, -1, "geometrySortingOrder", new lua_CSFunction(TMProTMP_TextWrap._s_set_geometrySortingOrder));
    Utils.RegisterFunc(L, -1, "isTextObjectScaleStatic", new lua_CSFunction(TMProTMP_TextWrap._s_set_isTextObjectScaleStatic));
    Utils.RegisterFunc(L, -1, "vertexBufferAutoSizeReduction", new lua_CSFunction(TMProTMP_TextWrap._s_set_vertexBufferAutoSizeReduction));
    Utils.RegisterFunc(L, -1, "firstVisibleCharacter", new lua_CSFunction(TMProTMP_TextWrap._s_set_firstVisibleCharacter));
    Utils.RegisterFunc(L, -1, "maxVisibleCharacters", new lua_CSFunction(TMProTMP_TextWrap._s_set_maxVisibleCharacters));
    Utils.RegisterFunc(L, -1, "maxVisibleWords", new lua_CSFunction(TMProTMP_TextWrap._s_set_maxVisibleWords));
    Utils.RegisterFunc(L, -1, "maxVisibleLines", new lua_CSFunction(TMProTMP_TextWrap._s_set_maxVisibleLines));
    Utils.RegisterFunc(L, -1, "useMaxVisibleDescender", new lua_CSFunction(TMProTMP_TextWrap._s_set_useMaxVisibleDescender));
    Utils.RegisterFunc(L, -1, "pageToDisplay", new lua_CSFunction(TMProTMP_TextWrap._s_set_pageToDisplay));
    Utils.RegisterFunc(L, -1, "margin", new lua_CSFunction(TMProTMP_TextWrap._s_set_margin));
    Utils.RegisterFunc(L, -1, "havePropertiesChanged", new lua_CSFunction(TMProTMP_TextWrap._s_set_havePropertiesChanged));
    Utils.RegisterFunc(L, -1, "isUsingLegacyAnimationComponent", new lua_CSFunction(TMProTMP_TextWrap._s_set_isUsingLegacyAnimationComponent));
    Utils.RegisterFunc(L, -1, "autoSizeTextContainer", new lua_CSFunction(TMProTMP_TextWrap._s_set_autoSizeTextContainer));
    Utils.RegisterFunc(L, -1, "isVolumetricText", new lua_CSFunction(TMProTMP_TextWrap._s_set_isVolumetricText));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TMProTMP_TextWrap.__CreateInstance), 3, 0, 0);
    Utils.RegisterFunc(L, -4, "OnFontAssetRequest", new lua_CSFunction(TMProTMP_TextWrap._e_OnFontAssetRequest));
    Utils.RegisterFunc(L, -4, "OnSpriteAssetRequest", new lua_CSFunction(TMProTMP_TextWrap._e_OnSpriteAssetRequest));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "TMPro.TMP_Text does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ForceMeshUpdate(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
        csObj.ForceMeshUpdate(ignoreActiveState);
        return 0;
      }
      if (num == 1)
      {
        csObj.ForceMeshUpdate();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TMP_Text.ForceMeshUpdate!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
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

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateVertexData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TMP_Text.UpdateVertexData!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetVertices(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).SetVertices((Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[])));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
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

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CrossFadeColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      bool ignoreTimeScale = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
      bool useAlpha = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
      csObj.CrossFadeColor(val, duration, ignoreTimeScale, useAlpha);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CrossFadeAlpha(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
      double alpha = (double) num1;
      double duration = (double) num2;
      int num3 = flag ? 1 : 0;
      csObj.CrossFadeAlpha((float) alpha, (float) duration, num3 != 0);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetText(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && objectTranslator.Assignable<StringBuilder>(L, 2))
      {
        StringBuilder sourceText = (StringBuilder) objectTranslator.GetObject(L, 2, typeof (StringBuilder));
        csObj.SetText(sourceText);
        return 0;
      }
      if (num1 == 2 && objectTranslator.Assignable<char[]>(L, 2))
      {
        char[] sourceText = (char[]) objectTranslator.GetObject(L, 2, typeof (char[]));
        csObj.SetText(sourceText);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string sourceText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        bool syncTextInputBox = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.SetText(sourceText, syncTextInputBox);
        return 0;
      }
      if (num1 == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string sourceText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        csObj.SetText(sourceText);
        return 0;
      }
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string sourceText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.SetText(sourceText, num2);
        return 0;
      }
      if (num1 == 4 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        string sourceText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        csObj.SetText(sourceText, num3, num4);
        return 0;
      }
      if (num1 == 4 && objectTranslator.Assignable<char[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        char[] sourceText = (char[]) objectTranslator.GetObject(L, 2, typeof (char[]));
        int start = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int length = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        csObj.SetText(sourceText, start, length);
        return 0;
      }
      if (num1 == 5 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        string sourceText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num6 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        csObj.SetText(sourceText, num5, num6, num7);
        return 0;
      }
      if (num1 == 6 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        string sourceText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        csObj.SetText(sourceText, num8, num9, num10, num11);
        return 0;
      }
      if (num1 == 7 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        string sourceText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num13 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num15 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 7);
        csObj.SetText(sourceText, num12, num13, num14, num15, num16);
        return 0;
      }
      if (num1 == 8 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8))
      {
        string sourceText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num19 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 7);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 8);
        csObj.SetText(sourceText, num17, num18, num19, num20, num21, num22);
        return 0;
      }
      if (num1 == 9 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 9))
      {
        string sourceText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        float num23 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num24 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        float num25 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        float num26 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        float num27 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 7);
        float num28 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 8);
        float num29 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 9);
        csObj.SetText(sourceText, num23, num24, num25, num26, num27, num28, num29);
        return 0;
      }
      if (num1 == 10)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_37;
        }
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
                        string sourceText = XLua.LuaDLL.Lua.lua_tostring(L, 2);
                        float num30 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                        float num31 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                        float num32 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                        float num33 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
                        float num34 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 7);
                        float num35 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 8);
                        float num36 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 9);
                        float num37 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 10);
                        csObj.SetText(sourceText, num30, num31, num32, num33, num34, num35, num36, num37);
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
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_37:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TMP_Text.SetText!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCharArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<char[]>(L, 2))
      {
        char[] sourceText = (char[]) objectTranslator.GetObject(L, 2, typeof (char[]));
        csObj.SetCharArray(sourceText);
        return 0;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<char[]>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              char[] sourceText = (char[]) objectTranslator.GetObject(L, 2, typeof (char[]));
              int start = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              int length = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
              csObj.SetCharArray(sourceText, start, length);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TMP_Text.SetCharArray!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPreferredValues(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        Vector2 preferredValues = csObj.GetPreferredValues();
        objectTranslator.PushUnityEngineVector2(L, preferredValues);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float width = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float height = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Vector2 preferredValues = csObj.GetPreferredValues(width, height);
        objectTranslator.PushUnityEngineVector2(L, preferredValues);
        return 1;
      }
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        string text = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Vector2 preferredValues = csObj.GetPreferredValues(text);
        objectTranslator.PushUnityEngineVector2(L, preferredValues);
        return 1;
      }
      if (num == 4)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_13;
        }
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
          {
            string text = XLua.LuaDLL.Lua.lua_tostring(L, 2);
            float width = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            float height = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
            Vector2 preferredValues = csObj.GetPreferredValues(text, width, height);
            objectTranslator.PushUnityEngineVector2(L, preferredValues);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_13:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TMP_Text.GetPreferredValues!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRenderedValues(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Vector2 renderedValues1 = csObj.GetRenderedValues();
          objectTranslator.PushUnityEngineVector2(L, renderedValues1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool onlyVisibleCharacters = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Vector2 renderedValues2 = csObj.GetRenderedValues(onlyVisibleCharacters);
            objectTranslator.PushUnityEngineVector2(L, renderedValues2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TMP_Text.GetRenderedValues!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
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

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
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

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearMesh(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.ClearMesh();
          return 0;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool uploadGeometry = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            csObj.ClearMesh(uploadGeometry);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TMP_Text.ClearMesh!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetParsedText(IntPtr L)
  {
    try
    {
      string parsedText = ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetParsedText();
      XLua.LuaDLL.Lua.lua_pushstring(L, parsedText);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RgbToLabelColor(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RgbToLabelColor(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ParseTMPSpriteText(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ParseTMPSpriteText(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_text(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.text);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_textPreprocessor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, (object) csObj.textPreprocessor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isRightToLeftText(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isRightToLeftText);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_font(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.font);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fontSharedMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.fontSharedMaterial);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fontSharedMaterials(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.fontSharedMaterials);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fontMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.fontMaterial);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fontMaterials(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.fontMaterials);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_color(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineColor(L, csObj.color);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_alpha(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.alpha);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_enableVertexGradient(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.enableVertexGradient);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_colorGradient(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.colorGradient);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_colorGradientPreset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.colorGradientPreset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_spriteAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.spriteAsset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_tintAllSprites(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.tintAllSprites);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_styleSheet(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.styleSheet);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_textStyle(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.textStyle);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_overrideColorTags(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.overrideColorTags);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_faceColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.faceColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_outlineColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.outlineColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_outlineWidth(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.outlineWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fontSize(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.fontSize);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fontWeight(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.fontWeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pixelsPerUnit(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.pixelsPerUnit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_enableAutoSizing(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.enableAutoSizing);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fontSizeMin(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.fontSizeMin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fontSizeMax(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.fontSizeMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fontStyle(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.fontStyle);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isUsingBold(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isUsingBold);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_horizontalAlignment(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.horizontalAlignment);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_verticalAlignment(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.verticalAlignment);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_alignment(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.alignment);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_characterSpacing(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.characterSpacing);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_wordSpacing(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.wordSpacing);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lineSpacing(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.lineSpacing);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lineSpacingAdjustment(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.lineSpacingAdjustment);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_paragraphSpacing(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.paragraphSpacing);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_characterWidthAdjustment(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.characterWidthAdjustment);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_enableWordWrapping(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.enableWordWrapping);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_wordWrappingRatios(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.wordWrappingRatios);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_overflowMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.overflowMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isTextOverflowing(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isTextOverflowing);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_firstOverflowCharacterIndex(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.firstOverflowCharacterIndex);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_linkedTextComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.linkedTextComponent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isTextTruncated(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isTextTruncated);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_enableKerning(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.enableKerning);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_extraPadding(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.extraPadding);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_richText(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.richText);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_parseCtrlCharacters(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.parseCtrlCharacters);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isOverlay(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isOverlay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isOrthographic(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isOrthographic);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_enableCulling(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.enableCulling);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ignoreVisibility(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ignoreVisibility);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_horizontalMapping(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.horizontalMapping);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_verticalMapping(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.verticalMapping);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mappingUvLineOffset(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.mappingUvLineOffset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.renderMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_geometrySortingOrder(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.geometrySortingOrder);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isTextObjectScaleStatic(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isTextObjectScaleStatic);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_vertexBufferAutoSizeReduction(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.vertexBufferAutoSizeReduction);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_firstVisibleCharacter(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.firstVisibleCharacter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maxVisibleCharacters(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.maxVisibleCharacters);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maxVisibleWords(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.maxVisibleWords);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maxVisibleLines(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.maxVisibleLines);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useMaxVisibleDescender(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.useMaxVisibleDescender);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_pageToDisplay(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.pageToDisplay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_margin(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector4(L, csObj.margin);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_textInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.textInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_havePropertiesChanged(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.havePropertiesChanged);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isUsingLegacyAnimationComponent(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isUsingLegacyAnimationComponent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_transform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.transform);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rectTransform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.rectTransform);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_autoSizeTextContainer(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.autoSizeTextContainer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_mesh(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.mesh);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isVolumetricText(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isVolumetricText);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_bounds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineBounds(L, csObj.bounds);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_textBounds(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineBounds(L, csObj.textBounds);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flexibleHeight(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.flexibleHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_flexibleWidth(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.flexibleWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minWidth(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_minHeight(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.minHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maxWidth(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.maxWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maxHeight(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.maxHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_preferredWidth(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.preferredWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_preferredHeight(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.preferredHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderedWidth(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.renderedWidth);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_renderedHeight(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.renderedHeight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_layoutPriority(IntPtr L)
  {
    try
    {
      TMP_Text csObj = (TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.layoutPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_text(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).text = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_textPreprocessor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).textPreprocessor = (ITextPreprocessor) objectTranslator.GetObject(L, 2, typeof (ITextPreprocessor));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isRightToLeftText(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isRightToLeftText = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_font(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).font = (TMP_FontAsset) objectTranslator.GetObject(L, 2, typeof (TMP_FontAsset));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fontSharedMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).fontSharedMaterial = (Material) objectTranslator.GetObject(L, 2, typeof (Material));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fontSharedMaterials(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).fontSharedMaterials = (Material[]) objectTranslator.GetObject(L, 2, typeof (Material[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fontMaterial(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).fontMaterial = (Material) objectTranslator.GetObject(L, 2, typeof (Material));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fontMaterials(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).fontMaterials = (Material[]) objectTranslator.GetObject(L, 2, typeof (Material[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_color(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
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

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_alpha(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).alpha = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_enableVertexGradient(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableVertexGradient = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_colorGradient(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      VertexGradient v;
      objectTranslator.Get<VertexGradient>(L, 2, out v);
      csObj.colorGradient = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_colorGradientPreset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).colorGradientPreset = (TMP_ColorGradient) objectTranslator.GetObject(L, 2, typeof (TMP_ColorGradient));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_spriteAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).spriteAsset = (TMP_SpriteAsset) objectTranslator.GetObject(L, 2, typeof (TMP_SpriteAsset));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_tintAllSprites(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).tintAllSprites = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_styleSheet(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).styleSheet = (TMP_StyleSheet) objectTranslator.GetObject(L, 2, typeof (TMP_StyleSheet));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_textStyle(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).textStyle = (TMP_Style) objectTranslator.GetObject(L, 2, typeof (TMP_Style));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_overrideColorTags(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).overrideColorTags = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_faceColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      Color32 v;
      objectTranslator.Get<Color32>(L, 2, out v);
      csObj.faceColor = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_outlineColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      Color32 v;
      objectTranslator.Get<Color32>(L, 2, out v);
      csObj.outlineColor = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_outlineWidth(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).outlineWidth = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fontSize(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fontSize = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fontWeight(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      FontWeight v;
      objectTranslator.Get<FontWeight>(L, 2, out v);
      csObj.fontWeight = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_enableAutoSizing(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableAutoSizing = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fontSizeMin(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fontSizeMin = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fontSizeMax(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fontSizeMax = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fontStyle(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      FontStyles v;
      objectTranslator.Get<FontStyles>(L, 2, out v);
      csObj.fontStyle = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_horizontalAlignment(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      HorizontalAlignmentOptions v;
      objectTranslator.Get<HorizontalAlignmentOptions>(L, 2, out v);
      csObj.horizontalAlignment = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_verticalAlignment(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      VerticalAlignmentOptions v;
      objectTranslator.Get<VerticalAlignmentOptions>(L, 2, out v);
      csObj.verticalAlignment = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_alignment(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      TextAlignmentOptions v;
      objectTranslator.Get<TextAlignmentOptions>(L, 2, out v);
      csObj.alignment = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_characterSpacing(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).characterSpacing = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_wordSpacing(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).wordSpacing = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_lineSpacing(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lineSpacing = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_lineSpacingAdjustment(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lineSpacingAdjustment = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_paragraphSpacing(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).paragraphSpacing = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_characterWidthAdjustment(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).characterWidthAdjustment = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_enableWordWrapping(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableWordWrapping = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_wordWrappingRatios(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).wordWrappingRatios = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_overflowMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      TextOverflowModes v;
      objectTranslator.Get<TextOverflowModes>(L, 2, out v);
      csObj.overflowMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_linkedTextComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((TMP_Text) objectTranslator.FastGetCSObj(L, 1)).linkedTextComponent = (TMP_Text) objectTranslator.GetObject(L, 2, typeof (TMP_Text));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_enableKerning(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableKerning = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_extraPadding(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).extraPadding = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_richText(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).richText = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_parseCtrlCharacters(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).parseCtrlCharacters = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isOverlay(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isOverlay = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isOrthographic(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isOrthographic = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_enableCulling(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableCulling = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ignoreVisibility(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ignoreVisibility = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_horizontalMapping(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      TextureMappingOptions v;
      objectTranslator.Get<TextureMappingOptions>(L, 2, out v);
      csObj.horizontalMapping = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_verticalMapping(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      TextureMappingOptions v;
      objectTranslator.Get<TextureMappingOptions>(L, 2, out v);
      csObj.verticalMapping = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_mappingUvLineOffset(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mappingUvLineOffset = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_renderMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      TextRenderFlags v;
      objectTranslator.Get<TextRenderFlags>(L, 2, out v);
      csObj.renderMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_geometrySortingOrder(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      VertexSortingOrder v;
      objectTranslator.Get<VertexSortingOrder>(L, 2, out v);
      csObj.geometrySortingOrder = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isTextObjectScaleStatic(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isTextObjectScaleStatic = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_vertexBufferAutoSizeReduction(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).vertexBufferAutoSizeReduction = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_firstVisibleCharacter(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).firstVisibleCharacter = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_maxVisibleCharacters(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxVisibleCharacters = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_maxVisibleWords(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxVisibleWords = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_maxVisibleLines(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxVisibleLines = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useMaxVisibleDescender(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useMaxVisibleDescender = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_pageToDisplay(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).pageToDisplay = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_margin(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
      Vector4 val;
      objectTranslator.Get(L, 2, out val);
      csObj.margin = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_havePropertiesChanged(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).havePropertiesChanged = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isUsingLegacyAnimationComponent(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isUsingLegacyAnimationComponent = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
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

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isVolumetricText(IntPtr L)
  {
    try
    {
      ((TMP_Text) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isVolumetricText = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OnPreRenderText(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      TMP_Text csObj = (TMP_Text) objectTranslator.FastGetCSObj(L, 1);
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
    XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TMP_Text.OnPreRenderText!");
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OnFontAssetRequest(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      IntPtr L1 = L;
      Func<int, string, TMP_FontAsset> func = objectTranslator.GetDelegate<Func<int, string, TMP_FontAsset>>(L1, 2);
      if (func == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#2 need System.Func<int, string, TMPro.TMP_FontAsset>!");
      if (num == 2 && XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "+"))
      {
        TMP_Text.OnFontAssetRequest += func;
        return 0;
      }
      if (num == 2)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "-"))
        {
          TMP_Text.OnFontAssetRequest -= func;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TMP_Text.OnFontAssetRequest!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OnSpriteAssetRequest(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      IntPtr L1 = L;
      Func<int, string, TMP_SpriteAsset> func = objectTranslator.GetDelegate<Func<int, string, TMP_SpriteAsset>>(L1, 2);
      if (func == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#2 need System.Func<int, string, TMPro.TMP_SpriteAsset>!");
      if (num == 2 && XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "+"))
      {
        TMP_Text.OnSpriteAssetRequest += func;
        return 0;
      }
      if (num == 2)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "-"))
        {
          TMP_Text.OnSpriteAssetRequest -= func;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TMPro.TMP_Text.OnSpriteAssetRequest!");
  }
}
