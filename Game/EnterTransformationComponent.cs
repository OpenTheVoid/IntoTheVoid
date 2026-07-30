// Decompiled with JetBrains decompiler
// Type: EnterTransformationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
public class EnterTransformationComponent : EntityComponentBase
{
  public SharedPInt index;
  public SharedPBool notShowExit;

  public override void OnAwake(int uid)
  {
    this.index?.SafeSetReferenceID(uid);
    this.notShowExit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EnterTransformationComponent transformationComponent = ReferencePool.Acquire<EnterTransformationComponent>();
    transformationComponent.index = this.index?.Copy();
    transformationComponent.notShowExit = this.notShowExit?.Copy();
    return (IComponent) transformationComponent;
  }

  public override void Clear()
  {
    SharedPInt index = this.index;
    if (index != null)
      ((IReference) index).Release();
    SharedPBool notShowExit = this.notShowExit;
    if (notShowExit == null)
      return;
    ((IReference) notShowExit).Release();
  }

  public override bool OnEnter()
  {
    List<CharacterPreinstallSht> transformableCharacterShts = Singleton<LevelManager>.instance.transformableCharacterShts;
    if (transformableCharacterShts == null)
    {
      LogManager.LogError($"此关卡:{Singleton<LevelManager>.instance.levelID} 没有找到可变身角色数据>>>>>>>>>>>");
      return false;
    }
    if (transformableCharacterShts.Count <= this.index.Value)
    {
      LogManager.LogError($"此关卡:{Singleton<LevelManager>.instance.levelID} 变身角色数据越界, index:{this.index.Value} >>>>>>>>>>>");
      return false;
    }
    int num = this.notShowExit.Value ? 1 : 0;
    Singleton<TeamManager>.instance.ChangeTempCharacter(transformableCharacterShts[this.index.Value].ID);
    return base.OnEnter();
  }

  public override bool OnExit() => base.OnExit();
}
