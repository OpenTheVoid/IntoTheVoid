// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.AsyncObj`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UniRx.Async;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class AsyncObj<T>
{
  private bool _loadOk;
  private UniTaskCompletionSource<T> asyncGo;
  private T val;
  private UniTask lastTask;

  private UniTask<T> AsyncGo => this.asyncGo.Task;

  public bool Ok => this._loadOk;

  public AsyncObj() => this.asyncGo = new UniTaskCompletionSource<T>();

  private bool LoadOk() => this._loadOk;

  public void SetValue(T go)
  {
    this.val = go;
    this._loadOk = true;
    this.asyncGo.TrySetResult(go);
  }

  public async UniTask<bool> UntilLoadOk()
  {
    AsyncObj<T> asyncObj = this;

    if (asyncObj._loadOk)
      return true;
    try
    {
      await UniTask.WaitUntil(new Func<bool>(asyncObj.LoadOk), cancellationToken: Singleton<RoomManagerDemo>.instance.cts.Token);
      return true;
    }
    catch (OperationCanceledException ex)
    {
      return false;
    }
  }

  public async UniTask<T> UntilLoadVal()
  {
    AsyncObj<T> asyncObj = this;

    if (asyncObj._loadOk)
      return asyncObj.val;
    try
    {
      await UniTask.WaitUntil(new Func<bool>(asyncObj.LoadOk), cancellationToken: Singleton<RoomManagerDemo>.instance.cts.Token);
      return asyncObj.val;
    }
    catch (OperationCanceledException ex)
    {
      return default (T);
    }
  }
}
