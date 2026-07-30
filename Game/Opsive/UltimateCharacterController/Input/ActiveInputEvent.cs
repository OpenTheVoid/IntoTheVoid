// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.ActiveInputEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace Opsive.UltimateCharacterController.Input;

public class ActiveInputEvent
{
  private ActiveInputEvent.Type m_InputType;
  private string m_InputName;
  private float m_LongPressDuration;
  private bool m_WaitForLongPressRelease;
  private string m_EventName;

  public string EventName => this.m_EventName;

  public void Initialize(ActiveInputEvent.Type inputType, string inputName, string eventName)
  {
    this.Initialize(inputType, inputName, 0.0f, false, eventName);
  }

  public void Initialize(
    ActiveInputEvent.Type inputType,
    string inputName,
    float longPressDuration,
    bool waitForLongPressRelease,
    string eventName)
  {
    this.m_InputType = inputType;
    this.m_InputName = inputName;
    this.m_LongPressDuration = longPressDuration;
    this.m_WaitForLongPressRelease = waitForLongPressRelease;
    this.m_EventName = eventName;
  }

  public bool HasButtonEvent(PlayerInput playerInput)
  {
    return this.m_InputType == ActiveInputEvent.Type.ButtonDown && playerInput.GetButtonDown(this.m_InputName) || this.m_InputType == ActiveInputEvent.Type.ButtonUp && playerInput.GetButtonUp(this.m_InputName) || this.m_InputType == ActiveInputEvent.Type.DoublePress && playerInput.GetDoublePress(this.m_InputName) || this.m_InputType == ActiveInputEvent.Type.LongPress && playerInput.GetLongPress(this.m_InputName, this.m_LongPressDuration, this.m_WaitForLongPressRelease);
  }

  public bool HasAxisEvent(PlayerInput playerInput)
  {
    return this.m_InputType == ActiveInputEvent.Type.Axis;
  }

  public float GetAxisValue(PlayerInput playerInput) => playerInput.GetAxisRaw(this.m_InputName);

  public enum Type
  {
    ButtonDown,
    ButtonUp,
    DoublePress,
    LongPress,
    Axis,
  }
}
