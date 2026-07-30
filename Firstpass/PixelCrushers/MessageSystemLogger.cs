// Decompiled with JetBrains decompiler
// Type: PixelCrushers.MessageSystemLogger
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class MessageSystemLogger : MonoBehaviour
{
  [Tooltip("Log a message when this GameObject sends a message to the Message System.")]
  public bool logWhenSendingMessages;
  [Tooltip("Log a message when this GameObject receives a message from the Message System.")]
  public bool logWhenReceivingMessages;

  private void OnEnable()
  {
    if (this.logWhenSendingMessages)
      MessageSystem.LogWhenSendingMessages(this.gameObject);
    if (!this.logWhenReceivingMessages)
      return;
    if ((Object) this.GetComponent(typeof (IMessageHandler)) == (Object) null)
    {
      if (!Debug.isDebugBuild)
        return;
      Debug.LogWarning((object) $"MessageSystem: {this.name} doesn't have any IMessageHandler components. Can't log when receiving messages.", (Object) this);
    }
    else
      MessageSystem.LogWhenReceivingMessages(this.gameObject);
  }

  private void OnDisable()
  {
    if (this.logWhenSendingMessages)
      MessageSystem.StopLoggingWhenSendingMessages(this.gameObject);
    if (!this.logWhenReceivingMessages)
      return;
    MessageSystem.StopLoggingWhenReceivingMessages(this.gameObject);
  }
}
