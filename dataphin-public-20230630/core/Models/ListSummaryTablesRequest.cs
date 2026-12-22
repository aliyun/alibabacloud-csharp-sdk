// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListSummaryTablesRequest : TeaModel {
        /// <summary>
        /// <para>Required. The business unit ID. Only aggregate tables in visible projects under this unit in the current environment are returned.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7306990012783552</para>
        /// </summary>
        [NameInMap("BizUnitId")]
        [Validation(Required=false)]
        public long? BizUnitId { get; set; }

        /// <summary>
        /// <para>Optional. Default value: PROD. The basic mode uses only PROD (production environment). The standard mode supports DEV (development environment) or PROD (production environment). List and detail queries use the same environment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DEV</para>
        /// </summary>
        [NameInMap("Env")]
        [Validation(Required=false)]
        public string Env { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The ID of the operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Optional. Pass pagination and filter conditions as a JSON object. If omitted, the first page with 20 entries per page is queried. Example: {&quot;PeriodTypes&quot;:[&quot;DAY&quot;],&quot;Page&quot;:1,&quot;PageSize&quot;:20}.</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public ListSummaryTablesRequestQuery Query { get; set; }
        public class ListSummaryTablesRequestQuery : TeaModel {
            /// <summary>
            /// <para>Optional. Enter a part of the English or Chinese name for fuzzy match. If omitted or only blank spaces are passed, no name filtering is applied.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0a</para>
            /// </summary>
            [NameInMap("Keyword")]
            [Validation(Required=false)]
            public string Keyword { get; set; }

            /// <summary>
            /// <para>Optional. The page number starts from 1. Default value: 1. Increment Page by 1 for each subsequent page while keeping other filter conditions unchanged.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Page")]
            [Validation(Required=false)]
            public int? Page { get; set; }

            /// <summary>
            /// <para>Optional. The number of entries per page. Default value: 20. Both Page and PageSize must be positive integers, and their product must not exceed 2147483647.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>Optional. Pass an array of time granularity strings. Valid values: DAY (day), HOUR (hour), and MINUTE (minute). Example: [&quot;DAY&quot;,&quot;HOUR&quot;]. If omitted or an empty array [] is passed, no time granularity filtering is applied.</para>
            /// </summary>
            [NameInMap("PeriodTypes")]
            [Validation(Required=false)]
            public List<string> PeriodTypes { get; set; }

        }

    }

}
