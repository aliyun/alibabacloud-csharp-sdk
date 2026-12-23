// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms20250414.Models
{
    public class GetMyAgenticNotificationChannelAuthorizeUrlRequest : TeaModel {
        /// <summary>
        /// <para>The type of the notification channel. Currently, only FEISHU is supported. Specifying other values returns a parameter error.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FEISHU</para>
        /// </summary>
        [NameInMap("Channel")]
        [Validation(Required=false)]
        public string Channel { get; set; }

    }

}
