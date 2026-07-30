// Decompiled with JetBrains decompiler
// Type: PixelCrushers.SaveSystemTestMenu
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class SaveSystemTestMenu : MonoBehaviour
{
  [Tooltip("Unity input button that toggles menu open/closed.")]
  public string menuInputButton = "Cancel";
  [Tooltip("Optional GUI Skin to provide custom Label, Button, and Box styles.")]
  public GUISkin guiSkin;
  [Tooltip("Size of menu buttons.")]
  public Vector2 buttonSize = new Vector2(200f, 30f);
  [Tooltip("Slot that menu saves game in.")]
  public int saveSlot = 1;
  [Tooltip("Optional instructions to show when script starts.")]
  public string instructions = "Press Escape for menu.";
  [Tooltip("How long to show instructions.")]
  public float instructionsDuration = 5f;
  [Tooltip("Pause the game while the menu is open.")]
  public bool pauseWhileOpen;
  [Tooltip("If Input Device Manager mode is mouse, show cursor when opening and hide when closing.")]
  public bool allowCursorWhileOpen;
  public UnityEvent onShow = new UnityEvent();
  public UnityEvent onHide = new UnityEvent();
  private bool m_isVisible;
  private float m_instructionsDoneTime;
  private bool m_prevCursorState;

  private void Awake()
  {
    this.m_instructionsDoneTime = string.IsNullOrEmpty(this.instructions) ? 0.0f : Time.time + this.instructionsDuration;
  }

  private void Update()
  {
    if (!InputDeviceManager.IsButtonDown(this.menuInputButton))
      return;
    this.ToggleMenu();
  }

  public void ToggleMenu()
  {
    this.m_isVisible = !this.m_isVisible;
    if (this.pauseWhileOpen)
      Time.timeScale = this.m_isVisible ? 0.0f : 1f;
    if (this.m_isVisible)
    {
      this.HandleCursor(true);
      this.onShow.Invoke();
    }
    else
    {
      this.HandleCursor(false);
      this.onHide.Invoke();
    }
  }

  private void HandleCursor(bool open)
  {
    if (!this.allowCursorWhileOpen || !InputDeviceManager.deviceUsesCursor)
      return;
    if (open)
    {
      this.m_prevCursorState = Cursor.visible;
      Cursor.visible = true;
      Cursor.lockState = CursorLockMode.None;
    }
    else
    {
      Cursor.visible = this.m_prevCursorState;
      Cursor.lockState = this.m_prevCursorState ? CursorLockMode.None : CursorLockMode.Locked;
    }
  }

  private void OnGUI()
  {
    GUISkin skin = GUI.skin;
    if ((UnityEngine.Object) this.guiSkin != (UnityEngine.Object) null)
      GUI.skin = this.guiSkin;
    if ((double) Time.time < (double) this.m_instructionsDoneTime)
      GUILayout.Label(this.instructions, Array.Empty<GUILayoutOption>());
    if (!this.m_isVisible)
      return;
    float x = this.buttonSize.x;
    float y = this.buttonSize.y;
    GUILayout.BeginArea(new Rect((float) (((double) Screen.width - (double) x) / 2.0), (float) (((double) Screen.height - 4.0 * (double) y) / 2.0), x, (float) (4.0 * ((double) y + 10.0))));
    if (GUILayout.Button("Resume", new GUILayoutOption[1]
    {
      GUILayout.Height(y)
    }))
      this.ToggleMenu();
    if (GUILayout.Button("Save", new GUILayoutOption[1]
    {
      GUILayout.Height(y)
    }))
    {
      this.ToggleMenu();
      Debug.Log((object) ("Saving game to slot " + this.saveSlot.ToString()));
      SaveSystem.SaveToSlot(this.saveSlot);
    }
    if (GUILayout.Button("Load", new GUILayoutOption[1]
    {
      GUILayout.Height(y)
    }))
    {
      this.ToggleMenu();
      Debug.Log((object) ("Loading game from slot " + this.saveSlot.ToString()));
      SaveSystem.LoadFromSlot(this.saveSlot);
    }
    if (GUILayout.Button("Quit", new GUILayoutOption[1]
    {
      GUILayout.Height(y)
    }))
    {
      this.ToggleMenu();
      Debug.Log((object) "Quitting");
      Application.Quit();
    }
    GUILayout.EndArea();
    if (!((UnityEngine.Object) this.guiSkin != (UnityEngine.Object) null))
      return;
    GUI.skin = skin;
  }
}
