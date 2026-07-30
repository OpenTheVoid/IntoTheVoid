// Decompiled with JetBrains decompiler
// Type: InputEventRegisterInfo`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public class InputEventRegisterInfo<T> : InputEventRegisterInfo where T : IInputEventBase
{
  public InputEventHandle<T> callBack;

  public override void AddListener() => InputManager.AddListener<T>(this.eventKey, this.callBack);

  public override void RemoveListener()
  {
    InputManager.RemoveListener<T>(this.eventKey, this.callBack);
    HeapObjectPool<InputEventRegisterInfo<T>>.PutObject(this);
    this.callBack = (InputEventHandle<T>) null;
  }
}
