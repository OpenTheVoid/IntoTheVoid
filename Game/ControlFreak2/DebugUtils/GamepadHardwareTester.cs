// Decompiled with JetBrains decompiler
// Type: ControlFreak2.DebugUtils.GamepadHardwareTester
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace ControlFreak2.DebugUtils;

[ExecuteInEditMode]
public class GamepadHardwareTester : MonoBehaviour
{
  public GUISkin skin;
  public const int MAX_JOYSTICKS = 4;
  public const int MAX_JOYSTICK_AXES = 10;
  public const int MAX_JOYSTICK_KEYS = 20;
  private const float AXIS_DEADZONE = 0.05f;
  private const int AXIS_COUNT = 8;
  private const int KEY_COUNT = 20;

  public static string GetJoyAxisName(int joyId, int axisId)
  {
    return $"cfJ{joyId.ToString()}{axisId.ToString()}";
  }

  public static KeyCode GetJoyKeyCode(int joyId, int keyId)
  {
    KeyCode keyCode;
    switch (joyId)
    {
      case 0:
        keyCode = KeyCode.Joystick1Button0;
        break;
      case 1:
        keyCode = KeyCode.Joystick2Button0;
        break;
      case 2:
        keyCode = KeyCode.Joystick3Button0;
        break;
      case 3:
        keyCode = KeyCode.Joystick4Button0;
        break;
      default:
        return KeyCode.None;
    }
    return keyId < 0 || keyId >= 20 ? KeyCode.None : keyCode + keyId;
  }

  private string GetAxisCode(int axis, bool positiveSide)
  {
    return $"Axis{axis.ToString()}{(positiveSide ? "+" : "-")}";
  }

  private string GetAxisName(int axis, bool positiveSide)
  {
    return $"Axis[{axis.ToString()}] {(positiveSide ? "+" : "-")}";
  }

  private float GetAxisState(int axis) => Input.GetAxis("JoyAxis" + axis.ToString());

  private string GetKeyCode(int key) => "Key" + key.ToString();

  private bool GetKeyState(int key) => Input.GetKey((KeyCode) (350 + key));

  private void OnGUI()
  {
    GUI.skin = this.skin;
    string[] joystickNames = Input.GetJoystickNames();
    for (int joyId = 0; joyId < 4; ++joyId)
    {
      string str = "";
      string text;
      if (joystickNames == null || joystickNames.Length <= joyId)
      {
        text = "No joystick connected!";
      }
      else
      {
        for (int index = 0; index < 10; ++index)
        {
          float axisRaw = Input.GetAxisRaw(GamepadHardwareTester.GetJoyAxisName(joyId, index));
          if ((double) Mathf.Abs(axisRaw) > 0.05000000074505806)
            str = $"{str}{this.GetAxisName(index, (double) axisRaw > 0.0)}   [ {axisRaw.ToString("0.00")}]\n";
        }
        for (int keyId = 0; keyId < 20; ++keyId)
        {
          if (Input.GetKey(GamepadHardwareTester.GetJoyKeyCode(joyId, keyId)))
            str = $"{str}Key{keyId.ToString()}\n";
        }
        if (str == "")
          str = "Nothing pressed";
        text = $"{joyId.ToString()}:[{joystickNames[joyId]}]\n\n{str}";
      }
      float num = (float) ((Screen.width - 20) / 4);
      GUI.Box(new Rect((float) (10.0 + (double) joyId * (double) num + 5.0), 10f, num - 5f, (float) (Screen.height - 130)), text);
    }
    string text1 = "";
    if (Input.GetKey(KeyCode.Escape))
      text1 += "Escape ";
    if (Input.GetKey(KeyCode.Return))
      text1 += "Enter ";
    if (Input.GetKey(KeyCode.LeftShift))
      text1 += "LShift ";
    if (Input.GetKey(KeyCode.RightShift))
      text1 += "RShift ";
    if (Input.GetKey(KeyCode.LeftControl))
      text1 += "LCtrl ";
    if (Input.GetKey(KeyCode.RightControl))
      text1 += "RCtrl ";
    if (Input.GetKey(KeyCode.Space))
      text1 += "Space ";
    GUI.Box(new Rect(10f, (float) (Screen.height - 100), (float) (Screen.width - 20), 50f), text1);
    if (GUI.Button(new Rect(10f, (float) (Screen.height - 40), 100f, 30f), "Reset Axes"))
      Input.ResetInputAxes();
    if (GUI.Button(new Rect(115f, (float) (Screen.height - 40), 100f, 30f), "Exit"))
      Application.Quit();
    GUI.Box(new Rect(220f, (float) (Screen.height - 40), (float) (Screen.width - 230), 30f), $"Unity Ver [{Application.unityVersion}]");
  }
}
