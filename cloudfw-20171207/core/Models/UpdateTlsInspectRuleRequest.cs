// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudfw20171207.Models
{
    public class UpdateTlsInspectRuleRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the CA certificate.</para>
        /// <remarks>
        /// <para>You can call the ListTlsInspectCACertificates operation to query existing CA certificates.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>C3E91391-16CD-1BFC-A133-******D429</para>
        /// </summary>
        [NameInMap("CaCertId")]
        [Validation(Required=false)]
        public string CaCertId { get; set; }

        /// <summary>
        /// <para>The server certificate verification mode. Valid values: enable (enables verification) and disable (disables verification). If this parameter is not specified, the original value is retained. If an empty string is explicitly passed, the value is reset to disable. If SniVerifyMode is set to strict, this parameter must be set to enable.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enable</para>
        /// </summary>
        [NameInMap("CertVerifyMode")]
        [Validation(Required=false)]
        public string CertVerifyMode { get; set; }

        /// <summary>
        /// <para>Specifies whether to clear the custom domain name list. Valid values: true (clears the list) and false (does not actively clear the list, and updates the list based on the Domains parameter). Default value: false. If this parameter is set to true, a non-empty Domains list must not be passed at the same time. This parameter does not modify DomainMatchMode or the built-in domain name exclusion settings.</para>
        /// </summary>
        [NameInMap("ClearDomains")]
        [Validation(Required=false)]
        public bool? ClearDomains { get; set; }

        /// <summary>
        /// <para>The matching mode for Domains. Valid values: exclusion (excludes the domain names in the list and performs TLS offloading only for the remaining domain names) and inclusion (performs TLS offloading only for the domain names in the list). If this parameter is not specified, the original value is retained. If an empty string is explicitly passed, the value is reset to exclusion. An empty list does not exclude any custom domain names in exclusion mode, and does not offload any domain names in inclusion mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exclusion</para>
        /// </summary>
        [NameInMap("DomainMatchMode")]
        [Validation(Required=false)]
        public string DomainMatchMode { get; set; }

        /// <summary>
        /// <para>The list of custom domain names for TLS inspection. The domain names are included or excluded based on DomainMatchMode. If this parameter is not specified, the original list is retained. If an empty list is passed, the list is cleared. A maximum of 1,000 domain names are supported, and exact duplicates are not allowed. If ClearDomains is set to true, a non-empty list must not be passed.</para>
        /// </summary>
        [NameInMap("Domains")]
        [Validation(Required=false)]
        public List<string> Domains { get; set; }

        /// <summary>
        /// <para>The processing method of the policy for TLS connections that use Encrypted Client Hello (ECH). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>block</b>: Blocks the connection (default).</description></item>
        /// <item><description><b>bypass</b>: Allows the connection and skips TLS inspection.</description></item>
        /// </list>
        /// <para>When InspectMode is set to offload, the only valid value is block.</para>
        /// 
        /// <b>Example:</b>
        /// <para>block</para>
        /// </summary>
        [NameInMap("EchAction")]
        [Validation(Required=false)]
        public string EchAction { get; set; }

        /// <summary>
        /// <para>Specifies whether to add built-in domain names to the TLS offloading exclusion list. Valid values: true (excludes built-in domain names) and false (does not automatically exclude built-in domain names). If this parameter is not specified, the original value is retained. This parameter takes effect only when DomainMatchMode is set to exclusion.</para>
        /// </summary>
        [NameInMap("ExcludeBuiltInDomains")]
        [Validation(Required=false)]
        public bool? ExcludeBuiltInDomains { get; set; }

        /// <summary>
        /// <para>The bypass validity period after a TLS handshake failure, in seconds. Valid values: 0 to 3153600000. If this parameter is not specified, the original value is retained. If an empty string is explicitly passed, the value is processed as 0. If HandshakeFailPolicy is set to businessFirst, this value must be greater than 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("HandshakeFailBypassTtl")]
        [Validation(Required=false)]
        public string HandshakeFailBypassTtl { get; set; }

        /// <summary>
        /// <para>The processing policy after a TLS handshake failure. Valid values: securityFirst (prioritizes security and disconnects the session) and businessFirst (prioritizes business and does not perform TLS offloading for subsequent requests within the bypass validity period). If this parameter is not specified, the original value is retained. If an empty string is explicitly passed, the value is reset to securityFirst. If this parameter is set to businessFirst, HandshakeFailBypassTtl must be greater than 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>businessFirst</para>
        /// </summary>
        [NameInMap("HandshakeFailPolicy")]
        [Validation(Required=false)]
        public string HandshakeFailPolicy { get; set; }

        /// <summary>
        /// <para>The TLS inspection pattern. Valid values: </para>
        /// <list type="bullet">
        /// <item><description><b>offload</b>: TLS uninstall and decryption inspection (default).</description></item>
        /// <item><description><b>certOnly</b>: Inspects only the certificate and does not decrypt service traffic.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>offload</para>
        /// </summary>
        [NameInMap("InspectMode")]
        [Validation(Required=false)]
        public string InspectMode { get; set; }

        /// <summary>
        /// <para>The consistency verification mode between the Server Name Indication (SNI) and the server certificate. Valid values: disable (disables verification), enable (returns the Subject Alternative Name (SAN) information in the certificate to the client if they are inconsistent), and strict (disconnects the session if they are inconsistent). If this parameter is not specified, the original value is retained. If an empty string is explicitly passed, the value is reset to disable. If this parameter is set to strict, CertVerifyMode must be set to enable.</para>
        /// 
        /// <b>Example:</b>
        /// <para>strict</para>
        /// </summary>
        [NameInMap("SniVerifyMode")]
        [Validation(Required=false)]
        public string SniVerifyMode { get; set; }

        /// <summary>
        /// <para>The description of the policy. The maximum length is 256 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Description1</para>
        /// </summary>
        [NameInMap("TlsInspectRuleDescription")]
        [Validation(Required=false)]
        public string TlsInspectRuleDescription { get; set; }

        /// <summary>
        /// <para>The ID of the TLS inspection policy.</para>
        /// <remarks>
        /// <para>You can call the ListTlsInspectRules operation to query TLS inspection policies.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tir-ed0db721f*****ab262</para>
        /// </summary>
        [NameInMap("TlsInspectRuleId")]
        [Validation(Required=false)]
        public string TlsInspectRuleId { get; set; }

        /// <summary>
        /// <para>The Policy Name. The maximum length is 256 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Name1</para>
        /// </summary>
        [NameInMap("TlsInspectRuleName")]
        [Validation(Required=false)]
        public string TlsInspectRuleName { get; set; }

        /// <summary>
        /// <para>The status of the policy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>enabled</b>: Enabled.</description></item>
        /// <item><description><b>disabled</b>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>enabled</para>
        /// </summary>
        [NameInMap("TlsInspectRuleStatus")]
        [Validation(Required=false)]
        public string TlsInspectRuleStatus { get; set; }

    }

}
