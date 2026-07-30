// Decompiled with JetBrains decompiler
// Type: WeakTokenManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class WeakTokenManager : TokenManager<WeakTokenManager>
{
  private static int MaxWeakToken = 2;
  private int leftOfToken;

  public Dictionary<EnemyUnit, int> emyTokenDict { get; private set; }

  public override void OnEnter()
  {
    base.OnEnter();
    this.emyTokenDict = new Dictionary<EnemyUnit, int>(10);
    WeakTokenManager.MaxWeakToken = Singleton<LevelManager>.instance.levelSht.WeakToken;
    this.leftOfToken = WeakTokenManager.MaxWeakToken;
  }

  protected override void OnExit()
  {
    base.OnExit();
    Singleton<WeakTokenManager>.DestroyInstance();
    this.emyTokenDict?.Clear();
  }

  public bool TokenIsEnough(int needCount) => this.leftOfToken >= needCount;

  public bool AddWeakTokenToEmy(EnemyUnit emyUnit, int num)
  {
    num = Mathf.Min(num, this.leftOfToken);
    if (num <= 0 || (emyUnit != null ? (emyUnit.Invalid() ? 1 : 0) : 1) != 0)
      return false;
    int num1;
    this.emyTokenDict.TryGetValue(emyUnit, out num1);
    int num2 = num1 + num;
    this.emyTokenDict[emyUnit] = num2;
    this.leftOfToken -= num;
    return true;
  }

  public void GiveBackWeakToken(EnemyUnit emyUnit, int num)
  {
    int a;
    if (this.emyTokenDict == null || !this.emyTokenDict.TryGetValue(emyUnit, out a))
      return;
    num = Mathf.Min(a, num);
    int num1 = a - num;
    this.emyTokenDict[emyUnit] = num1;
    if (num1 <= 0)
      this.emyTokenDict.Remove(emyUnit);
    this.leftOfToken = Mathf.Min(this.leftOfToken + num, WeakTokenManager.MaxWeakToken);
  }

  protected override void OnEnemyDieEventFun(EnemyUnit enemyUnit)
  {
    int num;
    if (!this.emyTokenDict.TryGetValue(enemyUnit, out num))
      return;
    this.emyTokenDict.Remove(enemyUnit);
    this.leftOfToken = Mathf.Min(this.leftOfToken + num, WeakTokenManager.MaxWeakToken);
  }
}
