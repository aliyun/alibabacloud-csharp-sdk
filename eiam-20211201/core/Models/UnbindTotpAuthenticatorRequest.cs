// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eiam20211201.Models
{
    public class UnbindTotpAuthenticatorRequest : TeaModel {
        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>idaas_ue2jvisn35ea5lmthk267xxxxx</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The unique identifier of the OTP server. If this parameter is not specified, the default value is iauthn_totp (standard TOTP).</para>
        /// 
        /// <b>Example:</b>
        /// <para>iauthn_totp</para>
        /// </summary>
        [NameInMap("TotpAuthenticatorId")]
        [Validation(Required=false)]
        public string TotpAuthenticatorId { get; set; }

        /// <summary>
        /// <para>UserID</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user_1asdfghjmnbcxxxxx</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

    }

}
