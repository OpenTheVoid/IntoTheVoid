// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.Input.InputBuffer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer.ActionMessages;
using System;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer.Input;

public class InputBuffer
{
  private const int BUFFER_SIZE = 256 /*0x0100*/;
  public InputFrameData[] buffer;
  private bool bufferReady;
  private int _head;
  private int _tail;

  public InputBuffer()
  {
    this.Init();
    this.buffer = new InputFrameData[256 /*0x0100*/];
  }

  private void Init()
  {
    this._head = 0;
    this._tail = 0;
  }

  public InputFrameData TakeInputFrameData()
  {
    if (!this.bufferReady)
      return InputFrameData.DEFAULT;
    if (this._head == this._tail)
    {
      int index = this._head - 1;
      if (index < 0)
        index += 256 /*0x0100*/;
      return this.buffer[index] ?? new InputFrameData();
    }
    InputFrameData inputFrameData = this.buffer[this._head];
    this._head = (this._head + 1) % 256 /*0x0100*/;
    return inputFrameData;
  }

  public void LogBuffer()
  {
    int num1 = this._tail - this._head;
    if (num1 >= 0)
      return;
    int num2 = num1 + 256 /*0x0100*/;
  }

  public void TrySpeedUp()
  {
    int num1 = this._tail - this._head;
    if (num1 < 0)
      num1 += 256 /*0x0100*/;
    if (num1 < 20)
      return;
    int head = this._head;
    while (this._head != this._tail && this.buffer[this._head].buttonState.Count <= 0)
      this._head = (this._head + 1) % 256 /*0x0100*/;
    int num2 = this._head - head;
    if (num2 >= 0)
      return;
    int num3 = num2 + 256 /*0x0100*/;
  }

  public void CheckBufferReady()
  {
    if (this.bufferReady || this._tail - this._head <= 0)
      return;
    this.bufferReady = true;
  }

  public void AddInputFrameData(Action<InputFrameData> foo)
  {
    this.CheckBufferReady();
    if (this.buffer[this._tail] == null)
      this.buffer[this._tail] = new InputFrameData();
    foo(this.buffer[this._tail]);
    this._tail = (this._tail + 1) % 256 /*0x0100*/;
    int tail = this._tail;
    int head = this._head;
  }
}
