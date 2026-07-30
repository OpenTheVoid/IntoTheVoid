// Decompiled with JetBrains decompiler
// Type: TPS.Net.HandlerWrapper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Reflection;

#nullable disable
namespace TPS.Net;

internal class HandlerWrapper
{
  public MessageHandler Handler { get; }

  public object OriginalHandler { get; }

  public HandlerWrapper(MessageHandler handler, object originalHandler = null)
  {
    this.Handler = handler;
    this.OriginalHandler = originalHandler ?? (object) handler;
  }

  public override bool Equals(object obj)
  {
    if (obj is HandlerWrapper handlerWrapper)
    {
      if (this.OriginalHandler == handlerWrapper.OriginalHandler)
        return true;
      return this.OriginalHandler != null && handlerWrapper.OriginalHandler != null && this.OriginalHandler.Equals(handlerWrapper.OriginalHandler);
    }
    Delegate originalHandler = this.OriginalHandler as Delegate;
    if ((object) originalHandler != null)
    {
      Delegate @delegate = obj as Delegate;
      if ((object) @delegate != null)
        return originalHandler.Method.Equals((object) @delegate.Method) && originalHandler.Target == @delegate.Target;
    }
    if (this.OriginalHandler == obj)
      return true;
    return this.OriginalHandler != null && this.OriginalHandler.Equals(obj);
  }

  public override int GetHashCode()
  {
    Delegate originalHandler1 = this.OriginalHandler as Delegate;
    if ((object) originalHandler1 != null)
    {
      MethodInfo method = originalHandler1.Method;
      int hashCode1 = (object) method != null ? method.GetHashCode() : 0;
      object target = originalHandler1.Target;
      int hashCode2 = target != null ? target.GetHashCode() : 0;
      return hashCode1 ^ hashCode2;
    }
    object originalHandler2 = this.OriginalHandler;
    return originalHandler2 == null ? 0 : originalHandler2.GetHashCode();
  }
}
