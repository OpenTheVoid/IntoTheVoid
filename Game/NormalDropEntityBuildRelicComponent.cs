// Decompiled with JetBrains decompiler
// Type: NormalDropEntityBuildRelicComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class NormalDropEntityBuildRelicComponent : EntityComponentBase
{
  public SharedPInt[] validCharacters;
  public SharedPInt relicLevel;

  public override void OnAwake(int uid)
  {
    SharedPInt[] validCharacters = this.validCharacters;
    if (validCharacters == null)
      return;
    validCharacters.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    NormalDropEntityBuildRelicComponent buildRelicComponent = ReferencePool.Acquire<NormalDropEntityBuildRelicComponent>();
    SharedPInt[] validCharacters = this.validCharacters;
    buildRelicComponent.validCharacters = validCharacters != null ? validCharacters.Copy() : (SharedPInt[]) null;
    buildRelicComponent.relicLevel = this.relicLevel?.Copy();
    return (IComponent) buildRelicComponent;
  }

  public override void Clear()
  {
    SharedPInt[] validCharacters = this.validCharacters;
    if (validCharacters != null)
      validCharacters.Release();
    SharedPInt relicLevel = this.relicLevel;
    if (relicLevel == null)
      return;
    ((IReference) relicLevel).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Entity == null || (Object) this.m_Entity.beObject == (Object) null)
    {
      LogManager.LogError("Entity ==null,无法获取relic数据 ");
      return false;
    }
    int[] numArray = (int[]) null;
    if (this.validCharacters != null && this.validCharacters.Length != 0)
    {
      numArray = IArrayPool<int>.Get(this.validCharacters.Length);
      this.validCharacters.Copy2Array(numArray);
    }
    SharedPInt relicLevel = this.relicLevel;
    int num = Singleton<LevelManager>.instance.SelectEntityRelicItem(this.m_Entity.UID, relicLevel != null ? relicLevel.Value : 1, out int _, numArray) ? 1 : 0;
    if (numArray == null)
      return num != 0;
    IArrayPool<int>.Release(numArray);
    return num != 0;
  }

  public override bool OnExit() => true;
}
