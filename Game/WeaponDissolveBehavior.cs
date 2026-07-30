// Decompiled with JetBrains decompiler
// Type: WeaponDissolveBehavior
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class WeaponDissolveBehavior : PlayableBehaviour
{
  public int dissolveIndex;
  public DissolveInteractionType dissolveType;
  public float duration;

  public override void OnBehaviourPlay(Playable playable, FrameData info)
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if ((Object) characterObj == (Object) null)
    {
      LogManager.LogError("没有战斗角色");
    }
    else
    {
      DissolveScript component = characterObj.GetComponent<DissolveScript>();
      if ((Object) component == (Object) null)
      {
        LogManager.LogError($"character={characterObj.name}没有DissolveScript脚本");
      }
      else
      {
        Transform transform = characterObj.transform.Find("ModelSlot");
        if ((Object) transform == (Object) null)
          LogManager.LogError($"character={characterObj.name}Dont Find ModelSlot");
        else if ((Object) transform.transform.Find("Weapon") == (Object) null)
          LogManager.LogError($"character={characterObj.name}Dont Weapon");
        else
          component.StartWeaponDissolve(this.dissolveType, this.dissolveIndex, dissolveTime: this.duration);
      }
    }
  }
}
