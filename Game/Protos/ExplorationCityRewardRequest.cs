// Decompiled with JetBrains decompiler
// Type: Protos.ExplorationCityRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ExplorationCityRewardRequest : 
  IMessage<ExplorationCityRewardRequest>,
  IMessage,
  IEquatable<ExplorationCityRewardRequest>,
  IDeepCloneable<ExplorationCityRewardRequest>
{
  private static readonly MessageParser<ExplorationCityRewardRequest> _parser = new MessageParser<ExplorationCityRewardRequest>((Func<ExplorationCityRewardRequest>) (() => new ExplorationCityRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int CityIDFieldNumber = 1;
  private int cityID_;

  [DebuggerNonUserCode]
  public static MessageParser<ExplorationCityRewardRequest> Parser
  {
    get => ExplorationCityRewardRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ExplorationReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ExplorationCityRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public ExplorationCityRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public ExplorationCityRewardRequest(ExplorationCityRewardRequest other)
    : this()
  {
    this.cityID_ = other.cityID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ExplorationCityRewardRequest Clone() => new ExplorationCityRewardRequest(this);

  [DebuggerNonUserCode]
  public int CityID
  {
    get => this.cityID_;
    set => this.cityID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ExplorationCityRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(ExplorationCityRewardRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CityID == other.CityID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.CityID != 0)
      hashCode ^= this.CityID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CityID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CityID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CityID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CityID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ExplorationCityRewardRequest other)
  {
    if (other == null)
      return;
    if (other.CityID != 0)
      this.CityID = other.CityID;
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
        this.CityID = input.ReadInt32();
    }
  }
}
