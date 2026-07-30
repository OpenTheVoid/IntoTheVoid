// Decompiled with JetBrains decompiler
// Type: EnemyUnitPlayDeadAudioIndex
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class EnemyUnitPlayDeadAudioIndex : CommonComponentBase
{
  public SharedPInt audioindex;

  public override void EditorInit() => this.audioindex = SharedPInt.Acquire();

  public override void OnAwake(int uid) => this.audioindex?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    EnemyUnitPlayDeadAudioIndex playDeadAudioIndex = ReferencePool.Acquire<EnemyUnitPlayDeadAudioIndex>();
    playDeadAudioIndex.audioindex = this.audioindex?.Copy();
    return (IComponent) playDeadAudioIndex;
  }

  public override void Clear()
  {
    SharedPInt audioindex = this.audioindex;
    if (audioindex == null)
      return;
    ((IReference) audioindex).Release();
  }

  public override bool OnEnter()
  {
    if (this.Owner == null || (Object) this.Owner.beObject == (Object) null)
      return false;
    if (this.Owner is EnemyUnit owner)
    {
      SharedPInt audioindex = this.audioindex;
      int audioIndex = audioindex != null ? audioindex.Value : -1;
      owner.SetPlayDeadAudioIndex(audioIndex);
    }
    else
      LogManager.LogError($"@策划 {this.Self?.ExcelID} [设置怪物死亡音效index] 此单位不是怪物");
    return true;
  }

  public override bool OnExit() => true;
}
