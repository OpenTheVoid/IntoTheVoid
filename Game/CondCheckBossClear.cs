// Decompiled with JetBrains decompiler
// Type: CondCheckBossClear
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.Spawner;

#nullable disable
public class CondCheckBossClear : ConditionBase
{
  public override IConditionComponent Copy()
  {
    return (IConditionComponent) ReferencePool.Acquire<CondCheckBossClear>();
  }

  public override bool OnCondition() => Singleton<RORSpawnManager>.instance.bossIsClear;
}
