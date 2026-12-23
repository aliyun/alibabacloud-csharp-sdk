// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribeAtiAgentRegisterInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed information about the access denial. This field is returned only when RAM authentication fails.</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public DescribeAtiAgentRegisterInfoResponseBodyAccessDeniedDetail AccessDeniedDetail { get; set; }
        public class DescribeAtiAgentRegisterInfoResponseBodyAccessDeniedDetail : TeaModel {
            /// <summary>
            /// <para>The unauthorized operation that was attempted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RemoveRspDomainServerHoldStatusForGateway</para>
            /// </summary>
            [NameInMap("AuthAction")]
            [Validation(Required=false)]
            public string AuthAction { get; set; }

            /// <summary>
            /// <para>The display name of the authorized principal.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2015555733387XXXX</para>
            /// </summary>
            [NameInMap("AuthPrincipalDisplayName")]
            [Validation(Required=false)]
            public string AuthPrincipalDisplayName { get; set; }

            /// <summary>
            /// <para>The ID of the owner of the authorized principal.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1046973331XXXX</para>
            /// </summary>
            [NameInMap("AuthPrincipalOwnerId")]
            [Validation(Required=false)]
            public string AuthPrincipalOwnerId { get; set; }

            /// <summary>
            /// <para>The identity type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SubUser</para>
            /// </summary>
            [NameInMap("AuthPrincipalType")]
            [Validation(Required=false)]
            public string AuthPrincipalType { get; set; }

            /// <summary>
            /// <para>The encoded complete diagnostic message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AQFohtp4aIbaeEXXXXQxNjFDLUIzMzgtNTXXXX05NkFCLUI2RkY5XXXXzAzQQ==</para>
            /// </summary>
            [NameInMap("EncodedDiagnosticMessage")]
            [Validation(Required=false)]
            public string EncodedDiagnosticMessage { get; set; }

            /// <summary>
            /// <para>The cause of the authentication failure. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ExplicitDeny: Explicit deny.</description></item>
            /// <item><description>ImplicitDeny: Implicit deny.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ImplicitDeny</para>
            /// </summary>
            [NameInMap("NoPermissionType")]
            [Validation(Required=false)]
            public string NoPermissionType { get; set; }

            /// <summary>
            /// <para>The policy type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DlpSend</para>
            /// </summary>
            [NameInMap("PolicyType")]
            [Validation(Required=false)]
            public string PolicyType { get; set; }

        }

        /// <summary>
        /// <para>The capability description of the agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Payment service</para>
        /// </summary>
        [NameInMap("AgentDescription")]
        [Validation(Required=false)]
        public string AgentDescription { get; set; }

        /// <summary>
        /// <para>The display name of the agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test Agent</para>
        /// </summary>
        [NameInMap("AgentDisplayName")]
        [Validation(Required=false)]
        public string AgentDisplayName { get; set; }

        /// <summary>
        /// <para>The endpoint domain name that the agent uses to provide external services.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("AgentHost")]
        [Validation(Required=false)]
        public string AgentHost { get; set; }

        /// <summary>
        /// <para>The agent ID. This ID is uniformly allocated by CNNIC after real-name verification. The agent ID serves as the unique identifier that binds the agent to the real-name verified registrant.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019f3672-9705-7a7a-88fd-9a6a211aa5f2</para>
        /// </summary>
        [NameInMap("AgentId")]
        [Validation(Required=false)]
        public string AgentId { get; set; }

        /// <summary>
        /// <para>The agent registration ID. This ID is automatically generated by the Alibaba Cloud ATS platform and is globally unique within the platform. It is generated during the agent registration process. In a multi-step registration process through the API, this ID must be included in all steps to ensure that all steps are associated with the same agent and to complete the registration loop.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2074753647748672512</para>
        /// </summary>
        [NameInMap("AgentRegisterInfoId")]
        [Validation(Required=false)]
        public string AgentRegisterInfoId { get; set; }

        /// <summary>
        /// <para>The endpoint subdomain of the agent. In shared domain name mode, this subdomain is used to uniquely identify the agent under the shared parent domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agent.example.com</para>
        /// </summary>
        [NameInMap("AgentSubHost")]
        [Validation(Required=false)]
        public string AgentSubHost { get; set; }

        /// <summary>
        /// <para>The agent version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.0.1</para>
        /// </summary>
        [NameInMap("AgentVersion")]
        [Validation(Required=false)]
        public string AgentVersion { get; set; }

        /// <summary>
        /// <para>The ATI name, which is the globally unique identifier in the ATI trust system. Example analysis: ati://v1.0.0.<a href="http://www.example.com">www.example.com</a>.</para>
        /// <list type="bullet">
        /// <item><description>ati://: The protocol prefix, which identifies this as a resource in the ATI system.</description></item>
        /// <item><description>v1.0.0: The agent version number.</description></item>
        /// <item><description><a href="http://www.example.com">www.example.com</a>: The domain name (FQDN) bound to the agent.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ati://v1.0.0.<a href="http://www.example.com">www.example.com</a></para>
        /// </summary>
        [NameInMap("AtiName")]
        [Validation(Required=false)]
        public string AtiName { get; set; }

        /// <summary>
        /// <para>The creation time. The value is a UNIX timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1527690629357</para>
        /// </summary>
        [NameInMap("CreateTimestamp")]
        [Validation(Required=false)]
        public long? CreateTimestamp { get; set; }

        /// <summary>
        /// <para>The domain name mode of the agent, which describes the relationship between the access hostname and the identity hostname. In independent domain name mode, the two hostnames are the same. In shared domain name mode, the identity hostname uses an additional subdomain.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INDEPENDENT</para>
        /// </summary>
        [NameInMap("DomainMode")]
        [Validation(Required=false)]
        public string DomainMode { get; set; }

        [NameInMap("Endpoints")]
        [Validation(Required=false)]
        public DescribeAtiAgentRegisterInfoResponseBodyEndpoints Endpoints { get; set; }
        public class DescribeAtiAgentRegisterInfoResponseBodyEndpoints : TeaModel {
            [NameInMap("Endpoint")]
            [Validation(Required=false)]
            public List<DescribeAtiAgentRegisterInfoResponseBodyEndpointsEndpoint> Endpoint { get; set; }
            public class DescribeAtiAgentRegisterInfoResponseBodyEndpointsEndpoint : TeaModel {
                [NameInMap("AgentUrl")]
                [Validation(Required=false)]
                public string AgentUrl { get; set; }

                [NameInMap("MetadataUrl")]
                [Validation(Required=false)]
                public string MetadataUrl { get; set; }

                [NameInMap("Protocol")]
                [Validation(Required=false)]
                public string Protocol { get; set; }

                [NameInMap("Transports")]
                [Validation(Required=false)]
                public DescribeAtiAgentRegisterInfoResponseBodyEndpointsEndpointTransports Transports { get; set; }
                public class DescribeAtiAgentRegisterInfoResponseBodyEndpointsEndpointTransports : TeaModel {
                    [NameInMap("Transport")]
                    [Validation(Required=false)]
                    public List<string> Transport { get; set; }

                }

            }

        }

        /// <summary>
        /// <para>Ignore this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ignore</para>
        /// </summary>
        [NameInMap("IdentityCertSerialNumber")]
        [Validation(Required=false)]
        public string IdentityCertSerialNumber { get; set; }

        /// <summary>
        /// <para>The ID of the real-name verified registrant.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2072277378616354816</para>
        /// </summary>
        [NameInMap("RegistrantId")]
        [Validation(Required=false)]
        public string RegistrantId { get; set; }

        /// <summary>
        /// <para>The name of the registrant.</para>
        /// 
        /// <b>Example:</b>
        /// <para>John Doe</para>
        /// </summary>
        [NameInMap("RegistrantName")]
        [Validation(Required=false)]
        public string RegistrantName { get; set; }

        /// <summary>
        /// <para>The reason why the agent registration review failed.</para>
        /// </summary>
        [NameInMap("RejectReason")]
        [Validation(Required=false)]
        public DescribeAtiAgentRegisterInfoResponseBodyRejectReason RejectReason { get; set; }
        public class DescribeAtiAgentRegisterInfoResponseBodyRejectReason : TeaModel {
            /// <summary>
            /// <para>The detailed information about the agent registration failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Invalid status</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The type of the review failure. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ACME_VERIFY_FAILED: ACME verification failed.  </description></item>
            /// <item><description>INFO_AUDIT_FAILED: Agent information review failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ACME_VERIFY_FAILED</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The unique request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>536E9CAD-DB30-4647-AC87-AA5CC38C5382</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Ignore this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ignore</para>
        /// </summary>
        [NameInMap("ServerCertSerialNumber")]
        [Validation(Required=false)]
        public string ServerCertSerialNumber { get; set; }

        /// <summary>
        /// <para>The agent status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Draft: The agent registration form is being filled out and has not been officially submitted. In the draft status, only modification and detail viewing are supported. Other operations are not supported.</description></item>
        /// <item><description>Private CA pending issuance: The agent registration has been officially submitted. Alibaba Cloud has completed the ACME DNS-01 pre-check and submitted the registration information and generated DNS records to CNNIC. The system is waiting for CNNIC to approve the application, issue the private CA, and complete the TL sealing.</description></item>
        /// <item><description>DNS pending verification: CNNIC has approved the application, issued the private CA certificate, and completed the TL sealing, but the user&quot;s DNS records have not been verified. The system is waiting for the user to add the corresponding DNS records in domain name resolution and complete the verification.</description></item>
        /// <item><description>Active: All processes are completed. The private CA certificate is issued, the TL is sealed, and the DNS records are verified. The agent is activated and can be discovered and trusted by the entire network.</description></item>
        /// <item><description>Expired: The agent identity certificate has expired, and the user did not renew the certificate within the validity period.</description></item>
        /// <item><description>Revoked: The agent certificate is revoked, the DNS records are cleared, and the agent cannot be discovered or trusted. The agent cannot be restored to the active status.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Active</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>Ignore this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ignore</para>
        /// </summary>
        [NameInMap("TrustCard")]
        [Validation(Required=false)]
        public string TrustCard { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b></para>
        /// 
        /// <b>Example:</b>
        /// <para><b>[Deprecated]</b></para>
        /// </summary>
        [NameInMap("TrustCardUrl")]
        [Validation(Required=false)]
        public string TrustCardUrl { get; set; }

        /// <summary>
        /// <para>The trust authentication level of the agent. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>BASIC: Basic authentication.</description></item>
        /// <item><description>ENHANCED: Enhanced authentication.</description></item>
        /// <item><description>HIGHEST: Highest authentication.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>BASIC</para>
        /// </summary>
        [NameInMap("TrustLevel")]
        [Validation(Required=false)]
        public string TrustLevel { get; set; }

        /// <summary>
        /// <para>The update time. The value is a UNIX timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1527690629357</para>
        /// </summary>
        [NameInMap("UpdateTimestamp")]
        [Validation(Required=false)]
        public long? UpdateTimestamp { get; set; }

    }

}
