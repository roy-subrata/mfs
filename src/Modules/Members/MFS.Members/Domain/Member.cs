using MFS.Members.Domain.Events;
using MFS.Members.Domain.ValueObjects;
using MFS.SharedKernel.Domain;

namespace MFS.Members.Domain;

public class Member : AggregateRoot
{
    public string MemberCode { get; private set; } = default!;
    public string FullName { get; private set; } = default!;
    public string FatherName { get; private set; } = default!;
    public string MotherName { get; private set; } = default!;
    public NationalId NationalId { get; private set; } = default!;
    public PhoneNumber Phone { get; private set; } = default!;
    public string Address { get; private set; } = default!;
    public string Upazila { get; private set; } = default!;
    public string District { get; private set; } = default!;
    public DateOnly DateOfBirth { get; private set; }
    public Gender Gender { get; private set; }
    public MemberStatus Status { get; private set; } = MemberStatus.Active;
    public DateOnly JoinDate { get; private set; }

    public int? GroupId { get; private set; }       // Samiti
    public int? CenterId { get; private set; }

    private Member() { }

    public static Member Register(
        string memberCode,
        string fullName,
        string fatherName,
        string motherName,
        NationalId nid,
        PhoneNumber phone,
        string address,
        string upazila,
        string district,
        DateOnly dateOfBirth,
        Gender gender,
        int? groupId,
        int? centerId,
        string createdBy)
    {
        var member = new Member
        {
            MemberCode = memberCode,
            FullName = fullName,
            FatherName = fatherName,
            MotherName = motherName,
            NationalId = nid,
            Phone = phone,
            Address = address,
            Upazila = upazila,
            District = district,
            DateOfBirth = dateOfBirth,
            Gender = gender,
            GroupId = groupId,
            CenterId = centerId,
            JoinDate = DateOnly.FromDateTime(DateTime.UtcNow),
            CreatedBy = createdBy,
        };

        member.AddDomainEvent(new MemberRegisteredEvent(member.MemberCode, member.FullName, phone.Value));
        member.IncrementVersion();
        return member;
    }

    public void UpdateProfile(string fullName, string address, string upazila, string district, PhoneNumber phone, string updatedBy)
    {
        FullName = fullName;
        Address = address;
        Upazila = upazila;
        District = district;
        Phone = phone;
        MarkUpdated(updatedBy);
        IncrementVersion();
    }

    public void AssignToGroup(int groupId, int centerId)
    {
        GroupId = groupId;
        CenterId = centerId;
        IncrementVersion();
    }

    public void Deactivate()
    {
        Status = MemberStatus.Inactive;
        AddDomainEvent(new MemberDeactivatedEvent(Id, MemberCode));
        IncrementVersion();
    }
}

public enum Gender { Male, Female, Other }
public enum MemberStatus { Active, Inactive, Blacklisted }
