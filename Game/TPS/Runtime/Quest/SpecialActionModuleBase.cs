// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.SpecialActionModuleBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Quest;

public abstract class SpecialActionModuleBase
{
  public abstract int GetKey(ValuePars data);

  public abstract bool CheckCondition(ValuePars pars);

  public abstract void Add(ActionConditionParams actionConditionParams);

  public abstract void Remove(ActionConditionParams actionConditionParams);
}
