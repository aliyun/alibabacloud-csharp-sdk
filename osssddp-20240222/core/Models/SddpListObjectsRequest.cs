// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpListObjectsRequest : TeaModel {
        /// <summary>
        /// <para>The name of the OSS bucket.</para>
        /// <para>This parameter is required.</para>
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
        /// <para>The file category code. You can call the SddpListFileCategories operation to obtain the available codes and names, and then use a code to filter objects of a specific category. If this parameter is not specified, objects of all file categories are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("FileCategoryCode")]
        [Validation(Required=false)]
        public long? FileCategoryCode { get; set; }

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
        /// <para>Filters objects by matching a substring in the object name. The maximum length is 4,096 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>reports/</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The sorting format consists of a field name, a space, and a direction. asc indicates ascending order, and desc indicates descending order. Sorting by Size is used to view larger objects, sorting by SensitiveCount is used to view objects with more sensitive data, and sorting by RuleCount is used to view objects with more rule hits. Objects with the same value are sorted in ascending order of object name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Size desc</para>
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
        /// <para>Filters objects by risk level ID. ID 1 corresponds to S0, and IDs 2 to 11 correspond to S1 to S10 in sequence. Separate multiple IDs with commas (,). For example, 3,4 queries objects with a risk level of S2 or S3. If this parameter is not specified, risk levels are not limited.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2,3</para>
        /// </summary>
        [NameInMap("RiskLevels")]
        [Validation(Required=false)]
        public string RiskLevels { get; set; }

        /// <summary>
        /// <para>Filters objects by the IDs of the hit recognition rules. Separate multiple numeric IDs with commas (,). Objects that hit any of the specified rules are selected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2601,2602</para>
        /// </summary>
        [NameInMap("RuleIds")]
        [Validation(Required=false)]
        public string RuleIds { get; set; }

    }

}
