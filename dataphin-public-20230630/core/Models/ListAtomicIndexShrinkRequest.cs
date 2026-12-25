// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListAtomicIndexShrinkRequest : TeaModel {
        /// <summary>
        /// <para>Optional. A JSON object that specifies the atomic metric type, business entity, and development status. Specify only the fields that you want to filter by.</para>
        /// </summary>
        [NameInMap("AtomicIndexFilterCriteria")]
        [Validation(Required=false)]
        public string AtomicIndexFilterCriteriaShrink { get; set; }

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
        public string PaginationCriteriaShrink { get; set; }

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
        public string SearchCriteriaShrink { get; set; }

    }

}
