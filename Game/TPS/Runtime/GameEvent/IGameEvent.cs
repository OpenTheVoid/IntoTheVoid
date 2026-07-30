// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.IGameEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.GameEvent;

public abstract class IGameEvent
{
  protected BaseUnit target;

  public virtual bool AllowMultiple => true;

  public abstract string GameEventTag { get; }

  public virtual void Init(BaseUnit baseUnit) => this.target = baseUnit;

  public abstract void UnInit();
}
