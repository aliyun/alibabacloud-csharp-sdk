// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eiam_developerapi20220225.Models
{
    public class GenerateJwtAuthenticationTokenRequest : TeaModel {
        /// <summary>
        /// <para>The aud field of the JWT.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("audiences")]
        [Validation(Required=false)]
        public List<string> Audiences { get; set; }

        /// <summary>
        /// <para>The credential provider identifier.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test_example_identifier</para>
        /// </summary>
        [NameInMap("credentialProviderIdentifier")]
        [Validation(Required=false)]
        public string CredentialProviderIdentifier { get; set; }

        /// <summary>
        /// <para>The custom claims.</para>
        /// <remarks>
        /// <para>Notice: The claims are in key-value pairs, where the keys must be of the string type.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;department&quot;:&quot;engineering&quot;}</para>
        /// </summary>
        [NameInMap("customClaims")]
        [Validation(Required=false)]
        public Dictionary<string, object> CustomClaims { get; set; }

        /// <summary>
        /// <para>The validity period of the JWT, in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>900</para>
        /// </summary>
        [NameInMap("expiration")]
        [Validation(Required=false)]
        public int? Expiration { get; set; }

        /// <summary>
        /// <para>Specifies whether to include a derived short token when generating the JWT.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("includeDerivedShortToken")]
        [Validation(Required=false)]
        public bool? IncludeDerivedShortToken { get; set; }

        /// <summary>
        /// <para>The iss field of the JWT.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://test.issuer.com">https://test.issuer.com</a></para>
        /// </summary>
        [NameInMap("issuer")]
        [Validation(Required=false)]
        public string Issuer { get; set; }

        /// <summary>
        /// <para>The sub field of the JWT.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test_jwt_subject</para>
        /// </summary>
        [NameInMap("subject")]
        [Validation(Required=false)]
        public string Subject { get; set; }

    }

}
