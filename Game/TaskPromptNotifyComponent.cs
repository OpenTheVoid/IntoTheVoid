// Decompiled with JetBrains decompiler
// Type: TaskPromptNotifyComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class TaskPromptNotifyComponent : EntityComponentBase
{
  public SharedPInt LanguageID;
  public SharedPInt WindowShowTime;
  public SharedPBool IsCover;

  public override void EditorInit()
  {
    this.LanguageID = SharedPInt.Acquire();
    this.WindowShowTime = SharedPInt.Acquire(2000);
    this.IsCover = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.LanguageID?.SafeSetReferenceID(uid);
    this.WindowShowTime?.SafeSetReferenceID(uid);
    this.IsCover?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    TaskPromptNotifyComponent promptNotifyComponent = ReferencePool.Acquire<TaskPromptNotifyComponent>();
    promptNotifyComponent.LanguageID = this.LanguageID?.Copy();
    promptNotifyComponent.WindowShowTime = this.WindowShowTime?.Copy();
    promptNotifyComponent.IsCover = this.IsCover?.Copy();
    return (IComponent) promptNotifyComponent;
  }

  public override void Clear()
  {
    SharedPInt languageId = this.LanguageID;
    if (languageId != null)
      ((IReference) languageId).Release();
    SharedPInt windowShowTime = this.WindowShowTime;
    if (windowShowTime != null)
      ((IReference) windowShowTime).Release();
    SharedPBool isCover = this.IsCover;
    if (isCover == null)
      return;
    ((IReference) isCover).Release();
  }

  public override bool OnEnter()
  {
    if (this.LanguageID == null)
    {
      LogManager.LogError($"{this.m_Entity.ExcelID} 任务提示通知组件 文字ID为空");
      return false;
    }
    if (this.WindowShowTime == null)
    {
      LogManager.LogError($"{this.m_Entity.ExcelID} 任务提示通知组件 显示时间为空");
      return false;
    }
    GlobalEvent.DispatchEvent("ShowTaskPromptNotifyWindow", (object) this.LanguageID.GetValue(), (object) this.WindowShowTime.GetValue(), (object) this.IsCover?.GetValue());
    return true;
  }

  public override bool OnExit() => true;
}
