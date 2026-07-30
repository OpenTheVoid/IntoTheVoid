// Decompiled with JetBrains decompiler
// Type: UniTaskExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Threading;
using UniRx.Async;
using UnityEngine;

#nullable disable
public static class UniTaskExtensions
{
  public static async UniTask TimeoutRealtime(this UniTask task, float seconds)
  {
    UniTask uniTask = UniTask.Delay(TimeSpan.FromSeconds((double) seconds), true);
    if (await UniTask.WhenAny(new UniTask[2]
    {
      task,
      uniTask
    }) == 1)
      throw new TimeoutException();
    await task;
  }

  public static void SafeCancel(this CancellationTokenSource source)
  {
    if (source.IsCancellationRequested)
      return;
    source.Cancel();
  }

  public static async UniTask<bool> WaitUntilTimeout(Func<bool> predicate, float timeoutSeconds)
  {
    float timer = 0.0f;
    while (!predicate())
    {
      timer += Time.unscaledDeltaTime;
      if ((double) timer >= (double) timeoutSeconds)
        return false;
      await UniTask.Yield();
    }
    return true;
  }
}
