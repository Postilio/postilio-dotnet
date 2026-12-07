using System.Globalization;
using Microsoft.Extensions.Time.Testing;
using Postilio.Webhooks;

namespace Postilio.Client.Tests;

public sealed class WebhookVerifierTests
{
    // The test vector of the Standard Webhooks specification.
    private const string Secret = "whsec_MfKQ9r8GKYqrTwjUPD8ILPZIo2LaLaSw";
    private const string Id = "msg_p5jXN8AQM9LWM0D4loKWxJek";
    private const long Timestamp = 1614265330;
    private const string Body = """{"test": 2432232314}""";
    private const string Signature = "v1,g0hM9SsE+OTPJTGt/tmIKtSyZlE3uFJELVlNIOLJ1OE=";
    private const string OtherSecret = "whsec_c2VjcmV0LW9mLWEtcm90YXRlZC1lbmRwb2ludA==";

    [Theory]
    [InlineData(Secret, Id, "1614265330", Body, Signature, 0, true)]
    [InlineData("MfKQ9r8GKYqrTwjUPD8ILPZIo2LaLaSw", Id, "1614265330", Body, Signature, 0, true)]
    [InlineData(Secret, Id, "1614265330", """{"test": 2432232315}""", Signature, 0, false)]
    [InlineData(Secret, "msg_other", "1614265330", Body, Signature, 0, false)]
    [InlineData(Secret, Id, "1614265331", Body, Signature, 0, false)]
    [InlineData(OtherSecret, Id, "1614265330", Body, Signature, 0, false)]
    [InlineData(Secret, Id, "1614265330", Body, Signature, 300, true)]
    [InlineData(Secret, Id, "1614265330", Body, Signature, -300, true)]
    [InlineData(Secret, Id, "1614265330", Body, Signature, 301, false)]
    [InlineData(Secret, Id, "1614265330", Body, Signature, -301, false)]
    [InlineData(Secret, Id, "not-a-number", Body, Signature, 0, false)]
    [InlineData(Secret, Id, "99999999999999", Body, Signature, 0, false)]
    [InlineData(Secret, Id, "-1614265330", Body, Signature, 0, false)]
    [InlineData(Secret, Id, "1614265330", Body, "v2,g0hM9SsE+OTPJTGt/tmIKtSyZlE3uFJELVlNIOLJ1OE=", 0, false)]
    [InlineData(Secret, Id, "1614265330", Body, "g0hM9SsE+OTPJTGt/tmIKtSyZlE3uFJELVlNIOLJ1OE=", 0, false)]
    [InlineData(Secret, Id, "1614265330", Body, "v1,not-base64!", 0, false)]
    [InlineData(Secret, Id, "1614265330", Body, "v1,g0hM9SsE+OTPJTGt/tmIKtSyZlE3uFJELVlNIOLJ1A==", 0, false)]
    [InlineData(Secret, Id, "1614265330", Body, "v1,g0hM9SsE+OTPJTGt/tmIKtSyZlE3uFJELVlNIOLJ1OE=AAAA", 0, false)]
    [InlineData(Secret, Id, "1614265330", Body, "v1,AAAA v1,g0hM9SsE+OTPJTGt/tmIKtSyZlE3uFJELVlNIOLJ1OE=", 0, true)]
    [InlineData(Secret, Id, "1614265330", Body, "v1,AAAA9SsE+OTPJTGt/tmIKtSyZlE3uFJELVlNIOLJ1OE= v1,g0hM", 0, false)]
    [InlineData(Secret, Id, "1614265330", Body, "", 0, false)]
    [InlineData(Secret, "", "1614265330", Body, Signature, 0, false)]
    public void Verify_StandardWebhooksTestVector_AcceptsOnlyAFreshMatchingSignature(
        string secret, string id, string timestamp, string body, string signature, int secondsLater, bool valid)
    {
        var verifier = new WebhookVerifier(secret, ClockAt(Timestamp + secondsLater));

        Assert.Equal(valid, verifier.Verify(id, timestamp, signature, body));
    }

    [Fact]
    public void Verify_MissingHeaders_IsFalse()
    {
        var verifier = new WebhookVerifier(Secret, ClockAt(Timestamp));

        Assert.False(verifier.Verify(null, null, null, Body));
    }

    [Fact]
    public void Verify_WiderTolerance_AcceptsAnOlderTimestamp()
    {
        var verifier = new WebhookVerifier(Secret, ClockAt(Timestamp + 600)) { Tolerance = TimeSpan.FromMinutes(10) };

        Assert.True(verifier.Verify(Id, Timestamp.ToString(CultureInfo.InvariantCulture), Signature, Body));
    }

