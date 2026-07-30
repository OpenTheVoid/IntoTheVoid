// Decompiled with JetBrains decompiler
// Type: Protos.InviteJoinSceneRoomRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class InviteJoinSceneRoomRequest : 
  IMessage<InviteJoinSceneRoomRequest>,
  IMessage,
  IEquatable<InviteJoinSceneRoomRequest>,
  IDeepCloneable<InviteJoinSceneRoomRequest>
{
  private static readonly MessageParser<InviteJoinSceneRoomRequest> _parser = new MessageParser<InviteJoinSceneRoomRequest>((Func<InviteJoinSceneRoomRequest>) (() => new InviteJoinSceneRoomRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TargetFieldNumber = 1;
  private string target_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<InviteJoinSceneRoomRequest> Parser
  {
    get => InviteJoinSceneRoomRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[97];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => InviteJoinSceneRoomRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public InviteJoinSceneRoomRequest()
  {
  }

  [DebuggerNonUserCode]
  public InviteJoinSceneRoomRequest(InviteJoinSceneRoomRequest other)
    : this()
  {
    this.target_ = other.target_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public InviteJoinSceneRoomRequest Clone() => new InviteJoinSceneRoomRequest(this);

  [DebuggerNonUserCode]
  public string Target
  {
    get => this.target_;
    set => this.target_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as InviteJoinSceneRoomRequest);

  [DebuggerNonUserCode]
  public bool Equals(InviteJoinSceneRoomRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Target != other.Target) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Target.Length != 0)
      hashCode ^= this.Target.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Target.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Target);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Target.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Target);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(InviteJoinSceneRoomRequest other)
  {
    if (other == null)
      return;
    if (other.Target.Length != 0)
      this.Target = other.Target;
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
        this.Target = input.ReadString();
    }
  }
}
