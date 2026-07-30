// Decompiled with JetBrains decompiler
// Type: DestroyComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class DestroyComponent : EntityComponentBase
{
  public DestroyType type;
  public SharedPInt destroyDelay;
  public SharedPInt reallyDestroyTimer;
  public SharedPInt effectID;

  public override void EditorInit()
  {
    this.type = DestroyType.All;
    this.destroyDelay = SharedPInt.Acquire();
    this.reallyDestroyTimer = SharedPInt.Acquire();
  }

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.OnEnter((BaseUnit) this.m_Entity);
    return base.OnEnter();
  }

  public override void OnEnter(BaseUnit context)
  {
    if (!(context is EntityUnit entityUnit))
      return;
    int uid = context.UID;
    SharedPInt destroyDelay = this.destroyDelay;
    float delayTime = (destroyDelay != null ? (float) destroyDelay.GetValue(uid) : 0.0f) / 1000f;
    SharedPInt effectId = this.effectID;
    int effectIDValue = effectId != null ? effectId.GetValue(uid) : 0;
    entityUnit.DestroyProgress(this.type, effectIDValue, delayTime);
  }

  public override bool OnExit() => base.OnExit();
}
