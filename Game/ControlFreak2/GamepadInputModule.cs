// Decompiled with JetBrains decompiler
// Type: ControlFreak2.GamepadInputModule
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace ControlFreak2;

public class GamepadInputModule : BaseInputModule
{
  public GamepadManager.GamepadKey submitGamepadButton;
  public GamepadManager.GamepadKey submitGamepadButtonAlt = GamepadManager.GamepadKey.Start;
  public GamepadManager.GamepadKey cancelGamepadButton = GamepadManager.GamepadKey.FaceRight;
  public GamepadManager.GamepadKey cancelGamepadButtonAlt = GamepadManager.GamepadKey.Select;

  public override bool IsModuleSupported() => true;

  private bool JustPressedSubmitButton()
  {
    if (Input.GetKeyDown(KeyCode.Return))
      return true;
    GamepadManager activeManager = GamepadManager.activeManager;
    return (Object) activeManager != (Object) null && (activeManager.GetCombinedGamepad().GetKeyDown(this.submitGamepadButton) || activeManager.GetCombinedGamepad().GetKeyDown(this.submitGamepadButtonAlt));
  }

  private bool JustPressedCancelButton()
  {
    if (Input.GetKeyDown(KeyCode.Escape))
      return true;
    GamepadManager activeManager = GamepadManager.activeManager;
    return (Object) activeManager != (Object) null && (activeManager.GetCombinedGamepad().GetKeyDown(this.cancelGamepadButton) || activeManager.GetCombinedGamepad().GetKeyDown(this.cancelGamepadButtonAlt));
  }

  private MoveDirection JustPressedDirectionKey()
  {
    bool flag1 = Input.GetKeyDown(KeyCode.LeftArrow);
    bool flag2 = Input.GetKeyDown(KeyCode.RightArrow);
    bool flag3 = Input.GetKeyDown(KeyCode.UpArrow);
    bool flag4 = Input.GetKeyDown(KeyCode.DownArrow);
    GamepadManager activeManager = GamepadManager.activeManager;
    if ((Object) activeManager != (Object) null)
    {
      flag1 = ((flag1 ? 1 : 0) | (activeManager.GetCombinedGamepad().leftStick.state.JustPressedDir4(Dir.L) ? 1 : (activeManager.GetCombinedGamepad().dpad.state.JustPressedDir4(Dir.L) ? 1 : 0))) != 0;
      flag2 = ((flag2 ? 1 : 0) | (activeManager.GetCombinedGamepad().leftStick.state.JustPressedDir4(Dir.R) ? 1 : (activeManager.GetCombinedGamepad().dpad.state.JustPressedDir4(Dir.R) ? 1 : 0))) != 0;
      flag3 = ((flag3 ? 1 : 0) | (activeManager.GetCombinedGamepad().leftStick.state.JustPressedDir4(Dir.U) ? 1 : (activeManager.GetCombinedGamepad().dpad.state.JustPressedDir4(Dir.U) ? 1 : 0))) != 0;
      flag4 = ((flag4 ? 1 : 0) | (activeManager.GetCombinedGamepad().leftStick.state.JustPressedDir4(Dir.D) ? 1 : (activeManager.GetCombinedGamepad().dpad.state.JustPressedDir4(Dir.D) ? 1 : 0))) != 0;
    }
    if (flag1 & flag2)
      flag1 = flag2 = false;
    if (flag3 & flag4)
      flag3 = flag4 = false;
    if (flag3)
      return MoveDirection.Up;
    if (flag4)
      return MoveDirection.Down;
    if (flag1)
      return MoveDirection.Left;
    return !flag2 ? MoveDirection.None : MoveDirection.Right;
  }

  public override bool ShouldActivateModule()
  {
    if (!base.ShouldActivateModule())
      return false;
    return this.JustPressedCancelButton() || this.JustPressedSubmitButton() || this.JustPressedDirectionKey() != MoveDirection.None;
  }

  public override void ActivateModule()
  {
    base.ActivateModule();
    GameObject selectedGameObject = this.eventSystem.currentSelectedGameObject;
    if ((Object) selectedGameObject != (Object) null)
    {
      this.eventSystem.SetSelectedGameObject((GameObject) null, this.GetBaseEventData());
      this.eventSystem.SetSelectedGameObject(selectedGameObject, this.GetBaseEventData());
      this.SendMoveEventToSelectedObject();
    }
    else
    {
      GameObject selected = !((Object) selectedGameObject == (Object) null) ? this.FindFirstSelectableInScene() : this.eventSystem.firstSelectedGameObject;
      if (!((Object) selected != (Object) null))
        return;
      this.eventSystem.SetSelectedGameObject((GameObject) null, this.GetBaseEventData());
      this.eventSystem.SetSelectedGameObject(selected, this.GetBaseEventData());
    }
  }

