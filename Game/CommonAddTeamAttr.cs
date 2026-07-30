// Decompiled with JetBrains decompiler
// Type: CommonAddTeamAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonAddTeamAttr : CommonComponentBase
{
  public AttributeType AttributeType;
  public SharedPInt AttrValue;

  public override void OnAwake(int uid) => this.AttrValue?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonAddTeamAttr commonAddTeamAttr = ReferencePool.Acquire<CommonAddTeamAttr>();
    commonAddTeamAttr.AttrValue = this.AttrValue?.Copy();
    commonAddTeamAttr.AttributeType = this.AttributeType;
    return (IComponent) commonAddTeamAttr;
  }

  public override void Clear()
  {
    SharedPInt attrValue = this.AttrValue;
    if (attrValue == null)
      return;
    ((IReference) attrValue).Release();
  }

  public override bool OnEnter()
  {
    Singleton<TeamManager>.GetInstance().TeamUnit.AddAttrValue(this.AttributeType, (float) this.AttrValue.Value);
    return true;
  }

  public override bool OnExit() => true;
}
