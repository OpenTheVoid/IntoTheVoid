// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.TestScripts.AutoSkillTest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.GameCheat.Runtime;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.TestScripts;

public class AutoSkillTest
{
  public static List<AutoSkillTest.TestResult> Results = new List<AutoSkillTest.TestResult>();
  private static bool _isRunning = false;
  private static bool continueFlag = false;

  public static void Run(List<object> args)
  {
    if (AutoSkillTest._isRunning)
    {
      Debug.LogWarning((object) "AutoSkillTest is already running.");
    }
    else
    {
      AutoSkillTest._isRunning = true;
      AutoSkillTest.Results.Clear();
      string mode = "all";
      targetId = 0;
      if (args != null && args.Count > 0)
      {
        if (args[0] is string str)
          mode = str;
        int result;
        if ((args.Count <= 1 || !(args[1] is int targetId)) && args.Count > 1 && args[1] is string s && int.TryParse(s, out result))
          targetId = result;
      }
      AutoSkillTest.RunTask(mode, targetId).Forget();
    }
  }

  private static async UniTaskVoid RunTask(string mode, int targetId)
  {
    Debug.Log((object) $"[AutoSkillTest] Start running mode: {mode}, targetId: {targetId}");
    try
    {
      switch (mode.ToLower())
      {
        case "monster":
          if (targetId > 0)
          {
            await AutoSkillTest.SingleMonster(targetId);
            break;
          }
          await AutoSkillTest.Monsters();
          break;
        case "character":
          await AutoSkillTest.Characters();
          break;
        case "continue":
          AutoSkillTest.Continue();
          break;
        default:
          UniTask uniTask = AutoSkillTest.Characters();
          await uniTask;
          Singleton<CharacterManager>.instance.Character.CanBeHurt = false;
          uniTask = AutoSkillTest.Monsters();
          await uniTask;
          break;
      }
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"[AutoSkillTest] Global Error: {ex}");
    }
    finally
    {
      AutoSkillTest._isRunning = false;
      Debug.Log((object) $"[AutoSkillTest] Finished. Total Tested: {AutoSkillTest.Results.Count}, Failed: {AutoSkillTest.Results.Count<AutoSkillTest.TestResult>((Func<AutoSkillTest.TestResult, bool>) (x => !x.Success))}");
    }
  }

  public static async void AllInOne()
  {
    UniTask uniTask = AutoSkillTest.Characters();
    await uniTask;
    Singleton<CharacterManager>.instance.Character.CanBeHurt = false;
    uniTask = AutoSkillTest.Monsters();
    await uniTask;
  }

  public static async void OnlyCharacter() => await AutoSkillTest.Characters();

  public static async void OnlyMonster()
  {
    Singleton<CharacterManager>.instance.Character.CanBeHurt = false;
    await AutoSkillTest.Monsters();
  }

  public static async void Continue()
  {
    AutoSkillTest.continueFlag = true;
    AutoSkillTest.AllInOne();
  }

  public static async void SpecifyMonster(int id) => await AutoSkillTest.SingleMonster(id);

  public static void DrawIdBtn(string t, int id)
  {
    MonoSingleton<AutoSkillMono>.GetInstance().SetId(t, id);
  }

  private static async UniTask Monsters()
  {
    GameEntry.Base.GameSpeed = 6f;
    List<EnemyLevelSht> list = Singleton<ExcelDataLoader>.instance.GetList<EnemyLevelSht>();
    List<EnemyLevelSht> enemyLevelShtList1 = new List<EnemyLevelSht>();
    foreach (EnemySht enemySht in Singleton<ExcelDataLoader>.instance.GetList<EnemySht>())
    {
      EnemySht x = enemySht;
      EnemyLevelSht enemyLevelSht = list.Find((Predicate<EnemyLevelSht>) (y => y.EnemyID == x.ID));
      if (enemyLevelSht != null)
        enemyLevelShtList1.Add(Singleton<ExcelDataLoader>.instance.Get<EnemyLevelSht>(enemyLevelSht.ID));
    }
    List<EnemyLevelSht> all1 = enemyLevelShtList1.FindAll((Predicate<EnemyLevelSht>) (x => x.EnmType == EnmType.Puny));
    List<EnemyLevelSht> all2 = enemyLevelShtList1.FindAll((Predicate<EnemyLevelSht>) (x => x.EnmType == EnmType.Ordinary));
    List<EnemyLevelSht> all3 = enemyLevelShtList1.FindAll((Predicate<EnemyLevelSht>) (x => x.EnmType == EnmType.Elite));
    List<EnemyLevelSht> all4 = enemyLevelShtList1.FindAll((Predicate<EnemyLevelSht>) (x => x.EnmType == EnmType.Epic));
    List<EnemyLevelSht> enemyLevelShtList2 = new List<EnemyLevelSht>();
    enemyLevelShtList2.AddRange((IEnumerable<EnemyLevelSht>) all1);
    enemyLevelShtList2.AddRange((IEnumerable<EnemyLevelSht>) all2);
    enemyLevelShtList2.AddRange((IEnumerable<EnemyLevelSht>) all3);
    enemyLevelShtList2.AddRange((IEnumerable<EnemyLevelSht>) all4);
    foreach (EnemyLevelSht x in enemyLevelShtList2)
    {
      try
      {
        await AutoSkillTest.SingleMonster(x.ID);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"[AutoSkillTest] Monster {x.ID} failed: {ex}");
        AutoSkillTest.Results.Add(new AutoSkillTest.TestResult()
        {
          Id = x.ID,
          Type = "Monster",
          Success = false,
          Message = ex.Message
        });
      }
    }
  }

  private static async UniTask SingleMonster(int enemyLevelId)
  {
    CheatCommands._woodenBeUnit = (BeAIUnit) null;
    EnemyLevelSht sht = Singleton<ExcelDataLoader>.instance.Get<EnemyLevelSht>(enemyLevelId);
    BeAIUnit unit;
    if (Singleton<ExcelDataLoader>.instance.Get<EnemySht>(sht.EnemyID) == null)
    {
      sht = (EnemyLevelSht) null;
      unit = (BeAIUnit) null;
    }
    else if (AutoSkillTest.continueFlag && AutoSkillTestConf.continueId != sht.EnemyID)
    {
      sht = (EnemyLevelSht) null;
      unit = (BeAIUnit) null;
    }
    else
    {
      AutoSkillTest.continueFlag = false;
      if (AutoSkillTestConf.IgnoreGeneral.Contains(sht.EnemyID))
      {
        sht = (EnemyLevelSht) null;
        unit = (BeAIUnit) null;
      }
      else
      {
        AutoSkillTest.DrawIdBtn("monster", sht.EnemyID);
        CheatCommands.CommandSpawnTargetEnemy(enemyLevelId);
        float startTime = Time.realtimeSinceStartup;
        UniTask uniTask = UniTask.WaitUntil((Func<bool>) (() => CheatCommands._woodenBeUnit != null || (double) Time.realtimeSinceStartup - (double) startTime > 10.0));
        await uniTask;
        if (CheatCommands._woodenBeUnit == null)
        {
          LogManager.LogError("生成敌人超时");
          sht = (EnemyLevelSht) null;
          unit = (BeAIUnit) null;
        }
        else
        {
          unit = CheatCommands._woodenBeUnit;
          int skillTime = 3000;
          switch (sht.EnmType)
          {
            case EnmType.Elite:
            case EnmType.Epic:
              skillTime = 5000;
              break;
          }
          for (int i = 0; i < 25; ++i)
          {
            int s = i;
            uniTask = UniTask.Delay(skillTime);
            await uniTask;
            if (unit.IsDead)
            {
              sht = (EnemyLevelSht) null;
              unit = (BeAIUnit) null;
              return;
            }
            if (unit.isDestroyed)
            {
              sht = (EnemyLevelSht) null;
              unit = (BeAIUnit) null;
              return;
            }
            if (s >= unit.GetSKills().Length)
            {
              unit.SetDead();
              foreach (EntityUnit entityUnit in (IEnumerable<EntityUnit>) Singleton<EntityManager>.instance.GetAllUnit())
              {
                if (!entityUnit.isDestroyed && !entityUnit.IsDead && entityUnit.OriginalCreator == unit)
                  entityUnit.SetDead();
              }
              await UniTask.Delay(skillTime);
              sht = (EnemyLevelSht) null;
              unit = (BeAIUnit) null;
              return;
            }
            unit.ActionSkill(s);
          }
          sht = (EnemyLevelSht) null;
          unit = (BeAIUnit) null;
        }
      }
    }
  }

  private static async UniTask ChaSkill()
  {
    SkillAbility[] skillAbilityArray = Singleton<CharacterManager>.instance.Character.GetSkillAbilities();
    for (int index = 0; index < skillAbilityArray.Length; ++index)
    {
      SkillAbility skillAbility = skillAbilityArray[index];
      switch (skillAbility.m_SkillIndex)
      {
        case SkillIndex.Skill_N:
        case SkillIndex.Skill_T1:
        case SkillIndex.Skill_T2:
        case SkillIndex.Skill_Replace:
        case SkillIndex.Skill_killReplace:
        case SkillIndex.Skill_T3:
        case SkillIndex.Skill_M:
        case SkillIndex.Skill_ExitTransform:
          continue;
        default:
          await AutoSkillTest.SingleChaSkill(skillAbility.m_SkillIndex);
          continue;
      }
    }
    skillAbilityArray = (SkillAbility[]) null;
  }

  private static async UniTask ChaNormal()
  {
    SelfUnit cha = Singleton<CharacterManager>.instance.Character;
    if (cha.characterSht.WeaponList == null)
    {
      cha = (SelfUnit) null;
    }
    else
    {
      for (int i = 0; i < cha.characterSht.WeaponList.Length; ++i)
      {
        Singleton<CharacterManager>.instance.ChangeCharacterWeaponID(i);
        await UniTask.Delay(1000);
        for (int j = 0; j < 3; ++j)
        {
          Singleton<SkillManager>.GetInstance().TryStartSkillAbility(SkillIndex.Skill_N);
          await UniTask.Delay(200);
        }
      }
      cha = (SelfUnit) null;
    }
  }

  private static async UniTask SingleChaSkill(SkillIndex skillIndex)
  {
    Singleton<SkillManager>.GetInstance().TryStartSkillAbility(skillIndex);
    await UniTask.Delay(5000);
  }

  private static async UniTask Characters()
  {
    GameEntry.Base.GameSpeed = 2f;
    int[] validid = new int[11]
    {
      16100031,
      16100034,
      16100035,
      16100038,
      16100039,
      16100040,
      16100044,
      16100055,
      16100023,
      16100015,
      307
    };
    foreach (CharacterSht characterSht in Singleton<ExcelDataLoader>.GetInstance().GetList<CharacterSht>())
    {
      CharacterSht x = characterSht;
      if (((IEnumerable<int>) validid).Contains<int>(x.ID))
      {
        try
        {
          if (AutoSkillTest.continueFlag)
          {
            if (AutoSkillTestConf.continueId != x.ID)
              continue;
          }
          AutoSkillTest.continueFlag = false;
          if (!AutoSkillTestConf.IgnoreGeneral.Contains(x.ID))
          {
            List<int> frames = ((IEnumerable<int>) x.FrameList).ToList<int>().Where<int>((Func<int, bool>) (a => Singleton<ExcelDataLoader>.instance.Get<ItemSht>(a) != null)).Select<int, int>((Func<int, int>) (a => Singleton<ExcelDataLoader>.instance.Get<ItemSht>(a).LinkID)).ToList<int>();
            if (frames.Count != 0)
            {
              if (x.WeaponList != null)
              {
                if (x.WeaponList.Length != 0)
                {
                  if (x.CampType == CampType.Char)
                  {
                    AutoSkillTest.DrawIdBtn("character", x.ID);
                    AutoSkillTest.ChangeCharacterId(x.ID);
                    await UniTask.Delay(3000);
                    await AutoSkillTest.ChaNormal();
                    await AutoSkillTest.ChaSkill();
                    await UniTask.Delay(3000);
                    foreach (int frameId in frames)
                    {
                      try
                      {
                        if (AutoSkillTest.continueFlag)
                        {
                          if (AutoSkillTestConf.continueId != x.ID)
                            continue;
                        }
                        AutoSkillTest.continueFlag = false;
                        if (!AutoSkillTestConf.IgnoreGeneral.Contains(frameId))
                        {
                          AutoSkillTest.DrawIdBtn("frame", frameId);
                          if (Singleton<CharacterManager>.instance.Character.frameID != frameId)
                          {
                            CheatCommands.ReplaceCharacterFrame(frameId);
                            await UniTask.Delay(3000);
                            Singleton<CharacterManager>.instance.CharacterObj.CharacterLocomotion.SetPosition(Vector3.zero, false);
                            await UniTask.Delay(1000);
                            await AutoSkillTest.ChaSkill();
                            await UniTask.Delay(3000);
                            AutoSkillTest.Results.Add(new AutoSkillTest.TestResult()
                            {
                              Id = frameId,
                              Type = "CharacterFrame",
                              Success = true
                            });
                          }
                        }
                      }
                      catch (Exception ex)
                      {
                        Debug.LogError((object) $"[AutoSkillTest] Character Frame {frameId} failed: {ex}");
                        AutoSkillTest.Results.Add(new AutoSkillTest.TestResult()
                        {
                          Id = frameId,
                          Type = "CharacterFrame",
                          Success = false,
                          Message = ex.Message
                        });
                      }
                    }
                    AutoSkillTest.Results.Add(new AutoSkillTest.TestResult()
                    {
                      Id = x.ID,
                      Type = "Character",
                      Success = true
                    });
                    frames = (List<int>) null;
                  }
                  else
                    continue;
                }
                else
                  continue;
              }
              else
                continue;
            }
            else
              continue;
          }
          else
            continue;
        }
        catch (Exception ex)
        {
          Debug.LogError((object) $"[AutoSkillTest] Character {x.ID} failed: {ex}");
          AutoSkillTest.Results.Add(new AutoSkillTest.TestResult()
          {
            Id = x.ID,
            Type = "Character",
            Success = false,
            Message = ex.Message
          });
        }
        x = (CharacterSht) null;
      }
    }
    validid = (int[]) null;
  }

  private static void ChangeCharacterId(int characterId)
  {
    Singleton<LevelManager>.instance.SetCharacterSquad(new Dictionary<int, ItemData>()
    {
      {
        1,
        new ItemData() { ItemID = characterId, Rank = 1 }
      }
    });
    if (Singleton<CharacterManager>.GetInstance().GetUnitByExcelID(characterId, true) == null)
      Singleton<TeamManager>.GetInstance().PreloadCharacter(characterId);
    else
      Singleton<TeamManager>.GetInstance().NormalChangeCharacter(characterId);
  }

  public class TestResult
  {
    public int Id;
    public string Type;
    public bool Success;
    public string Message;
  }
}
