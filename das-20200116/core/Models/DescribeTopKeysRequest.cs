// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class DescribeTopKeysRequest : TeaModel {
        /// <summary>
        /// <para>The end time of the query. It is a UNIX timestamp in milliseconds. It must be at least 1 second later than StartTime, and the interval between it and StartTime cannot exceed 7 days.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796554800000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The list of optional filter conditions. The key must be the same as the returned field name, and the value is the filter value. Keys irrelevant to the current type are ignored.</para>
        /// </summary>
        [NameInMap("Filters")]
        [Validation(Required=false)]
        public List<DescribeTopKeysRequestFilters> Filters { get; set; }
        public class DescribeTopKeysRequestFilters : TeaModel {
            /// <summary>
            /// <para>The filter key, which must be the same as the returned field name.</para>
            /// <list type="bullet">
            /// <item><description>For hotkey, exact match filtering is supported for tableName, rowKey, and operation, and integer range filtering is supported for qpsMin, qpsMax, throughputMin, throughputMax, rtMin, and rtMax.</description></item>
            /// <item><description>For bigcall, exact match filtering is supported for tableName and method, and integer range filtering is supported for blocksReadMin and blocksReadMax.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>rowKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The filter value. Exact match filtering performs exact string matching. Range filtering requires integers, and the lower limit cannot be greater than the upper limit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user:1001</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The ID of the Lindorm instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ld-bp********</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public int? PageNo { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Default value: 10. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The start time of the query. It is a UNIX timestamp in milliseconds. The earliest time can be traced back to 30 days before the current time.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796551200000</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The detail type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>hotkey: hotkey details</description></item>
        /// <item><description>bigcall: big call details</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hotkey</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
