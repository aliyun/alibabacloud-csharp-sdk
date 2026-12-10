// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class CreateOIDCProviderRequest : TeaModel {
        /// <summary>
        /// <para>The client IDs. The IDs are provided by the external IdP. Separate multiple client IDs with commas (,).</para>
        /// <para>Format: A client ID can contain letters, digits, and special characters such as periods (.), hyphens (-), underscores (_), colons (:), and forward slashes (/). It cannot start with a special character.</para>
        /// <para>Length: A single client ID can be up to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>498469743454717****</para>
        /// </summary>
        [NameInMap("ClientIds")]
        [Validation(Required=false)]
        public string ClientIds { get; set; }

        /// <summary>
        /// <para>The custom claims that are used as conditions for the Resource Access Management (RAM) access policy during subsequent role assumption. The value is a JSON array. Each element contains the Name (claim name) and Format (claim format) fields. You can specify up to 10 claims, and the claim names must be unique.</para>
        /// <para>Claim name: The name can contain letters, digits, and special characters such as periods (.), underscores (_), and hyphens (-). The name can be up to 128 characters in length. The following reserved names are not supported: iss, aud, sub, exp, iat, nbf, and nonce.</para>
        /// <para>Claim format: Valid values: string and array.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Name&quot;:&quot;groups&quot;,&quot;Format&quot;:&quot;array&quot;},{&quot;Name&quot;:&quot;department&quot;,&quot;Format&quot;:&quot;string&quot;}]</para>
        /// </summary>
        [NameInMap("CustomConditionClaims")]
        [Validation(Required=false)]
        public string CustomConditionClaims { get; set; }

        /// <summary>
        /// <para>The description of the OIDC IdP.</para>
        /// <para>Length: The description can be up to 256 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is an OIDC Provider.</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The verification fingerprints of the HTTPS CA certificate. The fingerprints are provided by the external IdP. Separate multiple fingerprints with commas (,).</para>
        /// <para>Format: A fingerprint can contain only letters and digits.</para>
        /// <para>Length: A single fingerprint can be up to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>902ef2deeb3c5b13ea4c3d5193629309e231****</para>
        /// </summary>
        [NameInMap("Fingerprints")]
        [Validation(Required=false)]
        public string Fingerprints { get; set; }

        /// <summary>
        /// <para>The earliest allowed issuance time for the external IdP to issue an ID token. If the difference between the current time and the <c>iat</c> field in the ID token exceeds this value, the request is rejected.
        /// Unit: hours. Valid values: 1 to 168.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("IssuanceLimitTime")]
        [Validation(Required=false)]
        public long? IssuanceLimitTime { get; set; }

        /// <summary>
        /// <para>The issuer URL. The URL is provided by the external IdP and must be unique within the same Alibaba Cloud account.</para>
        /// <para>Format: The URL must start with <c>https</c> and conform to the standard URL format. It cannot contain query parameters (identified by <c>?</c>), fragments (identified by <c>#</c>), or logon information (identified by <c>@</c>).</para>
        /// <para>Length: The URL can be up to 255 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://xxxxxx.example.com">https://xxxxxx.example.com</a></para>
        /// </summary>
        [NameInMap("IssuerUrl")]
        [Validation(Required=false)]
        public string IssuerUrl { get; set; }

        /// <summary>
        /// <para>The name of the OIDC IdP.</para>
        /// <para>Format: The name can contain letters, digits, and special characters such as periods (.), hyphens (-), and underscores (_). It cannot start or end with a special character.</para>
        /// <para>Length: The name can be up to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TestOIDCProvider</para>
        /// </summary>
        [NameInMap("OIDCProviderName")]
        [Validation(Required=false)]
        public string OIDCProviderName { get; set; }

    }

}
