// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.TaskCoroutine
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime;

public class TaskCoroutine
{
  private IEnumerator mCoroutineEnumerator;
  private Coroutine mCoroutine;
  private Behavior mParent;
  private string mCoroutineName;
  private bool mStop;

  public Coroutine Coroutine => this.mCoroutine;

  public void Stop() => this.mStop = true;

  public TaskCoroutine(Behavior parent, IEnumerator coroutine, string coroutineName)
  {
    this.mParent = parent;
    this.mCoroutineEnumerator = coroutine;
    this.mCoroutineName = coroutineName;
    this.mCoroutine = parent.StartCoroutine(this.RunCoroutine());
  }

  public IEnumerator RunCoroutine()
  {
    TaskCoroutine taskCoroutine = this;
    while (!taskCoroutine.mStop && taskCoroutine.mCoroutineEnumerator != null && taskCoroutine.mCoroutineEnumerator.MoveNext())
      yield return taskCoroutine.mCoroutineEnumerator.Current;
    taskCoroutine.mParent.TaskCoroutineEnded(taskCoroutine, taskCoroutine.mCoroutineName);
  }
}
