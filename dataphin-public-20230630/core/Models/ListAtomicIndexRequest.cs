// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListAtomicIndexRequest : TeaModel {
        /// <summary>
        /// <para>Optional. A JSON object that specifies the atomic metric type, business entity, and development status. Specify only the fields that you want to filter by.</para>
        /// </summary>
        [NameInMap("AtomicIndexFilterCriteria")]
        [Validation(Required=false)]
        public ListAtomicIndexRequestAtomicIndexFilterCriteria AtomicIndexFilterCriteria { get; set; }
        public class ListAtomicIndexRequestAtomicIndexFilterCriteria : TeaModel {
            /// <summary>
            /// <para>Set this parameter to the string &quot;0&quot; to filter regular atomic metrics, or &quot;1&quot; to filter derived atomic metrics. If omitted, all types are queried. The return values are PROTO and DERIVED, respectively.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AtomIndexType")]
            [Validation(Required=false)]
            public string AtomIndexType { get; set; }

            /// <summary>
            /// <para>An array of strings that represent business entity IDs. Use the ID of a business object or business activity. Specify one entity at a time, such as [&quot;223386&quot;].</para>
            /// </summary>
            [NameInMap("BizEntityIdList")]
            [Validation(Required=false)]
            public List<string> BizEntityIdList { get; set; }

            /// <summary>
            /// <para>An array of strings that represent development status codes. Valid values: &quot;0&quot; for Draft, &quot;1&quot; for Submitting, &quot;2&quot; for Submitted, and &quot;100&quot; for Developing. For example, set this parameter to [&quot;0&quot;,&quot;100&quot;] to find working versions that are pending submission.</para>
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
        public ListAtomicIndexRequestPaginationCriteria PaginationCriteria { get; set; }
        public class ListAtomicIndexRequestPaginationCriteria : TeaModel {
            /// <summary>
            /// <para>Specifies whether to skip counting the total number of records. If omitted or set to false, the total count is queried. Set this parameter to true to reduce counting overhead. When paginating, the pagination ends when the number of returned records is less than PageSize.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("DoNotCount")]
            [Validation(Required=false)]
            public bool? DoNotCount { get; set; }

            /// <summary>
            /// <para>Starts counting from 0. If a non-negative value is passed, it takes precedence over Page. Omit this parameter when querying by page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Offset")]
            [Validation(Required=false)]
            public int? Offset { get; set; }

            /// <summary>
            /// <para>Starts from 1. When paginating by page number, specify a positive PageSize and omit Offset. If neither the page number nor the offset is specified, the query starts from the first record.</para>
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
        /// <para>Optional. If specified, the project must belong to the business unit specified by BizUnitId and you must have view permissions. If omitted, only the projects that the current user can view within the business unit are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7308813864180736</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>Optional. A JSON object that provides name keywords or a range of owners. If both are specified, the query matches by name or owner.</para>
        /// </summary>
        [NameInMap("SearchCriteria")]
        [Validation(Required=false)]
        public ListAtomicIndexRequestSearchCriteria SearchCriteria { get; set; }
        public class ListAtomicIndexRequestSearchCriteria : TeaModel {
            /// <summary>
            /// <para>Performs a fuzzy search by English or Chinese name. If omitted, no name filter is applied.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0a</para>
            /// </summary>
            [NameInMap("Keyword")]
            [Validation(Required=false)]
            public string Keyword { get; set; }

            /// <summary>
            /// <para>An array of strings that represent owner user IDs. Used to match by owner. Pass user IDs instead of display names.</para>
            /// </summary>
            [NameInMap("OwnerIdList")]
            [Validation(Required=false)]
            public List<string> OwnerIdList { get; set; }

        }

    }

}
