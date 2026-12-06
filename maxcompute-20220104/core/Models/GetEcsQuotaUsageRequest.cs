// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetEcsQuotaUsageRequest : TeaModel {
        /// <summary>
        /// <para>The metric aggregation method. Valid values: avg (average value, default) and max (maximum value).</para>
        /// 
        /// <b>Example:</b>
        /// <para>avg</para>
        /// </summary>
        [NameInMap("aggMethod")]
        [Validation(Required=false)]
        public string AggMethod { get; set; }

        /// <summary>
        /// <para>The start time of the query. The time is a UNIX timestamp in seconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1793520000</para>
        /// </summary>
        [NameInMap("from")]
        [Validation(Required=false)]
        public long? From { get; set; }

        /// <summary>
        /// <para>The region ID. The server uses the region in the context of the current call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The name of the sub-quota. The current implementation aggregates data by tenant and region. This parameter is not used for filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_subquota</para>
        /// </summary>
        [NameInMap("subQuotaNickname")]
        [Validation(Required=false)]
        public string SubQuotaNickname { get; set; }

        /// <summary>
        /// <para>The tenant ID. The server uses the tenant associated with the current call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

        /// <summary>
        /// <para>The end time of the query. The time is a UNIX timestamp in seconds. The end time must be later than the start time, and the time range cannot exceed 7 days.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1793523600</para>
        /// </summary>
        [NameInMap("to")]
        [Validation(Required=false)]
        public long? To { get; set; }

    }

}
