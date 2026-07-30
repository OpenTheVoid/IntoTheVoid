// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.ControlFromBagItemCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class ControlFromBagItemCount : ControlFrom<int>
{
  public SharedPInt ItemResID;

  public override void SafeSetReferenceID(int uid) => this.ItemResID?.SafeSetReferenceID(uid);

  public override ControlFrom<int> Copy()
  {
    ControlFromBagItemCount fromBagItemCount = ReferencePool.Acquire<ControlFromBagItemCount>();
    fromBagItemCount.ItemResID = this.ItemResID?.Copy();
    return (ControlFrom<int>) fromBagItemCount;
  }

  public override void Clear()
  {
    SharedPInt itemResId = this.ItemResID;
    if (itemResId == null)
      return;
    ((IReference) itemResId).Release();
  }

  public override void Init()
  {
  }

  public override bool TryGetValue(out int value)
  {
    SharedPInt itemResId = this.ItemResID;
    int itemID = itemResId != null ? itemResId.GetValue() : 0;
    value = GameEntry.Lua.GetBagItemCount(itemID);
    return true;
  }
}
