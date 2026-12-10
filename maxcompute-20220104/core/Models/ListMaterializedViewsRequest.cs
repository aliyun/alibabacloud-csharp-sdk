// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListMaterializedViewsRequest : TeaModel {
        /// <summary>
        /// <para>The start date of the query. The format is yyyyMMdd.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20261120</para>
        /// </summary>
        [NameInMap("from")]
        [Validation(Required=false)]
        public string From { get; set; }

        /// <summary>
        /// <para>The filter condition for recommendation IDs. Separate multiple IDs with commas.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a7b1d9e0f43c25a8</para>
        /// </summary>
        [NameInMap("id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The name prefix of the materialized view.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mv_sales</para>
        /// </summary>
        [NameInMap("mvFilter")]
        [Validation(Required=false)]
        public string MvFilter { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values: asc (ascending order) and desc (descending order). Default value: desc.</para>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("order")]
        [Validation(Required=false)]
        public string Order { get; set; }

        /// <summary>
        /// <para>The owner of the materialized view.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_owner</para>
        /// </summary>
        [NameInMap("owner")]
        [Validation(Required=false)]
        public string Owner { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. The value must be a positive integer. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The field used for sorting. Valid values: createTime, usedCount, savedCu, savedCalculation, savedTime, and the LastDay fields corresponding to the last four fields. Default value: createTime.</para>
        /// 
        /// <b>Example:</b>
        /// <para>createTime</para>
        /// </summary>
        [NameInMap("sortField")]
        [Validation(Required=false)]
        public string SortField { get; set; }

        /// <summary>
        /// <para>The creation status used to filter materialized views. For example, CREATED indicates that the view is created, and CREATING indicates that the view is being created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CREATED</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The end date of the query. The format is yyyyMMdd.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20261124</para>
        /// </summary>
        [NameInMap("to")]
        [Validation(Required=false)]
        public string To { get; set; }

    }

}
