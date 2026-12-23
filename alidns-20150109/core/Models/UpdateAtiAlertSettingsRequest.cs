// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class UpdateAtiAlertSettingsRequest : TeaModel {
        /// <summary>
        /// <para>The list of alert configurations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;[{&quot;NoticeType&quot;:&quot;identity_cert_expiring&quot;,&quot;SmsNotice&quot;:true,&quot;EmailNotice&quot;:true,&quot;DingtalkNotice&quot;:true},{&quot;NoticeType&quot;:&quot;server_cert_expiring&quot;,&quot;SmsNotice&quot;:true,&quot;EmailNotice&quot;:true,&quot;DingtalkNotice&quot;:true}]&quot;</para>
        /// </summary>
        [NameInMap("AlertConfig")]
        [Validation(Required=false)]
        public string AlertConfig { get; set; }

        /// <summary>
        /// <para>The list of alert notification groups.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Cloud account alert contacts&quot;]</para>
        /// </summary>
        [NameInMap("AlertGroup")]
        [Validation(Required=false)]
        public string AlertGroup { get; set; }

        /// <summary>
        /// <para>Ensures the idempotence of the request. You can generate the value from your client, but you must ensure that it is unique among different requests. The ClientToken parameter supports only ASCII characters and cannot exceed 64 characters in length. If you do not specify this parameter, the system automatically uses the RequestId of the API request as the client token. The RequestId of each API request may be different.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJhbGciOiJIUzI1NiIsInR5cC.....</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
