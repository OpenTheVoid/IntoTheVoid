// Decompiled with JetBrains decompiler
// Type: Protos.ModCastRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ModCastRequest : 
  IMessage<ModCastRequest>,
  IMessage,
  IEquatable<ModCastRequest>,
  IDeepCloneable<ModCastRequest>
{
  private static readonly MessageParser<ModCastRequest> _parser = new MessageParser<ModCastRequest>((Func<ModCastRequest>) (() => new ModCastRequest()));
  private UnknownFieldSet _unknownFields;
  public const int ModSeqIDFieldNumber = 1;
  private int modSeqID_;
  public const int ActionFieldNumber = 2;
  private CastAction action_;

  [DebuggerNonUserCode]
  public static MessageParser<ModCastRequest> Parser => ModCastRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ModReflection.Descriptor.MessageTypes[13];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ModCastRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ModCastRequest()
  {
  }

  [DebuggerNonUserCode]
  public ModCastRequest(ModCastRequest other)
    : this()
  {
    this.modSeqID_ = other.modSeqID_;
    this.action_ = other.action_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ModCastRequest Clone() => new ModCastRequest(this);

  [DebuggerNonUserCode]
  public int ModSeqID
  {
    get => this.modSeqID_;
    set => this.modSeqID_ = value;
  }

  [DebuggerNonUserCode]
  public CastAction Action
  {
    get => this.action_;
    set => this.action_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ModCastRequest);

  [DebuggerNonUserCode]
  public bool Equals(ModCastRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.ModSeqID == other.ModSeqID && this.Action == other.Action && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.ModSeqID != 0)
      hashCode ^= this.ModSeqID.GetHashCode();
    if (this.Action != CastAction.InvalidCastAction)
      hashCode ^= this.Action.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.ModSeqID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.ModSeqID);
    }
    if (this.Action != CastAction.InvalidCastAction)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.Action);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.ModSeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ModSeqID);
    if (this.Action != CastAction.InvalidCastAction)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Action);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ModCastRequest other)
  {
    if (other == null)
      return;
    if (other.ModSeqID != 0)
      this.ModSeqID = other.ModSeqID;
    if (other.Action != CastAction.InvalidCastAction)
      this.Action = other.Action;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.ModSeqID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.Action = (CastAction) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
