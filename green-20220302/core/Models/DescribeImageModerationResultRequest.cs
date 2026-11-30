// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class DescribeImageModerationResultRequest : TeaModel {
        /// <summary>
        /// <para>The Data.ReqId field returned by the ImageAsyncModeration operation. This field is used to query the results of the asynchronous image moderation task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B0963D30-BAB4-562F-9ED0-7A23AEC51C7C</para>
        /// </summary>
        [NameInMap("ReqId")]
        [Validation(Required=false)]
        public string ReqId { get; set; }

    }

}
