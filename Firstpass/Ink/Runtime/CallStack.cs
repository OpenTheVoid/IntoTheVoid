// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.CallStack
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace Ink.Runtime;

public class CallStack
{
  private List<CallStack.Thread> _threads;
  private int _threadCounter;
  private Pointer _startOfRoot;

  public List<CallStack.Element> elements => this.callStack;

  public int depth => this.elements.Count;

  public CallStack.Element currentElement
  {
    get
    {
      List<CallStack.Element> callstack = this._threads[this._threads.Count - 1].callstack;
      return callstack[callstack.Count - 1];
    }
  }

  public int currentElementIndex => this.callStack.Count - 1;

  public CallStack.Thread currentThread
  {
    get => this._threads[this._threads.Count - 1];
    set
    {
      this._threads.Clear();
      this._threads.Add(value);
    }
  }

  public bool canPop => this.callStack.Count > 1;

  public CallStack(Story storyContext)
  {
    this._startOfRoot = Pointer.StartOf(storyContext.rootContentContainer);
    this.Reset();
  }

  public CallStack(CallStack toCopy)
  {
    this._threads = new List<CallStack.Thread>();
    foreach (CallStack.Thread thread in toCopy._threads)
      this._threads.Add(thread.Copy());
    this._threadCounter = toCopy._threadCounter;
    this._startOfRoot = toCopy._startOfRoot;
  }

  public void Reset()
  {
    this._threads = new List<CallStack.Thread>();
    this._threads.Add(new CallStack.Thread());
    this._threads[0].callstack.Add(new CallStack.Element(PushPopType.Tunnel, this._startOfRoot));
  }

  public void SetJsonToken(Dictionary<string, object> jObject, Story storyContext)
  {
    this._threads.Clear();
    foreach (Dictionary<string, object> jThreadObj in (List<object>) jObject["threads"])
      this._threads.Add(new CallStack.Thread(jThreadObj, storyContext));
    this._threadCounter = (int) jObject["threadCounter"];
    this._startOfRoot = Pointer.StartOf(storyContext.rootContentContainer);
  }

  public void WriteJson(SimpleJson.Writer w)
  {
    w.WriteObject((Action<SimpleJson.Writer>) (writer =>
    {
      writer.WritePropertyStart("threads");
      writer.WriteArrayStart();
      foreach (CallStack.Thread thread in this._threads)
        thread.WriteJson(writer);
      writer.WriteArrayEnd();
      writer.WritePropertyEnd();
      writer.WritePropertyStart("threadCounter");
      writer.Write(this._threadCounter);
      writer.WritePropertyEnd();
    }));
  }

  public void PushThread()
  {
    CallStack.Thread thread = this.currentThread.Copy();
    ++this._threadCounter;
    thread.threadIndex = this._threadCounter;
    this._threads.Add(thread);
  }

  public CallStack.Thread ForkThread()
  {
    CallStack.Thread thread = this.currentThread.Copy();
    ++this._threadCounter;
    thread.threadIndex = this._threadCounter;
    return thread;
  }

  public void PopThread()
  {
    if (!this.canPopThread)
      throw new Exception("Can't pop thread");
    this._threads.Remove(this.currentThread);
  }

  public bool canPopThread => this._threads.Count > 1 && !this.elementIsEvaluateFromGame;

  public bool elementIsEvaluateFromGame
  {
    get => this.currentElement.type == PushPopType.FunctionEvaluationFromGame;
  }

  public void Push(
    PushPopType type,
    int externalEvaluationStackHeight = 0,
    int outputStreamLengthWithPushed = 0)
  {
    this.callStack.Add(new CallStack.Element(type, this.currentElement.currentPointer)
    {
      evaluationStackHeightWhenPushed = externalEvaluationStackHeight,
      functionStartInOuputStream = outputStreamLengthWithPushed
    });
  }

  public bool CanPop(PushPopType? type = null)
  {
    if (!this.canPop)
      return false;
    if (!type.HasValue)
      return true;
    int type1 = (int) this.currentElement.type;
    PushPopType? nullable = type;
    int valueOrDefault = (int) (nullable ?? default);
    return type1 == valueOrDefault & nullable.HasValue;
  }

  public void Pop(PushPopType? type = null)
  {
    if (!this.CanPop(type))
      throw new Exception("Mismatched push/pop in Callstack");
    this.callStack.RemoveAt(this.callStack.Count - 1);
  }

  public Object GetTemporaryVariableWithName(string name, int contextIndex = -1)
  {
    if (contextIndex == -1)
      contextIndex = this.currentElementIndex + 1;
    Object @object = (Object) null;
    return this.callStack[contextIndex - 1].temporaryVariables.TryGetValue(name, out @object) ? @object : (Object) null;
  }

  public void SetTemporaryVariable(string name, Object value, bool declareNew, int contextIndex = -1)
  {
    if (contextIndex == -1)
      contextIndex = this.currentElementIndex + 1;
    CallStack.Element call = this.callStack[contextIndex - 1];
    if (!declareNew && !call.temporaryVariables.ContainsKey(name))
      throw new Exception("Could not find temporary variable to set: " + name);
    Object oldValue;
    if (call.temporaryVariables.TryGetValue(name, out oldValue))
      ListValue.RetainListOriginsForAssignment(oldValue, value);
    call.temporaryVariables[name] = value;
  }

  public int ContextForVariableNamed(string name)
  {
    return this.currentElement.temporaryVariables.ContainsKey(name) ? this.currentElementIndex + 1 : 0;
  }

  public CallStack.Thread ThreadWithIndex(int index)
  {
    return this._threads.Find((Predicate<CallStack.Thread>) (t => t.threadIndex == index));
  }

