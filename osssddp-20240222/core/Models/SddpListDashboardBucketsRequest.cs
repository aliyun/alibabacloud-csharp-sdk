// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpListDashboardBucketsRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to perform an asynchronous query. By default, the query is synchronous. If you set this parameter to true and the SyncStatus is Processing, poll the API with the same parameters.</para>
        /// </summary>
        [NameInMap("AsyncQuery")]
        [Validation(Required=false)]
        public bool? AsyncQuery { get; set; }

        /// <summary>
        /// <para>Limits the scope of recognition results by the exact bucket name. If omitted, all eligible buckets in the region are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-archive</para>
        /// </summary>
        [NameInMap("BucketName")]
        [Validation(Required=false)]
        public string BucketName { get; set; }

        /// <summary>
        /// <para>The ID of the OSS region to which the bucket belongs. Select this region when you call the operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("BucketRegionId")]
        [Validation(Required=false)]
        public string BucketRegionId { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The language of the localizable text in the response. Common values are zh_cn for Simplified Chinese and en_us for English.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh_cn</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The sorting format, which consists of a field name, a space, and a direction. Use asc for ascending order and desc for descending order. Sort by RiskLevelId to prioritize high-risk buckets, by SensitiveCount to locate buckets with more sensitive objects, or by LastFinishTime to view recently scanned buckets. If omitted, the results are sorted by SensitiveCount in descending order, and then by name in ascending order for identical values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SensitiveCount desc</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The maximum number of records to return per page. Valid values: 1 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Filters by the highest risk level ID of the bucket. ID 1 corresponds to S0, and IDs 2 to 11 correspond to S1 to S10 in sequence. Separate multiple IDs with commas (,). For example, 3,4 queries S2 or S3. If omitted, no risk level is specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2,3</para>
        /// </summary>
        [NameInMap("RiskLevels")]
        [Validation(Required=false)]
        public string RiskLevels { get; set; }

        /// <summary>
        /// <para>Matches by the inclusion of the keyword in the bucket name. Maximum length: 4,096 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("SearchKey")]
        [Validation(Required=false)]
        public string SearchKey { get; set; }

    }

}
