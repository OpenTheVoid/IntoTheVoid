// Decompiled with JetBrains decompiler
// Type: Ink.StringParserState
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace Ink;

public class StringParserState
{
  private StringParserState.Element[] _stack;
  private int _numElements;

  public int lineIndex
  {
    get => this.currentElement.lineIndex;
    set => this.currentElement.lineIndex = value;
  }

  public int characterIndex
  {
    get => this.currentElement.characterIndex;
    set => this.currentElement.characterIndex = value;
  }

  public int characterInLineIndex
  {
    get => this.currentElement.characterInLineIndex;
    set => this.currentElement.characterInLineIndex = value;
  }

  public uint customFlags
  {
    get => this.currentElement.customFlags;
    set => this.currentElement.customFlags = value;
  }

  public bool errorReportedAlreadyInScope => this.currentElement.reportedErrorInScope;

  public int stackHeight => this._numElements;

  public StringParserState()
  {
    this._stack = new StringParserState.Element[200];
    for (int index = 0; index < 200; ++index)
      this._stack[index] = new StringParserState.Element();
    this._numElements = 1;
  }

  public int Push()
  {
    if (this._numElements >= this._stack.Length)
      throw new Exception("Stack overflow in parser state");
    StringParserState.Element fromElement = this._stack[this._numElements - 1];
    StringParserState.Element element = this._stack[this._numElements];
    ++this._numElements;
    element.CopyFrom(fromElement);
    return element.uniqueId;
  }

  public void Pop(int expectedRuleId)
  {
    if (this._numElements == 1)
      throw new Exception("Attempting to remove final stack element is illegal! Mismatched Begin/Succceed/Fail?");
    if (this.currentElement.uniqueId != expectedRuleId)
      throw new Exception("Mismatched rule IDs - do you have mismatched Begin/Succeed/Fail?");
    --this._numElements;
  }

  public StringParserState.Element Peek(int expectedRuleId)
  {
    if (this.currentElement.uniqueId != expectedRuleId)
      throw new Exception("Mismatched rule IDs - do you have mismatched Begin/Succeed/Fail?");
    return this._stack[this._numElements - 1];
  }

  public StringParserState.Element PeekPenultimate()
  {
    return this._numElements >= 2 ? this._stack[this._numElements - 2] : (StringParserState.Element) null;
  }

  public void Squash()
  {
    if (this._numElements < 2)
      throw new Exception("Attempting to remove final stack element is illegal! Mismatched Begin/Succceed/Fail?");
    this._stack[this._numElements - 2].SquashFrom(this._stack[this._numElements - 1]);
    --this._numElements;
  }

  public void NoteErrorReported()
  {
    foreach (StringParserState.Element element in this._stack)
      element.reportedErrorInScope = true;
  }

  protected StringParserState.Element currentElement => this._stack[this._numElements - 1];

  public class Element
  {
    public int characterIndex;
    public int characterInLineIndex;
    public int lineIndex;
    public bool reportedErrorInScope;
    public int uniqueId;
    public uint customFlags;
    private static int _uniqueIdCounter;

    public void CopyFrom(StringParserState.Element fromElement)
    {
      ++StringParserState.Element._uniqueIdCounter;
      this.uniqueId = StringParserState.Element._uniqueIdCounter;
      this.characterIndex = fromElement.characterIndex;
      this.characterInLineIndex = fromElement.characterInLineIndex;
      this.lineIndex = fromElement.lineIndex;
      this.customFlags = fromElement.customFlags;
      this.reportedErrorInScope = false;
    }

    public void SquashFrom(StringParserState.Element fromElement)
    {
      this.characterIndex = fromElement.characterIndex;
      this.characterInLineIndex = fromElement.characterInLineIndex;
      this.lineIndex = fromElement.lineIndex;
      this.reportedErrorInScope = fromElement.reportedErrorInScope;
    }
  }
}
