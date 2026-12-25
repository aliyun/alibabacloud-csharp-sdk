// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class AddSharesToExpressSyncResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code. A status code of 200 indicates that the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The description of the request result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The latency of the first full synchronization, in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>719</para>
        /// </summary>
        [NameInMap("MnsFullSyncDelay")]
        [Validation(Required=false)]
        public long? MnsFullSyncDelay { get; set; }

        /// <summary>
        /// <para>The internal endpoint of Simple Message Queue (formerly MNS) used by the express synchronization group.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://123.mns.cn-hangzhou-internal.aliyuncs.com/">http://123.mns.cn-hangzhou-internal.aliyuncs.com/</a></para>
        /// </summary>
        [NameInMap("MnsInnerEndpoint")]
        [Validation(Required=false)]
        public string MnsInnerEndpoint { get; set; }

        /// <summary>
        /// <para>The public endpoint of Simple Message Queue (formerly MNS) used by the express synchronization group.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://123.mns.cn-hangzhou.aliyuncs.com/">http://123.mns.cn-hangzhou.aliyuncs.com/</a></para>
        /// </summary>
        [NameInMap("MnsPublicEndpoint")]
        [Validation(Required=false)]
        public string MnsPublicEndpoint { get; set; }

        /// <summary>
        /// <para>The Simple Message Queue (formerly MNS) queues used by the express synchronization group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sgw-express-sync-queue-gw-0009e51kabuoty9***-341604</para>
        /// </summary>
        [NameInMap("MnsQueues")]
        [Validation(Required=false)]
        public string MnsQueues { get; set; }

        /// <summary>
        /// <para>The Simple Message Queue (formerly MNS) topic used by the express synchronization group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sgw-express-sync-topic-sync-0009e51kabuou08***</para>
        /// </summary>
        [NameInMap("MnsTopic")]
        [Validation(Required=false)]
        public string MnsTopic { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1EDBC004-6B1C-4511-ACF5-0B4875BA3887</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The ID of the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>t-0001xv7je357xr6ql***</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
