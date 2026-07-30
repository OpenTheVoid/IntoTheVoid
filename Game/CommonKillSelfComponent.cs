// Decompiled with JetBrains decompiler
// Type: CommonKillSelfComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonKillSelfComponent : CommonComponentBase
{
  public SharedPBeUnit Target;
  public SharedPBool TriggerEvent;

  public override void OnAwake(int uid) => this.Target?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonKillSelfComponent killSelfComponent = ReferencePool.Acquire<CommonKillSelfComponent>();
    killSelfComponent.Target = this.Target?.Copy();
    return (IComponent) killSelfComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.Target;
    if (target == null)
      return;
    ((IReference) target).Release();
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    BeUnit a = this.Target?.GetValue(context.UID) ?? CommonComponentBase.GetOwnerFromContext(context, this.Type);
    if (a == null || a.IsDead)
      return;
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
    {
      int networkedId = Singleton<RoomManagerDemo>.instance.GetNetworkedId(a);
      if (networkedId == 0)
        return;
      RoomManagerDemo.DelaySendDamage(networkedId, 1073741823 /*0x3FFFFFFF*/);
    }
    else
    {
      float attrValue = a.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
      a.AddAttrValue(AttributeType.CurHp, (float) (-(double) attrValue - 1.0));
      if (a.IsDead)
        return;
      a.SetDead();
      a.DeadProgress();
    }
  }
}
