// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class GetContextDatabaseUsageResponseBody : TeaModel {
        /// <summary>
        /// <para>The query dimension. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Workspace: A single workspace.</description></item>
        /// <item><description>Account: All workspaces under the caller account.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Workspace</para>
        /// </summary>
        [NameInMap("Dimension")]
        [Validation(Required=false)]
        public string Dimension { get; set; }

        /// <summary>
        /// <para>The end time of the query range passed in the request, exclusive of this moment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-08-01T00:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The usage list. Returns all 7 metering items in a fixed order. If an item has no data within the query range, its usage is 0.</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<GetContextDatabaseUsageResponseBodyItems> Items { get; set; }
        public class GetContextDatabaseUsageResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The metering item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>KnowledgeBaseRead</para>
            /// </summary>
            [NameInMap("Item")]
            [Validation(Required=false)]
            public string Item { get; set; }

            /// <summary>
            /// <para>The usage of the item within the query range, in the unit specified by <c>Unit</c>. The number of calls, tokens, and context evolution are accumulated over the range. Storage is calculated by averaging the usage snapshots of each workspace within the range and rounding to the nearest whole byte. At the account dimension, the average values of all workspaces are summed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>15</para>
            /// </summary>
            [NameInMap("Quantity")]
            [Validation(Required=false)]
            public long? Quantity { get; set; }

            /// <summary>
            /// <para>The metering unit. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Count: The number of calls.</description></item>
            /// <item><description>Token: The number of tokens.</description></item>
            /// <item><description>MicroCredit: One millionth of a credit.</description></item>
            /// <item><description>Byte: Bytes.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Count</para>
            /// </summary>
            [NameInMap("Unit")]
            [Validation(Required=false)]
            public string Unit { get; set; }

        }

        /// <summary>
        /// <para>The ID of the API request, used to troubleshoot call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The start time of the query range passed in the request, inclusive of this moment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-07-01T00:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The ID of the queried workspace. This parameter has a value only when <c>Dimension</c> is <c>Workspace</c>. It is empty at the account dimension.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ws-x9z4ctzed9gfu2w</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
