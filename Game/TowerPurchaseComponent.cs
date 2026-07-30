// Decompiled with JetBrains decompiler
// Type: TowerPurchaseComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class TowerPurchaseComponent : EntityComponentBase
{
  public override IComponent Copy() => (IComponent) ReferencePool.Acquire<TowerPurchaseComponent>();

  public static InteractiveUnit interactiveUnit { get; private set; }

  public override bool OnEnter()
  {
    if (this.m_Entity.OriginalCreator is InteractiveUnit originalCreator)
    {
      TowerPurchaseComponent.interactiveUnit = originalCreator;
      GameEntry.Lua.OpenUIWindow(LuaWindowConfig.TowerPurchaseWindow);
    }
    return true;
  }
}
