// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using System;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public abstract class EffectComponent
{
  public int SkillID { get; set; }

  public abstract void Enter(GameObject ownerObj);

  public virtual bool CanStart(GameObject ownerObj)
  {
    return !Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle || !ownerObj.IsNetworkedPlayer();
  }

  public abstract void TakeEffect(GameObject ownerObj, float speed = 1f);

  public abstract void Exit(GameObject ownerObj);

  public virtual void OnSkillEnd(GameObject ownerObj, SkillUnitBase skillUnitBase)
  {
  }
}
