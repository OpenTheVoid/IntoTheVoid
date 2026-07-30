// Decompiled with JetBrains decompiler
// Type: Protos.SetTowerSquadNameRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetTowerSquadNameRequest : 
  IMessage<SetTowerSquadNameRequest>,
  IMessage,
  IEquatable<SetTowerSquadNameRequest>,
  IDeepCloneable<SetTowerSquadNameRequest>
{
  private static readonly MessageParser<SetTowerSquadNameRequest> _parser = new MessageParser<SetTowerSquadNameRequest>((Func<SetTowerSquadNameRequest>) (() => new SetTowerSquadNameRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SquadIdxFieldNumber = 1;
  private int squadIdx_;
  public const int SquadNameFieldNumber = 2;
  private string squadName_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<SetTowerSquadNameRequest> Parser => SetTowerSquadNameRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[34];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetTowerSquadNameRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetTowerSquadNameRequest()
  {
  }

  [DebuggerNonUserCode]
  public SetTowerSquadNameRequest(SetTowerSquadNameRequest other)
    : this()
  {
    this.squadIdx_ = other.squadIdx_;
    this.squadName_ = other.squadName_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetTowerSquadNameRequest Clone() => new SetTowerSquadNameRequest(this);

  [DebuggerNonUserCode]
  public int SquadIdx
  {
    get => this.squadIdx_;
    set => this.squadIdx_ = value;
  }

  [DebuggerNonUserCode]
  public string SquadName
  {
    get => this.squadName_;
    set => this.squadName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetTowerSquadNameRequest);

  [DebuggerNonUserCode]
  public bool Equals(SetTowerSquadNameRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SquadIdx == other.SquadIdx && !(this.SquadName != other.SquadName) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SquadIdx != 0)
      hashCode ^= this.SquadIdx.GetHashCode();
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
    if (this.SquadIdx != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SquadIdx);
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
    if (this.SquadIdx != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SquadIdx);
    if (this.SquadName.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.SquadName);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetTowerSquadNameRequest other)
  {
    if (other == null)
      return;
    if (other.SquadIdx != 0)
      this.SquadIdx = other.SquadIdx;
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
          this.SquadIdx = input.ReadInt32();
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
