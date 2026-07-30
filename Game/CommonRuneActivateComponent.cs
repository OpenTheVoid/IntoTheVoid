// Decompiled with JetBrains decompiler
// Type: CommonRuneActivateComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;

#nullable disable
public class CommonRuneActivateComponent : CommonComponentBase
{
  public OnlyObjectType boxType;
  public RuneType runeType;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    CommonRuneActivateComponent activateComponent = ReferencePool.Acquire<CommonRuneActivateComponent>();
    activateComponent.boxType = this.boxType;
    activateComponent.runeType = this.runeType;
    return (IComponent) activateComponent;
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    InteractiveUnit runeBoxUnit = this.GetRuneBoxUnit();
    if (runeBoxUnit == null)
    {
      LogManager.LogError($"找不到关联的宝箱 boxType={this.boxType}");
      return false;
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RuneType>((object) runeBoxUnit, "OnRuneActivate", this.runeType);
    return true;
  }

  public override bool OnExit() => true;

  private InteractiveUnit GetRuneBoxUnit()
  {
    return Singleton<MapManager>.instance.GetOnlyObject(this.boxType).TryGetBeUnit() as InteractiveUnit;
  }
}
