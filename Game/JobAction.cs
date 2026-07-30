// Decompiled with JetBrains decompiler
// Type: JobAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Unity.Collections.LowLevel.Unsafe;

#nullable disable
public struct JobAction : IDisposable
{
  [NativeDisableUnsafePtrRestriction]
  private unsafe void* m_Ptr;
  private ulong m_Handle;

  public unsafe JobAction(Action aCallback)
  {
    this.m_Ptr = UnsafeUtility.PinGCArrayAndGetDataAddress((Array) new Action[1]
    {
      aCallback
    }, out this.m_Handle);
  }

  public void Invoke()
  {
    Action callback = this.Callback;
    if (callback == null)
      return;
    callback();
  }

  public unsafe Action Callback
  {
    get => UnsafeUtility.ReadArrayElement<Action>(this.m_Ptr, 0);
    set
    {
      this.Dispose();
      this.m_Ptr = UnsafeUtility.PinGCArrayAndGetDataAddress((Array) new Action[1]
      {
        value
      }, out this.m_Handle);
    }
  }

  public unsafe void Dispose()
  {
    if (this.m_Handle == 0UL)
      return;
    UnsafeUtility.ReleaseGCObject(this.m_Handle);
    this.m_Ptr = (void*) null;
    this.m_Handle = 0UL;
  }

  public static implicit operator Action(JobAction aCallback) => aCallback.Callback;

  public static explicit operator JobAction(Action aCallback) => new JobAction(aCallback);
}
