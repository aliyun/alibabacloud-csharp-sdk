// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListDerivedIndexRequest : TeaModel {
        /// <summary>
        /// <para>Required. The ID of the business unit to query. If ProjectId is also specified, the project must belong to this business unit.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7306990012783552</para>
        /// </summary>
        [NameInMap("BizUnitId")]
        [Validation(Required=false)]
        public long? BizUnitId { get; set; }

        /// <summary>
        /// <para>Optional. A JSON object used to filter derived metrics by parent atomic metric, business condition, statistical granularity, and other attributes. Each sub-item is an array of strings. Numeric IDs must also be enclosed in double quotation marks. We recommend that you omit SummaryIds for now.</para>
        /// </summary>
        [NameInMap("DerivedIndexFilterCriteria")]
        [Validation(Required=false)]
        public ListDerivedIndexRequestDerivedIndexFilterCriteria DerivedIndexFilterCriteria { get; set; }
        public class ListDerivedIndexRequestDerivedIndexFilterCriteria : TeaModel {
            /// <summary>
            /// <para>An array of strings representing the IDs of parent atomic metrics. You can obtain the IDs from the Id field of the objects returned by ListAtomicIndex. Example: [&quot;223528&quot;].</para>
            /// </summary>
            [NameInMap("AtomicIndexId")]
            [Validation(Required=false)]
            public List<string> AtomicIndexId { get; set; }

            /// <summary>
            /// <para>An array of strings representing the IDs of directly associated business conditions. You can obtain the IDs from the Id field of the objects returned by ListBizCondition. This parameter does not expand the sub-conditions of combined conditions.</para>
            /// </summary>
            [NameInMap("BizConditionId")]
            [Validation(Required=false)]
            public List<string> BizConditionId { get; set; }

            /// <summary>
            /// <para>An array of strings representing the user IDs of business owners. This is different from the owner specified by Creator.</para>
            /// </summary>
            [NameInMap("BizOwnerId")]
            [Validation(Required=false)]
            public List<string> BizOwnerId { get; set; }

            /// <summary>
            /// <para>An array of strings representing the computing methods. Valid values: &quot;1&quot; for automatic coding, &quot;2&quot; for expert coding, &quot;3&quot; for external table registration, and &quot;4&quot; for derived metric specific. This parameter is used to filter existing records.</para>
            /// </summary>
            [NameInMap("ComputeType")]
            [Validation(Required=false)]
            public List<string> ComputeType { get; set; }

            /// <summary>
            /// <para>An array of strings representing the user IDs of owners. The system actually matches the current owner. After the owner is changed, the owner may be different from the creator.</para>
            /// </summary>
            [NameInMap("Creator")]
            [Validation(Required=false)]
            public List<string> Creator { get; set; }

            /// <summary>
            /// <para>An array of strings representing the IDs of statistical granularities. Example: [&quot;223551&quot;]. Specify the identifier of the granularity itself, not the dimension ID within the granularity.</para>
            /// </summary>
            [NameInMap("GranularityId")]
            [Validation(Required=false)]
            public List<string> GranularityId { get; set; }

            /// <summary>
            /// <para>An array of strings representing the IDs of metric catalogs. Obtain the Id field from CatalogDTOS in the list result and convert it to a string.</para>
            /// </summary>
            [NameInMap("IndexCatalog")]
            [Validation(Required=false)]
            public List<string> IndexCatalog { get; set; }

            /// <summary>
            /// <para>An array of strings representing the types of computing periods. Valid values: &quot;1&quot; for day, &quot;2&quot; for hour, and &quot;3&quot; for minute. For example, [&quot;1&quot;] indicates a daily period. Use StatPeriod to filter by statistical window.</para>
            /// </summary>
            [NameInMap("PeriodType")]
            [Validation(Required=false)]
            public List<string> PeriodType { get; set; }

            /// <summary>
            /// <para>An array of strings representing the IDs of statistical periods. You can obtain the IDs from the StatPeriodId field returned by ListStatPeriods. Example: [&quot;120023&quot;]. Do not pass values like 1d directly.</para>
            /// </summary>
            [NameInMap("StatPeriod")]
            [Validation(Required=false)]
            public List<string> StatPeriod { get; set; }

            /// <summary>
            /// <para>An array of strings representing the codes of development statuses. Valid values: &quot;0&quot; for draft, &quot;1&quot; for submitting, &quot;2&quot; for submitted, and &quot;100&quot; for developing. For example, [&quot;0&quot;,&quot;100&quot;] is used to find working versions to be submitted.</para>
            /// </summary>
            [NameInMap("StatusList")]
            [Validation(Required=false)]
            public List<string> StatusList { get; set; }

            /// <summary>
            /// <para>An array of strings representing the IDs of aggregate tables. The current implementation may misread IndexCatalog. Passing this parameter alone may cause an error, so we recommend that you omit it. To filter by the aggregate table of a business unit, you can check the UnitSummaryId field in the results page by page.</para>
            /// </summary>
            [NameInMap("SummaryIds")]
            [Validation(Required=false)]
            public List<string> SummaryIds { get; set; }

            /// <summary>
            /// <para>An array of strings representing the IDs of data domains. This corresponds to DataDomainId. You cannot use the business unit ID.</para>
            /// </summary>
            [NameInMap("ThemeDomainId")]
            [Validation(Required=false)]
            public List<string> ThemeDomainId { get; set; }

        }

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
        /// <para>The ID of the operator.</para>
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
        public ListDerivedIndexRequestPaginationCriteria PaginationCriteria { get; set; }
        public class ListDerivedIndexRequestPaginationCriteria : TeaModel {
            /// <summary>
            /// <para>If omitted or set to false, the total count is queried. Set this parameter to true to reduce the counting overhead. When paging, the pagination ends when the number of returned records is less than PageSize.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("DoNotCount")]
            [Validation(Required=false)]
            public bool? DoNotCount { get; set; }

            /// <summary>
            /// <para>The offset starts from 0. If a non-negative value is passed, it takes precedence over Page. Omit this parameter when querying by page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Offset")]
            [Validation(Required=false)]
            public int? Offset { get; set; }

            /// <summary>
            /// <para>The page number starts from 1. When paging by page number, specify a positive PageSize and omit Offset. If neither the page number nor the offset is specified, the query starts from the first record.</para>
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
        /// <para>Optional. A JSON object used to perform fuzzy search on names by using the Keyword field. To filter by owner, use DerivedIndexFilterCriteria.Creator.</para>
        /// </summary>
        [NameInMap("SearchCriteria")]
        [Validation(Required=false)]
        public ListDerivedIndexRequestSearchCriteria SearchCriteria { get; set; }
        public class ListDerivedIndexRequestSearchCriteria : TeaModel {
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
            /// <para>This field is not used for the current derived metric name search. We recommend that you omit it. To query by owner, pass DerivedIndexFilterCriteria.Creator.</para>
            /// </summary>
            [NameInMap("OwnerIdList")]
            [Validation(Required=false)]
            public List<string> OwnerIdList { get; set; }

        }

    }

}
