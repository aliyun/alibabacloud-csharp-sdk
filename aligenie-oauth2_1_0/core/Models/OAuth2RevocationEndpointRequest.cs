// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AliGenieoauth2_1_0.Models
{
    public class OAuth2RevocationEndpointRequest : TeaModel {
        /// <summary>
        /// <para>The token to revoke, which can be an access token or a refresh token.<br>If an access_token is provided, only the access token is revoked, and the refresh token can still be used to obtain a new access token.<br>If a refresh_token is provided, both the access token and the corresponding refresh token are revoked.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UJMiksSwuMJvwXrJLULMykSw6qZ6VqaxOkN4qd5cW1Q4HhsLxvUR5xVOIv1WB3br5LoP20lPa8xiYLSMbt8JqHACXdSdw7fNkhRTIHnadxWW5jfDg7BELUB0FcFfPiv0</para>
        /// </summary>
        [NameInMap("Token")]
        [Validation(Required=false)]
        public string Token { get; set; }

        /// <summary>
        /// <para>A hint about the type of token being revoked, which can be access_token or refresh_token, to help the authorization server identify the token type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>refresh_token</para>
        /// </summary>
        [NameInMap("TokenTypeHint")]
        [Validation(Required=false)]
        public string TokenTypeHint { get; set; }

    }

}
