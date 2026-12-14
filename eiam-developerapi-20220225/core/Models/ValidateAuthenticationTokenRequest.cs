// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eiam_developerapi20220225.Models
{
    public class ValidateAuthenticationTokenRequest : TeaModel {
        /// <summary>
        /// <para>The raw authentication token.</para>
        /// <remarks>
        /// <para>You can pass either the raw authentication token or a derived short token.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJhbGciOixxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("token")]
        [Validation(Required=false)]
        public string Token { get; set; }

        /// <summary>
        /// <para>The authentication token type hint.</para>
        /// <remarks>
        /// <para>Notice: Currently, no value is required.</notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>access_token</para>
        /// </summary>
        [NameInMap("token_type_hint")]
        [Validation(Required=false)]
        public string TokenTypeHint { get; set; }

    }

}
