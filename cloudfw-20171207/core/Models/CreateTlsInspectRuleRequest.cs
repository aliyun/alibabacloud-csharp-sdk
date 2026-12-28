// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudfw20171207.Models
{
    public class CreateTlsInspectRuleRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the CA certificate.</para>
        /// <remarks>
        /// <para>You can call the ListTlsInspectCACertificates operation to query existing PCA certificates. If you do not have a PCA certificate, you can purchase one from Certificate Management Service.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>C3E91391-16CD-1BFC-A133-******D429</para>
        /// </summary>
        [NameInMap("CaCertId")]
        [Validation(Required=false)]
        public string CaCertId { get; set; }

        /// <summary>
        /// <para>The verification mode for the server certificate. Valid values: enable (enables verification) and disable (disables verification). Default value: disable. If SniVerifyMode is set to strict, this parameter must be set to enable.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enable</para>
        /// </summary>
        [NameInMap("CertVerifyMode")]
        [Validation(Required=false)]
        public string CertVerifyMode { get; set; }

        /// <summary>
        /// <para>The matching mode for Domains. Valid values: exclusion (excludes the domain names in the list and performs TLS offloading only for the remaining domain names) and inclusion (performs TLS offloading only for the domain names in the list). Default value: exclusion. An empty list does not exclude any custom domain names in exclusion mode and does not offload any domain names in inclusion mode. Built-in excluded domain names are controlled by ExcludeBuiltInDomains.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exclusion</para>
        /// </summary>
        [NameInMap("DomainMatchMode")]
        [Validation(Required=false)]
        public string DomainMatchMode { get; set; }

        /// <summary>
        /// <para>The list of custom domain names for TLS inspection. The domain names are included or excluded based on DomainMatchMode. Default value: an empty list. You can specify up to 1,000 domain names. Exact duplicates are not allowed. Regular domain names, wildcard domain names prefixed with *., and a single * to match all domain names are supported.</para>
        /// </summary>
        [NameInMap("Domains")]
        [Validation(Required=false)]
        public List<string> Domains { get; set; }

        /// <summary>
        /// <para>The action that the policy takes on TLS connections that use Encrypted Client Hello (ECH). Valid values:</para>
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
        /// <para>Specifies whether to add built-in domain names to the TLS offloading exclusion list. Valid values: true (excludes built-in domain names) and false (does not automatically exclude built-in domain names). Default value: true. This parameter takes effect only when DomainMatchMode is set to exclusion.</para>
        /// </summary>
        [NameInMap("ExcludeBuiltInDomains")]
        [Validation(Required=false)]
        public bool? ExcludeBuiltInDomains { get; set; }

        /// <summary>
        /// <para>The bypass validity period after a TLS handshake failure. Unit: seconds. Valid values: 0 to 3153600000. Default value: 0. If HandshakeFailPolicy is set to businessFirst, this value must be greater than 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("HandshakeFailBypassTtl")]
        [Validation(Required=false)]
        public string HandshakeFailBypassTtl { get; set; }

        /// <summary>
        /// <para>The processing policy after a TLS handshake failure. Valid values: securityFirst (prioritizes security and disconnects the session) and businessFirst (prioritizes business and does not perform TLS offloading for subsequent requests within the bypass validity period). Default value: securityFirst. If this parameter is set to businessFirst, HandshakeFailBypassTtl must be greater than 0.</para>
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
        /// <item><description><b>certOnly</b>: Inspects only certificates without decrypting service traffic.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>offload</para>
        /// </summary>
        [NameInMap("InspectMode")]
        [Validation(Required=false)]
        public string InspectMode { get; set; }

        /// <summary>
        /// <para>The consistency verification mode between the SNI and the server certificate. Valid values: disable (disables verification), enable (returns the SAN information in the certificate to the client when they are inconsistent), and strict (disconnects the session when they are inconsistent). Default value: disable. If this parameter is set to strict, CertVerifyMode must be set to enable.</para>
        /// 
        /// <b>Example:</b>
        /// <para>strict</para>
        /// </summary>
        [NameInMap("SniVerifyMode")]
        [Validation(Required=false)]
        public string SniVerifyMode { get; set; }

        /// <summary>
        /// <para>The description of the policy. The description can be up to 256 bytes in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Description1</para>
        /// </summary>
        [NameInMap("TlsInspectRuleDescription")]
        [Validation(Required=false)]
        public string TlsInspectRuleDescription { get; set; }

        /// <summary>
        /// <para>Policy Name of the policy. Policy Name can be up to 256 bytes in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Policy1</para>
        /// </summary>
        [NameInMap("TlsInspectRuleName")]
        [Validation(Required=false)]
        public string TlsInspectRuleName { get; set; }

    }

}
