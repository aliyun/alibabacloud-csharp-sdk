// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListConsumeDetailSummaryShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of billing filter conditions. Each item specifies a field, a matching method, and candidate values. Multiple fields can be combined for filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;FilterField&quot;:&quot;ProductCode&quot;,&quot;Operation&quot;:&quot;IN&quot;,&quot;Values&quot;:[&quot;ecs&quot;]}]</para>
        /// </summary>
        [NameInMap("CommonFilters")]
        [Validation(Required=false)]
        public string CommonFiltersShrink { get; set; }

        /// <summary>
        /// <para>The aggregation dimension. BILLING_ITEM aggregates by billing item, which is the default value. RESOURCE aggregates by resource. PRODUCT aggregates by product. ACCOUNT aggregates by account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BILLING_ITEM</para>
        /// </summary>
        [NameInMap("DimensionType")]
        [Validation(Required=false)]
        public string DimensionType { get; set; }

        /// <summary>
        /// <para>The enterprises and their accounts to query. If omitted or an empty list is passed, the current account is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;EcId&quot;:&quot;100001&quot;,&quot;AccountIds&quot;:[1234567890123456]}]</para>
        /// </summary>
        [NameInMap("EcIdAccountIds")]
        [Validation(Required=false)]
        public string EcIdAccountIdsShrink { get; set; }

        /// <summary>
        /// <para>The maximum number of summary records to return per page. Specify a positive integer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The ID of the primary sales site. If omitted, the sales site to which the current user belongs is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>26842</para>
        /// </summary>
        [NameInMap("Nbid")]
        [Validation(Required=false)]
        public string Nbid { get; set; }

        /// <summary>
        /// <para>The pagination token. Omit this parameter for the first query. For subsequent queries, pass the NextToken returned in the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJwYWdlIjoyfQ==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The billing period and time granularity for the query. Specify a date range within the same billing month for daily queries, or a single billing month for monthly queries.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Granularity&quot;:&quot;DAILY&quot;,&quot;StartTime&quot;:&quot;2025-08-06&quot;,&quot;EndTime&quot;:&quot;2025-08-06&quot;}</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string PeriodShrink { get; set; }

    }

}
