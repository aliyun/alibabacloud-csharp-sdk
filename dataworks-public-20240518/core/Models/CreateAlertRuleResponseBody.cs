// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateAlertRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the created alert rule. You can pass this ID to <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/GetAlertRule">GetAlertRule</a> to query the rule details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123123</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The ID of the request. You can use the ID to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A6C6B486-E3A2-5D52-9E76-D9380485D946</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
