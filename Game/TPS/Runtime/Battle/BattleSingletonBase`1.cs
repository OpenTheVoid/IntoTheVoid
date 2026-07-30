// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BattleSingletonBase`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Battle;

public class BattleSingletonBase<T> : Singleton<T> where T : class, new()
{
  public virtual void OnEnter()
  {
  }

  protected override void OnExit()
  {
  }

  public new static void SafeExit()
  {
    if ((object) Singleton<T>.s_instance == null || !(Singleton<T>.s_instance is BattleSingletonBase<T> instance))
      return;
    instance.OnExit();
  }
}
