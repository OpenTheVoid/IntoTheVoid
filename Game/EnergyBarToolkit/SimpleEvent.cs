// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.SimpleEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class SimpleEvent : MonoBehaviour
{
  public EnergyBar energyBar;
  public SimpleEvent.Target targetType;
  public GameObject[] targetGameObjects;
  public string[] targetTags;
  public SimpleEvent.Action onTriggerEnterAction = new SimpleEvent.Action();
  public SimpleEvent.Action onTriggerStayAction = new SimpleEvent.Action();
  public SimpleEvent.Action onTriggerLeaveAction = new SimpleEvent.Action();

  private void OnEnable()
  {
    this.onTriggerEnterAction.simpleEvent = this;
    this.onTriggerStayAction.simpleEvent = this;
    this.onTriggerLeaveAction.simpleEvent = this;
  }

  private void OnTriggerEnter(Collider other)
  {
    this.OnTrigger(other.gameObject, SimpleEvent.TriggerType.Enter);
  }

  private void OnTriggerStay(Collider other)
  {
    this.OnTrigger(other.gameObject, SimpleEvent.TriggerType.Stay);
  }

  private void OnTriggerLeave(Collider other)
  {
    this.OnTrigger(other.gameObject, SimpleEvent.TriggerType.Leave);
    this.onTriggerLeaveAction.Reset();
  }

  private void OnTriggerEnter2D(Collider2D other)
  {
    this.OnTrigger(other.gameObject, SimpleEvent.TriggerType.Enter);
  }

  private void OnTriggerStay2D(Collider2D other)
  {
    this.OnTrigger(other.gameObject, SimpleEvent.TriggerType.Stay);
  }

  private void OnTriggerLeave2D(Collider2D other)
  {
    this.OnTrigger(other.gameObject, SimpleEvent.TriggerType.Leave);
    this.onTriggerLeaveAction.Reset();
  }

  private void OnTrigger(GameObject other, SimpleEvent.TriggerType type)
  {
    if (!this.IsReactingTo(other))
      return;
    switch (type)
    {
      case SimpleEvent.TriggerType.Enter:
        this.onTriggerEnterAction.Invoke(other);
        break;
      case SimpleEvent.TriggerType.Stay:
        this.onTriggerStayAction.Invoke(other);
        break;
      case SimpleEvent.TriggerType.Leave:
        this.onTriggerLeaveAction.Invoke(other);
        break;
      default:
        Debug.LogError((object) ("Unknown option: " + type.ToString()));
        break;
    }
  }

  private bool IsReactingTo(GameObject other)
  {
    switch (this.targetType)
    {
      case SimpleEvent.Target.GameObjects:
        return Array.Exists<GameObject>(this.targetGameObjects, (System.Predicate<GameObject>) (go => (UnityEngine.Object) go == (UnityEngine.Object) other));
      case SimpleEvent.Target.Tags:
        return Array.Exists<string>(this.targetTags, (System.Predicate<string>) (tag => tag == other.tag));
      default:
        return false;
    }
  }

  [Serializable]
  public class Action
  {
    internal SimpleEvent simpleEvent;
    public bool changeBar;
    public SimpleEvent.Action.Type changeBarType;
    public float changeBarValue;
    public bool intervaled;
    public float timeInterval = 1f;
    private float timeIntervalAccum;
    public bool sendMessage;
    public SimpleEvent.Signal[] signals;

    public void Invoke(GameObject collider)
    {
      if (this.intervaled)
      {
        this.timeIntervalAccum += Time.deltaTime;
        while ((double) this.timeIntervalAccum >= (double) this.timeInterval)
        {
          this.timeIntervalAccum -= this.timeInterval;
          this.InvokeActual(collider);
        }
      }
      else
        this.InvokeActual(collider);
    }

    private void InvokeActual(GameObject collider)
    {
      EnergyBar energyBar = this.simpleEvent.energyBar;
      if (this.changeBar)
      {
        if ((UnityEngine.Object) energyBar != (UnityEngine.Object) null)
        {
          switch (this.changeBarType)
          {
            case SimpleEvent.Action.Type.IncreaseByValue:
              energyBar.valueCurrent += (int) this.changeBarValue;
              break;
            case SimpleEvent.Action.Type.IncreaseByPercent:
              energyBar.ValueF += this.changeBarValue;
              break;
            case SimpleEvent.Action.Type.DecreaseByValue:
              energyBar.valueCurrent -= (int) this.changeBarValue;
              break;
            case SimpleEvent.Action.Type.DecreaseByPercent:
              energyBar.ValueF -= this.changeBarValue;
              break;
            case SimpleEvent.Action.Type.SetToValue:
              energyBar.valueCurrent = (int) this.changeBarValue;
              break;
            case SimpleEvent.Action.Type.SetToPercent:
              energyBar.ValueF = this.changeBarValue;
              break;
            default:
              Debug.LogError((object) ("Unknown option: " + this.changeBarType.ToString()));
              break;
          }
        }
        else
          Debug.LogError((object) "Energy bar not set for this event.", (UnityEngine.Object) this.simpleEvent);
      }
      if (!this.sendMessage)
        return;
      foreach (SimpleEvent.Signal signal in this.signals)
        signal.Invoke(this.simpleEvent, collider);
    }

    public void Reset() => this.timeIntervalAccum = 0.0f;

    public enum Type
    {
      IncreaseByValue,
      IncreaseByPercent,
      DecreaseByValue,
      DecreaseByPercent,
      SetToValue,
      SetToPercent,
    }
  }

  [Serializable]
  public class Signal
  {
    public SimpleEvent.Signal.ReceiverType receiverType;
    public GameObject receiver;
    public string methodName;
    public SimpleEvent.Signal.MessageArgument argument;

    public void Invoke(SimpleEvent simpleEvent, GameObject collider)
    {
      GameObject gameObject;
      switch (this.receiverType)
      {
        case SimpleEvent.Signal.ReceiverType.Self:
          gameObject = simpleEvent.gameObject;
          break;
        case SimpleEvent.Signal.ReceiverType.Collider:
          gameObject = collider;
          break;
        case SimpleEvent.Signal.ReceiverType.FixedGameObject:
          gameObject = this.receiver;
          break;
        default:
          Debug.LogError((object) ("Unknown option: " + this.receiverType.ToString()));
          gameObject = (GameObject) null;
          break;
      }
      switch (this.argument)
      {
        case SimpleEvent.Signal.MessageArgument.Caller:
          gameObject.SendMessage(this.methodName, (object) simpleEvent.gameObject, SendMessageOptions.RequireReceiver);
          break;
        case SimpleEvent.Signal.MessageArgument.BarValue:
          gameObject.SendMessage(this.methodName, (object) simpleEvent.energyBar.valueCurrent, SendMessageOptions.RequireReceiver);
          break;
        case SimpleEvent.Signal.MessageArgument.BarValuePercent:
          gameObject.SendMessage(this.methodName, (object) simpleEvent.energyBar.ValueF, SendMessageOptions.RequireReceiver);
          break;
        default:
          Debug.LogError((object) ("Unknown option: " + this.argument.ToString()));
          break;
      }
    }

    public enum ReceiverType
    {
      Self,
      Collider,
      FixedGameObject,
    }

    public enum MessageArgument
    {
      Caller,
      BarValue,
      BarValuePercent,
    }
  }

  public enum Target
  {
    GameObjects,
    Tags,
  }

  private enum TriggerType
  {
    Enter,
    Stay,
    Leave,
  }
}
