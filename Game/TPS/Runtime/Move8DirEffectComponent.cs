// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Move8DirEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class Move8DirEffectComponent : EffectComponent
{
  [SerializeField]
  public Move8DirEffectNode[] Move8DirEffect = new Move8DirEffectNode[8];

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    UltimateCharacterLocomotion characterLocomotion;
    AnimatorMonitor animatorMonitor;
    if (ownerObj.gameObject.TryGetBeUnit() is CharacterUnit beUnit)
    {
      characterLocomotion = beUnit.beObject.CharacterLocomotion;
      animatorMonitor = beUnit.beObject.AnimatorMonitor;
    }
    else
    {
      characterLocomotion = Singleton<CharacterManager>.GetInstance().Character.beObject.CharacterLocomotion;
      animatorMonitor = Singleton<CharacterManager>.GetInstance().Character.beObject.AnimatorMonitor;
    }
    Vector2 vector2 = (Object) characterLocomotion != (Object) null ? characterLocomotion.RawInputVector : new Vector2(animatorMonitor.HorizontalMovementInSkill, animatorMonitor.ForwardMovementInSkill);
    float num = Mathf.Atan2(vector2.y, vector2.x);
    int index1 = (double) vector2.magnitude < 1.0 / 1000.0 ? 2 : Mathf.RoundToInt((float) (8.0 * (double) num / 6.2831854820251465 + 8.0)) % 8;
    if (index1 >= this.Move8DirEffect.Length)
    {
      LogManager.LogError($"Error: index >= Move8DirEffect.Length! {this.SkillID} Move8DirEffect 配置数量不对");
    }
    else
    {
      if (this.Move8DirEffect[index1] == null || this.Move8DirEffect[index1].EffectArray == null)
        return;
      for (int index2 = 0; index2 < this.Move8DirEffect[index1].EffectArray.Length; ++index2)
        this.Move8DirEffect[index1].EffectArray[index2].TakeEffect(ownerObj, speed);
    }
  }

  public override void Exit(GameObject ownerObj)
  {
  }
}
