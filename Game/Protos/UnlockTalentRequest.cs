// Decompiled with JetBrains decompiler
// Type: Protos.UnlockTalentRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class UnlockTalentRequest : 
  IMessage<UnlockTalentRequest>,
  IMessage,
  IEquatable<UnlockTalentRequest>,
  IDeepCloneable<UnlockTalentRequest>
{
  private static readonly MessageParser<UnlockTalentRequest> _parser = new MessageParser<UnlockTalentRequest>((Func<UnlockTalentRequest>) (() => new UnlockTalentRequest()));
  private UnknownFieldSet _unknownFields;
  public const int FormalTalentIDFieldNumber = 1;
  private int formalTalentID_;
  public const int NewTalentIDFieldNumber = 2;
  private int newTalentID_;

  [DebuggerNonUserCode]
  public static MessageParser<UnlockTalentRequest> Parser => UnlockTalentRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[147];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => UnlockTalentRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public UnlockTalentRequest()
  {
  }

  [DebuggerNonUserCode]
  public UnlockTalentRequest(UnlockTalentRequest other)
    : this()
  {
    this.formalTalentID_ = other.formalTalentID_;
    this.newTalentID_ = other.newTalentID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public UnlockTalentRequest Clone() => new UnlockTalentRequest(this);

  [DebuggerNonUserCode]
  public int FormalTalentID
  {
    get => this.formalTalentID_;
    set => this.formalTalentID_ = value;
  }

  [DebuggerNonUserCode]
  public int NewTalentID
  {
    get => this.newTalentID_;
    set => this.newTalentID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as UnlockTalentRequest);

  [DebuggerNonUserCode]
  public bool Equals(UnlockTalentRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.FormalTalentID == other.FormalTalentID && this.NewTalentID == other.NewTalentID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.FormalTalentID != 0)
    {
      int num2 = hashCode1;
      num1 = this.FormalTalentID;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.NewTalentID != 0)
    {
      int num3 = hashCode1;
      num1 = this.NewTalentID;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.FormalTalentID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.FormalTalentID);
    }
    if (this.NewTalentID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.NewTalentID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.FormalTalentID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FormalTalentID);
    if (this.NewTalentID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NewTalentID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(UnlockTalentRequest other)
  {
    if (other == null)
      return;
    if (other.FormalTalentID != 0)
      this.FormalTalentID = other.FormalTalentID;
    if (other.NewTalentID != 0)
      this.NewTalentID = other.NewTalentID;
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
          this.FormalTalentID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.NewTalentID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
