// Decompiled with JetBrains decompiler
// Type: CommonGetCharacterElementFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonGetCharacterElementFlag : CommonComponentBase
{
  public SharedPInt elementFlag;

  public override void OnAwake(int uid) => this.elementFlag?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonGetCharacterElementFlag characterElementFlag = ReferencePool.Acquire<CommonGetCharacterElementFlag>();
    characterElementFlag.elementFlag = this.elementFlag?.Copy();
    return (IComponent) characterElementFlag;
  }

  public override void Clear()
  {
    SharedPInt elementFlag = this.elementFlag;
    if (elementFlag == null)
      return;
    ((IReference) elementFlag).Release();
  }

  public override bool OnEnter()
  {
    this.elementFlag?.SetValue(0);
    this.elementFlag?.SetValue(Util.EnumIntToIndex((int) (Singleton<CharacterManager>.instance.Character?.characterSht?.CharecterElementFlag ?? default)));
    return true;
  }
}