    [Theory]
    [InlineData("")]
    [InlineData("whsec_")]
    [InlineData("whsec_not base64")]
    public void Constructor_SecretThatIsNotBase64_Throws(string secret)
    {
        Assert.Throws<ArgumentException>(() => new WebhookVerifier(secret));
    }

    [Fact]
    public void Parse_DocsExample_IsReadIntoTypedProperties()
    {
        var bounced = WebhookEvent.Parse("""
            {
              "type": "email.bounced.v1",
              "timestamp": "2026-10-03T14:07:45.102+00:00",
              "data": {
                "emailId": "0199a7c4-5a1e-7d2b-9c41-6f3e0b8a2d17", "projectId": "0199a1b2-0000-7000-8000-000000000001",
                "to": "ada.lovelace@example.com", "tag": "sign-in", "test": false, "event": "bounced",
                "occurredAt": "2026-10-03T14:07:45.102+00:00", "attempt": 1, "smtpCode": 550, "enhancedCode": "5.1.1",
                "classification": "InvalidRecipient", "response": "550 5.1.1 The email account that you tried to reach does not exist",
                "remoteHost": "mx.example.com", "aFieldAddedLater": true
              }
            }
            """);

        Assert.Equal("email.bounced.v1", bounced.Type);
        Assert.Equal(Guid.Parse("0199a7c4-5a1e-7d2b-9c41-6f3e0b8a2d17"), bounced.Data.EmailId);
        Assert.Equal(EmailStatuses.Bounced, bounced.Data.Event);
        Assert.Equal(550, bounced.Data.SmtpCode);
        Assert.Equal(new DateTimeOffset(2026, 10, 3, 14, 7, 45, 102, TimeSpan.Zero), bounced.Data.OccurredAt);
    }

    [Fact]
    public void Parse_CanceledScheduledEvent_CarriesReasonAndSendAt()
    {
        var canceled = WebhookEvent.Parse("""
            {
              "type": "email.canceled.v1",
              "timestamp": "2026-10-08T09:00:00.000+00:00",
              "data": {
                "emailId": "0199a7c4-5a1e-7d2b-9c41-6f3e0b8a2d17", "projectId": "0199a1b2-0000-7000-8000-000000000001",
                "to": "ada.lovelace@example.com", "test": false, "event": "canceled", "occurredAt": "2026-10-08T09:00:00.000+00:00",
                "reason": "lost_in_restore", "sendAt": "2026-10-09T08:00:00+00:00"
              }
            }
            """);

        Assert.Equal(WebhookEventTypes.Canceled, canceled.Data.Event);
        Assert.Equal(EmailEventReasons.LostInRestore, canceled.Data.Reason);
        Assert.Equal(new DateTimeOffset(2026, 10, 9, 8, 0, 0, TimeSpan.Zero), canceled.Data.SendAt);
    }

    [Fact]
    public void Parse_BounceAfterDelivery_CarriesAsync()
    {
        var bounced = WebhookEvent.Parse("""
            {
              "type": "email.bounced.v1",
              "timestamp": "2026-10-09T09:00:00.000+00:00",
              "data": {
                "emailId": "0199a7c4-5a1e-7d2b-9c41-6f3e0b8a2d17", "projectId": "0199a1b2-0000-7000-8000-000000000001",
                "to": "ada.lovelace@example.com", "test": false, "event": "bounced", "occurredAt": "2026-10-09T09:00:00.000+00:00",
                "reason": "async_bounce", "async": true
              }
            }
            """);

        Assert.Equal(EmailEventReasons.AsyncBounce, bounced.Data.Reason);
        Assert.True(bounced.Data.Async);
    }

