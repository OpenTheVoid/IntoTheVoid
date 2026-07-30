// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.Flow
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Ink.Runtime;

public class Flow
{
  public string name;
  public CallStack callStack;
  public List<Object> outputStream;
  public List<Choice> currentChoices;

  public Flow(string name, Story story)
  {
    this.name = name;
    this.callStack = new CallStack(story);
    this.outputStream = new List<Object>();
    this.currentChoices = new List<Choice>();
  }

  public Flow(string name, Story story, Dictionary<string, object> jObject)
  {
    this.name = name;
    this.callStack = new CallStack(story);
    this.callStack.SetJsonToken((Dictionary<string, object>) jObject["callstack"], story);
    this.outputStream = Json.JArrayToRuntimeObjList((List<object>) jObject[nameof (outputStream)]);
    this.currentChoices = Json.JArrayToRuntimeObjList<Choice>((List<object>) jObject[nameof (currentChoices)]);
    object jChoiceThreads;
    jObject.TryGetValue("choiceThreads", out jChoiceThreads);
    this.LoadFlowChoiceThreads((Dictionary<string, object>) jChoiceThreads, story);
  }

  public void WriteJson(SimpleJson.Writer writer)
  {
    writer.WriteObjectStart();
    writer.WriteProperty("callstack", new Action<SimpleJson.Writer>(this.callStack.WriteJson));
    writer.WriteProperty("outputStream", (Action<SimpleJson.Writer>) (w => Json.WriteListRuntimeObjs(w, this.outputStream)));
    bool flag = false;
    foreach (Choice currentChoice in this.currentChoices)
    {
      currentChoice.originalThreadIndex = currentChoice.threadAtGeneration.threadIndex;
      if (this.callStack.ThreadWithIndex(currentChoice.originalThreadIndex) == null)
      {
        if (!flag)
        {
          flag = true;
          writer.WritePropertyStart("choiceThreads");
          writer.WriteObjectStart();
        }
        writer.WritePropertyStart(currentChoice.originalThreadIndex);
        currentChoice.threadAtGeneration.WriteJson(writer);
        writer.WritePropertyEnd();
      }
    }
    if (flag)
    {
      writer.WriteObjectEnd();
      writer.WritePropertyEnd();
    }
    writer.WriteProperty("currentChoices", (Action<SimpleJson.Writer>) (w =>
    {
      w.WriteArrayStart();
      foreach (Choice currentChoice in this.currentChoices)
        Json.WriteChoice(w, currentChoice);
      w.WriteArrayEnd();
    }));
    writer.WriteObjectEnd();
  }

  public void LoadFlowChoiceThreads(Dictionary<string, object> jChoiceThreads, Story story)
  {
    foreach (Choice currentChoice in this.currentChoices)
    {
      CallStack.Thread thread = this.callStack.ThreadWithIndex(currentChoice.originalThreadIndex);
      if (thread != null)
      {
        currentChoice.threadAtGeneration = thread.Copy();
      }
      else
      {
        Dictionary<string, object> jChoiceThread = (Dictionary<string, object>) jChoiceThreads[currentChoice.originalThreadIndex.ToString()];
        currentChoice.threadAtGeneration = new CallStack.Thread(jChoiceThread, story);
      }
    }
  }
}
