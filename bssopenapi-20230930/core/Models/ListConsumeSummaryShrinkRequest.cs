// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListConsumeSummaryShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The common filter conditions. Valid conditions for different fields take effect simultaneously. For supported fields and operations, see &quot;Common filtering&quot; in the supplementary description of request parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;FilterField&quot;:&quot;ProductCode&quot;,&quot;Operation&quot;:&quot;IN&quot;,&quot;Values&quot;:[&quot;ecs&quot;]}]</para>
        /// </summary>
        [NameInMap("CommonFilters")]
        [Validation(Required=false)]
        public string CommonFiltersShrink { get; set; }

        /// <summary>
        /// <para>The aggregation dimension. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>BILLING_ITEM</c>: Aggregates data by billing item. This is the default value.</description></item>
        /// <item><description><c>RESOURCE</c>: Aggregates data by resource.</description></item>
        /// <item><description><c>PRODUCT</c>: Aggregates data by product.</description></item>
        /// <item><description><c>ACCOUNT</c>: Aggregates data by account.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>BILLING_ITEM</para>
        /// </summary>
        [NameInMap("DimensionType")]
        [Validation(Required=false)]
        public string DimensionType { get; set; }

        /// <summary>
        /// <para>The query scope for enterprises and accounts. If this parameter is not specified, the default billing scope of the current calling account is used. You can specify only one enterprise object in a single request, and the actual scope is limited by permissions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;EcId&quot;:&quot;123456&quot;,&quot;AccountIds&quot;:[1234567890123456]}]</para>
        /// </summary>
        [NameInMap("EcIdAccountIds")]
        [Validation(Required=false)]
        public string EcIdAccountIdsShrink { get; set; }

        /// <summary>
        /// <para>The maximum number of records expected to be returned for a single query. We recommend that you explicitly pass a positive integer. Keep this value unchanged during pagination. The actual number of returned records may be less than this value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next page query. Do not specify this parameter for the first query. For subsequent queries, pass the value returned in the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-next-token</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The query time range, which specifies the time granularity, start time, and end time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Granularity&quot;:&quot;DAILY&quot;,&quot;StartTime&quot;:&quot;2026-10-01&quot;,&quot;EndTime&quot;:&quot;2026-10-07&quot;}</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string PeriodShrink { get; set; }

    }

}
