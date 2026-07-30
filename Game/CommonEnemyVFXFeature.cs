// Decompiled with JetBrains decompiler
// Type: CommonEnemyVFXFeature
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine.Rendering.Universal;

#nullable disable
public class CommonEnemyVFXFeature : CommonComponentBase
{
  public SharedPBool Enable;

  public override void OnAwake(int uid) => this.Enable?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonEnemyVFXFeature commonEnemyVfxFeature = ReferencePool.Acquire<CommonEnemyVFXFeature>();
    commonEnemyVfxFeature.Enable = this.Enable?.Copy();
    return (IComponent) commonEnemyVfxFeature;
  }

  public override void Clear()
  {
    SharedPBool enable = this.Enable;
    if (enable == null)
      return;
    ((IReference) enable).Release();
  }

  public override bool OnEnter()
  {
    URPRenderManager instance = Singleton<URPRenderManager>.GetInstance();
    SharedPBool enable = this.Enable;
    int num = enable != null ? (enable.Value ? 1 : 0) : 0;
    instance.EnemyVFXEnable(num != 0);
    return true;
  }

  public override bool OnExit() => true;
}
