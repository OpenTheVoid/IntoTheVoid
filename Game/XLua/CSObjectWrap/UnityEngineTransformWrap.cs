// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineTransformWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.UI;
using Coffee.UIExtensions;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using SuperScrollView;
using System;
using System.Collections;
using TMPro;
using TPS.UI;
using UI.ThreeDimensional;
using UnityEngine;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineTransformWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Transform);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 94, 19, 13);
    XLua.Utils.RegisterFunc(L, -3, "SetParent", new lua_CSFunction(UnityEngineTransformWrap._m_SetParent));
    XLua.Utils.RegisterFunc(L, -3, "SetPositionAndRotation", new lua_CSFunction(UnityEngineTransformWrap._m_SetPositionAndRotation));
    XLua.Utils.RegisterFunc(L, -3, "SetLocalPositionAndRotation", new lua_CSFunction(UnityEngineTransformWrap._m_SetLocalPositionAndRotation));
    XLua.Utils.RegisterFunc(L, -3, "GetPositionAndRotation", new lua_CSFunction(UnityEngineTransformWrap._m_GetPositionAndRotation));
    XLua.Utils.RegisterFunc(L, -3, "GetLocalPositionAndRotation", new lua_CSFunction(UnityEngineTransformWrap._m_GetLocalPositionAndRotation));
    XLua.Utils.RegisterFunc(L, -3, "Translate", new lua_CSFunction(UnityEngineTransformWrap._m_Translate));
    XLua.Utils.RegisterFunc(L, -3, "Rotate", new lua_CSFunction(UnityEngineTransformWrap._m_Rotate));
    XLua.Utils.RegisterFunc(L, -3, "RotateAround", new lua_CSFunction(UnityEngineTransformWrap._m_RotateAround));
    XLua.Utils.RegisterFunc(L, -3, "LookAt", new lua_CSFunction(UnityEngineTransformWrap._m_LookAt));
    XLua.Utils.RegisterFunc(L, -3, "TransformDirection", new lua_CSFunction(UnityEngineTransformWrap._m_TransformDirection));
    XLua.Utils.RegisterFunc(L, -3, "InverseTransformDirection", new lua_CSFunction(UnityEngineTransformWrap._m_InverseTransformDirection));
    XLua.Utils.RegisterFunc(L, -3, "TransformVector", new lua_CSFunction(UnityEngineTransformWrap._m_TransformVector));
    XLua.Utils.RegisterFunc(L, -3, "InverseTransformVector", new lua_CSFunction(UnityEngineTransformWrap._m_InverseTransformVector));
    XLua.Utils.RegisterFunc(L, -3, "TransformPoint", new lua_CSFunction(UnityEngineTransformWrap._m_TransformPoint));
    XLua.Utils.RegisterFunc(L, -3, "InverseTransformPoint", new lua_CSFunction(UnityEngineTransformWrap._m_InverseTransformPoint));
    XLua.Utils.RegisterFunc(L, -3, "DetachChildren", new lua_CSFunction(UnityEngineTransformWrap._m_DetachChildren));
    XLua.Utils.RegisterFunc(L, -3, "SetAsFirstSibling", new lua_CSFunction(UnityEngineTransformWrap._m_SetAsFirstSibling));
    XLua.Utils.RegisterFunc(L, -3, "SetAsLastSibling", new lua_CSFunction(UnityEngineTransformWrap._m_SetAsLastSibling));
    XLua.Utils.RegisterFunc(L, -3, "SetSiblingIndex", new lua_CSFunction(UnityEngineTransformWrap._m_SetSiblingIndex));
    XLua.Utils.RegisterFunc(L, -3, "GetSiblingIndex", new lua_CSFunction(UnityEngineTransformWrap._m_GetSiblingIndex));
    XLua.Utils.RegisterFunc(L, -3, "Find", new lua_CSFunction(UnityEngineTransformWrap._m_Find));
    XLua.Utils.RegisterFunc(L, -3, "IsChildOf", new lua_CSFunction(UnityEngineTransformWrap._m_IsChildOf));
    XLua.Utils.RegisterFunc(L, -3, "GetEnumerator", new lua_CSFunction(UnityEngineTransformWrap._m_GetEnumerator));
    XLua.Utils.RegisterFunc(L, -3, "GetChild", new lua_CSFunction(UnityEngineTransformWrap._m_GetChild));
    XLua.Utils.RegisterFunc(L, -3, "SetTransScale", new lua_CSFunction(UnityEngineTransformWrap._m_SetTransScale));
    XLua.Utils.RegisterFunc(L, -3, "SetChildScale", new lua_CSFunction(UnityEngineTransformWrap._m_SetChildScale));
    XLua.Utils.RegisterFunc(L, -3, "VIsZero", new lua_CSFunction(UnityEngineTransformWrap._m_VIsZero));
    XLua.Utils.RegisterFunc(L, -3, "SetLocalPosition", new lua_CSFunction(UnityEngineTransformWrap._m_SetLocalPosition));
    XLua.Utils.RegisterFunc(L, -3, "SetPosition", new lua_CSFunction(UnityEngineTransformWrap._m_SetPosition));
    XLua.Utils.RegisterFunc(L, -3, "GetPosition", new lua_CSFunction(UnityEngineTransformWrap._m_GetPosition));
    XLua.Utils.RegisterFunc(L, -3, "GetLocalPosition", new lua_CSFunction(UnityEngineTransformWrap._m_GetLocalPosition));
    XLua.Utils.RegisterFunc(L, -3, "SetAncPosition", new lua_CSFunction(UnityEngineTransformWrap._m_SetAncPosition));
    XLua.Utils.RegisterFunc(L, -3, "GetRectWeidth", new lua_CSFunction(UnityEngineTransformWrap._m_GetRectWeidth));
    XLua.Utils.RegisterFunc(L, -3, "GetRectHeight", new lua_CSFunction(UnityEngineTransformWrap._m_GetRectHeight));
    XLua.Utils.RegisterFunc(L, -3, "GetTransformPoint", new lua_CSFunction(UnityEngineTransformWrap._m_GetTransformPoint));
    XLua.Utils.RegisterFunc(L, -3, "SetForceRebuildLayout", new lua_CSFunction(UnityEngineTransformWrap._m_SetForceRebuildLayout));
    XLua.Utils.RegisterFunc(L, -3, "SafeSetSibling", new lua_CSFunction(UnityEngineTransformWrap._m_SafeSetSibling));
    XLua.Utils.RegisterFunc(L, -3, "SafeSetSiblingFromLast", new lua_CSFunction(UnityEngineTransformWrap._m_SafeSetSiblingFromLast));
    XLua.Utils.RegisterFunc(L, -3, "FindGameObject", new lua_CSFunction(UnityEngineTransformWrap._m_FindGameObject));
    XLua.Utils.RegisterFunc(L, -3, "FindTransform", new lua_CSFunction(UnityEngineTransformWrap._m_FindTransform));
    XLua.Utils.RegisterFunc(L, -3, "FindRectTransform", new lua_CSFunction(UnityEngineTransformWrap._m_FindRectTransform));
    XLua.Utils.RegisterFunc(L, -3, "FindUIParticle", new lua_CSFunction(UnityEngineTransformWrap._m_FindUIParticle));
    XLua.Utils.RegisterFunc(L, -3, "FindButton", new lua_CSFunction(UnityEngineTransformWrap._m_FindButton));
    XLua.Utils.RegisterFunc(L, -3, "FindCustomButton", new lua_CSFunction(UnityEngineTransformWrap._m_FindCustomButton));
    XLua.Utils.RegisterFunc(L, -3, "FindCanvasGroup", new lua_CSFunction(UnityEngineTransformWrap._m_FindCanvasGroup));
    XLua.Utils.RegisterFunc(L, -3, "FindUIPicoButton", new lua_CSFunction(UnityEngineTransformWrap._m_FindUIPicoButton));
    XLua.Utils.RegisterFunc(L, -3, "FindImage", new lua_CSFunction(UnityEngineTransformWrap._m_FindImage));
    XLua.Utils.RegisterFunc(L, -3, "FindRawImage", new lua_CSFunction(UnityEngineTransformWrap._m_FindRawImage));
    XLua.Utils.RegisterFunc(L, -3, "FindSlider", new lua_CSFunction(UnityEngineTransformWrap._m_FindSlider));
    XLua.Utils.RegisterFunc(L, -3, "FindTMP_Text", new lua_CSFunction(UnityEngineTransformWrap._m_FindTMP_Text));
    XLua.Utils.RegisterFunc(L, -3, "FindText", new lua_CSFunction(UnityEngineTransformWrap._m_FindText));
    XLua.Utils.RegisterFunc(L, -3, "FindToggle", new lua_CSFunction(UnityEngineTransformWrap._m_FindToggle));
    XLua.Utils.RegisterFunc(L, -3, "FindTMP_InputField", new lua_CSFunction(UnityEngineTransformWrap._m_FindTMP_InputField));
    XLua.Utils.RegisterFunc(L, -3, "FindUIObject3D", new lua_CSFunction(UnityEngineTransformWrap._m_FindUIObject3D));
    XLua.Utils.RegisterFunc(L, -3, "FindLoopListView2", new lua_CSFunction(UnityEngineTransformWrap._m_FindLoopListView2));
    XLua.Utils.RegisterFunc(L, -3, "FindUIToggleSwitch", new lua_CSFunction(UnityEngineTransformWrap._m_FindUIToggleSwitch));
    XLua.Utils.RegisterFunc(L, -3, "FindLongPress", new lua_CSFunction(UnityEngineTransformWrap._m_FindLongPress));
    XLua.Utils.RegisterFunc(L, -3, "FindDragAcceptor", new lua_CSFunction(UnityEngineTransformWrap._m_FindDragAcceptor));
    XLua.Utils.RegisterFunc(L, -3, "FindDragMoveAcceptor", new lua_CSFunction(UnityEngineTransformWrap._m_FindDragMoveAcceptor));
    XLua.Utils.RegisterFunc(L, -3, "FindComponent", new lua_CSFunction(UnityEngineTransformWrap._m_FindComponent));
    XLua.Utils.RegisterFunc(L, -3, "GetOrAddComponent", new lua_CSFunction(UnityEngineTransformWrap._m_GetOrAddComponent));
    XLua.Utils.RegisterFunc(L, -3, "DOMove", new lua_CSFunction(UnityEngineTransformWrap._m_DOMove));
    XLua.Utils.RegisterFunc(L, -3, "DOMoveX", new lua_CSFunction(UnityEngineTransformWrap._m_DOMoveX));
    XLua.Utils.RegisterFunc(L, -3, "DOMoveY", new lua_CSFunction(UnityEngineTransformWrap._m_DOMoveY));
    XLua.Utils.RegisterFunc(L, -3, "DOMoveZ", new lua_CSFunction(UnityEngineTransformWrap._m_DOMoveZ));
    XLua.Utils.RegisterFunc(L, -3, "DOLocalMove", new lua_CSFunction(UnityEngineTransformWrap._m_DOLocalMove));
    XLua.Utils.RegisterFunc(L, -3, "DOLocalMoveX", new lua_CSFunction(UnityEngineTransformWrap._m_DOLocalMoveX));
    XLua.Utils.RegisterFunc(L, -3, "DOLocalMoveY", new lua_CSFunction(UnityEngineTransformWrap._m_DOLocalMoveY));
    XLua.Utils.RegisterFunc(L, -3, "DOLocalMoveZ", new lua_CSFunction(UnityEngineTransformWrap._m_DOLocalMoveZ));
    XLua.Utils.RegisterFunc(L, -3, "DORotate", new lua_CSFunction(UnityEngineTransformWrap._m_DORotate));
    XLua.Utils.RegisterFunc(L, -3, "DORotateQuaternion", new lua_CSFunction(UnityEngineTransformWrap._m_DORotateQuaternion));
    XLua.Utils.RegisterFunc(L, -3, "DOLocalRotate", new lua_CSFunction(UnityEngineTransformWrap._m_DOLocalRotate));
    XLua.Utils.RegisterFunc(L, -3, "DOLocalRotateQuaternion", new lua_CSFunction(UnityEngineTransformWrap._m_DOLocalRotateQuaternion));
    XLua.Utils.RegisterFunc(L, -3, "DOScale", new lua_CSFunction(UnityEngineTransformWrap._m_DOScale));
    XLua.Utils.RegisterFunc(L, -3, "DOScaleX", new lua_CSFunction(UnityEngineTransformWrap._m_DOScaleX));
    XLua.Utils.RegisterFunc(L, -3, "DOScaleY", new lua_CSFunction(UnityEngineTransformWrap._m_DOScaleY));
    XLua.Utils.RegisterFunc(L, -3, "DOScaleZ", new lua_CSFunction(UnityEngineTransformWrap._m_DOScaleZ));
    XLua.Utils.RegisterFunc(L, -3, "DOLookAt", new lua_CSFunction(UnityEngineTransformWrap._m_DOLookAt));
    XLua.Utils.RegisterFunc(L, -3, "DOPunchPosition", new lua_CSFunction(UnityEngineTransformWrap._m_DOPunchPosition));
    XLua.Utils.RegisterFunc(L, -3, "DOPunchScale", new lua_CSFunction(UnityEngineTransformWrap._m_DOPunchScale));
    XLua.Utils.RegisterFunc(L, -3, "DOPunchRotation", new lua_CSFunction(UnityEngineTransformWrap._m_DOPunchRotation));
    XLua.Utils.RegisterFunc(L, -3, "DOShakePosition", new lua_CSFunction(UnityEngineTransformWrap._m_DOShakePosition));
    XLua.Utils.RegisterFunc(L, -3, "DOShakeRotation", new lua_CSFunction(UnityEngineTransformWrap._m_DOShakeRotation));
    XLua.Utils.RegisterFunc(L, -3, "DOShakeScale", new lua_CSFunction(UnityEngineTransformWrap._m_DOShakeScale));
    XLua.Utils.RegisterFunc(L, -3, "DOJump", new lua_CSFunction(UnityEngineTransformWrap._m_DOJump));
    XLua.Utils.RegisterFunc(L, -3, "DOLocalJump", new lua_CSFunction(UnityEngineTransformWrap._m_DOLocalJump));
    XLua.Utils.RegisterFunc(L, -3, "DOPath", new lua_CSFunction(UnityEngineTransformWrap._m_DOPath));
    XLua.Utils.RegisterFunc(L, -3, "DOLocalPath", new lua_CSFunction(UnityEngineTransformWrap._m_DOLocalPath));
    XLua.Utils.RegisterFunc(L, -3, "DOBlendableMoveBy", new lua_CSFunction(UnityEngineTransformWrap._m_DOBlendableMoveBy));
    XLua.Utils.RegisterFunc(L, -3, "DOBlendableLocalMoveBy", new lua_CSFunction(UnityEngineTransformWrap._m_DOBlendableLocalMoveBy));
    XLua.Utils.RegisterFunc(L, -3, "DOBlendableRotateBy", new lua_CSFunction(UnityEngineTransformWrap._m_DOBlendableRotateBy));
    XLua.Utils.RegisterFunc(L, -3, "DOBlendableLocalRotateBy", new lua_CSFunction(UnityEngineTransformWrap._m_DOBlendableLocalRotateBy));
    XLua.Utils.RegisterFunc(L, -3, "DOBlendablePunchRotation", new lua_CSFunction(UnityEngineTransformWrap._m_DOBlendablePunchRotation));
    XLua.Utils.RegisterFunc(L, -3, "DOBlendableScaleBy", new lua_CSFunction(UnityEngineTransformWrap._m_DOBlendableScaleBy));
    XLua.Utils.RegisterFunc(L, -2, "position", new lua_CSFunction(UnityEngineTransformWrap._g_get_position));
    XLua.Utils.RegisterFunc(L, -2, "localPosition", new lua_CSFunction(UnityEngineTransformWrap._g_get_localPosition));
    XLua.Utils.RegisterFunc(L, -2, "eulerAngles", new lua_CSFunction(UnityEngineTransformWrap._g_get_eulerAngles));
    XLua.Utils.RegisterFunc(L, -2, "localEulerAngles", new lua_CSFunction(UnityEngineTransformWrap._g_get_localEulerAngles));
    XLua.Utils.RegisterFunc(L, -2, "right", new lua_CSFunction(UnityEngineTransformWrap._g_get_right));
    XLua.Utils.RegisterFunc(L, -2, "up", new lua_CSFunction(UnityEngineTransformWrap._g_get_up));
    XLua.Utils.RegisterFunc(L, -2, "forward", new lua_CSFunction(UnityEngineTransformWrap._g_get_forward));
    XLua.Utils.RegisterFunc(L, -2, "rotation", new lua_CSFunction(UnityEngineTransformWrap._g_get_rotation));
    XLua.Utils.RegisterFunc(L, -2, "localRotation", new lua_CSFunction(UnityEngineTransformWrap._g_get_localRotation));
    XLua.Utils.RegisterFunc(L, -2, "localScale", new lua_CSFunction(UnityEngineTransformWrap._g_get_localScale));
    XLua.Utils.RegisterFunc(L, -2, "parent", new lua_CSFunction(UnityEngineTransformWrap._g_get_parent));
    XLua.Utils.RegisterFunc(L, -2, "worldToLocalMatrix", new lua_CSFunction(UnityEngineTransformWrap._g_get_worldToLocalMatrix));
    XLua.Utils.RegisterFunc(L, -2, "localToWorldMatrix", new lua_CSFunction(UnityEngineTransformWrap._g_get_localToWorldMatrix));
    XLua.Utils.RegisterFunc(L, -2, "root", new lua_CSFunction(UnityEngineTransformWrap._g_get_root));
    XLua.Utils.RegisterFunc(L, -2, "childCount", new lua_CSFunction(UnityEngineTransformWrap._g_get_childCount));
    XLua.Utils.RegisterFunc(L, -2, "lossyScale", new lua_CSFunction(UnityEngineTransformWrap._g_get_lossyScale));
    XLua.Utils.RegisterFunc(L, -2, "hasChanged", new lua_CSFunction(UnityEngineTransformWrap._g_get_hasChanged));
    XLua.Utils.RegisterFunc(L, -2, "hierarchyCapacity", new lua_CSFunction(UnityEngineTransformWrap._g_get_hierarchyCapacity));
    XLua.Utils.RegisterFunc(L, -2, "hierarchyCount", new lua_CSFunction(UnityEngineTransformWrap._g_get_hierarchyCount));
    XLua.Utils.RegisterFunc(L, -1, "position", new lua_CSFunction(UnityEngineTransformWrap._s_set_position));
    XLua.Utils.RegisterFunc(L, -1, "localPosition", new lua_CSFunction(UnityEngineTransformWrap._s_set_localPosition));
    XLua.Utils.RegisterFunc(L, -1, "eulerAngles", new lua_CSFunction(UnityEngineTransformWrap._s_set_eulerAngles));
    XLua.Utils.RegisterFunc(L, -1, "localEulerAngles", new lua_CSFunction(UnityEngineTransformWrap._s_set_localEulerAngles));
    XLua.Utils.RegisterFunc(L, -1, "right", new lua_CSFunction(UnityEngineTransformWrap._s_set_right));
    XLua.Utils.RegisterFunc(L, -1, "up", new lua_CSFunction(UnityEngineTransformWrap._s_set_up));
    XLua.Utils.RegisterFunc(L, -1, "forward", new lua_CSFunction(UnityEngineTransformWrap._s_set_forward));
    XLua.Utils.RegisterFunc(L, -1, "rotation", new lua_CSFunction(UnityEngineTransformWrap._s_set_rotation));
    XLua.Utils.RegisterFunc(L, -1, "localRotation", new lua_CSFunction(UnityEngineTransformWrap._s_set_localRotation));
    XLua.Utils.RegisterFunc(L, -1, "localScale", new lua_CSFunction(UnityEngineTransformWrap._s_set_localScale));
    XLua.Utils.RegisterFunc(L, -1, "parent", new lua_CSFunction(UnityEngineTransformWrap._s_set_parent));
    XLua.Utils.RegisterFunc(L, -1, "hasChanged", new lua_CSFunction(UnityEngineTransformWrap._s_set_hasChanged));
    XLua.Utils.RegisterFunc(L, -1, "hierarchyCapacity", new lua_CSFunction(UnityEngineTransformWrap._s_set_hierarchyCapacity));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineTransformWrap.__CreateInstance), 1, 0, 0);
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.Transform does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetParent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Transform>(L, 2))
      {
        Transform p = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
        csObj.SetParent(p);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Transform>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Transform parent = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
            bool worldPositionStays = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            csObj.SetParent(parent, worldPositionStays);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.SetParent!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPositionAndRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val1;
      objectTranslator.Get(L, 2, out val1);
      Quaternion val2;
      objectTranslator.Get(L, 3, out val2);
      csObj.SetPositionAndRotation(val1, val2);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLocalPositionAndRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val1;
      objectTranslator.Get(L, 2, out val1);
      Quaternion val2;
      objectTranslator.Get(L, 3, out val2);
      csObj.SetLocalPositionAndRotation(val1, val2);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPositionAndRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 position;
      Quaternion rotation;
      ((Transform) objectTranslator.FastGetCSObj(L, 1)).GetPositionAndRotation(out position, out rotation);
      objectTranslator.PushUnityEngineVector3(L, position);
      objectTranslator.PushUnityEngineQuaternion(L, rotation);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLocalPositionAndRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 localPosition;
      Quaternion localRotation;
      ((Transform) objectTranslator.FastGetCSObj(L, 1)).GetLocalPositionAndRotation(out localPosition, out localRotation);
      objectTranslator.PushUnityEngineVector3(L, localPosition);
      objectTranslator.PushUnityEngineQuaternion(L, localRotation);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Translate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        csObj.Translate(x, y, z);
        return 0;
      }
      if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        csObj.Translate(val);
        return 0;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<Space>(L, 5))
      {
        float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Space v;
        objectTranslator.Get<Space>(L, 5, out v);
        csObj.Translate(x, y, z, v);
        return 0;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<Transform>(L, 5))
      {
        float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Transform relativeTo = (Transform) objectTranslator.GetObject(L, 5, typeof (Transform));
        csObj.Translate(x, y, z, relativeTo);
        return 0;
      }
      if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Space>(L, 3))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        Space v;
        objectTranslator.Get<Space>(L, 3, out v);
        csObj.Translate(val, v);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          if (objectTranslator.Assignable<Transform>(L, 3))
          {
            Vector3 val;
            objectTranslator.Get(L, 2, out val);
            Transform relativeTo = (Transform) objectTranslator.GetObject(L, 3, typeof (Transform));
            csObj.Translate(val, relativeTo);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.Translate!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Rotate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float xAngle = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float yAngle = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float zAngle = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        csObj.Rotate(xAngle, yAngle, zAngle);
        return 0;
      }
      if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        csObj.Rotate(val);
        return 0;
      }
      if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float angle = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        csObj.Rotate(val, angle);
        return 0;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<Space>(L, 5))
      {
        float xAngle = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float yAngle = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float zAngle = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Space v;
        objectTranslator.Get<Space>(L, 5, out v);
        csObj.Rotate(xAngle, yAngle, zAngle, v);
        return 0;
      }
      if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Space>(L, 3))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        Space v;
        objectTranslator.Get<Space>(L, 3, out v);
        csObj.Rotate(val, v);
        return 0;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (objectTranslator.Assignable<Space>(L, 4))
            {
              Vector3 val;
              objectTranslator.Get(L, 2, out val);
              float angle = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
              Space v;
              objectTranslator.Get<Space>(L, 4, out v);
              csObj.Rotate(val, angle, v);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.Rotate!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RotateAround(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val1;
      objectTranslator.Get(L, 2, out val1);
      Vector3 val2;
      objectTranslator.Get(L, 3, out val2);
      float angle = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      csObj.RotateAround(val1, val2, angle);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LookAt(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Transform>(L, 2))
      {
        Transform target = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
        csObj.LookAt(target);
        return 0;
      }
      if (num == 2 && objectTranslator.Assignable<Vector3>(L, 2))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        csObj.LookAt(val);
        return 0;
      }
      if (num == 3 && objectTranslator.Assignable<Transform>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3))
      {
        Transform target = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        csObj.LookAt(target, val);
        return 0;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          if (objectTranslator.Assignable<Vector3>(L, 3))
          {
            Vector3 val1;
            objectTranslator.Get(L, 2, out val1);
            Vector3 val2;
            objectTranslator.Get(L, 3, out val2);
            csObj.LookAt(val1, val2);
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.LookAt!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TransformDirection(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3 val = csObj.TransformDirection(x, y, z);
        objectTranslator.PushUnityEngineVector3(L, val);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val1;
          objectTranslator.Get(L, 2, out val1);
          Vector3 val2 = csObj.TransformDirection(val1);
          objectTranslator.PushUnityEngineVector3(L, val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.TransformDirection!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InverseTransformDirection(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3 val = csObj.InverseTransformDirection(x, y, z);
        objectTranslator.PushUnityEngineVector3(L, val);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val1;
          objectTranslator.Get(L, 2, out val1);
          Vector3 val2 = csObj.InverseTransformDirection(val1);
          objectTranslator.PushUnityEngineVector3(L, val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.InverseTransformDirection!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TransformVector(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3 val = csObj.TransformVector(x, y, z);
        objectTranslator.PushUnityEngineVector3(L, val);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val1;
          objectTranslator.Get(L, 2, out val1);
          Vector3 val2 = csObj.TransformVector(val1);
          objectTranslator.PushUnityEngineVector3(L, val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.TransformVector!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InverseTransformVector(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3 val = csObj.InverseTransformVector(x, y, z);
        objectTranslator.PushUnityEngineVector3(L, val);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val1;
          objectTranslator.Get(L, 2, out val1);
          Vector3 val2 = csObj.InverseTransformVector(val1);
          objectTranslator.PushUnityEngineVector3(L, val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.InverseTransformVector!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TransformPoint(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3 val = csObj.TransformPoint(x, y, z);
        objectTranslator.PushUnityEngineVector3(L, val);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val1;
          objectTranslator.Get(L, 2, out val1);
          Vector3 val2 = csObj.TransformPoint(val1);
          objectTranslator.PushUnityEngineVector3(L, val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.TransformPoint!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InverseTransformPoint(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        Vector3 val = csObj.InverseTransformPoint(x, y, z);
        objectTranslator.PushUnityEngineVector3(L, val);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          Vector3 val1;
          objectTranslator.Get(L, 2, out val1);
          Vector3 val2 = csObj.InverseTransformPoint(val1);
          objectTranslator.PushUnityEngineVector3(L, val2);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.InverseTransformPoint!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DetachChildren(IntPtr L)
  {
    try
    {
      ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DetachChildren();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAsFirstSibling(IntPtr L)
  {
    try
    {
      ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAsFirstSibling();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAsLastSibling(IntPtr L)
  {
    try
    {
      ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAsLastSibling();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSiblingIndex(IntPtr L)
  {
    try
    {
      ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetSiblingIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSiblingIndex(IntPtr L)
  {
    try
    {
      int siblingIndex = ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSiblingIndex();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, siblingIndex);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Find(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform o = ((Transform) objectTranslator.FastGetCSObj(L, 1)).Find(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsChildOf(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((Transform) objectTranslator.FastGetCSObj(L, 1)).IsChildOf((Transform) objectTranslator.GetObject(L, 2, typeof (Transform)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEnumerator(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IEnumerator enumerator = ((Transform) objectTranslator.FastGetCSObj(L, 1)).GetEnumerator();
      objectTranslator.PushAny(L, (object) enumerator);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetChild(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform child = ((Transform) objectTranslator.FastGetCSObj(L, 1)).GetChild(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) child);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTransScale(IntPtr L)
  {
    try
    {
      Transform csObj = (Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        bool recursion = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        csObj.SetTransScale(x, y, z, recursion);
        return 0;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              float x = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
              float y = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
              float z = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
              csObj.SetTransScale(x, y, z);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.SetTransScale!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetChildScale(IntPtr L)
  {
    try
    {
      Transform csObj = (Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      int childIndex = num1;
      double x = (double) num2;
      double y = (double) num3;
      double z = (double) num4;
      csObj.SetChildScale(childIndex, (float) x, (float) y, (float) z);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_VIsZero(IntPtr L)
  {
    try
    {
      bool stackPos = ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).VIsZero();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLocalPosition(IntPtr L)
  {
    try
    {
      Transform csObj = (Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      double x = (double) num1;
      double y = (double) num2;
      double z = (double) num3;
      csObj.SetLocalPosition((float) x, (float) y, (float) z);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPosition(IntPtr L)
  {
    try
    {
      Transform csObj = (Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      double x = (double) num1;
      double y = (double) num2;
      double z = (double) num3;
      csObj.SetPosition((float) x, (float) y, (float) z);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPosition(IntPtr L)
  {
    try
    {
      float x;
      float y;
      float z;
      ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPosition(out x, out y, out z);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) x);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) y);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) z);
      return 3;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLocalPosition(IntPtr L)
  {
    try
    {
      float x;
      float y;
      float z;
      ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLocalPosition(out x, out y, out z);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) x);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) y);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) z);
      return 3;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAncPosition(IntPtr L)
  {
    try
    {
      Transform csObj = (Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      double x = (double) num1;
      double y = (double) num2;
      double z = (double) num3;
      csObj.SetAncPosition((float) x, (float) y, (float) z);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRectWeidth(IntPtr L)
  {
    try
    {
      float rectWeidth = ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRectWeidth();
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) rectWeidth);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRectHeight(IntPtr L)
  {
    try
    {
      float rectHeight = ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRectHeight();
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) rectHeight);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTransformPoint(IntPtr L)
  {
    try
    {
      Transform csObj = (Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      double x = (double) num1;
      double y = (double) num2;
      double z = (double) num3;
      float stackPos1 = 0;
      ref float local1 = ref stackPos1;
      float stackPos2 = 0;
      ref float local2 = ref stackPos2;
      float stackPos3 = 0;
      ref float local3 = ref stackPos3;
      csObj.GetTransformPoint((float) x, (float) y, (float) z, out local1, out local2, out local3);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos3);
      return 3;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetForceRebuildLayout(IntPtr L)
  {
    try
    {
      ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetForceRebuildLayout();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SafeSetSibling(IntPtr L)
  {
    try
    {
      ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SafeSetSibling(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SafeSetSiblingFromLast(IntPtr L)
  {
    try
    {
      ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SafeSetSiblingFromLast(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindGameObject(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject gameObject = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindGameObject(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) gameObject);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindTransform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform transform = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindTransform(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) transform);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindRectTransform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RectTransform rectTransform = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindRectTransform(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) rectTransform);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindUIParticle(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIParticle uiParticle = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindUIParticle(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) uiParticle);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindButton(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Button button = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindButton(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) button);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindCustomButton(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UICustomButton customButton = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindCustomButton(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) customButton);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindCanvasGroup(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CanvasGroup canvasGroup = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindCanvasGroup(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) canvasGroup);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindUIPicoButton(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIPicoButton uiPicoButton = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindUIPicoButton(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) uiPicoButton);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindImage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image image = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindImage(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) image);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindRawImage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RawImage rawImage = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindRawImage(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) rawImage);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindSlider(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Slider slider = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindSlider(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) slider);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindTMP_Text(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_Text tmpText = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindTMP_Text(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) tmpText);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindText(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Text text = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindText(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) text);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindToggle(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Toggle toggle = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindToggle(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) toggle);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindTMP_InputField(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TMP_InputField tmpInputField = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindTMP_InputField(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) tmpInputField);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindUIObject3D(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIObject3DBase uiObject3D = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindUIObject3D(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) uiObject3D);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindLoopListView2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LoopListView2 loopListView2 = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindLoopListView2(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) loopListView2);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindUIToggleSwitch(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIToggleSwitch uiToggleSwitch = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindUIToggleSwitch(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) uiToggleSwitch);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindLongPress(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LongPressAcceptor longPress = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindLongPress(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) longPress);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindDragAcceptor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragAcceptor dragAcceptor = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindDragAcceptor(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) dragAcceptor);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindDragMoveAcceptor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DragMoveComponent dragMoveAcceptor = ((Transform) objectTranslator.FastGetCSObj(L, 1)).FindDragMoveAcceptor(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) dragMoveAcceptor);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
      string path = str1;
      string compName = str2;
      Component component = csObj.FindComponent(path, compName);
      objectTranslator.Push(L, (object) component);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOrAddComponent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Component orAddComponent = ((Transform) objectTranslator.FastGetCSObj(L, 1)).GetOrAddComponent(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      objectTranslator.Push(L, (object) orAddComponent);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOMove(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOMove(csObj, val, duration, snapping);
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
            TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOMove(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOMove!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOMoveX(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOMoveX(csObj, endValue, duration, snapping);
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
            TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOMoveX(csObj, endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOMoveX!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOMoveY(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOMoveY(csObj, endValue, duration, snapping);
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
            TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOMoveY(csObj, endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOMoveY!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOMoveZ(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOMoveZ(csObj, endValue, duration, snapping);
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
            TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOMoveZ(csObj, endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOMoveZ!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOLocalMove(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOLocalMove(csObj, val, duration, snapping);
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
            TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOLocalMove(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOLocalMove!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOLocalMoveX(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOLocalMoveX(csObj, endValue, duration, snapping);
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
            TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOLocalMoveX(csObj, endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOLocalMoveX!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOLocalMoveY(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOLocalMoveY(csObj, endValue, duration, snapping);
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
            TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOLocalMoveY(csObj, endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOLocalMoveY!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOLocalMoveZ(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOLocalMoveZ(csObj, endValue, duration, snapping);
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
            TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOLocalMoveZ(csObj, endValue, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOLocalMoveZ!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORotate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<RotateMode>(L, 4))
      {
        Vector3 val1;
        objectTranslator.Get(L, 2, out val1);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        RotateMode val2;
        objectTranslator.Get(L, 4, out val2);
        TweenerCore<Quaternion, Vector3, QuaternionOptions> o = ShortcutExtensions.DORotate(csObj, val1, duration, val2);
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
            TweenerCore<Quaternion, Vector3, QuaternionOptions> o = ShortcutExtensions.DORotate(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DORotate!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORotateQuaternion(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Quaternion val;
      objectTranslator.Get(L, 2, out val);
      float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      TweenerCore<Quaternion, Quaternion, NoOptions> o = ShortcutExtensions.DORotateQuaternion(csObj, val, duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOLocalRotate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<RotateMode>(L, 4))
      {
        Vector3 val1;
        objectTranslator.Get(L, 2, out val1);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        RotateMode val2;
        objectTranslator.Get(L, 4, out val2);
        TweenerCore<Quaternion, Vector3, QuaternionOptions> o = ShortcutExtensions.DOLocalRotate(csObj, val1, duration, val2);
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
            TweenerCore<Quaternion, Vector3, QuaternionOptions> o = ShortcutExtensions.DOLocalRotate(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOLocalRotate!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOLocalRotateQuaternion(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Quaternion val;
      objectTranslator.Get(L, 2, out val);
      float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      TweenerCore<Quaternion, Quaternion, NoOptions> o = ShortcutExtensions.DOLocalRotateQuaternion(csObj, val, duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOScale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float endValue = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOScale(csObj, endValue, duration);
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
            TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOScale(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOScale!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOScaleX(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double endValue = (double) num1;
      double duration = (double) num2;
      TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOScaleX(csObj, (float) endValue, (float) duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOScaleY(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double endValue = (double) num1;
      double duration = (double) num2;
      TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOScaleY(csObj, (float) endValue, (float) duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOScaleZ(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double endValue = (double) num1;
      double duration = (double) num2;
      TweenerCore<Vector3, Vector3, VectorOptions> o = ShortcutExtensions.DOScaleZ(csObj, (float) endValue, (float) duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOLookAt(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<AxisConstraint>(L, 4) && objectTranslator.Assignable<Vector3?>(L, 5))
      {
        Vector3 val1;
        objectTranslator.Get(L, 2, out val1);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        AxisConstraint val2;
        objectTranslator.Get(L, 4, out val2);
        Vector3? v;
        objectTranslator.Get<Vector3?>(L, 5, out v);
        Tweener o = ShortcutExtensions.DOLookAt(csObj, val1, duration, val2, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<AxisConstraint>(L, 4))
      {
        Vector3 val3;
        objectTranslator.Get(L, 2, out val3);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        AxisConstraint val4;
        objectTranslator.Get(L, 4, out val4);
        Tweener o = ShortcutExtensions.DOLookAt(csObj, val3, duration, val4);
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
            Tweener o = ShortcutExtensions.DOLookAt(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOLookAt!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPunchPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float elasticity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Tweener o = ShortcutExtensions.DOPunchPosition(csObj, val, duration, vibrato, elasticity, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float elasticity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = ShortcutExtensions.DOPunchPosition(csObj, val, duration, vibrato, elasticity);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = ShortcutExtensions.DOPunchPosition(csObj, val, duration, vibrato);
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
            Tweener o = ShortcutExtensions.DOPunchPosition(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOPunchPosition!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPunchScale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float elasticity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = ShortcutExtensions.DOPunchScale(csObj, val, duration, vibrato, elasticity);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = ShortcutExtensions.DOPunchScale(csObj, val, duration, vibrato);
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
            Tweener o = ShortcutExtensions.DOPunchScale(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOPunchScale!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPunchRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float elasticity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = ShortcutExtensions.DOPunchRotation(csObj, val, duration, vibrato, elasticity);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = ShortcutExtensions.DOPunchRotation(csObj, val, duration, vibrato);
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
            Tweener o = ShortcutExtensions.DOPunchRotation(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOPunchRotation!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOShakePosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        bool fadeOut = XLua.LuaDLL.Lua.lua_toboolean(L, 7);
        Tweener o = ShortcutExtensions.DOShakePosition(csObj, duration, strength, vibrato, randomness, snapping, fadeOut);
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
        Tweener o = ShortcutExtensions.DOShakePosition(csObj, duration, strength, vibrato, randomness, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = ShortcutExtensions.DOShakePosition(csObj, duration, strength, vibrato, randomness);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = ShortcutExtensions.DOShakePosition(csObj, duration, strength, vibrato);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Tweener o = ShortcutExtensions.DOShakePosition(csObj, duration, strength);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Tweener o = ShortcutExtensions.DOShakePosition(csObj, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        bool fadeOut = XLua.LuaDLL.Lua.lua_toboolean(L, 7);
        Tweener o = ShortcutExtensions.DOShakePosition(csObj, duration, val, vibrato, randomness, snapping, fadeOut);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Tweener o = ShortcutExtensions.DOShakePosition(csObj, duration, val, vibrato, randomness, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = ShortcutExtensions.DOShakePosition(csObj, duration, val, vibrato, randomness);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = ShortcutExtensions.DOShakePosition(csObj, duration, val, vibrato);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<Vector3>(L, 3))
          {
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            Vector3 val;
            objectTranslator.Get(L, 3, out val);
            Tweener o = ShortcutExtensions.DOShakePosition(csObj, duration, val);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOShakePosition!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOShakeRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool fadeOut = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Tweener o = ShortcutExtensions.DOShakeRotation(csObj, duration, strength, vibrato, randomness, fadeOut);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = ShortcutExtensions.DOShakeRotation(csObj, duration, strength, vibrato, randomness);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = ShortcutExtensions.DOShakeRotation(csObj, duration, strength, vibrato);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Tweener o = ShortcutExtensions.DOShakeRotation(csObj, duration, strength);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Tweener o = ShortcutExtensions.DOShakeRotation(csObj, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool fadeOut = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Tweener o = ShortcutExtensions.DOShakeRotation(csObj, duration, val, vibrato, randomness, fadeOut);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = ShortcutExtensions.DOShakeRotation(csObj, duration, val, vibrato, randomness);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = ShortcutExtensions.DOShakeRotation(csObj, duration, val, vibrato);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<Vector3>(L, 3))
          {
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            Vector3 val;
            objectTranslator.Get(L, 3, out val);
            Tweener o = ShortcutExtensions.DOShakeRotation(csObj, duration, val);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOShakeRotation!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOShakeScale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool fadeOut = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Tweener o = ShortcutExtensions.DOShakeScale(csObj, duration, strength, vibrato, randomness, fadeOut);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = ShortcutExtensions.DOShakeScale(csObj, duration, strength, vibrato, randomness);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = ShortcutExtensions.DOShakeScale(csObj, duration, strength, vibrato);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float strength = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Tweener o = ShortcutExtensions.DOShakeScale(csObj, duration, strength);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Tweener o = ShortcutExtensions.DOShakeScale(csObj, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool fadeOut = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Tweener o = ShortcutExtensions.DOShakeScale(csObj, duration, val, vibrato, randomness, fadeOut);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float randomness = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = ShortcutExtensions.DOShakeScale(csObj, duration, val, vibrato, randomness);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = ShortcutExtensions.DOShakeScale(csObj, duration, val, vibrato);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<Vector3>(L, 3))
          {
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
            Vector3 val;
            objectTranslator.Get(L, 3, out val);
            Tweener o = ShortcutExtensions.DOShakeScale(csObj, duration, val);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOShakeScale!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOJump(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float jumpPower = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int numJumps = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Sequence o = ShortcutExtensions.DOJump(csObj, val, jumpPower, numJumps, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                Vector3 val;
                objectTranslator.Get(L, 2, out val);
                float jumpPower = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                int numJumps = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                Sequence o = ShortcutExtensions.DOJump(csObj, val, jumpPower, numJumps, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOJump!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOLocalJump(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 6 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float jumpPower = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int numJumps = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        Sequence o = ShortcutExtensions.DOLocalJump(csObj, val, jumpPower, numJumps, duration, snapping);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5)
      {
        if (objectTranslator.Assignable<Vector3>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                Vector3 val;
                objectTranslator.Get(L, 2, out val);
                float jumpPower = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                int numJumps = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
                Sequence o = ShortcutExtensions.DOLocalJump(csObj, val, jumpPower, numJumps, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOLocalJump!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPath(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Path>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<PathMode>(L, 4))
      {
        Path path = (Path) objectTranslator.GetObject(L, 2, typeof (Path));
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        PathMode val;
        objectTranslator.Get(L, 4, out val);
        TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOPath(csObj, path, duration, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<Path>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Path path = (Path) objectTranslator.GetObject(L, 2, typeof (Path));
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOPath(csObj, path, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 7 && objectTranslator.Assignable<Vector3[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<DG.Tweening.PathType>(L, 4) && objectTranslator.Assignable<PathMode>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<Color?>(L, 7))
      {
        Vector3[] path = (Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[]));
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        DG.Tweening.PathType val1;
        objectTranslator.Get(L, 4, out val1);
        PathMode val2;
        objectTranslator.Get(L, 5, out val2);
        int resolution = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        Color? v;
        objectTranslator.Get<Color?>(L, 7, out v);
        TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOPath(csObj, path, duration, val1, val2, resolution, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 6 && objectTranslator.Assignable<Vector3[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<DG.Tweening.PathType>(L, 4) && objectTranslator.Assignable<PathMode>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        Vector3[] path = (Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[]));
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        DG.Tweening.PathType val3;
        objectTranslator.Get(L, 4, out val3);
        PathMode val4;
        objectTranslator.Get(L, 5, out val4);
        int resolution = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOPath(csObj, path, duration, val3, val4, resolution);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && objectTranslator.Assignable<Vector3[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<DG.Tweening.PathType>(L, 4) && objectTranslator.Assignable<PathMode>(L, 5))
      {
        Vector3[] path = (Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[]));
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        DG.Tweening.PathType val5;
        objectTranslator.Get(L, 4, out val5);
        PathMode val6;
        objectTranslator.Get(L, 5, out val6);
        TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOPath(csObj, path, duration, val5, val6);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Vector3[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<DG.Tweening.PathType>(L, 4))
      {
        Vector3[] path = (Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[]));
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        DG.Tweening.PathType val;
        objectTranslator.Get(L, 4, out val);
        TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOPath(csObj, path, duration, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector3[]>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector3[] path = (Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[]));
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOPath(csObj, path, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOPath!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOLocalPath(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Path>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<PathMode>(L, 4))
      {
        Path path = (Path) objectTranslator.GetObject(L, 2, typeof (Path));
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        PathMode val;
        objectTranslator.Get(L, 4, out val);
        TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOLocalPath(csObj, path, duration, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<Path>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Path path = (Path) objectTranslator.GetObject(L, 2, typeof (Path));
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOLocalPath(csObj, path, duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 7 && objectTranslator.Assignable<Vector3[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<DG.Tweening.PathType>(L, 4) && objectTranslator.Assignable<PathMode>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<Color?>(L, 7))
      {
        Vector3[] path = (Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[]));
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        DG.Tweening.PathType val1;
        objectTranslator.Get(L, 4, out val1);
        PathMode val2;
        objectTranslator.Get(L, 5, out val2);
        int resolution = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        Color? v;
        objectTranslator.Get<Color?>(L, 7, out v);
        TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOLocalPath(csObj, path, duration, val1, val2, resolution, v);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 6 && objectTranslator.Assignable<Vector3[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<DG.Tweening.PathType>(L, 4) && objectTranslator.Assignable<PathMode>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        Vector3[] path = (Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[]));
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        DG.Tweening.PathType val3;
        objectTranslator.Get(L, 4, out val3);
        PathMode val4;
        objectTranslator.Get(L, 5, out val4);
        int resolution = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOLocalPath(csObj, path, duration, val3, val4, resolution);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 5 && objectTranslator.Assignable<Vector3[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<DG.Tweening.PathType>(L, 4) && objectTranslator.Assignable<PathMode>(L, 5))
      {
        Vector3[] path = (Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[]));
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        DG.Tweening.PathType val5;
        objectTranslator.Get(L, 4, out val5);
        PathMode val6;
        objectTranslator.Get(L, 5, out val6);
        TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOLocalPath(csObj, path, duration, val5, val6);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Vector3[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<DG.Tweening.PathType>(L, 4))
      {
        Vector3[] path = (Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[]));
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        DG.Tweening.PathType val;
        objectTranslator.Get(L, 4, out val);
        TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOLocalPath(csObj, path, duration, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<Vector3[]>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            Vector3[] path = (Vector3[]) objectTranslator.GetObject(L, 2, typeof (Vector3[]));
            float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
            TweenerCore<Vector3, Path, PathOptions> o = ShortcutExtensions.DOLocalPath(csObj, path, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOLocalPath!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOBlendableMoveBy(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        Tweener o = ShortcutExtensions.DOBlendableMoveBy(csObj, val, duration, snapping);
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
            Tweener o = ShortcutExtensions.DOBlendableMoveBy(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOBlendableMoveBy!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOBlendableLocalMoveBy(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        bool snapping = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
        Tweener o = ShortcutExtensions.DOBlendableLocalMoveBy(csObj, val, duration, snapping);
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
            Tweener o = ShortcutExtensions.DOBlendableLocalMoveBy(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOBlendableLocalMoveBy!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOBlendableRotateBy(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<RotateMode>(L, 4))
      {
        Vector3 val1;
        objectTranslator.Get(L, 2, out val1);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        RotateMode val2;
        objectTranslator.Get(L, 4, out val2);
        Tweener o = ShortcutExtensions.DOBlendableRotateBy(csObj, val1, duration, val2);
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
            Tweener o = ShortcutExtensions.DOBlendableRotateBy(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOBlendableRotateBy!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOBlendableLocalRotateBy(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<RotateMode>(L, 4))
      {
        Vector3 val1;
        objectTranslator.Get(L, 2, out val1);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        RotateMode val2;
        objectTranslator.Get(L, 4, out val2);
        Tweener o = ShortcutExtensions.DOBlendableLocalRotateBy(csObj, val1, duration, val2);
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
            Tweener o = ShortcutExtensions.DOBlendableLocalRotateBy(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOBlendableLocalRotateBy!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOBlendablePunchRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        float elasticity = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
        Tweener o = ShortcutExtensions.DOBlendablePunchRotation(csObj, val, duration, vibrato, elasticity);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        Vector3 val;
        objectTranslator.Get(L, 2, out val);
        float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int vibrato = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        Tweener o = ShortcutExtensions.DOBlendablePunchRotation(csObj, val, duration, vibrato);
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
            Tweener o = ShortcutExtensions.DOBlendablePunchRotation(csObj, val, duration);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.Transform.DOBlendablePunchRotation!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOBlendableScaleBy(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      float duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      Tweener o = ShortcutExtensions.DOBlendableScaleBy(csObj, val, duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_position(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.position);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_localPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.localPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_eulerAngles(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.eulerAngles);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_localEulerAngles(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.localEulerAngles);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_right(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.right);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_up(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.up);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_forward(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.forward);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_rotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineQuaternion(L, csObj.rotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_localRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineQuaternion(L, csObj.localRotation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_localScale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.localScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_parent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.parent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_worldToLocalMatrix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.worldToLocalMatrix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_localToWorldMatrix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.localToWorldMatrix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_root(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.root);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_childCount(IntPtr L)
  {
    try
    {
      Transform csObj = (Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.childCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_lossyScale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.lossyScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hasChanged(IntPtr L)
  {
    try
    {
      Transform csObj = (Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.hasChanged);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hierarchyCapacity(IntPtr L)
  {
    try
    {
      Transform csObj = (Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.hierarchyCapacity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_hierarchyCount(IntPtr L)
  {
    try
    {
      Transform csObj = (Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.hierarchyCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_position(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.position = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_localPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.localPosition = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_eulerAngles(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.eulerAngles = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_localEulerAngles(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.localEulerAngles = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_right(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.right = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_up(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.up = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_forward(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.forward = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_rotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Quaternion val;
      objectTranslator.Get(L, 2, out val);
      csObj.rotation = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_localRotation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Quaternion val;
      objectTranslator.Get(L, 2, out val);
      csObj.localRotation = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_localScale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Transform csObj = (Transform) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.localScale = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_parent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Transform) objectTranslator.FastGetCSObj(L, 1)).parent = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_hasChanged(IntPtr L)
  {
    try
    {
      ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasChanged = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_hierarchyCapacity(IntPtr L)
  {
    try
    {
      ((Transform) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hierarchyCapacity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
