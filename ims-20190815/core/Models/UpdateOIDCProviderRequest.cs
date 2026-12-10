// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class UpdateOIDCProviderRequest : TeaModel {
        /// <summary>
        /// <para>The client IDs. Separate multiple client IDs with commas (,).</para>
        /// <para>Format: The client ID can contain letters, digits, and the following special characters: <c>.-_:/</c>. It cannot start with a special character.</para>
        /// <para>Length: A single client ID can be up to 128 characters in length.</para>
        /// <remarks>
        /// <para>If you specify this parameter, all existing client IDs of the OIDC IdP are replaced. To add or delete a single client ID, use AddClientIdToOIDCProvider or RemoveClientIdFromOIDCProvider. For more information, see <a href="https://help.aliyun.com/document_detail/332057.html">AddClientIdToOIDCProvider</a> or <a href="https://help.aliyun.com/document_detail/332058.html">RemoveClientIdFromOIDCProvider</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>498469743454717****</para>
        /// </summary>
        [NameInMap("ClientIds")]
        [Validation(Required=false)]
        public string ClientIds { get; set; }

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
        /// <para>The description of the OIDC IdP.</para>
        /// <para>Length: The description can be up to 256 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is a new OIDC Provider.</para>
        /// </summary>
        [NameInMap("NewDescription")]
        [Validation(Required=false)]
        public string NewDescription { get; set; }

        /// <summary>
        /// <para>The name of the OIDC IdP.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TestOIDCProvider</para>
        /// </summary>
        [NameInMap("OIDCProviderName")]
        [Validation(Required=false)]
        public string OIDCProviderName { get; set; }

    }

}
