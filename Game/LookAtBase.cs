// Decompiled with JetBrains decompiler
// Type: LookAtBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using TPS.RunTime;

#nullable disable
public abstract class LookAtBase : 
  ILookAt,
  IDynamicParams<ILookAt>,
  IDynamicReference,
  IDynamicCopy<ILookAt>,
  IReference,
  IDynamicEditorInit
{
  public SharedPFloat angleSpeed;
  public SharedPBool OnlyYAxis;
  protected CoroutineHandle timer;

  public virtual void SafeSetReferenceID(int id)
  {
    this.angleSpeed?.SafeSetReferenceID(id);
    this.OnlyYAxis?.SafeSetReferenceID(id);
  }

  public abstract ILookAt Copy();

  public abstract void Invoke(SkillLookAtComponent com);

  public virtual void OnExit() => Timing.KillCoroutines(this.timer);

  public virtual void Clear()
  {
    SharedPFloat angleSpeed = this.angleSpeed;
    if (angleSpeed != null)
      ((IReference) angleSpeed).Release();
    SharedPBool onlyYaxis = this.OnlyYAxis;
    if (onlyYaxis == null)
      return;
    ((IReference) onlyYaxis).Release();
  }

  public void EditorInit()
  {
  }
}
