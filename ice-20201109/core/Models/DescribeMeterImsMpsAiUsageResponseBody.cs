// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class DescribeMeterImsMpsAiUsageResponseBody : TeaModel {
        /// <summary>
        /// <para>The MPS-AI metering data in IMS.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<DescribeMeterImsMpsAiUsageResponseBodyData> Data { get; set; }
        public class DescribeMeterImsMpsAiUsageResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The duration, in minutes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>644</para>
            /// </summary>
            [NameInMap("Duration")]
            [Validation(Required=false)]
            public long? Duration { get; set; }

            /// <summary>
            /// <para>The start timestamp of the time period, which is a 10-digit UNIX timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1656950400</para>
            /// </summary>
            [NameInMap("Time")]
            [Validation(Required=false)]
            public long? Time { get; set; }

            /// <summary>
            /// <para>The AI type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Censor: moderation.</description></item>
            /// <item><description>Product: production.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Censor</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0622C702-41BE-467E-AF2E-883D4517962E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
