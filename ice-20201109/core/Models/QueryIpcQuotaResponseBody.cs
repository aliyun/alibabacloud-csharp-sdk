// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class QueryIpcQuotaResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of IPC usage information.</para>
        /// </summary>
        [NameInMap("IpcQuotaInfos")]
        [Validation(Required=false)]
        public List<QueryIpcQuotaResponseBodyIpcQuotaInfos> IpcQuotaInfos { get; set; }
        public class QueryIpcQuotaResponseBodyIpcQuotaInfos : TeaModel {
            /// <summary>
            /// <para>The capability. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>understand: Understanding.</description></item>
            /// <item><description>understand-reid: Understanding with ReID.</description></item>
            /// <item><description>search: Search.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>understand</para>
            /// </summary>
            [NameInMap("Capability")]
            [Validation(Required=false)]
            public string Capability { get; set; }

            /// <summary>
            /// <para>The consumed quota.</para>
            /// 
            /// <b>Example:</b>
            /// <para>32</para>
            /// </summary>
            [NameInMap("ConsumedQuota")]
            [Validation(Required=false)]
            public long? ConsumedQuota { get; set; }

            /// <summary>
            /// <para>The corresponding time. The time must be in UTC and follow the yyyy-MM-ddTHH:mm:ssZ format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-12-21T16:00:00Z</para>
            /// </summary>
            [NameInMap("DateTime")]
            [Validation(Required=false)]
            public string DateTime { get; set; }

            /// <summary>
            /// <para>The maximum available quota.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10000</para>
            /// </summary>
            [NameInMap("MaxQuota")]
            [Validation(Required=false)]
            public long? MaxQuota { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>11-DB8D-4A9A-875B-275798</b></b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public string Total { get; set; }

    }

}
