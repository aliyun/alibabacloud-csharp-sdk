// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListSplitDetailSummaryShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of common filter conditions. Each item specifies the filter field, matching operation, and values through FilterField, Operation, and Values. For supported combinations, refer to the supplementary description of request parameters below.</para>
        /// </summary>
        [NameInMap("CommonFilters")]
        [Validation(Required=false)]
        public string CommonFiltersShrink { get; set; }

        /// <summary>
        /// <para>Filters results by cost category. Each condition specifies a cost category name and the category values to match.</para>
        /// </summary>
        [NameInMap("CostCategoriesFilters")]
        [Validation(Required=false)]
        public string CostCategoriesFiltersShrink { get; set; }

        /// <summary>
        /// <para>The list of enterprises and accounts. If this parameter is empty, the current account is queried.</para>
        /// </summary>
        [NameInMap("EcIdAccountIds")]
        [Validation(Required=false)]
        public string EcIdAccountIdsShrink { get; set; }

        /// <summary>
        /// <para>The maximum number of split bill summary records returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The ID of the primary sales site. If this parameter is empty, the ID of the sales site to which the current user belongs is used by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>26842</para>
        /// </summary>
        [NameInMap("Nbid")]
        [Validation(Required=false)]
        public string Nbid { get; set; }

        /// <summary>
        /// <para>The pagination cursor. Omit this parameter for the first query. To query the next page, pass the NextToken returned from the previous page as is, and keep the billing cycle and filter conditions consistent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-next-token</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The billing cycle and time granularity for the query. For daily queries, specify a date range within the same billing month. For monthly queries, specify a single billing month.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string PeriodShrink { get; set; }

        /// <summary>
        /// <para>Filters results by custom tags on cloud resources. Each condition specifies a tag key and the values to match.</para>
        /// </summary>
        [NameInMap("TagFilters")]
        [Validation(Required=false)]
        public string TagFiltersShrink { get; set; }

    }

}
