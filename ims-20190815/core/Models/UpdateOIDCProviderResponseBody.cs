// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class UpdateOIDCProviderResponseBody : TeaModel {
        /// <summary>
        /// <para>The information about the OIDC IdP.</para>
        /// </summary>
        [NameInMap("OIDCProvider")]
        [Validation(Required=false)]
        public UpdateOIDCProviderResponseBodyOIDCProvider OIDCProvider { get; set; }
        public class UpdateOIDCProviderResponseBodyOIDCProvider : TeaModel {
            /// <summary>
            /// <para>The ARN of the OIDC IdP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ram::177242285274****:oidc-provider/TestOIDCProvider</para>
            /// </summary>
            [NameInMap("Arn")]
            [Validation(Required=false)]
            public string Arn { get; set; }

            /// <summary>
            /// <para>The client IDs. Separate multiple client IDs with commas (,).</para>
            /// 
            /// <b>Example:</b>
            /// <para>498469743454717****</para>
            /// </summary>
            [NameInMap("ClientIds")]
            [Validation(Required=false)]
            public string ClientIds { get; set; }

            /// <summary>
            /// <para>The time when the OIDC identity provider was created. The time is in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-11-11T06:56:03Z</para>
            /// </summary>
            [NameInMap("CreateDate")]
            [Validation(Required=false)]
            public string CreateDate { get; set; }

            /// <summary>
            /// <para>The custom claims used as conditions for the RAM access policy during subsequent role assumption. The value is a JSON array. Each element contains the Name (claim name) and Format (claim format) fields. Valid values for Format: string and array. You can specify up to 10 claims, and the claim names must be unique.</para>
            /// <para>Claim name: The name can contain letters, digits, and the special characters <c>.</c>, <c>_</c>, and <c>-</c>. The name can be up to 128 characters in length. The following reserved names are not supported: iss, aud, sub, exp, iat, nbf, and nonce.</para>
            /// <para>Claim format: Valid values are string and array.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;Name&quot;:&quot;groups&quot;,&quot;Format&quot;:&quot;array&quot;},{&quot;Name&quot;:&quot;department&quot;,&quot;Format&quot;:&quot;string&quot;}]</para>
            /// </summary>
            [NameInMap("CustomConditionClaims")]
            [Validation(Required=false)]
            public string CustomConditionClaims { get; set; }

            /// <summary>
            /// <para>The description of the OIDC IdP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This is a new OIDC Provider.</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The verification fingerprints of the HTTPS CA certificate. Separate multiple fingerprints with commas (,).</para>
            /// 
            /// <b>Example:</b>
            /// <para>902ef2deeb3c5b13ea4c3d5193629309e231****</para>
            /// </summary>
            [NameInMap("Fingerprints")]
            [Validation(Required=false)]
            public string Fingerprints { get; set; }

            /// <summary>
            /// <para>The time when the OIDC identity provider was created. The value is a UNIX timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1636613763000</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The time when the OIDC identity provider was updated. The value is a UNIX timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1636706309000</para>
            /// </summary>
            [NameInMap("GmtModified")]
            [Validation(Required=false)]
            public string GmtModified { get; set; }

            /// <summary>
            /// <para>The earliest allowed issuance time for ID tokens issued by the external IdP. If the time elapsed since the value of the <c>iat</c> field in the ID token exceeds this value, the request is rejected.
            /// Unit: hours. Valid values: 1 to 168.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("IssuanceLimitTime")]
            [Validation(Required=false)]
            public long? IssuanceLimitTime { get; set; }

            /// <summary>
            /// <para>The URL of the issuer.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://xxxxxx.example.com">https://xxxxxx.example.com</a></para>
            /// </summary>
            [NameInMap("IssuerUrl")]
            [Validation(Required=false)]
            public string IssuerUrl { get; set; }

            /// <summary>
            /// <para>The name of the OIDC IdP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestOIDCProvider</para>
            /// </summary>
            [NameInMap("OIDCProviderName")]
            [Validation(Required=false)]
            public string OIDCProviderName { get; set; }

            /// <summary>
            /// <para>The time when the OIDC identity provider was updated. The time is in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-11-12T08:38:29Z</para>
            /// </summary>
            [NameInMap("UpdateDate")]
            [Validation(Required=false)]
            public string UpdateDate { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E4C4D1BD-2558-5BD1-8C26-A5D7FB174A55</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