  private GameObject FindFirstSelectableInScene()
  {
    Selectable selectable1 = (Selectable) null;
    foreach (Selectable selectable2 in (Selectable[]) Object.FindObjectsOfType(typeof (Selectable)))
    {
      if (selectable2.navigation.mode != Navigation.Mode.None)
        selectable1 = selectable2;
    }
    return !((Object) selectable1 != (Object) null) ? (GameObject) null : selectable1.gameObject;
  }

  public override void DeactivateModule() => base.DeactivateModule();

  public override void Process()
  {
    bool selectedObject = this.SendUpdateEventToSelectedObject();
    if (!this.eventSystem.sendNavigationEvents)
      return;
    if (!selectedObject)
      selectedObject |= this.SendMoveEventToSelectedObject();
    if (selectedObject)
      return;
    this.SendSubmitEventToSelectedObject();
  }

  protected bool SendSubmitEventToSelectedObject()
  {
    if ((Object) this.eventSystem.currentSelectedGameObject == (Object) null || (Object) GamepadManager.activeManager == (Object) null)
      return false;
    BaseEventData baseEventData = this.GetBaseEventData();
    if (this.JustPressedSubmitButton())
      ExecuteEvents.Execute<ISubmitHandler>(this.eventSystem.currentSelectedGameObject, baseEventData, ExecuteEvents.submitHandler);
    if (this.JustPressedCancelButton())
      ExecuteEvents.Execute<ICancelHandler>(this.eventSystem.currentSelectedGameObject, baseEventData, ExecuteEvents.cancelHandler);
    return baseEventData.used;
  }

  protected bool SendMoveEventToSelectedObject()
  {
    GamepadManager activeManager = GamepadManager.activeManager;
    if ((Object) activeManager == (Object) null)
      return false;
    JoystickState stick1 = activeManager.GetCombinedGamepad().GetStick(GamepadManager.GamepadStick.LeftAnalog);
    JoystickState stick2 = activeManager.GetCombinedGamepad().GetStick(GamepadManager.GamepadStick.Dpad);
    Dir dir = Dir.N;
    if (stick1.JustReleasedDir4(Dir.N))
      dir = stick1.GetDir4();
    else if (stick2.JustReleasedDir4(Dir.N))
      dir = stick2.GetDir4();
    Vector2 vector = CFUtils.DirToVector(dir, false);
    Vector2 vector2 = new Vector2(Input.GetKeyDown(KeyCode.RightArrow) ? 1f : (Input.GetKeyDown(KeyCode.LeftArrow) ? -1f : 0.0f), Input.GetKeyDown(KeyCode.UpArrow) ? 1f : (Input.GetKeyDown(KeyCode.DownArrow) ? -1f : 0.0f));
    vector.x = CFUtils.ApplyDeltaInput(vector.x, vector2.x);
    vector.y = CFUtils.ApplyDeltaInput(vector.y, vector2.y);
    if ((double) vector.sqrMagnitude < 9.9999997473787516E-06)
      return false;
    AxisEventData axisEventData = this.GetAxisEventData(vector.x, vector.y, 0.3f);
    ExecuteEvents.Execute<IMoveHandler>(this.eventSystem.currentSelectedGameObject, (BaseEventData) axisEventData, ExecuteEvents.moveHandler);
    if ((Object) this.eventSystem.currentSelectedGameObject != (Object) null)
      this.eventSystem.firstSelectedGameObject = this.eventSystem.currentSelectedGameObject;
    return axisEventData.used;
  }

  protected bool SendUpdateEventToSelectedObject()
  {
    if ((Object) this.eventSystem.currentSelectedGameObject == (Object) null)
      return false;
    BaseEventData baseEventData = this.GetBaseEventData();
    ExecuteEvents.Execute<IUpdateSelectedHandler>(this.eventSystem.currentSelectedGameObject, baseEventData, ExecuteEvents.updateSelectedHandler);
    return baseEventData.used;
  }
}
