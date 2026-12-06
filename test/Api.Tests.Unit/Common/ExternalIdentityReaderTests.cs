using AwesomeAssertions;
using Desic.Api.Common;
using Desic.Application.Users;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace Desic.Api.Tests.Unit.Common;

public class ExternalIdentityReaderTests
{
    [Theory]
    [InlineData("sub", "subject")]
    [InlineData("oid", "object-id")]
    public void Read_IssuerAndSubjectClaims_IdentityFromConfiguredSubjectClaim(string subjectClaimType, string expectedSubject)
    {
        // act
        var result = Read(subjectClaimType, new Claim("iss", "issuer"), new Claim("sub", "subject"), new Claim("oid", "object-id"));

        // assert
        result.Should().Be(new ExternalIdentity(Issuer: "issuer", Subject: expectedSubject));
    }

    [Fact]
    public void Read_SubjectClaimMissing_Null() => Read("sub", new Claim("iss", "issuer"), new Claim("oid", "object-id")).Should().BeNull();

    [Fact]
    public void Read_IssuerClaimMissing_Null() => Read("sub", new Claim("sub", "subject")).Should().BeNull();

    private static ExternalIdentity? Read(string subjectClaimType, params Claim[] claims)
        => new ExternalIdentityReader(Options.Create(new ExternalIdentityOptions { SubjectClaimType = subjectClaimType })).Read(new ClaimsPrincipal(new ClaimsIdentity(claims)));
}
