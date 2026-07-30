// Decompiled with JetBrains decompiler
// Type: NormalTokenManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Threading;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
public class NormalTokenManager : TokenManager<NormalTokenManager>
{
  private CancellationTokenSource m_source;
  private Dictionary<TPSData.TokenType, List<EnemyUnit>> cacheLastAllocateEmys;
  private Dictionary<TPSData.TokenType, NormalTokenManager.DesireRankData> cacheDesireDatas;
  private List<EnemyUnit> cacheStealEmys;
  private static readonly StateFlag ReleaseTokenFlag = StateFlag.BlockSeek | StateFlag.Frozen | StateFlag.Stun;
  private readonly int tokenCDSecond = 3;
  private readonly int collateTokenSecond = 2;

  public Dictionary<int, Tuple<int, float>> allTokenDict { get; private set; }

  public Dictionary<EnemyUnit, int> emyTokenDict { get; private set; }

  public Dictionary<int, int> poolTokenDict { get; private set; }

  public List<NormalTokenManager.TokenCDData> cdTokens { get; private set; }

  private CancellationTokenSource source
  {
    get => this.m_source ?? (this.m_source = new CancellationTokenSource());
  }

  public override void OnEnter()
  {
    base.OnEnter();
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    if (levelSht == null)
    {
      LogManager.LogError("[Token] Dont Find LevelSht");
    }
    else
    {
      base.OnEnter();
      this.allTokenDict = new Dictionary<int, Tuple<int, float>>();
      this.poolTokenDict = new Dictionary<int, int>();
      this.cdTokens = new List<NormalTokenManager.TokenCDData>();
      this.emyTokenDict = new Dictionary<EnemyUnit, int>();
      this.cacheStealEmys = new List<EnemyUnit>();
      this.cacheLastAllocateEmys = new Dictionary<TPSData.TokenType, List<EnemyUnit>>();
      this.cacheDesireDatas = new Dictionary<TPSData.TokenType, NormalTokenManager.DesireRankData>();
      float[] tokenNumber = levelSht.TokenNumber;
      float[] tokenCd = levelSht.TokenCD;
      for (int index1 = 0; index1 < tokenNumber.Length; ++index1)
      {
        if (!this.CheckTokenTypeIsValid(index1 + 1))
        {
          LogManager.LogError($"[Token] TokenType 超界限 type={index1 + 1}");
        }
        else
        {
          int num1 = (int) tokenNumber[index1];
          int index2 = Util.ClamArrayIndex(index1, tokenCd.Length);
          float num2 = tokenCd[index2];
          if (num1 > 0)
          {
            this.allTokenDict[index1 + 1] = new Tuple<int, float>(num1, num2);
            this.poolTokenDict[index1 + 1] = num1;
          }
        }
      }
      foreach (KeyValuePair<int, Tuple<int, float>> keyValuePair in this.allTokenDict)
      {
        if (!this.cacheLastAllocateEmys.TryGetValue((TPSData.TokenType) keyValuePair.Key, out List<EnemyUnit> _))
          this.cacheLastAllocateEmys[(TPSData.TokenType) keyValuePair.Key] = new List<EnemyUnit>();
        if (!this.cacheDesireDatas.TryGetValue((TPSData.TokenType) keyValuePair.Key, out NormalTokenManager.DesireRankData _))
          this.cacheDesireDatas[(TPSData.TokenType) keyValuePair.Key] = new NormalTokenManager.DesireRankData();
      }
      if (this.allTokenDict.Count > 0)
      {
        this.RecollateToken().Forget();
        this.UpdateCDToken().Forget();
      }
      Opsive.Shared.Events.EventHandler.RegisterEvent("AgentSkillEnd", new Action(this.AgentSkillEventFun));
    }
  }

  protected override void OnExit()
  {
    base.OnExit();
    Singleton<NormalTokenManager>.DestroyInstance();
    this.m_source?.Cancel();
    this.m_source = (CancellationTokenSource) null;
    this.allTokenDict?.Clear();
    this.poolTokenDict?.Clear();
    this.cdTokens?.Clear();
    this.emyTokenDict?.Clear();
    this.cacheLastAllocateEmys?.Clear();
    this.cacheDesireDatas?.Clear();
    this.cacheStealEmys?.Clear();
    Opsive.Shared.Events.EventHandler.UnregisterEvent("AgentSkillEnd", new Action(this.AgentSkillEventFun));
  }

