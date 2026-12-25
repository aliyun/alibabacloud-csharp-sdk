// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DeleteNotifyStrategyResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the notification policy returned upon successful deletion. The value is the same as the notifyStrategyId request parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5c3a1e8078364b4f9d11c9a2e041b782</para>
        /// </summary>
        [NameInMap("notifyStrategyId")]
        [Validation(Required=false)]
        public string NotifyStrategyId { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A1CF20-34D7-1C52-9B6E-42C7E5A83D10</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
