// Decompiled with JetBrains decompiler
// Type: CommonChangeRoomSkyboxMaterialProperty
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Map;

#nullable disable
public class CommonChangeRoomSkyboxMaterialProperty : CommonComponentBase
{
  public SharedPString m_PropertyName;
  public SharedPFloat m_FloatVal;
  public SharedPFloat m_LerpTime;

  public override void OnAwake(int uid)
  {
    this.m_PropertyName?.SafeSetReferenceID(uid);
    this.m_FloatVal?.SafeSetReferenceID(uid);
    this.m_LerpTime?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonChangeRoomSkyboxMaterialProperty materialProperty = ReferencePool.Acquire<CommonChangeRoomSkyboxMaterialProperty>();
    materialProperty.m_PropertyName = this.m_PropertyName?.Copy();
    materialProperty.m_FloatVal = this.m_FloatVal?.Copy();
    materialProperty.m_LerpTime = this.m_LerpTime?.Copy();
    return (IComponent) materialProperty;
  }

  public override void Clear()
  {
    SharedPString propertyName = this.m_PropertyName;
    if (propertyName != null)
      ((IReference) propertyName).Release();
    SharedPFloat floatVal = this.m_FloatVal;
    if (floatVal != null)
      ((IReference) floatVal).Release();
    SharedPFloat lerpTime = this.m_LerpTime;
    if (lerpTime == null)
      return;
    ((IReference) lerpTime).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_PropertyName != null && this.m_FloatVal != null && !string.IsNullOrEmpty(this.m_PropertyName.Value))
    {
      RoomBase activeRoom = Singleton<MapManager>.instance.activeRoom;
      if (activeRoom != null)
      {
        string propertyName = this.m_PropertyName.Value;
        double num = (double) this.m_FloatVal.Value;
        SharedPFloat lerpTime1 = this.m_LerpTime;
        double lerpTime2 = lerpTime1 != null ? (double) lerpTime1.Value : 0.0;
        activeRoom.ChangeSkyboxProperty(propertyName, (float) num, (float) lerpTime2);
      }
    }
    return true;
  }

  public override bool OnExit() => true;
}
