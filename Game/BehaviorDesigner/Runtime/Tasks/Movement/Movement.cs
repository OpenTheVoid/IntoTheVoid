// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.Movement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

public abstract class Movement : Action
{
  protected abstract bool SetDestination(Vector3 destination);

  protected abstract void UpdateRotation(bool update);

  protected abstract bool HasPath();

  protected abstract Vector3 Velocity();

  protected abstract bool HasArrived();

  protected abstract void Stop();
}
