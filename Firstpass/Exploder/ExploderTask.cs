// Decompiled with JetBrains decompiler
// Type: Exploder.ExploderTask
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Diagnostics;

#nullable disable
namespace Exploder;

internal abstract class ExploderTask
{
  protected Core core;

  public abstract TaskType Type { get; }

  public Stopwatch Watch { get; private set; }

  protected ExploderTask(Core Core)
  {
    this.core = Core;
    this.Watch = Stopwatch.StartNew();
  }

  public virtual void OnDestroy()
  {
  }

  public virtual void Init()
  {
    this.Watch.Reset();
    this.Watch.Start();
  }

  public abstract bool Run(float frameBudget);
}
