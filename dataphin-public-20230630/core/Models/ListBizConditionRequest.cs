// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListBizConditionRequest : TeaModel {
        /// <summary>
        /// <para>Optional. A JSON object used to filter business conditions by business entity and development status. If omitted, no restrictions are applied to these two items.</para>
        /// </summary>
        [NameInMap("BizConditionFilterCriteria")]
        [Validation(Required=false)]
        public ListBizConditionRequestBizConditionFilterCriteria BizConditionFilterCriteria { get; set; }
        public class ListBizConditionRequestBizConditionFilterCriteria : TeaModel {
            /// <summary>
            /// <para>An array of strings that represent business entity IDs. The IDs are those of business objects or business activities. We recommend that you specify one entity at a time, such as [&quot;223386&quot;].</para>
            /// </summary>
            [NameInMap("BizEntityIdList")]
            [Validation(Required=false)]
            public List<string> BizEntityIdList { get; set; }

            /// <summary>
            /// <para>An array of strings that represent development status codes. Valid values: &quot;0&quot; for Draft, &quot;1&quot; for Submitting, &quot;2&quot; for Submitted, and &quot;100&quot; for Developing. For example, set this parameter to [&quot;0&quot;,&quot;100&quot;] to find working versions to be submitted.</para>
            /// </summary>
            [NameInMap("StatusList")]
            [Validation(Required=false)]
            public List<string> StatusList { get; set; }

        }

        /// <summary>
        /// <para>Required. The business unit to query. If ProjectId is also specified, the project must belong to this business unit.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7306990012783552</para>
        /// </summary>
        [NameInMap("BizUnitId")]
        [Validation(Required=false)]
        public long? BizUnitId { get; set; }

        /// <summary>
        /// <para>For dual-environment projects, set this parameter to DEV to query the development environment or PROD to query the production environment. For basic projects, only PROD is supported. If omitted, the default value is PROD.</para>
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
        /// <para>The operator ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Optional. A JSON object. To query by page, use Page and PageSize. To query by offset, use Offset and PageSize. By default, 10 records are retrieved starting from the first record.</para>
        /// </summary>
        [NameInMap("PaginationCriteria")]
        [Validation(Required=false)]
        public ListBizConditionRequestPaginationCriteria PaginationCriteria { get; set; }
        public class ListBizConditionRequestPaginationCriteria : TeaModel {
            /// <summary>
            /// <para>If omitted or set to false, the total count is queried. Set this parameter to true to reduce the overhead of counting. When you turn pages, the pagination ends when the number of returned records is less than the value of PageSize.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("DoNotCount")]
            [Validation(Required=false)]
            public bool? DoNotCount { get; set; }

            /// <summary>
            /// <para>The offset starts from 0. If a non-negative value is specified, this parameter takes precedence over Page. Omit this parameter when you query by page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Offset")]
            [Validation(Required=false)]
            public int? Offset { get; set; }

            /// <summary>
            /// <para>The page number starts from 1. When you paginate by page number, specify a positive value for PageSize and omit Offset. If neither the page number nor the offset is specified, the query starts from the first record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Page")]
            [Validation(Required=false)]
            public int? Page { get; set; }

            /// <summary>
            /// <para>The maximum number of records to read at a time. If omitted or set to a value less than or equal to 0, the default value 10 is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

        }

        /// <summary>
        /// <para>Optional. If specified, the project must belong to the business unit specified by BizUnitId and you must have view permissions on the project. If omitted, only projects in the business unit that the current user can view are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7308813864180736</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>Optional. A JSON object used to provide name keywords or a range of owners. If both are specified, the system matches by name or owner.</para>
        /// </summary>
        [NameInMap("SearchCriteria")]
        [Validation(Required=false)]
        public ListBizConditionRequestSearchCriteria SearchCriteria { get; set; }
        public class ListBizConditionRequestSearchCriteria : TeaModel {
            /// <summary>
            /// <para>Performs a fuzzy search by English or Chinese name. If omitted, no restriction is applied to the name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0a</para>
            /// </summary>
            [NameInMap("Keyword")]
            [Validation(Required=false)]
            public string Keyword { get; set; }

            /// <summary>
            /// <para>An array of strings that represent the user IDs of owners. The system matches by owner. Specify user IDs instead of display names.</para>
            /// </summary>
            [NameInMap("OwnerIdList")]
            [Validation(Required=false)]
            public List<string> OwnerIdList { get; set; }

        }

    }

}