  private async UniTaskVoid RecollateToken()
  {
    UniTask uniTask;
    while (!FightDataManager.FightIsEnd())
    {
      uniTask = UniTask.Delay(this.collateTokenSecond * 1000, cancellationToken: this.source.Token);
      await uniTask;
      this.RecalculateTokenData();
    }
    uniTask = UniTask.Delay(100, cancellationToken: this.source.Token);
    await uniTask;
  }

  private void RecalculateTokenData()
  {
    if (!this.CheckCharaValid() || this.emyTokenDict == null)
      return;
    IReadOnlyList<EnemyUnit> allUnit = Singleton<EnemyManager>.instance.GetAllUnit();
    if (allUnit == null)
      return;
    this.ResetEmyDesire(allUnit);
    if (this.cacheDesireDatas.Count <= 0)
      return;
    foreach (KeyValuePair<TPSData.TokenType, List<EnemyUnit>> cacheLastAllocateEmy in this.cacheLastAllocateEmys)
      cacheLastAllocateEmy.Value.Clear();
    foreach (KeyValuePair<TPSData.TokenType, NormalTokenManager.DesireRankData> cacheDesireData in this.cacheDesireDatas)
    {
      if (!cacheDesireData.Value.IsEmpty())
      {
        TPSData.TokenType key = cacheDesireData.Key;
        int num1 = (int) key;
        int num2;
        this.poolTokenDict.TryGetValue(num1, out num2);
        int num3 = 0;
        foreach (KeyValuePair<EnemyUnit, int> keyValuePair in this.emyTokenDict)
        {
          if (keyValuePair.Value == num1)
            ++num3;
        }
        int allocateCount = num3 + num2;
        if (allocateCount != 0)
        {
          this.RecollateEmyToken(cacheDesireData.Value, key, allocateCount);
          List<EnemyUnit> cacheLastAllocateEmy = this.cacheLastAllocateEmys[key];
          this.cacheStealEmys.Clear();
          HashSet<int> intSet = new HashSet<int>();
          for (int index = 0; index < cacheLastAllocateEmy.Count; ++index)
            intSet.Add(cacheLastAllocateEmy[index].UID);
          foreach (KeyValuePair<EnemyUnit, int> keyValuePair in this.emyTokenDict)
          {
            if (keyValuePair.Value == num1 && !intSet.Contains(keyValuePair.Key.UID))
              this.cacheStealEmys.Add(keyValuePair.Key);
          }
          for (int index = 0; index < this.cacheStealEmys.Count; ++index)
            this.GiveBackEnemyToken(this.cacheStealEmys[index], false);
          for (int index = 0; index < cacheLastAllocateEmy.Count; ++index)
          {
            EnemyUnit enemyUnit = cacheLastAllocateEmy[index];
            if (!this.emyTokenDict.TryGetValue(enemyUnit, out int _) && this.GetToken(num1, 1))
              this.AddTokenToEmy(enemyUnit, num1);
          }
        }
      }
    }
  }

  private void RecollateEmyToken(
    NormalTokenManager.DesireRankData desireRankData,
    TPSData.TokenType tokenType,
    int allocateCount)
  {
    List<NormalTokenManager.EngageDesireData> highestDesires = desireRankData.highestDesires;
    List<NormalTokenManager.EngageDesireData> engageDesires = desireRankData.engageDesires;
    List<NormalTokenManager.EngageDesireData> lowestDesires = desireRankData.lowestDesires;
    int num1 = 0;
    List<EnemyUnit> cacheLastAllocateEmy = this.cacheLastAllocateEmys[tokenType];
    if (highestDesires != null && highestDesires.Count > 0)
    {
      int count = highestDesires.Count;
      for (int index = 0; index < count && num1 < allocateCount; ++index)
      {
        cacheLastAllocateEmy.Add(highestDesires[index].emyUnit);
        ++num1;
      }
    }
    if (num1 >= allocateCount)
      return;
    if (engageDesires != null && engageDesires.Count > 0)
    {
      engageDesires.Sort((Comparison<NormalTokenManager.EngageDesireData>) ((a, b) => b.desireNum.CompareTo(a.desireNum)));
      int num2 = Math.Min(allocateCount - num1, engageDesires.Count);
      for (int index = 0; index < num2; ++index)
      {
        cacheLastAllocateEmy.Add(engageDesires[index].emyUnit);
        ++num1;
      }
    }
    if (num1 >= allocateCount || lowestDesires == null || lowestDesires.Count <= 0)
      return;
    int count1 = lowestDesires.Count;
    for (int index = 0; index < count1 && num1 < allocateCount; ++index)
    {
      cacheLastAllocateEmy.Add(lowestDesires[index].emyUnit);
      ++num1;
    }
  }

