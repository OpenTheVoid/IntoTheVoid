// Decompiled with JetBrains decompiler
// Type: ControlFreak2.DebugUtils.AxisDebugger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ControlFreak2.DebugUtils;

public class AxisDebugger : MonoBehaviour
{
  public bool drawGUI = true;
  public bool drawMouseStats;
  public bool drawUnityAxes;
  [Tooltip("When pressed, delta accumulators will be reset.")]
  public KeyCode deltaResetKey = KeyCode.F5;
  private Vector2 cfScroll;
  private Vector2 unScroll;
  private Vector2 cfMouseDelta;
  private Vector2 unMouseDelta;
  public GUISkin skin;

  private void Update()
  {
    if (Input.GetKeyDown(this.deltaResetKey))
    {
      this.unScroll = Vector2.zero;
      this.cfScroll = Vector2.zero;
      this.cfMouseDelta = Vector2.zero;
      this.unMouseDelta = Vector2.zero;
    }
    this.cfScroll += CF2Input.mouseScrollDelta;
    this.unScroll.x += Input.mouseScrollDelta.x;
    this.unScroll.y += Input.mouseScrollDelta.y;
    if ((UnityEngine.Object) CF2Input.activeRig != (UnityEngine.Object) null)
    {
      this.cfMouseDelta.x += CF2Input.GetAxis("Mouse X");
      this.cfMouseDelta.y += CF2Input.GetAxis("Mouse Y");
    }
    this.unMouseDelta.x += this.GetUnityAxis("Mouse X");
    this.unMouseDelta.y += this.GetUnityAxis("Mouse Y");
  }

  private void OnGUI()
  {
    if ((UnityEngine.Object) CF2Input.activeRig == (UnityEngine.Object) null)
      return;
    GUI.skin = this.skin;
    GUILayout.BeginVertical((UnityEngine.Object) GUI.skin != (UnityEngine.Object) null ? GUI.skin.box : GUIStyle.none, Array.Empty<GUILayoutOption>());
    GUILayout.Box("Active RIG: " + CF2Input.activeRig.name, Array.Empty<GUILayoutOption>());
    if (this.drawMouseStats)
    {
      string[] strArray = new string[8];
      strArray[0] = "Scroll: cf:";
      Vector2 vector2 = this.cfScroll;
      strArray[1] = vector2.ToString();
      strArray[2] = " un:";
      vector2 = this.unScroll;
      strArray[3] = vector2.ToString();
      strArray[4] = "\nMouse Delta: cf: ";
      vector2 = this.cfMouseDelta;
      strArray[5] = vector2.ToString();
      strArray[6] = " un:";
      vector2 = this.unMouseDelta;
      strArray[7] = vector2.ToString();
      GUILayout.Box(string.Concat(strArray), Array.Empty<GUILayoutOption>());
    }
    List<InputRig.AxisConfig> list = CF2Input.activeRig.axes.list;
    for (int index = 0; index < list.Count; ++index)
    {
      InputRig.AxisConfig axisConfig = list[index];
      float f = 0.0f;
      bool flag = false;
      float analog = axisConfig.GetAnalog();
      try
      {
        f = Input.GetAxis(axisConfig.name);
        flag = true;
      }
      catch (Exception ex)
      {
      }
      if ((double) analog != 0.0 || this.drawUnityAxes && (double) f != 0.0)
      {
        GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
        GUILayout.Label(axisConfig.name, Array.Empty<GUILayoutOption>());
        GUI.color = (double) analog == 0.0 || (double) analog == 1.0 || (double) analog == -1.0 ? Color.green : Color.gray;
        GUILayout.Label("CF : " + analog.ToString("0.00000"), Array.Empty<GUILayoutOption>());
        GUILayout.Box("", new GUILayoutOption[1]
        {
          GUILayout.Width(Mathf.Abs(analog) * 100f)
        });
        if (this.drawUnityAxes)
        {
          GUI.color = (double) f == 0.0 || (double) f == 1.0 || (double) f == -1.0 ? Color.green : Color.gray;
          GUILayout.Label("UN : " + (flag ? f.ToString("0.00000") : "UNAVAILABLE!"), Array.Empty<GUILayoutOption>());
          GUILayout.Box("", new GUILayoutOption[1]
          {
            GUILayout.Width(Mathf.Abs(f) * 100f)
          });
        }
        GUILayout.EndVertical();
        GUI.color = Color.white;
        int axisType = (int) axisConfig.axisType;
      }
    }
    GUILayout.EndVertical();
  }

  private float GetUnityAxis(string name, float defaultVal = 0.0f)
  {
    float unityAxis = defaultVal;
    try
    {
      unityAxis = Input.GetAxis(name);
    }
    catch (Exception ex)
    {
    }
    return unityAxis;
  }
}
