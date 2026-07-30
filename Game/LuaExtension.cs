// Decompiled with JetBrains decompiler
// Type: LuaExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.UI;
using CODEROR.Scripts.UI.Common;
using CODEROR.UI;
using Coffee.UIExtensions;
using EnergyBarToolkit;
using FIMSpace;
using GameFramework;
using Michsky.UI.Hex;
using Opsive.Shared.Game;
using Spine.Unity;
using SuperScrollView;
using System;
using System.Collections.Generic;
using TMPro;
using TPS.DesData;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Attributes;
using TPS.UI;
using TPS.Utility;
using TPSData;
using UI.ThreeDimensional;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using UnityEngine.Video;
using Vuplex.WebView;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public static class LuaExtension
{
  private static Dictionary<Image, (int, int)> imgResIdDic = new Dictionary<Image, (int, int)>();
  private static Dictionary<string, System.Type> typeCache = new Dictionary<string, System.Type>()
  {
    {
      "Animation",
      typeof (Animation)
    },
    {
      "IPanelAni",
      typeof (IPanelAni)
    },
    {
      "IWindowAni",
      typeof (IWindowAni)
    },
    {
      "IWindowStep",
      typeof (IWindowStep)
    },
    {
      "AnimationMonoEvent",
      typeof (AnimationMonoEvent)
    },
    {
      "Animator",
      typeof (Animator)
    },
    {
      "AnnularSlider",
      typeof (AnnularSlider)
    },
    {
      "AppendedLevelItem",
      typeof (AppendedLevelItem)
    },
    {
      "AutoSizeText",
      typeof (AutoSizeText)
    },
    {
      "Button",
      typeof (Button)
    },
    {
      "Camera",
      typeof (Camera)
    },
    {
      "Canvas",
      typeof (Canvas)
    },
    {
      "CanvasGroup",
      typeof (CanvasGroup)
    },
    {
      "CanvasWebViewPrefab",
      typeof (CanvasWebViewPrefab)
    },
    {
      "ColorHueBoard",
      typeof (ColorHueBoard)
    },
    {
      "ContentSizeFitter",
      typeof (ContentSizeFitter)
    },
    {
      "CustomAnimatorComponent",
      typeof (CustomAnimatorComponent)
    },
    {
      "CustomRotateUIObject3D",
      typeof (CustomRotateUIObject3D)
    },
    {
      "DoubleClickAcceptor",
      typeof (DoubleClickAcceptor)
    },
    {
      "DragAcceptor",
      typeof (DragAcceptor)
    },
    {
      "DragRotateUIObject3D",
      typeof (DragRotateUIObject3D)
    },
    {
      "DragUIInput",
      typeof (DragUIInput)
    },
    {
      "EnergyBar",
      typeof (EnergyBar)
    },
    {
      "FilledRendererUGUI",
      typeof (FilledRendererUGUI)
    },
    {
      "HorizontalLayoutGroup",
      typeof (HorizontalLayoutGroup)
    },
    {
      "Image",
      typeof (Image)
    },
    {
      "LevelGroupProcessing",
      typeof (LevelGroupProcessing)
    },
    {
      "LockPickingArcComponent",
      typeof (LockPickingArcComponent)
    },
    {
      "LongPressAcceptor",
      typeof (LongPressAcceptor)
    },
    {
      "LoopListView2",
      typeof (LoopListView2)
    },
    {
      "LoopListViewItem2",
      typeof (LoopListViewItem2)
    },
    {
      "MapLevelManager",
      typeof (MapLevelManager)
    },
    {
      "MyScrollRect",
      typeof (MyScrollRect)
    },
    {
      "OneTouchDrawLineComponent",
      typeof (OneTouchDrawLineComponent)
    },
    {
      "PlayVideoUI",
      typeof (PlayVideoUI)
    },
    {
      "RawImage",
      typeof (RawImage)
    },
    {
      "RectTransform",
      typeof (RectTransform)
    },
    {
      "ScrollRect",
      typeof (ScrollRect)
    },
    {
      "SkeletonGraphic",
      typeof (SkeletonGraphic)
    },
    {
      "Slider",
      typeof (Slider)
    },
    {
      "TMP_Dropdown",
      typeof (TMP_Dropdown)
    },
    {
      "TMP_InputField",
      typeof (TMP_InputField)
    },
    {
      "TMP_Text",
      typeof (TMP_Text)
    },
    {
      "Text",
      typeof (Text)
    },
    {
      "TextMeshProUGUI",
      typeof (TextMeshProUGUI)
    },
    {
      "Toggle",
      typeof (Toggle)
    },
    {
      "ToggleGroup",
      typeof (ToggleGroup)
    },
    {
      "UIBlurPass",
      typeof (UIBlurPass)
    },
    {
      "UIDisplayComponent",
      typeof (UIDisplayComponent)
    },
    {
      "UIDisplayRTComponent",
      typeof (UIDisplayRTComponent)
    },
    {
      "UIFrameItemComponent",
      typeof (UIFrameItemComponent)
    },
    {
      "UIObject3DBase",
      typeof (UIObject3DBase)
    },
    {
      "UIPicoButton",
      typeof (UIPicoButton)
    },
    {
      "UIToggleSwitch",
      typeof (UIToggleSwitch)
    },
    {
      "UIWindowVoice",
      typeof (UIWindowVoice)
    },
    {
      "VerticalLayoutGroup",
      typeof (VerticalLayoutGroup)
    },
    {
      "VerticalScrollSnap",
      typeof (VerticalScrollSnap)
    },
    {
      "VideoPlayer",
      typeof (VideoPlayer)
    },
    {
      "WinCloseAni",
      typeof (WinCloseAni)
    },
    {
      "GraphicRaycaster",
      typeof (GraphicRaycaster)
    },
    {
      "PlayableDirector",
      typeof (PlayableDirector)
    },
    {
      "UIImageMaterialComponent",
      typeof (UIImageMaterialComponent)
    },
    {
      "UIParticle",
      typeof (UIParticle)
    },
    {
      "InfiniteScrolling",
      typeof (InfiniteScrolling)
    },
    {
      "Scrollbar",
      typeof (Scrollbar)
    },
    {
      "LayoutElement",
      typeof (LayoutElement)
    },
    {
      "UIManagerText",
      typeof (UIManagerText)
    },
    {
      "PanelButton",
      typeof (PanelButton)
    },
    {
      "ButtonManager",
      typeof (ButtonManager)
    },
    {
      "ShopButtonManager",
      typeof (ShopButtonManager)
    },
    {
      "HexDropdown",
      typeof (HexDropdown)
    },
    {
      "HorizontalSelector",
      typeof (HorizontalSelector)
    },
    {
      "UIManagerImage",
      typeof (UIManagerImage)
    },
    {
      "UIManagerAudio",
      typeof (UIManagerAudio)
    },
    {
      "SpotButtonManager",
      typeof (SpotButtonManager)
    },
    {
      "NewsSlider",
      typeof (NewsSlider)
    },
    {
      "SwitchManager",
      typeof (SwitchManager)
    },
    {
      "NotificationManager",
      typeof (NotificationManager)
    },
    {
      "ProgressBar",
      typeof (ProgressBar)
    },
    {
      "TimerBar",
      typeof (TimerBar)
    },
    {
      "PanelManager",
      typeof (PanelManager)
    },
    {
      "UIObject3DObjectBase",
      typeof (UIObject3DObjectBase)
    },
    {
      "ScrollRectContentAnchorController",
      typeof (ScrollRectContentAnchorController)
    },
    {
      "UICustomButton",
      typeof (UICustomButton)
    },
    {
      "UIScrollRectZoom",
      typeof (UIScrollRectZoom)
    },
    {
      "UILineConnector",
      typeof (UILineConnector)
    },
    {
      "UILineRenderer",
      typeof (UILineRenderer)
    },
    {
      "UIShareLinkTMPText",
      typeof (UIShareLinkTMPText)
    },
    {
      "UIShareLinkTMPInputField",
      typeof (UIShareLinkTMPInputField)
    },
    {
      "RectMask2D",
      typeof (RectMask2D)
    },
    {
      "SearchTMPInputField",
      typeof (SearchTMPInputField)
    },
    {
      "LoginWebView",
      typeof (LoginWebView)
    },
    {
      "PlayableAnimator",
      typeof (PlayableAnimator)
    }
  };

  public static void SetLayer(this GameObject obj, int layer) => obj.SetLayerRecursively(layer);

  public static void SetObjScale(this GameObject comp, float x, float y, float z)
  {
    if (!((UnityEngine.Object) comp != (UnityEngine.Object) null))
      return;
    comp.transform.localScale = new Vector3(x, y, z);
  }

  public static void SetTransScale(this Transform tr, float x, float y, float z, bool recursion = false)
  {
    Vector3 vector3 = new Vector3(x, y, z);
    tr.localScale = vector3;
    if (!recursion)
      return;
    foreach (Transform tr1 in tr)
      tr1.SetTransScale(x, y, z);
  }

  public static void SetChildScale(this Transform tr, int childIndex, float x, float y, float z)
  {
    Transform child = tr.GetChild(childIndex);
    if ((UnityEngine.Object) child == (UnityEngine.Object) null)
      return;
    child.localScale = new Vector3(x, y, z);
  }

  public static bool ObjIsActive(this GameObject comp)
  {
    return (bool) (UnityEngine.Object) comp && comp.activeSelf && comp.activeInHierarchy;
  }

  public static bool VIsZero(this Transform transform)
  {
    return !((UnityEngine.Object) transform != (UnityEngine.Object) null) || transform.localScale.VIsZero();
  }

  public static bool IsNull(this UnityEngine.Object o) => o == (UnityEngine.Object) null;

  public static void SetLocalPosition(this Transform trans, float x, float y, float z)
  {
    trans.localPosition = new Vector3(x, y, z);
  }

  public static void SetPosition(this Transform trans, float x, float y, float z)
  {
    trans.position = new Vector3(x, y, z);
  }

  public static void GetPosition(this Transform trans, out float x, out float y, out float z)
  {
    Vector3 position = trans.position;
    x = position.x;
    y = position.y;
    z = position.z;
  }

  public static void GetLocalPosition(this Transform trans, out float x, out float y, out float z)
  {
    Vector3 localPosition = trans.localPosition;
    x = localPosition.x;
    y = localPosition.y;
    z = localPosition.z;
  }

  public static void SetAncPosition(this Transform trans, float x, float y, float z)
  {
    trans.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(x, y, z);
  }

  public static float GetRectWeidth(this Transform trans)
  {
    RectTransform component = trans.GetComponent<RectTransform>();
    if (!((UnityEngine.Object) component == (UnityEngine.Object) null))
      return component.rect.width;
    LogManager.LogError($"obj={trans.name} dont compent RectTransform ");
    return -1f;
  }

  public static float GetRectHeight(this Transform trans)
  {
    RectTransform component = trans.GetComponent<RectTransform>();
    if (!((UnityEngine.Object) component == (UnityEngine.Object) null))
      return component.rect.height;
    LogManager.LogError($"obj={trans.name} dont compent RectTransform ");
    return -1f;
  }

  public static void SetRTPivot(this RectTransform rectTransform, float pivotX, float pivotY)
  {
    rectTransform.pivot = new Vector2(pivotX, pivotY);
  }

  public static void SetRTAnchors(
    this RectTransform rectTransform,
    float min_x,
    float min_y,
    float max_x,
    float max_y)
  {
    rectTransform.anchorMin = new Vector2(min_x, min_y);
    rectTransform.anchorMax = new Vector2(max_x, max_y);
  }

  public static void SetSizeDelta(this RectTransform rectTransform, float x, float y)
  {
    rectTransform.sizeDelta = new Vector2(x, y);
  }

  public static void SetPivot(this RectTransform rectTransform, float x, float y)
  {
    rectTransform.pivot = new Vector2(x, y);
  }

  public static void SetRTOffsetMin(this RectTransform rectTransform, float min_x, float min_y)
  {
    rectTransform.offsetMin = new Vector2(min_x, min_y);
  }

  public static void SetRTOffsetMax(this RectTransform rectTransform, float min_x, float min_y)
  {
    rectTransform.offsetMax = new Vector2(min_x, min_y);
  }

  public static void GetRTOffsetMax(
    this RectTransform rectTransform,
    out float max_x,
    out float max_y)
  {
    max_x = 0.0f;
    max_y = 0.0f;
    if (!((UnityEngine.Object) rectTransform != (UnityEngine.Object) null))
      return;
    Vector2 offsetMax = rectTransform.offsetMax;
    max_x = offsetMax.x;
    max_y = offsetMax.y;
  }

  public static void GetRTOffsetMin(
    this RectTransform rectTransform,
    out float min_x,
    out float min_y)
  {
    min_x = 0.0f;
    min_y = 0.0f;
    if (!((UnityEngine.Object) rectTransform != (UnityEngine.Object) null))
      return;
    Vector2 offsetMin = rectTransform.offsetMin;
    min_x = offsetMin.x;
    min_y = offsetMin.y;
  }

  public static void GetRTAnchorMax(
    this RectTransform rectTransform,
    out float max_x,
    out float max_y)
  {
    max_x = 0.0f;
    max_y = 0.0f;
    if (!((UnityEngine.Object) rectTransform != (UnityEngine.Object) null))
      return;
    Vector2 anchorMax = rectTransform.anchorMax;
    max_x = anchorMax.x;
    max_y = anchorMax.y;
  }

  public static void GetRTAnchorMin(
    this RectTransform rectTransform,
    out float min_x,
    out float min_y)
  {
    min_x = 0.0f;
    min_y = 0.0f;
    if (!((UnityEngine.Object) rectTransform != (UnityEngine.Object) null))
      return;
    Vector2 anchorMin = rectTransform.anchorMin;
    min_x = anchorMin.x;
    min_y = anchorMin.y;
  }

  public static void ChangeToCenterPivot(
    this RectTransform rt,
    float scale,
    float xPivot,
    float yPivot,
    float anchorsMinX,
    float anchorsMinY,
    float anchorsMaxX,
    float anchorsMaxY,
    float xPos,
    float yPos,
    Vector2? parentSize = null)
  {
    if ((UnityEngine.Object) rt == (UnityEngine.Object) null)
      return;
    Vector2 vector2 = Vector2.zero;
    Rect rect;
    if (parentSize.HasValue)
      vector2 = parentSize.Value;
    else if (rt.parent is RectTransform parent)
    {
      rect = parent.rect;
      vector2 = rect.size;
    }
    else
      Debug.LogWarning((object) "ApplyAndNormalize: rt has no parent and parentSize is not provided. Assuming parent size is zero.");
    int num1 = (double) Math.Abs(xPivot - 0.5f) >= 0.0099999997764825821 || (double) Math.Abs(yPivot - 0.5f) >= 0.0099999997764825821 || (double) Math.Abs(anchorsMinX - 0.5f) >= 0.0099999997764825821 || (double) Math.Abs(anchorsMinY - 0.5f) >= 0.0099999997764825821 || (double) Math.Abs(anchorsMaxX - 0.5f) >= 0.0099999997764825821 ? 0 : ((double) Math.Abs(anchorsMaxY - 0.5f) < 0.0099999997764825821 ? 1 : 0);
    if ((double) scale > 0.0)
      rt.localScale = Vector3.one * scale;
    rt.anchorMin = new Vector2(anchorsMinX, anchorsMinY);
    rt.anchorMax = new Vector2(anchorsMaxX, anchorsMaxY);
    rt.pivot = new Vector2(xPivot, yPivot);
    rt.anchoredPosition = new Vector2(xPos, yPos);
    if (num1 != 0)
      return;
    rect = rt.rect;
    float x1 = rect.width;
    rect = rt.rect;
    float y = rect.height;
    if ((UnityEngine.Object) rt.parent == (UnityEngine.Object) null && parentSize.HasValue)
    {
      if ((double) Math.Abs(anchorsMinX - anchorsMaxX) > 0.0099999997764825821)
        x1 = (anchorsMaxX - anchorsMinX) * vector2.x + rt.sizeDelta.x;
      if ((double) Math.Abs(anchorsMinY - anchorsMaxY) > 0.0099999997764825821)
        y = (anchorsMaxY - anchorsMinY) * vector2.y + rt.sizeDelta.y;
    }
    double num2 = (double) Mathf.Lerp(anchorsMinX, anchorsMaxX, xPivot);
    float num3 = Mathf.Lerp(anchorsMinY, anchorsMaxY, yPivot);
    double x2 = (double) vector2.x;
    double num4 = num2 * x2 + (double) xPos;
    float num5 = num3 * vector2.y + yPos;
    double num6 = (0.5 - (double) xPivot) * (double) x1 * (double) rt.localScale.x;
    float num7 = (float) (num4 + num6);
    float num8 = num5 + (0.5f - yPivot) * y * rt.localScale.y;
    rt.anchorMin = new Vector2(0.5f, 0.5f);
    rt.anchorMax = new Vector2(0.5f, 0.5f);
    rt.pivot = new Vector2(0.5f, 0.5f);
    rt.anchoredPosition = new Vector2(num7 - vector2.x * 0.5f, num8 - vector2.y * 0.5f);
    rt.sizeDelta = new Vector2(x1, y);
  }

  public static Vector2 CalculateNormalizedPosition(
    this RectTransform rt,
    float xPivot,
    float yPivot,
    float anchorsMinX,
    float anchorsMinY,
    float anchorsMaxX,
    float anchorsMaxY,
    float xPos,
    float yPos,
    Vector2 parentSize)
  {
    if ((UnityEngine.Object) rt == (UnityEngine.Object) null)
      return new Vector2(rt.anchoredPosition.x, rt.anchoredPosition.y);
    Vector2 size = rt.rect.size;
    double num1 = (double) Mathf.Lerp(anchorsMinX, anchorsMaxX, xPivot);
    float num2 = Mathf.Lerp(anchorsMinY, anchorsMaxY, yPivot);
    double x = (double) parentSize.x;
    double num3 = num1 * x + (double) xPos;
    float num4 = num2 * parentSize.y + yPos;
    double num5 = (0.5 - (double) xPivot) * (double) size.x;
    double num6 = num3 + num5;
    float num7 = num4 + (0.5f - yPivot) * size.y;
    double num8 = (double) parentSize.x * 0.5;
    return new Vector2((float) (num6 - num8), num7 - parentSize.y * 0.5f);
  }

  public static void GetUIScaleSize(this RectTransform rectTransform, out float w, out float h)
  {
    float width = rectTransform.rect.width;
    float height = rectTransform.rect.height;
    Vector3 localScale = rectTransform.localScale;
    float x = localScale.x;
    float y = localScale.y;
    w = width * x;
    h = height * y;
  }

  public static void ChangeRTPivotWithKeepPos(
    this RectTransform rt,
    float newPivotX,
    float newPivotY)
  {
    RectTransform rectTransform = rt;
    Vector3 position1 = rectTransform.position;
    Vector2 pivot = rectTransform.pivot;
    Vector2 vector2_1 = new Vector2(newPivotX, newPivotY);
    Vector2 size = rectTransform.rect.size;
    Transform parent = rectTransform.parent;
    rectTransform.pivot = vector2_1;
    Vector2 vector2_2 = pivot - vector2_1;
    Vector3 position2 = position1 + (Vector3) (vector2_2 * size);
    rectTransform.localPosition = parent.InverseTransformPoint(position2);
  }

  public static void CalculateBestAnchor(
    this RectTransform child,
    bool setAnchor,
    out float anchorX,
    out float anchorY)
  {
    RectTransform component = child.parent.GetComponent<RectTransform>();
    Vector2 size = component.rect.size;
    Vector2 vector2_1 = (Vector2) component.TransformPoint(child.localPosition);
    Vector2 vector2_2 = (Vector2) component.InverseTransformPoint((Vector3) (Vector2) child.position);
    float x = child.pivot.x;
    float y = child.pivot.y;
    anchorX = Mathf.InverseLerp(0.0f, size.x, vector2_2.x + size.x * x);
    anchorY = Mathf.InverseLerp(0.0f, size.y, vector2_2.y + size.y * y);
    if (!setAnchor)
      return;
    child.anchorMin = new Vector2(anchorX, anchorY);
    child.anchorMax = new Vector2(anchorX, anchorY);
    child.position = (Vector3) vector2_1;
  }

  public static bool AreaInRect(this RectTransform childRect, RectTransform parentRect)
  {
    Vector3[] fourCornersArray1 = new Vector3[4];
    childRect.GetWorldCorners(fourCornersArray1);
    Vector3[] fourCornersArray2 = new Vector3[4];
    parentRect.GetWorldCorners(fourCornersArray2);
    bool flag = true;
    foreach (Vector3 point in fourCornersArray1)
    {
      if (!LuaExtension.IsPointInRect(point, parentRect))
      {
        flag = false;
        break;
      }
    }
    return flag;
  }

  public static bool TargetLocalPosAreaInRect(
    this RectTransform rectTransform,
    RectTransform parentRect,
    float xPos,
    float yPos,
    float zPos)
  {
    Vector3 vector3 = new Vector3(xPos, yPos, zPos);
    Rect rect = rectTransform.rect;
    Vector3 position1 = new Vector3(vector3.x - rect.width / 2f, vector3.y + rect.height / 2f, 0.0f);
    Vector3 position2 = new Vector3(vector3.x - rect.width / 2f, vector3.y - rect.height / 2f, 0.0f);
    Vector3 position3 = new Vector3(vector3.x + rect.width / 2f, vector3.y + rect.height / 2f, 0.0f);
    Vector3 position4 = new Vector3(vector3.x + rect.width / 2f, vector3.y - rect.height / 2f, 0.0f);
    return LuaExtension.IsPointInRect(parentRect.TransformPoint(position1), parentRect) && LuaExtension.IsPointInRect(parentRect.TransformPoint(position2), parentRect) && LuaExtension.IsPointInRect(parentRect.TransformPoint(position3), parentRect) && LuaExtension.IsPointInRect(parentRect.TransformPoint(position4), parentRect);
  }

  private static bool IsPointInRect(Vector3 point, RectTransform parentTrans)
  {
    Camera uiCamera = GameEntry.Lua.GetUICamera();
    Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(uiCamera, point);
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(parentTrans, screenPoint, uiCamera, out localPoint);
    Rect rect1 = default;
    ref Rect local = ref rect1;
    Rect rect2 = parentTrans.rect;
    Vector2 position = rect2.position;
    rect2 = parentTrans.rect;
    Vector2 size = rect2.size;
    local = new Rect(position, size);
    return rect1.Contains(localPoint);
  }

  public static void ClampUIPosInParentRect(
    this RectTransform childRect,
    RectTransform parentRect,
    float screenX,
    float screenY)
  {
    Camera uiCamera = GameEntry.Lua.GetUICamera();
    double width = (double) childRect.rect.width;
    double height = (double) childRect.rect.height;
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, new Vector2(screenX, screenY), uiCamera, out localPoint);
    Rect rect1 = parentRect.rect;
    double num1 = (double) rect1.width / 2.0;
    rect1 = childRect.rect;
    double num2 = (double) rect1.width / 2.0;
    float max1 = (float) (num1 - num2);
    Rect rect2 = parentRect.rect;
    double num3 = (double) rect2.height / 2.0;
    rect2 = childRect.rect;
    double num4 = (double) rect2.height / 2.0;
    float max2 = (float) (num3 - num4);
    localPoint.x = Mathf.Clamp(localPoint.x, -max1, max1);
    localPoint.y = Mathf.Clamp(localPoint.y, -max2, max2);
    childRect.anchoredPosition = localPoint;
  }

  public static void GetTransformPoint(
    this Transform rt,
    float x,
    float y,
    float z,
    out float finalX,
    out float finalY,
    out float finalZ)
  {
    Vector3 vector3 = rt.TransformPoint(new Vector3(x, y, z));
    finalX = vector3.x;
    finalY = vector3.y;
    finalZ = vector3.z;
  }

  public static GameObject LuaInstantiate(this GameObject obj, GameObject parent = null, bool isActive = true)
  {
    if (!(bool) (UnityEngine.Object) obj)
      return (GameObject) null;
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(obj);
    if ((bool) (UnityEngine.Object) parent)
      gameObject.transform.SetParent(parent.transform);
    gameObject.CustomActive(isActive);
    return gameObject;
  }

  public static Quaternion GetAtan2Angle(this Vector3 curPos, Vector3 targetPos)
  {
    return Quaternion.Euler(0.0f, 0.0f, (float) (Math.Atan2((double) targetPos.y - (double) curPos.y, (double) targetPos.x - (double) curPos.x) * 180.0 / Math.PI) + 270f);
  }

  public static void SetForceRebuildLayout(this Transform rectTrans)
  {
    LayoutRebuilder.ForceRebuildLayoutImmediate(rectTrans as RectTransform);
  }

  public static BuffSht GetBuffShtShowBuff(this BuffSht buffSht)
  {
    int[] showBuffId = buffSht.ShowBuffID;
    return !showBuffId.IntArrayIsEmpty() ? Singleton<ExcelDataLoader>.instance.Get<BuffSht>(showBuffId[0]) : (BuffSht) null;
  }

  public static BuffSht GetCardShowBuff(this CharCardSht cardSht)
  {
    int[] cardBuff = cardSht.CardBuff;
    if (cardBuff.IntArrayIsEmpty())
      return (BuffSht) null;
    BuffSht buffSht = Singleton<ExcelDataLoader>.instance.Get<BuffSht>(cardBuff[0]);
    return buffSht == null ? (BuffSht) null : buffSht.GetBuffShtShowBuff();
  }

  public static string GetModLanguageDes(this ModSht modSht, int modLv)
  {
    return ValueDesData.GetModDesWithLanguage(modSht, modLv, out float[] _, out string[] _);
  }

  public static string GetBPModLanguageDes(this ModSht modSht, int modLv)
  {
    return ValueDesData.GetBPModDesWithLanguage(modSht, modLv, out float[] _, out string[] _);
  }

  public static string GetWeaponLanguageDes(this WeaponSht weaponSht, int modLv)
  {
    return ValueDesData.GetWeaponDesWithLanguage(weaponSht, modLv, out float[] _, out string[] _);
  }

  public static string GetBPWeaponLanguageDes(this WeaponSht weaponSht, int modLv)
  {
    return ValueDesData.GetBPWeaponDesWithLanguage(weaponSht, modLv, out float[] _, out string[] _);
  }

  public static string GetModLanguageDesByItemData(
    this ModSht modSht,
    FriendCampUnitType campUnitType,
    ItemData itemData,
    int modLv)
  {
    return ValueDesData.GetModDesWithLanguageByItemData(modSht, campUnitType, itemData, modLv, out float[] _, out string[] _);
  }

  public static string GetModLanguageByID(this ModSht modSht, int id, int modLv, bool isSeqID)
  {
    if (isSeqID)
    {
      ItemData bagItemData = GameEntry.Lua.GetBagItemData(id, TPSData.ItemType.Frame);
      if (bagItemData != null)
        return modSht.GetModLanguageDesByItemData(FriendCampUnitType.NormalCharacter, bagItemData, modLv);
      LogManager.LogError($"cant find frameData seqID={id}");
      return "";
    }
    ItemData itemData = new ItemData()
    {
      ItemID = id,
      Rank = 1
    };
    return modSht.GetModLanguageDesByItemData(FriendCampUnitType.SystemPreviewCharacter, itemData, modLv);
  }

  public static string GetModAscendDes(this ModSht modSht, int modLv, int compLv)
  {
    return ValueDesData.GetModAscendDes(modSht, modLv, compLv);
  }

  public static bool ModAttributeIsStatic(this ModSht modSht)
  {
    List<string[]> modValueMultSplits = modSht != null ? modSht.GetModValueMultSplits() : (List<string[]>) null;
    return modValueMultSplits != null && !modValueMultSplits.Exists((System.Predicate<string[]>) (x => x != null && x.Length >= 4));
  }

  public static string GetUnitSkillLanguageDes(
    this AllSkillSht skillSht,
    FriendCampUnitType campUnitType,
    int lv,
    ItemData itemData,
    bool detailInfo = false)
  {
    int equipLv = lv;
    return ValueDesData.GetEquipDesWithLanguage(skillSht, campUnitType, itemData, equipLv, detailInfo, out float[] _, out string[] _);
  }

  public static string GetUnitCompSkillLanguageDes(
    this AllSkillSht skillSht,
    FriendCampUnitType campUnitType,
    int lv,
    int compLv,
    ItemData itemData,
    bool detailInfo = false)
  {
    int equipLv = lv;
    return ValueDesData.GetEquipDesWithDifferentLv(skillSht, campUnitType, itemData, equipLv, compLv, detailInfo);
  }

  public static string GetUnitSkillLanguageDesByTable(
    this AllSkillSht skillSht,
    FriendCampUnitType campUnitType,
    int lv,
    LuaTable luaTable,
    bool detailInfo = false)
  {
    ItemData itemData = LuaExtension.LuaTable2ItemData(campUnitType, luaTable);
    if (itemData == null)
      return string.Empty;
    int equipLv = lv;
    return ValueDesData.GetEquipDesWithLanguage(skillSht, campUnitType, itemData, equipLv, detailInfo, out float[] _, out string[] _);
  }

  public static string GetUnitCompSkillLanguageDesByTable(
    this AllSkillSht skillSht,
    FriendCampUnitType campUnitType,
    int lv,
    int compLv,
    LuaTable luaTable,
    bool detailInfo = false)
  {
    ItemData itemData = LuaExtension.LuaTable2ItemData(campUnitType, luaTable);
    if (itemData == null)
      return string.Empty;
    int equipLv = lv;
    return ValueDesData.GetEquipDesWithDifferentLv(skillSht, campUnitType, itemData, equipLv, compLv, detailInfo);
  }

  public static ItemData LuaTable2ItemData(FriendCampUnitType campUnitType, LuaTable luaTable)
  {
    if (luaTable == null)
      return (ItemData) null;
    ItemData itemData1;
    switch (campUnitType)
    {
      case FriendCampUnitType.SharedCharacter:
        itemData1 = (ItemData) luaTable.Cast<ShareItemData>();
        break;
      case FriendCampUnitType.Pet:
        itemData1 = (ItemData) luaTable.Cast<PetItemData>();
        break;
      default:
        itemData1 = luaTable.Cast<ItemData>();
        break;
    }
    ItemData itemData2 = itemData1;
    luaTable.Dispose();
    return itemData2;
  }

  public static int GetSkillLvByFrame(this AllSkillSht allSkillSht, int frameRank)
  {
    if (allSkillSht == null)
      return 0;
    SkillIndex skillIndex = SkillIndex.Null;
    switch (allSkillSht.SkillTag)
    {
      case SkillTag.SkillA:
        skillIndex = SkillIndex.Skill_A1;
        break;
      case SkillTag.SkillR:
        skillIndex = SkillIndex.Skill_R1;
        break;
      case SkillTag.SkillQ:
        skillIndex = SkillIndex.Skill_QTE;
        break;
      case SkillTag.SkillP:
        skillIndex = SkillIndex.Skill_P1;
        break;
      case SkillTag.SkillA5:
        skillIndex = SkillIndex.Skill_A5;
        break;
      case SkillTag.SkillA4:
        skillIndex = SkillIndex.Skill_A4;
        break;
    }
    return ExcelUtility.GetSkillRankByFrameRank(frameRank, skillIndex);
  }

  public static void BrandTypeToSprite(this Image img, BrandType brandType)
  {
    int num = (int) brandType;
    int[] brandLogoUiResource = GameConfigUtilities.BrandLogoUIResource;
    if (num < 1 || num > brandLogoUiResource.Length)
      LogManager.LogError($"BrandType={brandType} 转换对数后索引大于等于ResLength={brandLogoUiResource.Length}");
    else
      img.SetSprite(brandLogoUiResource[num - 1]);
  }

  public static void ModTypeToSprite(this Image img, ModType modType)
  {
    int num = (int) modType;
    int[] typeLogoUiResource = GameConfigUtilities.WeaponTypeLogoUIResource;
    if (num < 1 || num > typeLogoUiResource.Length)
      LogManager.LogError($"modType={modType} 转换对数后索引大于等于BrandLogoUIResource.Length={typeLogoUiResource.Length}");
    else
      img.SetSprite(typeLogoUiResource[num - 1]);
  }

  public static void ElementTypeToSprite(this Image img, ElementFlag elementFlag)
  {
    img.gameObject.CustomActive(false);
    int index = Util.EnumIntToIndex((int) elementFlag);
    int[] elementUiResource = GameConfigUtilities.WeaponElementUIResource;
    if (index < 0 || index >= elementUiResource.Length)
      LogManager.LogError($"ElementFlag={elementFlag} 转换对数后索引{index}大于等于ResLength={elementUiResource.Length}");
    else
      img.SetSprite(elementUiResource[index], new Action<int>(CallBack));

    void CallBack(int resID) => img.gameObject.CustomActive(true);
  }

  public static void PolarityTypeToSprite(this Image img, PolarityType polarity)
  {
    int num = (int) polarity;
    int[] polarityIcon = GameConfigUtilities.PolarityIcon;
    if (num < 1 || num > polarityIcon.Length)
      img.CustomActive(false);
    else
      img.SetSprite(polarityIcon[num - 1], (System.Action) (() => img.CustomActive(true)));
  }

  public static void ReleaseImgSprite(this Image img)
  {
    Singleton<UIResManager>.instance.UnloadSprite(img);
  }

  public static void SetSprite(this Image img, int resID, System.Action callBack = null)
  {
    string path = "";
    if (ResourceSheetMananger.GetPath(resID, ref path) && !string.IsNullOrEmpty(path))
      Singleton<UIResManager>.instance.SetImgSprite(img, path, (System.Action) (() =>
      {
        System.Action action = callBack;
        if (action == null)
          return;
        action();
      }));
    else
      LogManager.LogError($"SetSprite resID={resID}未找到资源路径");
  }

  public static void SetSprite(this Image img, string resPath, System.Action callBack = null)
  {
    if (string.IsNullOrEmpty(resPath))
      return;
    Singleton<UIResManager>.instance.SetImgSprite(img, resPath, (System.Action) (() =>
    {
      System.Action action = callBack;
      if (action == null)
        return;
      action();
    }));
  }

  public static void SetSpriteNeedThrow(this Image img, int resID, System.Action callBack = null)
  {
    img.SetSprite(resID, callBack);
  }

  private static void CheckSprite(this Image img, int resID)
  {
    if (resID == 0)
      throw new GameFrameworkException("resID == 0");
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path) || string.IsNullOrEmpty(path))
      throw new GameFrameworkException($"resID = {resID} 未找到资源路径");
  }

  private static void SetSprite(this Image img, int resID, Action<int> loadCallBack)
  {
    string path = "";
    if (ResourceSheetMananger.GetPath(resID, ref path) && !string.IsNullOrEmpty(path))
    {
      Singleton<UIResManager>.instance.SetImgSprite(img, path, (System.Action) (() => loadCallBack(resID)));
    }
    else
    {
      LogManager.LogError($"SetSprite resID={resID}未找到资源路径");
      loadCallBack(resID);
    }
  }

  private static void SafeSetSpriteHelper(this Image img, int resID, System.Action callBack = null)
  {
    if ((UnityEngine.Object) img == (UnityEngine.Object) null)
      return;
    if (LuaExtension.imgResIdDic.ContainsKey(img) && Time.frameCount - LuaExtension.imgResIdDic[img].Item2 < 60)
    {
      LuaExtension.imgResIdDic[img] = (resID, Time.frameCount);
    }
    else
    {
      LuaExtension.imgResIdDic[img] = (resID, Time.frameCount);
      img.SetSprite(resID, (Action<int>) (loadId =>
      {
        if ((UnityEngine.Object) img == (UnityEngine.Object) null)
          return;
        (int, int) tuple;
        if (LuaExtension.imgResIdDic.TryGetValue(img, out tuple))
        {
          int resID1 = tuple.Item1;
          int num = tuple.Item2;
          LuaExtension.imgResIdDic.Remove(img);
          if (loadId != resID1 && Time.frameCount - num < 60)
          {
            img.SafeSetSpriteHelper(resID1, callBack);
          }
          else
          {
            System.Action action = callBack;
            if (action == null)
              return;
            action();
          }
        }
        else
          LuaExtension.imgResIdDic.Remove(img);
      }));
    }
  }

  public static void SafeImgSetSprite(this Image img, int resID, System.Action callBack = null)
  {
    img.SafeSetSpriteHelper(resID, callBack);
  }

  public static void RgbToColor(this Image img, string rgb)
  {
    if ((UnityEngine.Object) img == (UnityEngine.Object) null || string.IsNullOrEmpty(rgb))
      return;
    Color color;
    ColorUtility.TryParseHtmlString(rgb, out color);
    img.color = color;
  }

  public static void RgbToLabelColor(this TMP_Text txt, string rgb)
  {
    if ((UnityEngine.Object) txt == (UnityEngine.Object) null || string.IsNullOrEmpty(rgb))
      return;
    Color color;
    ColorUtility.TryParseHtmlString(rgb, out color);
    txt.color = color;
  }

  public static bool StringIsNull(this string str)
  {
    return string.IsNullOrEmpty(str) || string.IsNullOrWhiteSpace(str) || str == "Null" || str == "null" || str == "";
  }

  public static string EnumToString(this Enum eu) => eu.ToString();

  public static void CustomActive(this GameObject gameObject, bool bActive)
  {
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null || gameObject.activeSelf == bActive)
      return;
    int num = bActive ? 1 : 0;
    gameObject.SetActive(bActive);
  }

  public static void UIScaleActive(this GameObject gameObject, bool bActive)
  {
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    gameObject.transform.localScale = bActive ? Vector3.one : Vector3.zero;
    if (!bActive)
      return;
    gameObject.CustomActive(true);
  }

  public static void UICustomActiveWithCache(this GameObject gameObject, bool bActive)
  {
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    CanvasGroup canvasGroup = GameObjectExtensions.GetCachedComponent<CanvasGroup>(gameObject);
    if ((UnityEngine.Object) canvasGroup == (UnityEngine.Object) null)
      canvasGroup = gameObject.AddComponent<CanvasGroup>();
    if ((UnityEngine.Object) canvasGroup == (UnityEngine.Object) null)
    {
      canvasGroup = gameObject.GetComponent<CanvasGroup>();
      Debug.LogError((object) $"@程序 预制体 {gameObject.name} 需要提前添加CanvasGroup");
    }
    canvasGroup.alpha = bActive ? 1f : 0.0f;
    canvasGroup.interactable = bActive;
    canvasGroup.blocksRaycasts = bActive;
  }

  public static void UICustomActive(this GameObject gameObject, bool bActive)
  {
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    CanvasGroup canvasGroup = gameObject.SafeAddComponent<CanvasGroup>();
    canvasGroup.alpha = bActive ? 1f : 0.0f;
    canvasGroup.interactable = bActive;
    canvasGroup.blocksRaycasts = bActive;
  }

  public static void UIActiveByCg(this GameObject gameObject, bool bActive)
  {
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    gameObject.UICustomActive(bActive);
    if (!bActive)
      return;
    gameObject.CustomActive(true);
  }

  public static void CustomActive(this MonoBehaviour com, bool bActive)
  {
    if (!(bool) (UnityEngine.Object) com)
      return;
    com.gameObject.CustomActive(bActive);
  }

  public static Color GetSkinDefaultColor(this FrameSuitSht frameSuitSht, int areaID)
  {
    string proName;
    return !Singleton<CharacterFrameColorMgr>.instance.Area2Property(areaID, out proName) ? Color.clear : Singleton<CharacterFrameColorMgr>.instance.GetSKinDefaultColor(frameSuitSht.ID, proName);
  }

  public static Color GetCommonAccDefaultColor(
    this FrameSuitSht frameSuitSht,
    AccessoryType accessoryType,
    int commonAccShtID,
    int areaID)
  {
    string proName;
    return !Singleton<CharacterFrameColorMgr>.instance.Area2Property(areaID, out proName) ? Color.clear : Singleton<CharacterFrameColorMgr>.instance.GetCommonAccessoryDefaultColor(accessoryType, commonAccShtID, proName);
  }

  public static WheelPoseController GetWheelPoseController(this GameObject gameObject)
  {
    return gameObject.SafeAddComponent<WheelPoseController>();
  }

  public static void ParseTMPSpriteText(this TMP_Text textComponent, string str)
  {
    if (!((UnityEngine.Object) textComponent != (UnityEngine.Object) null))
      return;
    textComponent.text = StringUtility.ChangeString2TmpSpriteName(str);
  }

  public static void SafeSetSibling(this Transform trans, int index)
  {
    if ((UnityEngine.Object) trans == (UnityEngine.Object) null)
      return;
    Transform parent = trans.parent;
    if ((UnityEngine.Object) parent == (UnityEngine.Object) null)
      return;
    int childCount = parent.childCount;
    if (index < 0)
      index = 0;
    if (index > childCount - 1)
      index = childCount - 1;
    if ((UnityEngine.Object) parent.GetChild(index) == (UnityEngine.Object) trans)
      return;
    trans.SetSiblingIndex(index);
  }

  public static void SafeSetSiblingFromLast(this Transform trans, int index)
  {
    if ((UnityEngine.Object) trans == (UnityEngine.Object) null)
      return;
    Transform parent = trans.parent;
    if ((UnityEngine.Object) parent == (UnityEngine.Object) null)
      return;
    int childCount = parent.childCount;
    index = childCount - index - 1;
    if (index < 0)
      index = 0;
    if (index > childCount - 1)
      index = childCount - 1;
    if ((UnityEngine.Object) parent.GetChild(index) == (UnityEngine.Object) trans)
      return;
    trans.SetSiblingIndex(index);
  }

  public static T FindChildComponent<T>(this Transform transform, string path) where T : Component
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return (UnityEngine.Object) transByPath != (UnityEngine.Object) null ? transByPath.gameObject.GetComponent<T>() : default (T);
  }

  public static GameObject FindGameObject(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (GameObject) null : transByPath.gameObject;
  }

  public static Transform FindTransform(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (Transform) null : transByPath.transform;
  }

  public static RectTransform FindRectTransform(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (RectTransform) null : transByPath.GetComponent<RectTransform>();
  }

  public static UIParticle FindUIParticle(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (UIParticle) null : transByPath.GetComponent<UIParticle>();
  }

  public static Button FindButton(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (Button) null : transByPath.GetComponent<Button>();
  }

  public static UICustomButton FindCustomButton(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (UICustomButton) null : transByPath.GetComponent<UICustomButton>();
  }

  public static CanvasGroup FindCanvasGroup(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (CanvasGroup) null : transByPath.GetComponent<CanvasGroup>();
  }

  public static UIPicoButton FindUIPicoButton(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (UIPicoButton) null : transByPath.GetComponent<UIPicoButton>();
  }

  public static Image FindImage(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return (UnityEngine.Object) transByPath != (UnityEngine.Object) null ? transByPath.GetComponent<Image>() : (Image) null;
  }

  public static RawImage FindRawImage(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return (UnityEngine.Object) transByPath != (UnityEngine.Object) null ? transByPath.GetComponent<RawImage>() : (RawImage) null;
  }

  public static Slider FindSlider(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return (UnityEngine.Object) transByPath != (UnityEngine.Object) null ? transByPath.GetComponent<Slider>() : (Slider) null;
  }

  public static TMP_Text FindTMP_Text(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (TMP_Text) null : transByPath.GetComponent<TMP_Text>();
  }

  public static Text FindText(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (Text) null : transByPath.GetComponent<Text>();
  }

  public static Toggle FindToggle(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (Toggle) null : transByPath.GetComponent<Toggle>();
  }

  public static TMP_InputField FindTMP_InputField(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (TMP_InputField) null : transByPath.GetComponent<TMP_InputField>();
  }

  public static UIObject3DBase FindUIObject3D(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (UIObject3DBase) null : transByPath.GetComponent<UIObject3DBase>();
  }

  public static LoopListView2 FindLoopListView2(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (LoopListView2) null : transByPath.GetComponent<LoopListView2>();
  }

  public static UIToggleSwitch FindUIToggleSwitch(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (UIToggleSwitch) null : transByPath.GetComponent<UIToggleSwitch>();
  }

  public static LongPressAcceptor FindLongPress(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (LongPressAcceptor) null : transByPath.GetComponent<LongPressAcceptor>();
  }

  public static DragAcceptor FindDragAcceptor(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (DragAcceptor) null : transByPath.GetComponent<DragAcceptor>();
  }

  public static DragMoveComponent FindDragMoveAcceptor(this Transform transform, string path)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (DragMoveComponent) null : transByPath.GetComponent<DragMoveComponent>();
  }

  public static Component FindComponent(this Transform transform, string path, string compName)
  {
    Transform transByPath = LuaExtension.FindTransByPath(transform, path);
    return !((UnityEngine.Object) transByPath != (UnityEngine.Object) null) ? (Component) null : transByPath.GetStrComponent(compName);
  }

  private static Transform FindTransByPath(Transform trans, string path)
  {
    Transform transByPath = trans;
    if ((UnityEngine.Object) trans != (UnityEngine.Object) null && !path.StringIsNull())
      transByPath = trans.Find(path);
    return transByPath;
  }

  public static System.Type GetTypeFromCache(string typeName)
  {
    if (LuaExtension.typeCache.ContainsKey(typeName))
      return LuaExtension.typeCache[typeName];
    System.Type type = System.Type.GetType(typeName);
    if (type != (System.Type) null)
      LuaExtension.typeCache[typeName] = type;
    return type;
  }

  public static Component GetStrComponent(this GameObject go, string compName)
  {
    System.Type typeFromCache = LuaExtension.GetTypeFromCache(compName);
    if (!(typeFromCache != (System.Type) null))
      return (Component) null;
    return go?.GetComponent(typeFromCache);
  }

  public static Component GetStrComponent(this Component transform, string compName)
  {
    System.Type typeFromCache = LuaExtension.GetTypeFromCache(compName);
    if (!(typeFromCache != (System.Type) null))
      return (Component) null;
    return transform?.GetComponent(typeFromCache);
  }

  public static Component GetOrAddComponent(this GameObject go, string componentName)
  {
    System.Type typeFromCache = LuaExtension.GetTypeFromCache(componentName);
    if (!(typeFromCache != (System.Type) null))
      return (Component) null;
    Component orAddComponent = go?.GetComponent(typeFromCache);
    if ((UnityEngine.Object) orAddComponent == (UnityEngine.Object) null)
      orAddComponent = go?.AddComponent(typeFromCache);
    return orAddComponent;
  }

  public static Component GetOrAddComponent(this Transform transform, string componentName)
  {
    if (transform == null)
      return (Component) null;
    GameObject gameObject = transform.gameObject;
    return gameObject == null ? (Component) null : gameObject.GetOrAddComponent(componentName);
  }
}