  private void ResetEmyDesire(IReadOnlyList<EnemyUnit> allUnit)
  {
    if (this.emyTokenDict == null)
      return;
    foreach (KeyValuePair<TPSData.TokenType, NormalTokenManager.DesireRankData> cacheDesireData in this.cacheDesireDatas)
      cacheDesireData.Value.ClearData();
    int count = ((IReadOnlyCollection<EnemyUnit>) allUnit).Count;
    for (int index = 0; index < count; ++index)
    {
      EnemyUnit enemyUnit = allUnit[index];
      this.ReleaseEmyToken(enemyUnit);
      if (enemyUnit != null && !enemyUnit.Invalid())
      {
        TPSData.TokenType tokenType = this.EmyType2TokenType(allUnit[index]);
        Tuple<int, float> tuple;
        if (this.CheckTokenTypeIsValid((int) tokenType) && this.allTokenDict.TryGetValue((int) tokenType, out tuple) && tuple.Item1 > 0)
        {
          NormalTokenManager.DesireRankData desireData;
          if (!this.cacheDesireDatas.TryGetValue(tokenType, out desireData))
          {
            desireData = new NormalTokenManager.DesireRankData();
            this.cacheDesireDatas[tokenType] = desireData;
          }
          if (!this.HandleSpecialRankUnits(enemyUnit, desireData))
          {
            Vector3 position = enemyUnit.beObject.transform.position;
            float compNum = this.DisRate(enemyUnit) * this.CalZoneCoefficient(position);
            desireData.engageDesires.Add(new NormalTokenManager.EngageDesireData()
            {
              desireNum = compNum,
              emyUnit = enemyUnit
            });
            desireData.AddWeight(compNum);
          }
        }
      }
    }
  }

