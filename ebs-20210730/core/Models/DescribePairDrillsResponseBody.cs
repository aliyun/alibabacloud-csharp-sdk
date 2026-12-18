// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ebs20210730.Models
{
    public class DescribePairDrillsResponseBody : TeaModel {
        /// <summary>
        /// <para>The collection of information about disaster recovery drills for the replication pair.</para>
        /// </summary>
        [NameInMap("Drills")]
        [Validation(Required=false)]
        public List<DescribePairDrillsResponseBodyDrills> Drills { get; set; }
        public class DescribePairDrillsResponseBodyDrills : TeaModel {
            /// <summary>
            /// <para>The drill disk ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>d-xxx</para>
            /// </summary>
            [NameInMap("DrillDiskId")]
            [Validation(Required=false)]
            public string DrillDiskId { get; set; }

            /// <summary>
            /// <para>The drill disk status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>created: The disk was created.</description></item>
            /// <item><description>deleted: The disk was deleted.</description></item>
            /// <item><description>creating: The disk is being created.</description></item>
            /// <item><description>deleting: The disk is being deleted.</description></item>
            /// </list>
            /// <remarks>
            /// <para>In addition to the drill disk status, the error code details for disk creation or deletion failures can also be displayed.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>created</para>
            /// </summary>
            [NameInMap("DrillDiskStatus")]
            [Validation(Required=false)]
            public string DrillDiskStatus { get; set; }

            /// <summary>
            /// <para>The drill ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>drill-xxx</para>
            /// </summary>
            [NameInMap("DrillId")]
            [Validation(Required=false)]
            public string DrillId { get; set; }

            /// <summary>
            /// <para>The recovery point for the drill. The value of this parameter is a timestamp. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1690855931</para>
            /// </summary>
            [NameInMap("RecoverPoint")]
            [Validation(Required=false)]
            public long? RecoverPoint { get; set; }

            /// <summary>
            /// <para>The start time of the drill. The value of this parameter is a timestamp. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1690855888</para>
            /// </summary>
            [NameInMap("StartAt")]
            [Validation(Required=false)]
            public long? StartAt { get; set; }

            /// <summary>
            /// <para>The drill status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>execute_failed: The execution failed.</description></item>
            /// <item><description>executed: The drill was executed.</description></item>
            /// <item><description>executing: The drill is being executed.</description></item>
            /// <item><description>clear_failed: The cleanup failed.</description></item>
            /// <item><description>clearing: The cleanup is in progress.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>executing</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The error message for a task execution failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PAIR_SYNCPOINT_NOT_FOUND</para>
            /// </summary>
            [NameInMap("StatusMessage")]
            [Validation(Required=false)]
            public string StatusMessage { get; set; }

        }

        /// <summary>
        /// <para>The query token returned by the current call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAdDWBF2****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The page number for paged queries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of records per page for paged queries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>C46FF5A8-C5F0-4024-8262-B16B6392****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries returned for a paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
