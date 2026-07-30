// Decompiled with JetBrains decompiler
// Type: CanvasAdapter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (CanvasScaler))]
public class CanvasAdapter : MonoBehaviour
{
  private RectTransform adapterRoot;
  private CanvasScaler canvasScale;

  private void Awake()
  {
    if (Application.platform != RuntimePlatform.Android)
      return;
    this.canvasScale = this.GetComponent<CanvasScaler>();
    this.adapterRoot = this.transform.Find("AdapterRoot").GetComponent<RectTransform>();
    if ((UnityEngine.Object) this.adapterRoot != (UnityEngine.Object) null && (UnityEngine.Object) this.canvasScale != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.RegisterEvent("AdaptRadioChange", new Action(this.AdaptChange));
      this.canvasScale.referenceResolution = new Vector2((float) UGUITool.canvasWidth, (float) UGUITool.canvasHeight);
    }
    else
      Debug.LogError((object) "BattleCanvasAdapter 设置出错");
  }

  private void AdaptChange()
  {
    if (!((UnityEngine.Object) this.adapterRoot != (UnityEngine.Object) null))
      return;
    if ((double) UGUITool.SpecialAdaptRadioLeft != 1.0)
    {
      this.adapterRoot.anchorMin = new Vector2(1f - UGUITool.SpecialAdaptRadio, 0.0f);
      this.adapterRoot.anchorMax = new Vector2(1f, 1f);
      this.adapterRoot.anchoredPosition3D = Vector3.zero;
      this.adapterRoot.offsetMin = Vector2.zero;
      this.adapterRoot.offsetMax = Vector2.zero;
    }
    else
    {
      this.adapterRoot.anchorMin = Vector2.zero;
      this.adapterRoot.anchorMax = new Vector2(UGUITool.SpecialAdaptRadio, 1f);
      this.adapterRoot.anchoredPosition3D = Vector3.zero;
      this.adapterRoot.offsetMin = Vector2.zero;
      this.adapterRoot.offsetMax = Vector2.zero;
    }
  }

  private void OnDestroy()
  {
    if (Application.platform != RuntimePlatform.Android)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent("AdaptRadioChange", new Action(this.AdaptChange));
  }
}