  private bool CheckCharaValid()
  {
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return (UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj != (UnityEngine.Object) null;
    IReadOnlyList<CharacterUnit> allCharacter = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetAllCharacter();
    return allCharacter != null && ((IReadOnlyCollection<CharacterUnit>) allCharacter).Count != 0;
  }

  private bool HandleSpecialRankUnits(EnemyUnit unit, NormalTokenManager.DesireRankData desireData)
  {
    if (this.IsLowestRank(unit))
    {
      desireData.lowestDesires.Add(new NormalTokenManager.EngageDesireData()
      {
        emyUnit = unit
      });
      return true;
    }
    if (!this.IsHighestRank(unit))
      return false;
    desireData.highestDesires.Add(new NormalTokenManager.EngageDesireData()
    {
      emyUnit = unit
    });
    return true;
  }

  private float DisRate(EnemyUnit enemyUnit)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      IReadOnlyList<CharacterUnit> allCharacter = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetAllCharacter();
      float a = 0.0f;
      foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) allCharacter)
      {
        if (!((UnityEngine.Object) characterUnit?.beObject == (UnityEngine.Object) null))
          a = Mathf.Max(a, this.CalculateByChara(enemyUnit, characterUnit.beObject));
      }
      return a;
    }
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    return this.CalculateByChara(enemyUnit, (CharacterObject) characterObj);
  }

  private float CalculateByChara(EnemyUnit enemyUnit, CharacterObject charaObject)
  {
    float f = Vector3.Distance(enemyUnit.beObject.transform.position, charaObject.transform.position);
    if ((double) f >= 50.0)
      return 28f;
    float num = 1f;
    if ((double) f < 25.0)
      num = UnityEngine.Random.Range(0.8f, 1.2f);
    return Mathf.Max((float) (-100.0 * (double) Mathf.Pow(f, 0.1f) + 177.0) * num, 0.0f);
  }

  private TPSData.TokenType EmyType2TokenType(EnemyUnit emy)
  {
    return emy.EnemyLevelSht == null ? TPSData.TokenType.Null : emy.EnemyLevelSht.TokenType;
  }

  private bool IsLowestRank(EnemyUnit emy) => emy.HasState(NormalTokenManager.ReleaseTokenFlag);

  private bool IsHighestRank(EnemyUnit emy)
  {
    if (emy.EmyInSkill())
      return true;
    return emy.LastDamageInfo != null && (double) Time.time - (double) emy.LastDamageInfo.damageTime <= 2.0;
  }

  private void ReleaseEmyToken(EnemyUnit enemyUnit)
  {
    if (this.emyTokenDict == null)
      return;
    lock (this.emyTokenDict)
    {
      if (!this.emyTokenDict.TryGetValue(enemyUnit, out int _) || !enemyUnit.Invalid() && !enemyUnit.HasState(NormalTokenManager.ReleaseTokenFlag))
        return;
      this.GiveBackEnemyToken(enemyUnit);
    }
  }

  private float CalZoneCoefficient(Vector3 emyPos) => 1f;

  private async UniTaskVoid UpdateCDToken()
  {
    UniTask uniTask;
    while (!FightDataManager.FightIsEnd())
    {
      uniTask = UniTask.Delay(this.tokenCDSecond * 1000, cancellationToken: this.source.Token);
      await uniTask;
      if (!LinqExtensions.IsNullOrEmpty<NormalTokenManager.TokenCDData>((IList<NormalTokenManager.TokenCDData>) this.cdTokens))
      {
        for (int index = this.cdTokens.Count - 1; index >= 0; --index)
        {
          NormalTokenManager.TokenCDData cdToken = this.cdTokens[index];
          cdToken.ChangeTime((float) -this.tokenCDSecond);
          this.cdTokens[index] = cdToken;
          if ((double) this.cdTokens[index].cdTime <= 0.0)
          {
            this.GiveBackToken(this.cdTokens[index].tokenType, 1, false);
            this.cdTokens.RemoveAt(index);
          }
        }
      }
    }
    uniTask = UniTask.Delay(100, cancellationToken: this.source.Token);
    await uniTask;
  }

  private bool CheckTokenTypeIsValid(int tokenType) => tokenType > 0 && tokenType < 5;

  private bool CheckTokenInLevel(int tokenType)
  {
    return this.allTokenDict.TryGetValue(tokenType, out Tuple<int, float> _);
  }

  public void GiveBackEnemyToken(EnemyUnit enemy, bool needCD = true)
  {
    int tokenType;
    if (this.emyTokenDict == null || !this.emyTokenDict.TryGetValue(enemy, out tokenType))
      return;
    this.GiveBackToken(tokenType, 1, needCD);
    this.emyTokenDict.Remove(enemy);
  }

  protected override void OnEnemyDieEventFun(EnemyUnit enemy) => this.ReleaseEmyToken(enemy);

  protected void AgentSkillEventFun() => this.RecalculateTokenData();

  public bool EmyOwnerToken(EnemyUnit emy)
  {
    if (this.emyTokenDict == null)
      return false;
    Dictionary<EnemyUnit, int> emyTokenDict = this.emyTokenDict;
    // ISSUE: explicit non-virtual call
    return emyTokenDict != null && (emyTokenDict.TryGetValue(emy, out int _));
  }

  public bool AddTokenToEmy(EnemyUnit unit, int tokenType, int num = 1)
  {
    if (unit == null || unit.Invalid() || num <= 0)
      return false;
    if (!this.CheckTokenTypeIsValid(tokenType))
    {
      LogManager.LogError($"TokenType 超界限 type={tokenType}");
      return false;
    }
    if (!this.CheckTokenInLevel(tokenType))
    {
      LogManager.LogError($"关卡 ID={Singleton<LevelManager>.instance.levelSht.ID},不包含该类型Token TokenType Is  {tokenType}");
      return false;
    }
    if (this.emyTokenDict == null || this.emyTokenDict.TryGetValue(unit, out int _))
      return false;
    this.emyTokenDict[unit] = tokenType;
    return true;
  }

  public bool GetToken(int tokenType, int num)
  {
    lock (this.poolTokenDict)
    {
      if (num <= 0)
        return false;
      if (!this.CheckTokenTypeIsValid(tokenType))
      {
        LogManager.LogError($"TokenType 超界限 type={tokenType}");
        return false;
      }
      if (!this.CheckTokenInLevel(tokenType))
      {
        LogManager.LogError($"关卡 ID={Singleton<LevelManager>.instance.levelSht.ID},不包含该类型Token TokenType Is  {tokenType}");
        return false;
      }
      int num1 = 0;
      this.poolTokenDict.TryGetValue(tokenType, out num1);
      if (num1 < num)
        return false;
      this.poolTokenDict[tokenType] -= num;
      return true;
    }
  }

  public void GiveBackToken(int tokenType, int num, bool needCD = true)
  {
    if (!this.CheckTokenTypeIsValid(tokenType))
    {
      LogManager.LogError($"TokenType Is Invalid {tokenType}");
    }
    else
    {
      if (num <= 0)
        return;
      if (!this.CheckTokenInLevel(tokenType))
      {
        LogManager.LogError($"关卡 ID={Singleton<LevelManager>.instance.levelSht.ID},不包含该类型Token TokenType Is  {tokenType}");
      }
      else
      {
        Tuple<int, float> tuple;
        if (!this.allTokenDict.TryGetValue(tokenType, out tuple))
          return;
        lock (this.poolTokenDict)
        {
          int num1 = tuple.Item1;
          int num2 = this.poolTokenDict[tokenType];
          int num3 = num2;
          int num4 = num1 - num3;
          if (num > num4)
          {
            LogManager.LogError($"回池token {num} 大于最大回池数量 {num4}");
            num = num4;
          }
          if (needCD)
          {
            float time = tuple.Item2;
            if ((double) time > 0.0)
            {
              int num5 = this.cdTokens.Count + num;
              if (this.cdTokens.Capacity < num5)
                this.cdTokens.Capacity = num5;
              for (int index = 0; index < num; ++index)
                this.cdTokens.Add(new NormalTokenManager.TokenCDData(tokenType, time));
              return;
            }
          }
          this.poolTokenDict[tokenType] = num2 + num;
        }
      }
    }
  }

  public struct TokenCDData(int type, float time)
  {
    public float cdTime = time;
    public int tokenType = type;

    public void ChangeTime(float time) => this.cdTime += time;
  }

  public class DesireRankData
  {
    public List<NormalTokenManager.EngageDesireData> lowestDesires;
    public List<NormalTokenManager.EngageDesireData> highestDesires;
    public List<NormalTokenManager.EngageDesireData> engageDesires;

    public float maxWeight { get; private set; }

    public float allWeight { get; private set; }

    public DesireRankData()
    {
      this.lowestDesires = new List<NormalTokenManager.EngageDesireData>();
      this.highestDesires = new List<NormalTokenManager.EngageDesireData>();
      this.engageDesires = new List<NormalTokenManager.EngageDesireData>();
      this.maxWeight = 0.0f;
      this.allWeight = 0.0f;
    }

    public void ClearData()
    {
      this.lowestDesires.Clear();
      this.highestDesires.Clear();
      this.engageDesires.Clear();
      this.maxWeight = 0.0f;
      this.allWeight = 0.0f;
    }

    public bool IsEmpty()
    {
      return LinqExtensions.IsNullOrEmpty<NormalTokenManager.EngageDesireData>((IList<NormalTokenManager.EngageDesireData>) this.lowestDesires) && LinqExtensions.IsNullOrEmpty<NormalTokenManager.EngageDesireData>((IList<NormalTokenManager.EngageDesireData>) this.highestDesires) && LinqExtensions.IsNullOrEmpty<NormalTokenManager.EngageDesireData>((IList<NormalTokenManager.EngageDesireData>) this.engageDesires);
    }

    public void AddWeight(float compNum)
    {
      if ((double) compNum > (double) this.maxWeight)
        this.maxWeight = compNum;
      this.allWeight += compNum;
    }

    public void RmvWeight(float weight) => this.allWeight -= weight;
  }

  public struct EngageDesireData
  {
    public float desireNum;
    public EnemyUnit emyUnit;
  }
}
