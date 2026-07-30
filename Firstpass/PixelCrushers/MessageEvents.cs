// Decompiled with JetBrains decompiler
// Type: PixelCrushers.MessageEvents
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
[Serializable]
public class MessageEvents : MonoBehaviour, IMessageHandler
{
  [SerializeField]
  private MessageEvents.MessageEvent[] m_messagesToListenFor;
  [SerializeField]
  private MessageEvents.MessageToSend[] m_messagesToSend;

  public MessageEvents.MessageEvent[] messagesToListenFor
  {
    get => this.m_messagesToListenFor;
    set => this.m_messagesToListenFor = value;
  }

  public MessageEvents.MessageToSend[] messagesToSend
  {
    get => this.m_messagesToSend;
    set => this.m_messagesToSend = value;
  }

  private void OnEnable()
  {
    for (int index = 0; index < this.messagesToListenFor.Length; ++index)
    {
      MessageEvents.MessageEvent messageEvent = this.messagesToListenFor[index];
      MessageSystem.AddListener((IMessageHandler) this, messageEvent.message, messageEvent.parameter);
    }
  }

  private void OnDisable()
  {
    for (int index = 0; index < this.messagesToListenFor.Length; ++index)
    {
      MessageEvents.MessageEvent messageEvent = this.messagesToListenFor[index];
      MessageSystem.RemoveListener((IMessageHandler) this, messageEvent.message, messageEvent.parameter);
    }
  }

  public void OnMessage(MessageArgs messageArgs)
  {
    for (int index = 0; index < this.messagesToListenFor.Length; ++index)
    {
      MessageEvents.MessageEvent messageEvent = this.messagesToListenFor[index];
      if (this.IsParticipantOk(messageEvent.requiredSender, messageArgs.sender) && this.IsParticipantOk(messageEvent.requiredTarget, messageArgs.target) && object.Equals((object) messageEvent.message, (object) messageArgs.message) && object.Equals((object) messageEvent.parameter, (object) messageArgs.parameter))
        messageEvent.onMessage.Invoke(messageArgs);
    }
  }

  private bool IsParticipantOk(GameObject requiredParticipant, object actualParticipant)
  {
    if ((UnityEngine.Object) requiredParticipant == (UnityEngine.Object) null)
      return true;
    if (actualParticipant == null)
      return false;
    if ((UnityEngine.Object) (actualParticipant as GameObject) == (UnityEngine.Object) requiredParticipant || (UnityEngine.Object) (actualParticipant as Transform) == (UnityEngine.Object) requiredParticipant.transform || actualParticipant is MonoBehaviour && (UnityEngine.Object) (actualParticipant as MonoBehaviour).gameObject == (UnityEngine.Object) requiredParticipant || actualParticipant.GetType() == typeof (string) && (string) actualParticipant == requiredParticipant.name)
      return true;
    return actualParticipant.GetType() == typeof (StringField) && StringField.GetStringValue(actualParticipant as StringField) == requiredParticipant.name;
  }

  public void SendToMessageSystem(int index)
  {
    if (this.messagesToSend == null || 0 > index || index >= this.messagesToSend.Length)
      return;
    MessageSystem.SendMessageWithTarget((object) this, (object) this.messagesToSend[index].target, this.messagesToSend[index].message, this.messagesToSend[index].parameter);
  }

  [Serializable]
  public class MessageEvent
  {
    [Tooltip("(Optional) If set, only react to messages sent from this sender.")]
    public GameObject requiredSender;
    [Tooltip("(Optional) If set, only react to messages sent to this target.")]
    public GameObject requiredTarget;
    [Tooltip("Listen for this message.")]
    public StringField message;
    [Tooltip("(Optional) If set, listen for this parameter with the message.")]
    public StringField parameter;
    public MessageArgsEvent onMessage = new MessageArgsEvent();
  }

  [Serializable]
  public class MessageToSend
  {
    [Tooltip("(Optional) If set, specify this GameObject as the message target.")]
    public GameObject target;
    [Tooltip("Send this message.")]
    public StringField message;
    [Tooltip("(Optional) If set, send this parameter with the message.")]
    public StringField parameter;
  }
}
