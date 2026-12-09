// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListSplitDetailSummaryShrinkRequest : TeaModel {
        [NameInMap("CommonFilters")]
        [Validation(Required=false)]
        public string CommonFiltersShrink { get; set; }

        [NameInMap("CostCategoriesFilters")]
        [Validation(Required=false)]
        public string CostCategoriesFiltersShrink { get; set; }

        [NameInMap("EcIdAccountIds")]
        [Validation(Required=false)]
        public string EcIdAccountIdsShrink { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>26842</para>
        /// </summary>
        [NameInMap("Nbid")]
        [Validation(Required=false)]
        public string Nbid { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>example-next-token</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string PeriodShrink { get; set; }

        [NameInMap("TagFilters")]
        [Validation(Required=false)]
        public string TagFiltersShrink { get; set; }

    }

}
