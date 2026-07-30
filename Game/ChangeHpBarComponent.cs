// Decompiled with JetBrains decompiler
// Type: ChangeHpBarComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.GameEvent;

#nullable disable
public class ChangeHpBarComponent : BuffComponentBase
{
  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) ReferencePool.Acquire<ChangeHpBarComponent>();

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    switch (this.m_BuffTarget)
    {
      case EnemyUnit enemyUnit:
        Singleton<GameEventManager>.instance.RemoveByTag((BaseUnit) enemyUnit, "GameEventHpSliderHUD");
        GameEventManager.RemoveGameEvent<GameEventEnemyUnitFalterSliderHUD>((BaseUnit) enemyUnit);
        GameEventManager.AddGameEvent<GameEventEnemyUnitCountHpSliderHUD>((BaseUnit) enemyUnit);
        break;
      case InteractiveUnit interactiveUnit:
        Singleton<GameEventManager>.instance.RemoveByTag((BaseUnit) interactiveUnit, "GameEventHpSliderHUD");
        GameEventManager.AddGameEvent<GameEventInteractionUnitCountHpSliderHUD>((BaseUnit) interactiveUnit);
        break;
      default:
        LogManager.LogError("更换血条样式：次数盾");
        break;
    }
    return true;
  }

  public override bool OnExit()
  {
    switch (this.m_BuffTarget)
    {
      case EnemyUnit enemyUnit:
        Singleton<GameEventManager>.instance.RemoveByTag((BaseUnit) enemyUnit, "GameEventHpSliderHUD");
        GameEventManager.AddGameEvent<GameEventEnemyUnitFalterSliderHUD>((BaseUnit) enemyUnit);
        GameEventManager.AddGameEvent<GameEventEnemyUnitHpSliderHUD>((BaseUnit) enemyUnit);
        break;
      case InteractiveUnit interactiveUnit:
        Singleton<GameEventManager>.instance.RemoveByTag((BaseUnit) interactiveUnit, "GameEventHpSliderHUD");
        GameEventManager.AddGameEvent<GameEventInteractionHpSliderHUD>((BaseUnit) interactiveUnit);
        break;
      default:
        LogManager.LogError("更换血条样式：次数盾");
        break;
    }
    return true;
  }
}
