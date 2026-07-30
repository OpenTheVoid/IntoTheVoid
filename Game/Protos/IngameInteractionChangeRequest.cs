// Decompiled with JetBrains decompiler
// Type: Protos.IngameInteractionChangeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class IngameInteractionChangeRequest : 
  IMessage<IngameInteractionChangeRequest>,
  IMessage,
  IEquatable<IngameInteractionChangeRequest>,
  IDeepCloneable<IngameInteractionChangeRequest>
{
  private static readonly MessageParser<IngameInteractionChangeRequest> _parser = new MessageParser<IngameInteractionChangeRequest>((Func<IngameInteractionChangeRequest>) (() => new IngameInteractionChangeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int InteractionIDFieldNumber = 1;
  private int interactionID_;

  [DebuggerNonUserCode]
  public static MessageParser<IngameInteractionChangeRequest> Parser
  {
    get => IngameInteractionChangeRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => CityReflection.Descriptor.MessageTypes[7];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => IngameInteractionChangeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public IngameInteractionChangeRequest()
  {
  }

  [DebuggerNonUserCode]
  public IngameInteractionChangeRequest(IngameInteractionChangeRequest other)
    : this()
  {
    this.interactionID_ = other.interactionID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public IngameInteractionChangeRequest Clone() => new IngameInteractionChangeRequest(this);

  [DebuggerNonUserCode]
  public int InteractionID
  {
    get => this.interactionID_;
    set => this.interactionID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as IngameInteractionChangeRequest);

  [DebuggerNonUserCode]
  public bool Equals(IngameInteractionChangeRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.InteractionID == other.InteractionID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.InteractionID != 0)
      hashCode ^= this.InteractionID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.InteractionID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.InteractionID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.InteractionID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.InteractionID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(IngameInteractionChangeRequest other)
  {
    if (other == null)
      return;
    if (other.InteractionID != 0)
      this.InteractionID = other.InteractionID;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.InteractionID = input.ReadInt32();
    }
  }
}
