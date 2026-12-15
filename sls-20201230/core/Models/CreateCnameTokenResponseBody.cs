// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateCnameTokenResponseBody : TeaModel {
        /// <summary>
        /// <para>The expiration time of the verification token. The value is a UNIX timestamp in seconds. By default, the token expires 72 hours after it is created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796961600</para>
        /// </summary>
        [NameInMap("expireTime")]
        [Validation(Required=false)]
        public long? ExpireTime { get; set; }

        /// <summary>
        /// <para>The full TXT host record name that must be added to the DNS provider. The fixed format is <c>_dnsauth.&lt;cname&gt;</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>_dnsauth.logs.example.com</para>
        /// </summary>
        [NameInMap("hostRecord")]
        [Validation(Required=false)]
        public string HostRecord { get; set; }

        /// <summary>
        /// <para>The system-generated domain ownership verification token, which is used as the DNS TXT record value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>76e45690f2f9a6d2bee909c7c8b19121</para>
        /// </summary>
        [NameInMap("token")]
        [Validation(Required=false)]
        public string Token { get; set; }

    }

}
