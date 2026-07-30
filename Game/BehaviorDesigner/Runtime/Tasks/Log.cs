// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Log
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Log is a simple task which will output the specified text and return success. It can be used for debugging.")]
[TaskIcon("{SkinColor}LogIcon.png")]
public class Log : Action
{
  [Tooltip("Text to output to the log")]
  public SharedString text;
  [Tooltip("Is this text an error?")]
  public SharedBool logError;
  [Tooltip("Should the time be included in the log message?")]
  public SharedBool logTime;

  public override TaskStatus OnUpdate()
  {
    if (this.logError.Value)
      Debug.LogError(this.logTime.Value ? (object) (SharedString) $"{Time.time}: {this.text}" : (object) this.text);
    else
      Debug.Log(this.logTime.Value ? (object) (SharedString) $"{Time.time}: {this.text}" : (object) this.text);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.text = (SharedString) "";
    this.logError = (SharedBool) false;
    this.logTime = (SharedBool) false;
  }
}
