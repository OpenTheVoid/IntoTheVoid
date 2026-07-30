// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondOnCharacterLoginBattleChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondOnCharacterLoginBattleChecker : ConditionBase
{
  public CondOnCharacterLoginBattleChecker.TriggerEventType TriggerType;
  public CondOnCharacterLoginBattleChecker.ICondCheckCharacter[] CondFunc;
  public CondOnCharacterLoginBattleChecker.LogicType ELogicType;

  public override void OnAwake(int uid)
  {
    CondOnCharacterLoginBattleChecker.ICondCheckCharacter[] condFunc = this.CondFunc;
    if (condFunc == null)
      return;
    condFunc.SafeSetReferenceID(uid);
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit1))
      return false;
    CharacterUnit beUnit2 = (CharacterUnit) null;
    switch (this.TriggerType)
    {
      case CondOnCharacterLoginBattleChecker.TriggerEventType.OnCharaLoginBattle:
      case CondOnCharacterLoginBattleChecker.TriggerEventType.OnCharaExitBattle:
        beUnit2 = beUnit1.Target as CharacterUnit;
        break;
      default:
        LogManager.LogError("未实现");
        break;
    }
    if (beUnit2 == null)
      return false;
    bool flag = true;
    switch (this.ELogicType)
    {
      case CondOnCharacterLoginBattleChecker.LogicType.And:
        if (this.CondFunc != null)
        {
          foreach (CondOnCharacterLoginBattleChecker.ICondCheckCharacter condCheckCharacter in this.CondFunc)
          {
            if (condCheckCharacter != null)
              flag &= condCheckCharacter.Check(beUnit2);
          }
          break;
        }
        break;
      case CondOnCharacterLoginBattleChecker.LogicType.Or:
        if (this.CondFunc != null)
        {
          foreach (CondOnCharacterLoginBattleChecker.ICondCheckCharacter condCheckCharacter in this.CondFunc)
          {
            if (condCheckCharacter != null)
              flag |= condCheckCharacter.Check(beUnit2);
          }
          break;
        }
        break;
      default:
        LogManager.LogError("未实现!");
        break;
    }
    return flag;
  }

  public override IConditionComponent Copy()
  {
    CondOnCharacterLoginBattleChecker loginBattleChecker = ReferencePool.Acquire<CondOnCharacterLoginBattleChecker>();
    loginBattleChecker.TriggerType = this.TriggerType;
    loginBattleChecker.ELogicType = this.ELogicType;
    CondOnCharacterLoginBattleChecker.ICondCheckCharacter[] condFunc = this.CondFunc;
    loginBattleChecker.CondFunc = condFunc != null ? condFunc.Copy() : (CondOnCharacterLoginBattleChecker.ICondCheckCharacter[]) null;
    return (IConditionComponent) loginBattleChecker;
  }

  public override void Clear()
  {
    CondOnCharacterLoginBattleChecker.ICondCheckCharacter[] condFunc = this.CondFunc;
    if (condFunc == null)
      return;
    condFunc.Release();
  }

  public enum TriggerEventType
  {
    OnCharaLoginBattle,
    OnCharaExitBattle,
  }

  public enum LogicType
  {
    And,
    Or,
  }

  public interface ICondCheckCharacter : 
    IDynamicParams<CondOnCharacterLoginBattleChecker.ICondCheckCharacter>,
    IDynamicReference,
    IDynamicCopy<CondOnCharacterLoginBattleChecker.ICondCheckCharacter>,
    IReference,
    IDynamicEditorInit
  {
    bool Check(CharacterUnit beUnit);
  }

  public class CondCharacterIDChecker : 
    CondOnCharacterLoginBattleChecker.ICondCheckCharacter,
    IDynamicParams<CondOnCharacterLoginBattleChecker.ICondCheckCharacter>,
    IDynamicReference,
    IDynamicCopy<CondOnCharacterLoginBattleChecker.ICondCheckCharacter>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPInt ID;

    public void SafeSetReferenceID(int uid) => this.ID?.SafeSetReferenceID(uid);

    public CondOnCharacterLoginBattleChecker.ICondCheckCharacter Copy()
    {
      CondOnCharacterLoginBattleChecker.CondCharacterIDChecker characterIdChecker = ReferencePool.Acquire<CondOnCharacterLoginBattleChecker.CondCharacterIDChecker>();
      characterIdChecker.ID = this.ID?.Copy();
      return (CondOnCharacterLoginBattleChecker.ICondCheckCharacter) characterIdChecker;
    }

    public void Clear()
    {
      SharedPInt id = this.ID;
      if (id == null)
        return;
      ((IReference) id).Release();
    }

    public bool Check(CharacterUnit beUnit)
    {
      return beUnit != null && this.ID != null && beUnit.ExcelID == this.ID.Value;
    }

    public void EditorInit()
    {
    }
  }

  public class CondCharacterUnitChecker : 
    CondOnCharacterLoginBattleChecker.ICondCheckCharacter,
    IDynamicParams<CondOnCharacterLoginBattleChecker.ICondCheckCharacter>,
    IDynamicReference,
    IDynamicCopy<CondOnCharacterLoginBattleChecker.ICondCheckCharacter>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBeUnit m_Unit;

    public void SafeSetReferenceID(int uid) => this.m_Unit.SafeSetReferenceID(uid);

    public CondOnCharacterLoginBattleChecker.ICondCheckCharacter Copy()
    {
      CondOnCharacterLoginBattleChecker.CondCharacterUnitChecker characterUnitChecker = ReferencePool.Acquire<CondOnCharacterLoginBattleChecker.CondCharacterUnitChecker>();
      characterUnitChecker.m_Unit = this.m_Unit?.Copy();
      return (CondOnCharacterLoginBattleChecker.ICondCheckCharacter) characterUnitChecker;
    }

    public void Clear()
    {
      SharedPBeUnit unit = this.m_Unit;
      if (unit == null)
        return;
      ((IReference) unit).Release();
    }

    public bool Check(CharacterUnit beUnit)
    {
      return beUnit != null && this.m_Unit != null && this.m_Unit.Value != null && beUnit == this.m_Unit.Value;
    }

    public void EditorInit()
    {
    }
  }
}
