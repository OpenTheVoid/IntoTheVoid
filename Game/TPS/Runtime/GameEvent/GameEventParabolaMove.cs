// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventParabolaMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventParabolaMove : IGameEvent
{
  private InteractiveUnit _interactiveUnit;
  private Collider m_trigger;
  private Transform m_endTrans;
  private float m_gravity;
  private float m_angle;
  private SingleParaMove singleParaMove;
  private Dictionary<CharacterObject, MultiParaMove> paraMoveDic;

  public override string GameEventTag => nameof (GameEventParabolaMove);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._interactiveUnit = baseUnit as InteractiveUnit;
    if ((UnityEngine.Object) this._interactiveUnit?.beObject == (UnityEngine.Object) null)
      return;
    this.m_endTrans = this._interactiveUnit.beObject.transform.Find("EndPosition");
    if (!(bool) (UnityEngine.Object) this.m_endTrans)
    {
      LogManager.LogError($"@策划 {this._interactiveUnit.beObject.name}找不到子物体名字为EndPosition的终点,请检查预制体");
    }
    else
    {
      this.singleParaMove = new SingleParaMove();
      this.paraMoveDic = new Dictionary<CharacterObject, MultiParaMove>();
      Opsive.Shared.Events.EventHandler.RegisterEvent<string, float, float>((object) this._interactiveUnit, this.GameEventTag, new Action<string, float, float>(this.SetValue));
      GameGlobalManager.s_OnApplicationLateUpdate += new Action<float>(this.FixedUpdate);
    }
  }

  public override void UnInit()
  {
    if (this._interactiveUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<string, float, float>((object) this._interactiveUnit, this.GameEventTag, new Action<string, float, float>(this.SetValue));
    if ((bool) (UnityEngine.Object) this.m_trigger)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_trigger.gameObject, "OnCharacterEnter", new Action<CharacterObject>(this.StartMove));
    this._interactiveUnit = (InteractiveUnit) null;
    this.singleParaMove = (SingleParaMove) null;
    this.paraMoveDic?.Clear();
    this.paraMoveDic = (Dictionary<CharacterObject, MultiParaMove>) null;
    GameGlobalManager.s_OnApplicationLateUpdate -= new Action<float>(this.FixedUpdate);
  }

  private void SetValue(string trigger, float angle, float gravity)
  {
    this.m_gravity = Mathf.Abs(gravity);
    this.m_angle = angle;
    this.m_trigger = this._interactiveUnit.beObject.transform.Find(trigger)?.GetComponent<Collider>();
    if ((bool) (UnityEngine.Object) this.m_trigger)
      Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.m_trigger.gameObject, "OnCharacterEnter", new Action<CharacterObject>(this.StartMove));
    else
      LogManager.LogError($"没找到名字叫{trigger}的子物体或子物体上的collider");
  }

  private void StartMove(CharacterObject characterObject)
  {
    if (!this.CanMove(characterObject))
      return;
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      MultiParaMove multiParaMove;
      if (!this.paraMoveDic.TryGetValue(characterObject, out multiParaMove))
      {
        multiParaMove = new MultiParaMove();
        this.paraMoveDic.Add(characterObject, multiParaMove);
      }
      multiParaMove.charaUnit = characterObject.beUnit;
      multiParaMove.SingleStartMove(this.m_endTrans.position, this.m_gravity, this.m_angle);
    }
    else
      this.singleParaMove.SingleStartMove(this.m_endTrans.position, this.m_gravity, this.m_angle);
    if (this._interactiveUnit == null || !((UnityEngine.Object) this.m_trigger != (UnityEngine.Object) null))
      return;
    Singleton<AudioManager>.instance.PlayBeUnitVoice(61250132, this._interactiveUnit.ExcelID, this.m_trigger.gameObject, 0);
  }

  private void FixedUpdate(float deltaTime)
  {
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      if (this.paraMoveDic == null)
        return;
      foreach (KeyValuePair<CharacterObject, MultiParaMove> keyValuePair in this.paraMoveDic)
      {
        CharacterObject characterObject;
        MultiParaMove multiParaMove;
        keyValuePair.Deconstruct(out characterObject, out multiParaMove);
        multiParaMove?.FixedUpdate(deltaTime);
      }
    }
    else
      this.singleParaMove?.FixedUpdate(deltaTime);
  }

  private bool CanMove(CharacterObject characterObject)
  {
    CharacterUnit characterUnit = Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle ? characterObject.beUnit : (CharacterUnit) Singleton<CharacterManager>.instance.Character;
    return characterUnit != null && !characterUnit.Invalid();
  }
}
