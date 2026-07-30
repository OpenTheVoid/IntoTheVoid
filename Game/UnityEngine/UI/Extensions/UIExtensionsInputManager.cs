// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UIExtensionsInputManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

public static class UIExtensionsInputManager
{
  public static bool GetMouseButton(int button) => Input.GetMouseButton(button);

  public static bool GetMouseButtonDown(int button) => Input.GetMouseButtonDown(button);

  public static bool GetMouseButtonUp(int button) => Input.GetMouseButtonUp(button);

  public static bool GetButton(string input) => Input.GetButton(input);

  public static bool GetButtonDown(string input) => Input.GetButtonDown(input);

  public static bool GetButtonUp(string input) => Input.GetButtonUp(input);

  public static bool GetKey(KeyCode key) => Input.GetKey(key);

  public static bool GetKeyDown(KeyCode key) => Input.GetKeyDown(key);

  public static bool GetKeyUp(KeyCode key) => Input.GetKeyUp(key);

  public static float GetAxisRaw(string axis) => Input.GetAxisRaw(axis);

  public static Vector3 MousePosition => Input.mousePosition;

  public static Vector3 MouseScrollDelta => (Vector3) Input.mouseScrollDelta;
}
