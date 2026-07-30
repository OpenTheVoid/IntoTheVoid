// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.ExtensionsToggleGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI;

[AddComponentMenu("UI/Extensions/Extensions Toggle Group")]
[DisallowMultipleComponent]
public class ExtensionsToggleGroup : UIBehaviour
{
  [SerializeField]
  private bool m_AllowSwitchOff;
  private List<ExtensionsToggle> m_Toggles = new List<ExtensionsToggle>();
  public ExtensionsToggleGroup.ToggleGroupEvent onToggleGroupChanged = new ExtensionsToggleGroup.ToggleGroupEvent();
  public ExtensionsToggleGroup.ToggleGroupEvent onToggleGroupToggleChanged = new ExtensionsToggleGroup.ToggleGroupEvent();

  public bool AllowSwitchOff
  {
    get => this.m_AllowSwitchOff;
    set => this.m_AllowSwitchOff = value;
  }

  public ExtensionsToggle SelectedToggle { get; private set; }

  protected ExtensionsToggleGroup()
  {
  }

  private void ValidateToggleIsInGroup(ExtensionsToggle toggle)
  {
    if ((UnityEngine.Object) toggle == (UnityEngine.Object) null || !this.m_Toggles.Contains(toggle))
      throw new ArgumentException($"Toggle {toggle} is not part of ToggleGroup {this}");
  }

  public void NotifyToggleOn(ExtensionsToggle toggle)
  {
    this.ValidateToggleIsInGroup(toggle);
    for (int index = 0; index < this.m_Toggles.Count; ++index)
    {
      if ((UnityEngine.Object) this.m_Toggles[index] == (UnityEngine.Object) toggle)
        this.SelectedToggle = toggle;
      else
        this.m_Toggles[index].IsOn = false;
    }
    this.onToggleGroupChanged.Invoke(this.AnyTogglesOn());
  }

  public void UnregisterToggle(ExtensionsToggle toggle)
  {
    if (!this.m_Toggles.Contains(toggle))
      return;
    this.m_Toggles.Remove(toggle);
    toggle.onValueChanged.RemoveListener(new UnityAction<bool>(this.NotifyToggleChanged));
  }

  private void NotifyToggleChanged(bool isOn) => this.onToggleGroupToggleChanged.Invoke(isOn);

  public void RegisterToggle(ExtensionsToggle toggle)
  {
    if (this.m_Toggles.Contains(toggle))
      return;
    this.m_Toggles.Add(toggle);
    toggle.onValueChanged.AddListener(new UnityAction<bool>(this.NotifyToggleChanged));
  }

  public bool AnyTogglesOn()
  {
    return (UnityEngine.Object) this.m_Toggles.Find((Predicate<ExtensionsToggle>) (x => x.IsOn)) != (UnityEngine.Object) null;
  }

  public IEnumerable<ExtensionsToggle> ActiveToggles()
  {
    return this.m_Toggles.Where<ExtensionsToggle>((Func<ExtensionsToggle, bool>) (x => x.IsOn));
  }

  public void SetAllTogglesOff()
  {
    bool allowSwitchOff = this.m_AllowSwitchOff;
    this.m_AllowSwitchOff = true;
    for (int index = 0; index < this.m_Toggles.Count; ++index)
      this.m_Toggles[index].IsOn = false;
    this.m_AllowSwitchOff = allowSwitchOff;
  }

  public void HasTheGroupToggle(bool value)
  {
    Debug.Log((object) $"Testing, the group has toggled [{value.ToString()}]");
  }

  public void HasAToggleFlipped(bool value)
  {
    Debug.Log((object) $"Testing, a toggle has toggled [{value.ToString()}]");
  }

  [Serializable]
  public class ToggleGroupEvent : UnityEvent<bool>
  {
  }
}
