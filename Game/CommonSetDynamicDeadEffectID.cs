// Decompiled with JetBrains decompiler
// Type: CommonSetDynamicDeadEffectID
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class CommonSetDynamicDeadEffectID : CommonComponentBase
{
  public SharedPBeUnit TargetBeUnit;
  public EnemyUnit.DeadType EffectDeadType;
  public EnemyAsset.DeadEffect Effect;

  public override void EditorInit() => this.TargetBeUnit = SharedPBeUnit.Acquire();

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
    this.OnEnter(this.Self);
    return true;
  }

  public override void OnEnter(BaseUnit context)
  {
    BeUnit beUnit = (this.TargetBeUnit?.GetValue(context.UID) ?? (BeUnit) null) ?? CommonComponentBase.GetCasterFromContext(context);
    if (beUnit == null || this.Effect == null || !(beUnit is EnemyUnit enemyUnit))
      return;
    enemyUnit.SetDynamicDeadEffectByType(this.EffectDeadType, this.Effect);
  }

  public override bool OnExit() => true;
}
