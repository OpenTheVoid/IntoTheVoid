// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BeginnerGuidance.ThroughMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.BeginnerGuidance;

internal class ThroughMask : CommonMask
{
  public ThroughMask(GameObject root)
    : base(root)
  {
    this._Finger = root.transform.Find("Finger").GetComponent<RectTransform>();
  }

  protected override void RegisterEvent()
  {
    base.RegisterEvent();
    InputManager.AddAllEventListener<InputUIOnClickEvent>(new InputEventHandle<InputUIOnClickEvent>(this.ClickMaskButtonEvent));
    InputManager.AddAllEventListener<InputUIDoubleClickEvent>(new InputEventHandle<InputUIDoubleClickEvent>(this.ClickMaskButtonEvent));
    GlobalEvent.AddEvent("GuideMaskShortcutClick", new EventHandle(this.ClickMaskButtonEvent));
  }

  protected override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    InputManager.RemoveAllEventListener<InputUIOnClickEvent>(new InputEventHandle<InputUIOnClickEvent>(this.ClickMaskButtonEvent));
    InputManager.RemoveAllEventListener<InputUIDoubleClickEvent>(new InputEventHandle<InputUIDoubleClickEvent>(this.ClickMaskButtonEvent));
    GlobalEvent.RemoveEvent("GuideMaskShortcutClick", new EventHandle(this.ClickMaskButtonEvent));
  }

  private void ClickMaskButtonEvent(InputUIOnClickEvent inputevent)
  {
    Singleton<GuideManager>.instance.ExitMask();
  }

  private void ClickMaskButtonEvent(InputUIDoubleClickEvent inputevent)
  {
    Singleton<GuideManager>.instance.ExitMask();
  }

  private void ClickMaskButtonEvent(object[] args) => Singleton<GuideManager>.instance.ExitMask();
}
