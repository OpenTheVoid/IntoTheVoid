// Decompiled with JetBrains decompiler
// Type: Protos.SceneInteractiveStatusAllPush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SceneInteractiveStatusAllPush : 
  IMessage<SceneInteractiveStatusAllPush>,
  IMessage,
  IEquatable<SceneInteractiveStatusAllPush>,
  IDeepCloneable<SceneInteractiveStatusAllPush>
{
  private static readonly MessageParser<SceneInteractiveStatusAllPush> _parser = new MessageParser<SceneInteractiveStatusAllPush>((Func<SceneInteractiveStatusAllPush>) (() => new SceneInteractiveStatusAllPush()));
  private UnknownFieldSet _unknownFields;
  public const int InteractiveListFieldNumber = 1;
  private static readonly FieldCodec<RoomInteractiveStatus> _repeated_interactiveList_codec = FieldCodec.ForMessage<RoomInteractiveStatus>(10U, RoomInteractiveStatus.Parser);
  private readonly RepeatedField<RoomInteractiveStatus> interactiveList_ = new RepeatedField<RoomInteractiveStatus>();

  [DebuggerNonUserCode]
  public static MessageParser<SceneInteractiveStatusAllPush> Parser
  {
    get => SceneInteractiveStatusAllPush._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[105];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SceneInteractiveStatusAllPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public SceneInteractiveStatusAllPush()
  {
  }

  [DebuggerNonUserCode]
  public SceneInteractiveStatusAllPush(SceneInteractiveStatusAllPush other)
    : this()
  {
    this.interactiveList_ = other.interactiveList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SceneInteractiveStatusAllPush Clone() => new SceneInteractiveStatusAllPush(this);

  [DebuggerNonUserCode]
  public RepeatedField<RoomInteractiveStatus> InteractiveList => this.interactiveList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SceneInteractiveStatusAllPush);

  [DebuggerNonUserCode]
  public bool Equals(SceneInteractiveStatusAllPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.interactiveList_.Equals(other.interactiveList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.interactiveList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.interactiveList_.WriteTo(output, SceneInteractiveStatusAllPush._repeated_interactiveList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.interactiveList_.CalculateSize(SceneInteractiveStatusAllPush._repeated_interactiveList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SceneInteractiveStatusAllPush other)
  {
    if (other == null)
      return;
    this.interactiveList_.Add((IEnumerable<RoomInteractiveStatus>) other.interactiveList_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.interactiveList_.AddEntriesFrom(input, SceneInteractiveStatusAllPush._repeated_interactiveList_codec);
    }
  }
}
