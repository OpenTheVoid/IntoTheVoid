// Decompiled with JetBrains decompiler
// Type: InputSliderRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputSliderRegisterInfo : InputEventRegisterInfo<InputUISliderChangeEvent>
{
  public Slider m_slider;
  public UnityAction<float> m_SliderChange;

  public override void RemoveListener()
  {
    base.RemoveListener();
    this.m_slider.onValueChanged.RemoveListener(this.m_SliderChange);
    this.m_slider = (Slider) null;
    this.m_SliderChange = (UnityAction<float>) null;
  }

  public override void AddListener()
  {
    base.AddListener();
    this.m_slider.onValueChanged.AddListener(this.m_SliderChange);
  }
}
