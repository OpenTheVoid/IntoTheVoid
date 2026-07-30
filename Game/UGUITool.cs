// Decompiled with JetBrains decompiler
// Type: UGUITool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPS.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class UGUITool
{
  private static PointerEventData eventDatas = new PointerEventData(EventSystem.current);
  private static List<RaycastResult> hit = new List<RaycastResult>();
  public static float PixelZoom = 0.0f;
  public static float SpecialAdaptRadio = 1f;
  public static float SpecialAdaptRadioLeft = 1f;
  public static float SpecialAdaptRadioRight = 1f;
  public static float SpecialGuildAdaptRadio = 1f;
  public static bool ScreenOriginIsLeftDown = true;
  public static int canvasWidth = 1920;
  public static int canvasHeight = 1080;
  private static RectTransform m_adapterRoot;

  public static RectTransform adapterRoot
  {
    get
    {
      return UGUITool.m_adapterRoot ?? (UGUITool.m_adapterRoot = GameObject.Find("UIManager/DefaultUI/AdapterRoot").GetComponent<RectTransform>());
    }
  }

  public static void SetScreen(int direction)
  {
    if ((double) Math.Abs(UGUITool.SpecialAdaptRadio - 1f) < 0.0099999997764825821)
      return;
    if (direction == 0)
    {
      UGUITool.SpecialAdaptRadioLeft = UGUITool.SpecialAdaptRadio;
      UGUITool.SpecialAdaptRadioRight = 1f;
      UGUITool.SpecialGuildAdaptRadio = UGUITool.SpecialAdaptRadio;
    }
    else
    {
      UGUITool.SpecialAdaptRadioLeft = 1f;
      UGUITool.SpecialGuildAdaptRadio = 1f;
      UGUITool.SpecialAdaptRadioRight = UGUITool.SpecialAdaptRadio;
    }
    UGUITool.UpdateAdapterAnchors();
  }

  private static void UpdateAdapterAnchors()
  {
    if ((UnityEngine.Object) UGUITool.adapterRoot != (UnityEngine.Object) null)
    {
      if ((double) UGUITool.SpecialAdaptRadioLeft != 1.0)
      {
        UGUITool.adapterRoot.anchorMin = new Vector2(1f - UGUITool.SpecialAdaptRadio, 0.0f);
        UGUITool.adapterRoot.anchorMax = new Vector2(1f, 1f);
        UGUITool.adapterRoot.anchoredPosition3D = Vector3.zero;
        UGUITool.adapterRoot.offsetMin = Vector2.zero;
        UGUITool.adapterRoot.offsetMax = Vector2.zero;
      }
      else
      {
        UGUITool.adapterRoot.anchorMin = Vector2.zero;
        UGUITool.adapterRoot.anchorMax = new Vector2(UGUITool.SpecialAdaptRadio, 1f);
        UGUITool.adapterRoot.anchoredPosition3D = Vector3.zero;
        UGUITool.adapterRoot.offsetMin = Vector2.zero;
        UGUITool.adapterRoot.offsetMax = Vector2.zero;
      }
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent("AdaptRadioChange");
  }

  public static bool IsHitUI()
  {
    UGUITool.eventDatas.position = (Vector2) Input.mousePosition;
    UGUITool.eventDatas.pressPosition = (Vector2) Input.mousePosition;
    EventSystem.current.RaycastAll(UGUITool.eventDatas, UGUITool.hit);
    return UGUITool.hit.Count > 0 || EventSystem.current.IsPointerOverGameObject();
  }

  public static bool IsClickGameObject(GameObject go)
  {
    UGUITool.eventDatas.position = (Vector2) Input.mousePosition;
    UGUITool.eventDatas.pressPosition = (Vector2) Input.mousePosition;
    EventSystem.current.RaycastAll(UGUITool.eventDatas, UGUITool.hit);
    for (int index = 0; index < UGUITool.hit.Count; ++index)
    {
      if ((UnityEngine.Object) UGUITool.hit[index].gameObject == (UnityEngine.Object) go)
        return true;
    }
    return false;
  }

  public static void SetImageSprite(Image img, string name, bool is_nativesize = false)
  {
    if (name == null)
      Debug.LogError((object) "set_icon Image name 不能为 null !");
    else if ((UnityEngine.Object) img == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "set_icon Image 不能为 null !");
    }
    else
    {
      try
      {
        Debug.Log((object) ("LoadSprite img=" + img.name));
        ResourceManager.LoadIcon(name, (CallBack<Sprite>) (sp =>
        {
          img.overrideSprite = sp;
          img.sprite = img.overrideSprite;
          if (!is_nativesize)
            return;
          img.SetNativeSize();
        }));
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"SetImageSprite 加载失败，查看资源是否存在，图片格式是否正确:{name}\n{ex?.ToString()}");
      }
    }
  }

  public static void ScreenOriginType()
  {
    Vector2 localPoint;
    RectTransformUtility.ScreenPointToLocalPointInRectangle(GameObject.Find("UIManager/DefaultUI").gameObject.GetComponent<RectTransform>(), Vector2.zero, (Camera) null, out localPoint);
    double y = (double) localPoint.y;
    UGUITool.ScreenOriginIsLeftDown = (double) localPoint.y < 0.0;
  }

  public static bool ScreenPointToLocalPoint(
    RectTransform root,
    Vector2 pos,
    Camera camera,
    out Vector2 finalPos)
  {
    return RectTransformUtility.ScreenPointToLocalPointInRectangle(root, pos, camera, out finalPos);
  }

  public static Vector2 GetUGUIForScreenPos(Vector3 targetWordPos)
  {
    Camera uiCamera = GameEntry.Lua.GetUICamera();
    return !(bool) (UnityEngine.Object) uiCamera ? new Vector2(960f, 540f) : RectTransformUtility.WorldToScreenPoint(uiCamera, targetWordPos);
  }

  public static Vector2 GetRTSize(RectTransform rect)
  {
    Vector2 rootUiSize = Singleton<UILayerManager>.instance.GetRootUISize();
    int w;
    int h;
    UGUITool.GetPlatformRTSize(out w, out h);
    Rect rect1 = rect.rect;
    float num1 = (float) Screen.width / rootUiSize.x * Mathf.Abs(rect1.width);
    float num2 = (float) Screen.height / rootUiSize.y * Mathf.Abs(rect1.height);
    if ((double) num1 <= 0.0)
      num1 = 512f;
    if ((double) num2 <= 0.0)
      num2 = 512f;
    float b = LuaCSharpBridgeUtil.LuaGetPlatformIsPC() ? 3840f : 1920f;
    float num3 = Mathf.Min((float) w, b);
    float num4 = 1f;
    if ((double) num1 > (double) num3)
      num4 = num3 / num1;
    if ((double) num2 > (double) h)
      num4 = (float) h / num2;
    float num5 = num1 * num4;
    float num6 = num2 * num4;
    return new Vector2(Mathf.Max(64f, Mathf.Round(num5 / 2f) * 2f), Mathf.Max(64f, Mathf.Round(num6 / 2f) * 2f));
  }

  public static void GetPlatformRTSize(out int w, out int h)
  {
    int width = Screen.currentResolution.width;
    int height = Screen.currentResolution.height;
    w = Math.Max(width, height);
    h = Math.Min(width, height);
  }
}
