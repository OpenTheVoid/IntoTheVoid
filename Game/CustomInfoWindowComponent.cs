// Decompiled with JetBrains decompiler
// Type: CustomInfoWindowComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CustomInfoWindowComponent : EntityComponentBase
{
  public SharedPInt LanguageID;
  public SharedPInt IconID;
  public SharedPInt WindowShowTime;
  public SharedPVector2 Position;
  public SharedPBool IsCover;

  public override void EditorInit()
  {
    this.LanguageID = SharedPInt.Acquire();
    this.WindowShowTime = SharedPInt.Acquire(2000);
    this.Position = SharedPVector2.Acquire();
    this.IsCover = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.LanguageID?.SafeSetReferenceID(uid);
    this.IconID?.SafeSetReferenceID(uid);
    this.WindowShowTime?.SafeSetReferenceID(uid);
    this.Position?.SafeSetReferenceID(uid);
    this.IsCover?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CustomInfoWindowComponent infoWindowComponent = ReferencePool.Acquire<CustomInfoWindowComponent>();
    infoWindowComponent.LanguageID = this.LanguageID?.Copy();
    infoWindowComponent.IconID = this.IconID?.Copy();
    infoWindowComponent.WindowShowTime = this.WindowShowTime?.Copy();
    infoWindowComponent.Position = this.Position?.Copy();
    infoWindowComponent.IsCover = this.IsCover?.Copy();
    return (IComponent) infoWindowComponent;
  }

  public override void Clear()
  {
    SharedPInt languageId = this.LanguageID;
    if (languageId != null)
      ((IReference) languageId).Release();
    SharedPInt iconId = this.IconID;
    if (iconId != null)
      ((IReference) iconId).Release();
    SharedPInt windowShowTime = this.WindowShowTime;
    if (windowShowTime != null)
      ((IReference) windowShowTime).Release();
    SharedPVector2 position = this.Position;
    if (position != null)
      ((IReference) position).Release();
    SharedPBool isCover = this.IsCover;
    if (isCover == null)
      return;
    ((IReference) isCover).Release();
  }

  public override bool OnEnter()
  {
    if (this.LanguageID == null)
    {
      LogManager.LogError($"{this.m_Entity.ExcelID} 自定义局内信息组件 文字ID为空");
      return false;
    }
    if (this.WindowShowTime == null)
    {
      LogManager.LogError($"{this.m_Entity.ExcelID} 自定义局内信息组件 显示时间为空");
      return false;
    }
    int num1 = this.LanguageID.GetValue();
    SharedPInt iconId = this.IconID;
    int num2 = iconId != null ? iconId.GetValue() : 0;
    int num3 = this.WindowShowTime.GetValue();
    SharedPVector2 position = this.Position;
    Vector2 vector2 = position != null ? position.GetValue() : Vector2.zero;
    bool? nullable = this.IsCover?.GetValue();
    GlobalEvent.DispatchEvent("ShowCustomInfoWindow", (object) num1, (object) num2, (object) num3, (object) vector2, (object) nullable);
    return true;
  }

  public override bool OnExit() => true;
}
