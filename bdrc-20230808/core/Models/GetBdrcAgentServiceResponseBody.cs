// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class GetBdrcAgentServiceResponseBody : TeaModel {
        /// <summary>
        /// <para>The activation information of the Agent service.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetBdrcAgentServiceResponseBodyData Data { get; set; }
        public class GetBdrcAgentServiceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The activation time of the service. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1764835200</para>
            /// </summary>
            [NameInMap("OpenTime")]
            [Validation(Required=false)]
            public long? OpenTime { get; set; }

            /// <summary>
            /// <para>The activation status of the service. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>NOT_OPEN: Not activated.</description></item>
            /// <item><description>OPENED: Activated.</description></item>
            /// <item><description>CEASED: Suspending.</description></item>
            /// <item><description>CLOSED: Closed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>OPENED</para>
            /// </summary>
            [NameInMap("ServiceStatus")]
            [Validation(Required=false)]
            public string ServiceStatus { get; set; }

        }

        /// <summary>
        /// <para>The unique ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>700683DE-***-7DF9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
