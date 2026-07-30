// Decompiled with JetBrains decompiler
// Type: TPS.Net.ResExecutor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Reflection;
using TPS.RunTime;

#nullable disable
namespace TPS.Net;

public class ResExecutor : TimerCacheBase
{
  private object handler;
  private MethodInfo method;
  private object[] paramArray;
  private DateTime lastExecuteTime;
  private static readonly float TimeOutMinutes = 5f;

  public static ResExecutor Create(MethodInfo method, object handler)
  {
    if (method == (MethodInfo) null || handler == null)
    {
      LogManager.NetLogError($"[ResExecutor] 在创建对象时有问题 Method={method?.Name} handle={handler?.GetType()}");
      return (ResExecutor) null;
    }
    ResExecutor resExecutor = new ResExecutor();
    resExecutor.method = method;
    resExecutor.handler = handler;
    resExecutor.MaxWaitMinutes = ResExecutor.TimeOutMinutes;
    return resExecutor;
  }

  public void ExecuteMethod(object parameter)
  {
    if (this.handler == null || parameter == null)
    {
      LogManager.NetLogError($"[ResExecutor] Method={this.method?.Name} 在执行调用函数时参数传递有问题 handle={this.handler?.GetType()}, parameter={parameter?.GetType()}");
    }
    else
    {
      this.UpdateAccessTime();
      if (this.paramArray == null)
        this.paramArray = new object[1];
      this.paramArray[0] = parameter;
      this.method.Invoke(this.handler, this.paramArray);
    }
  }

  public override void Release()
  {
    if (this.paramArray != null && this.paramArray.Length != 0)
      this.paramArray[0] = (object) null;
    this.paramArray = (object[]) null;
    this.method = (MethodInfo) null;
    this.handler = (object) null;
  }
}
