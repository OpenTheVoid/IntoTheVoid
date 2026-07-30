// Decompiled with JetBrains decompiler
// Type: Protos.NameSquadResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class NameSquadResponse : 
  IMessage<NameSquadResponse>,
  IMessage,
  IEquatable<NameSquadResponse>,
  IDeepCloneable<NameSquadResponse>
{
  private static readonly MessageParser<NameSquadResponse> _parser = new MessageParser<NameSquadResponse>((Func<NameSquadResponse>) (() => new NameSquadResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SquadIDFieldNumber = 1;
  private int squadID_;
  public const int SquadNameFieldNumber = 2;
  private string squadName_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<NameSquadResponse> Parser => NameSquadResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[30];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => NameSquadResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public NameSquadResponse()
  {
  }

  [DebuggerNonUserCode]
  public NameSquadResponse(NameSquadResponse other)
    : this()
  {
    this.squadID_ = other.squadID_;
    this.squadName_ = other.squadName_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public NameSquadResponse Clone() => new NameSquadResponse(this);

  [DebuggerNonUserCode]
  public int SquadID
  {
    get => this.squadID_;
    set => this.squadID_ = value;
  }

  [DebuggerNonUserCode]
  public string SquadName
  {
    get => this.squadName_;
    set => this.squadName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as NameSquadResponse);

  [DebuggerNonUserCode]
  public bool Equals(NameSquadResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SquadID == other.SquadID && !(this.SquadName != other.SquadName) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SquadID != 0)
      hashCode ^= this.SquadID.GetHashCode();
    if (this.SquadName.Length != 0)
      hashCode ^= this.SquadName.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SquadID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SquadID);
    }
    if (this.SquadName.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.SquadName);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SquadID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SquadID);
    if (this.SquadName.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SquadName);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(NameSquadResponse other)
  {
    if (other == null)
      return;
    if (other.SquadID != 0)
      this.SquadID = other.SquadID;
    if (other.SquadName.Length != 0)
      this.SquadName = other.SquadName;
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
          this.SquadID = input.ReadInt32();
          continue;
        case 18:
          this.SquadName = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
