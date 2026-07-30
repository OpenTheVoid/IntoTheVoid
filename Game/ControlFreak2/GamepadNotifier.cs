// Decompiled with JetBrains decompiler
// Type: ControlFreak2.GamepadNotifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public class GamepadNotifier : MonoBehaviour
{
  public int maxNotifications = 8;
  public float msgDuration = 5f;
  public NotificationElementGUI notificationTemplate;
  public RectTransform notificationListBox;
  private List<NotificationElementGUI> notificationList;
  public string msgUnknownGamepadConnected = "Unknown gamepad {0} has been connected!";
  public string msgKnownGamepadConnected = "Gamepad {0} has been connected!";
  public string msgGamepadDisconnected = "Gamepad {0} at slot {1} has been disconnected.";
  public string msgGamepadActivated = "Gamepad {0} activated at slot {1}.";
  public string msgGamepadDisactivated = "Gamepad {0} disactivated at slot {1}.";
  public Sprite iconUnknownGamepadConnected;
  public Sprite iconKnownGamepadConnected;
  public Sprite iconGamepadDisconnected;
  public Sprite iconGamepadActivated;
  public Sprite iconGamepadDisactivated;

  public GamepadNotifier() => this.notificationList = new List<NotificationElementGUI>(8);

  private void OnEnable()
  {
    if (CFUtils.editorStopped)
      return;
    this.maxNotifications = Mathf.Max(this.maxNotifications, 1);
    if ((UnityEngine.Object) this.notificationTemplate == (UnityEngine.Object) null)
      return;
    this.notificationTemplate.gameObject.SetActive(false);
    while (this.notificationList.Count < this.maxNotifications)
      this.notificationList.Add((NotificationElementGUI) null);
    for (int index = 0; index < this.notificationList.Count; ++index)
    {
      if ((UnityEngine.Object) this.notificationList[index] == (UnityEngine.Object) null)
        this.notificationList[index] = UnityEngine.Object.Instantiate<NotificationElementGUI>(this.notificationTemplate);
      this.notificationList[index].End();
      this.notificationList[index].transform.SetParent((Transform) this.notificationListBox, false);
    }
    GamepadManager.onGamepadActivated += new GamepadManager.OnConnectionChnageCallback(this.OnGamepadActivated);
    GamepadManager.onGamepadConnected += new GamepadManager.OnConnectionChnageCallback(this.OnGamepadConnected);
    GamepadManager.onGamepadDisconnected += new GamepadManager.OnDisconnectionCallback(this.OnGamepadDisconnected);
    GamepadManager.onGamepadDisactivated += new GamepadManager.OnDisconnectionCallback(this.OnGamepadDisactivated);
  }

  private void OnDisable()
  {
    if (CFUtils.editorStopped)
      return;
    GamepadManager.onGamepadActivated -= new GamepadManager.OnConnectionChnageCallback(this.OnGamepadActivated);
    GamepadManager.onGamepadConnected -= new GamepadManager.OnConnectionChnageCallback(this.OnGamepadConnected);
    GamepadManager.onGamepadDisconnected -= new GamepadManager.OnDisconnectionCallback(this.OnGamepadDisconnected);
    GamepadManager.onGamepadDisactivated -= new GamepadManager.OnDisconnectionCallback(this.OnGamepadDisactivated);
  }

  private void Update()
  {
    int num = (UnityEngine.Object) GamepadManager.activeManager != (UnityEngine.Object) null ? 1 : 0;
    float deltaTimeClamped = CFUtils.realDeltaTimeClamped;
    for (int index = 0; index < this.notificationList.Count; ++index)
    {
      if ((UnityEngine.Object) this.notificationList[index] != (UnityEngine.Object) null)
        this.notificationList[index].UpdateNotification(deltaTimeClamped);
    }
  }

  private void OnGamepadConnected(GamepadManager.Gamepad gamepad)
  {
    if (string.IsNullOrEmpty(gamepad.GetProfileName()))
      this.AddNotification(string.Format(this.msgUnknownGamepadConnected, (object) gamepad.GetInternalJoyName()), this.iconUnknownGamepadConnected);
    else
      this.AddNotification(string.Format(this.msgKnownGamepadConnected, (object) gamepad.GetProfileName()), this.iconKnownGamepadConnected);
  }

  private void OnGamepadActivated(GamepadManager.Gamepad gamepad)
  {
    this.AddNotification(string.Format(this.msgGamepadActivated, (object) gamepad.GetProfileName(), (object) gamepad.GetSlot()), this.iconGamepadDisactivated);
  }

  private void OnGamepadDisconnected(
    GamepadManager.Gamepad gamepad,
    GamepadManager.DisconnectionReason reason)
  {
    this.AddNotification(string.Format(this.msgGamepadDisconnected, (object) gamepad.GetProfileName(), (object) gamepad.GetSlot()), this.iconGamepadDisconnected);
  }

  private void OnGamepadDisactivated(
    GamepadManager.Gamepad gamepad,
    GamepadManager.DisconnectionReason reason)
  {
  }

  private void AddNotification(string msg, Sprite icon)
  {
    if (string.IsNullOrEmpty(msg))
      return;
    NotificationElementGUI notificationElementGui = (NotificationElementGUI) null;
    for (int index = 0; index < this.notificationList.Count; ++index)
    {
      NotificationElementGUI notification = this.notificationList[index];
      if (!((UnityEngine.Object) notification == (UnityEngine.Object) null))
      {
        if (!notification.IsActive())
        {
          notificationElementGui = notification;
          break;
        }
        if ((UnityEngine.Object) notificationElementGui == (UnityEngine.Object) null || (double) notification.GetTimeElapsed() > (double) notificationElementGui.GetTimeElapsed())
          notificationElementGui = notification;
      }
    }
    if ((UnityEngine.Object) notificationElementGui == (UnityEngine.Object) null)
      return;
    notificationElementGui.End();
    notificationElementGui.Show(msg, icon, this.notificationListBox, this.msgDuration);
    this.SortNotifications();
  }

  private void SortNotifications()
  {
    this.notificationList.Sort(new Comparison<NotificationElementGUI>(NotificationElementGUI.Compare));
  }
}
