// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AliGenieoauth2_1_0.Models
{
    public class OAuth2TokenEndpointRequest : TeaModel {
        /// <summary>
        /// <para>Authorization code. It is required when exchanging an authorization code for an access token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rf3mi4JOU-xRIX2zEuRLHi-U9mPnvISeSphbwiBHJ5mEKZtG-xJsbBWrq8RmhQEPRYh0JOd3DaS_VZ90soD_YrsT4OBtgD06DmdIKL2_5KFfI6p_SjXX2-UMJuGfXDkB</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>Grant type, required.<br>authorization_code: Use an authorization code to obtain an access token.<br>refresh_token: Refresh an access token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>authorization_code</para>
        /// </summary>
        [NameInMap("GrantType")]
        [Validation(Required=false)]
        public string GrantType { get; set; }

        /// <summary>
        /// <para>Redirection URI. This value must exactly match the parameter value you provided in the initial authorization request. Required when exchanging an authorization code for an access token.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://xxx.xxx.com/xxx">https://xxx.xxx.com/xxx</a></para>
        /// </summary>
        [NameInMap("RedirectUri")]
        [Validation(Required=false)]
        public string RedirectUri { get; set; }

        /// <summary>
        /// <para>Refresh token, required when refreshing an access token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zsEcmaUeb8-NZW4IIUDD7qdgBNflrj6fH8BXJYbW9iXihZTgvbcr1_utC9p5HJLn_lXVwhfivBTgUQZBCGvGl5lxqaxFhmFtt-OrBduFQKL9x8p2lpEMKlxuKHZZZJ3A</para>
        /// </summary>
        [NameInMap("RefreshToken")]
        [Validation(Required=false)]
        public string RefreshToken { get; set; }

    }

}