    [Fact]
    public void Parse_InboundDocsExample_IsReadIntoInbound()
    {
        var received = WebhookEvent.Parse("""
            {
              "type": "inbound.received.v1",
              "timestamp": "2026-10-21T13:52:50.102+00:00",
              "data": {
                "inboundId": "01a1527c-8e14-7b2a-9c51-3f0e2d6a4b10",
                "projectId": "0199a1b2-0000-7000-8000-000000000001",
                "routeId": "01a15270-3c4d-7e5f-8a6b-7c8d9e0f1a2b",
                "test": false,
                "receivedAt": "2026-10-21T13:52:48.611+00:00",
                "envelope": { "mailFrom": "marie@example.org", "recipients": ["support@inbound.northwind-labs.eu"],
                              "remoteIp": "209.85.220.41", "helo": "mail-sor-f41.google.com", "tls": "TLSv1.3" },
                "from": { "name": "Marie Curie", "address": "marie@example.org" },
                "to": [{ "name": "Northwind support", "address": "support@inbound.northwind-labs.eu" }],
                "cc": [],
                "replyTo": [],
                "subject": "Re: Your order 4821",
                "date": "2026-10-21T15:52:41+02:00",
                "messageId": "<CAF4x9@mail.gmail.com>",
                "inReplyTo": "<01a14f7e2b6d7c119a3e5d0c8e1f4a27@northwind-labs.eu>",
                "references": ["<01a14f7e2b6d7c119a3e5d0c8e1f4a27@northwind-labs.eu>"],
                "related": { "emailId": "01a14f7e-2b6d-7c11-9a3e-5d0c8e1f4a27", "match": "in_reply_to" },
                "text": "Hi, the parcel arrived damaged…",
                "textTruncated": false,
                "textFromHtml": false,
                "html": "<div dir=\"ltr\">Hi, the parcel arrived damaged…</div>",
                "htmlTruncated": false,
                "headers": [{ "name": "Received", "value": "from mail-sor-f41.google.com …" }],
                "attachments": [{ "index": 0, "filename": "photo.jpg", "contentType": "image/jpeg", "size": 482113,
                                  "sha256": "9f2c…", "disposition": "attachment", "contentId": null, "risk": "none",
                                  "url": "https://api.postilio.eu/v1/inbound/messages/01a1527c-8e14-7b2a-9c51-3f0e2d6a4b10/attachments/0" }],
                "auth": { "spf": { "result": "pass", "domain": "example.org" },
                          "dkim": [{ "result": "pass", "domain": "example.org", "selector": "s1", "aligned": true }],
                          "dmarc": { "result": "pass", "policy": "none", "aligned": true },
                          "arc": null },
                "spam": { "score": 1.2, "verdict": "clean", "symbols": ["MIME_GOOD"] },
                "parseError": null,
                "parseWarnings": [],
                "contentExpiresAt": "2026-10-25T13:52:48.611+00:00"
              }
            }
            """);

        var inbound = received.Inbound;
        Assert.NotNull(inbound);
        Assert.Equal(Guid.Parse("01a1527c-8e14-7b2a-9c51-3f0e2d6a4b10"), inbound.InboundId);
        Assert.Equal(["support@inbound.northwind-labs.eu"], inbound.Envelope.Recipients);
        Assert.Equal("Marie Curie", inbound.From?.Name);
        Assert.Equal("support@inbound.northwind-labs.eu", Assert.Single(inbound.To).Address);
        Assert.Equal(new DateTimeOffset(2026, 10, 21, 15, 52, 41, TimeSpan.FromHours(2)), inbound.Date);
        Assert.Equal(Guid.Parse("01a14f7e-2b6d-7c11-9a3e-5d0c8e1f4a27"), inbound.Related?.EmailId);
        Assert.Equal("Received", Assert.Single(inbound.Headers).Name);
        var attachment = Assert.Single(inbound.Attachments);
        Assert.Equal(482113, attachment.Size);
        Assert.Null(attachment.ContentId);
        Assert.Equal("pass", inbound.Auth.Dmarc?.Result);
        Assert.True(Assert.Single(inbound.Auth.Dkim).Aligned);
        Assert.Null(inbound.Auth.Arc);
        Assert.Equal(1.2, inbound.Spam.Score);
        Assert.Equal(new DateTimeOffset(2026, 10, 25, 13, 52, 48, 611, TimeSpan.Zero), inbound.ContentExpiresAt);
    }

    [Fact]
    public void Parse_EmailEvent_HasNoInbound()
    {
        var delivered = WebhookEvent.Parse("""{ "type": "email.delivered.v1", "timestamp": "2026-10-03T14:07:45Z", "data": { "to": "ada@example.com" } }""");

        Assert.Null(delivered.Inbound);
        Assert.Equal("ada@example.com", delivered.Data.To);
    }

    [Theory]
    [InlineData("""{ "type": "email.delivered.v1" }""")]
    [InlineData("""{ "type": "inbound.received.v1", "data": null }""")]
    public void Parse_WithoutData_HasEmptyData(string body)
    {
        var parsed = WebhookEvent.Parse(body);

        Assert.Null(parsed.Data.EmailId);
        Assert.Null(parsed.Inbound);
    }

    private static FakeTimeProvider ClockAt(long unixSeconds) => new(DateTimeOffset.FromUnixTimeSeconds(unixSeconds));
}
