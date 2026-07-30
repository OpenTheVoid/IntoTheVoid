// Decompiled with JetBrains decompiler
// Type: UIModelShowTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
public static class UIModelShowTool
{
  private static Vector3 s_ShowSpace = new Vector3(0.0f, 20f, 0.0f);
  private static string s_defaultLayer = "UI";
  private const bool c_defaultOrthographic = true;
  private const float c_defaultOrthographicSize = 0.72f;
  private const float c_defaultFOV = 60f;
  private static Color s_defaultBackgroundColor = new Color(0.0f, 0.0f, 0.0f, 0.0f);
  private static Vector3 s_StartPosition = new Vector3(5000f, 5000f, 5000f);
  private static Vector3 s_defaultLocationPosition = new Vector3(0.0f, 0.0f, 10f);
  private static Vector3 s_defaultEulerAngles = new Vector3(0.0f, 180f, 0.0f);
  private static Vector3 s_defaultLocalScale = Vector3.one;
  private static Vector3 s_defaultTexSize = new Vector3(512f, 512f, 100f);
  private static Vector2 s_clippingPlanes = new Vector2(0.2f, 20f);
  private static List<UIModelShowTool.UIModelShowData> modelShowList = new List<UIModelShowTool.UIModelShowData>();

  private static void ResetModelShowPosition()
  {
    for (int index = 0; index < UIModelShowTool.modelShowList.Count; ++index)
      UIModelShowTool.modelShowList[index].top.transform.position = UIModelShowTool.s_StartPosition + (float) index * UIModelShowTool.s_ShowSpace;
  }

  public static void DisposeModelShow(UIModelShowTool.UIModelShowData data)
  {
    data.Dispose();
    UIModelShowTool.modelShowList.Remove(data);
    UIModelShowTool.ResetModelShowPosition();
  }

  public static void AddDrag(GameObject UIObj, GameObject modelObj)
  {
    ModelRotate modelRotate = modelObj.AddComponent<ModelRotate>();
    EventTrigger eventTrigger = UIObj.GetComponent<EventTrigger>();
    if ((bool) (Object) eventTrigger)
      eventTrigger.triggers.Clear();
    else
      eventTrigger = UIObj.AddComponent<EventTrigger>();
    eventTrigger.triggers.Add(UIModelShowTool.GetEvent(EventTriggerType.Drag, new UnityAction<BaseEventData>(modelRotate.OnDrag)));
  }

  private static EventTrigger.Entry GetEvent(
    EventTriggerType type,
    UnityAction<BaseEventData> eventFun)
  {
    UnityAction<BaseEventData> call = new UnityAction<BaseEventData>(eventFun.Invoke);
    EventTrigger.Entry entry = new EventTrigger.Entry();
    entry.eventID = EventTriggerType.Drag;
    entry.callback.AddListener(call);
    return entry;
  }

  public class UIModelShowData
  {
    public GameObject top;
    public GameObject root;
    public GameObject model;
    public Camera camera;
    public RenderTexture renderTexture;

    public void Dispose()
    {
    }
  }
}