  private List<CallStack.Element> callStack => this.currentThread.callstack;

  public string callStackTrace
  {
    get
    {
      StringBuilder stringBuilder = new StringBuilder();
      for (int index1 = 0; index1 < this._threads.Count; ++index1)
      {
        CallStack.Thread thread = this._threads[index1];
        bool flag = index1 == this._threads.Count - 1;
        stringBuilder.AppendFormat("=== THREAD {0}/{1} {2}===\n", (object) (index1 + 1), (object) this._threads.Count, flag ? (object) "(current) " : (object) "");
        for (int index2 = 0; index2 < thread.callstack.Count; ++index2)
        {
          if (thread.callstack[index2].type == PushPopType.Function)
            stringBuilder.Append("  [FUNCTION] ");
          else
            stringBuilder.Append("  [TUNNEL] ");
          Pointer currentPointer = thread.callstack[index2].currentPointer;
          if (!currentPointer.isNull)
          {
            stringBuilder.Append("<SOMEWHERE IN ");
            stringBuilder.Append(currentPointer.container.path.ToString());
            stringBuilder.AppendLine(">");
          }
        }
      }
      return stringBuilder.ToString();
    }
  }

  public class Element
  {
    public Pointer currentPointer;
    public bool inExpressionEvaluation;
    public Dictionary<string, Object> temporaryVariables;
    public PushPopType type;
    public int evaluationStackHeightWhenPushed;
    public int functionStartInOuputStream;

    public Element(PushPopType type, Pointer pointer, bool inExpressionEvaluation = false)
    {
      this.currentPointer = pointer;
      this.inExpressionEvaluation = inExpressionEvaluation;
      this.temporaryVariables = new Dictionary<string, Object>();
      this.type = type;
    }

    public CallStack.Element Copy()
    {
      return new CallStack.Element(this.type, this.currentPointer, this.inExpressionEvaluation)
      {
        temporaryVariables = new Dictionary<string, Object>((IDictionary<string, Object>) this.temporaryVariables),
        evaluationStackHeightWhenPushed = this.evaluationStackHeightWhenPushed,
        functionStartInOuputStream = this.functionStartInOuputStream
      };
    }
  }

  public class Thread
  {
    public List<CallStack.Element> callstack;
    public int threadIndex;
    public Pointer previousPointer;

    public Thread() => this.callstack = new List<CallStack.Element>();

    public Thread(Dictionary<string, object> jThreadObj, Story storyContext)
      : this()
    {
      this.threadIndex = (int) jThreadObj[nameof (threadIndex)];
      foreach (Dictionary<string, object> dictionary in (List<object>) jThreadObj[nameof (callstack)])
      {
        PushPopType type = (PushPopType) dictionary["type"];
        Pointer pointer = Pointer.Null;
        object obj;
        if (dictionary.TryGetValue("cPath", out obj))
        {
          string componentsString = obj.ToString();
          SearchResult searchResult = storyContext.ContentAtPath(new Path(componentsString));
          pointer.container = searchResult.container;
          pointer.index = (int) dictionary["idx"];
          if (searchResult.obj == (Object) null)
            throw new Exception($"When loading state, internal story location couldn't be found: {componentsString}. Has the story changed since this save data was created?");
          if (searchResult.approximate)
            storyContext.Warning($"When loading state, exact internal story location couldn't be found: '{componentsString}', so it was approximated to '{pointer.container.path.ToString()}' to recover. Has the story changed since this save data was created?");
        }
        bool inExpressionEvaluation = (bool) dictionary["exp"];
        CallStack.Element element = new CallStack.Element(type, pointer, inExpressionEvaluation);
        object jObject;
        if (dictionary.TryGetValue("temp", out jObject))
          element.temporaryVariables = Json.JObjectToDictionaryRuntimeObjs((Dictionary<string, object>) jObject);
        else
          element.temporaryVariables.Clear();
        this.callstack.Add(element);
      }
      object componentsString1;
      if (!jThreadObj.TryGetValue("previousContentObject", out componentsString1))
        return;
      Path path = new Path((string) componentsString1);
      this.previousPointer = storyContext.PointerAtPath(path);
    }

    public CallStack.Thread Copy()
    {
      CallStack.Thread thread = new CallStack.Thread();
      thread.threadIndex = this.threadIndex;
      foreach (CallStack.Element element in this.callstack)
        thread.callstack.Add(element.Copy());
      thread.previousPointer = this.previousPointer;
      return thread;
    }

    public void WriteJson(SimpleJson.Writer writer)
    {
      writer.WriteObjectStart();
      writer.WritePropertyStart("callstack");
      writer.WriteArrayStart();
      foreach (CallStack.Element element in this.callstack)
      {
        writer.WriteObjectStart();
        if (!element.currentPointer.isNull)
        {
          writer.WriteProperty("cPath", element.currentPointer.container.path.componentsString);
          writer.WriteProperty("idx", element.currentPointer.index);
        }
        writer.WriteProperty("exp", element.inExpressionEvaluation);
        writer.WriteProperty("type", (int) element.type);
        if (element.temporaryVariables.Count > 0)
        {
          writer.WritePropertyStart("temp");
          Json.WriteDictionaryRuntimeObjs(writer, element.temporaryVariables);
          writer.WritePropertyEnd();
        }
        writer.WriteObjectEnd();
      }
      writer.WriteArrayEnd();
      writer.WritePropertyEnd();
      writer.WriteProperty("threadIndex", this.threadIndex);
      if (!this.previousPointer.isNull)
        writer.WriteProperty("previousContentObject", this.previousPointer.Resolve().path.ToString());
      writer.WriteObjectEnd();
    }
  }
}
