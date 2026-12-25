// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ListSQLReviewOriginSQLRequest : TeaModel {
        /// <summary>
        /// <para>The ticket parameters (filter conditions).</para>
        /// </summary>
        [NameInMap("OrderActionDetail")]
        [Validation(Required=false)]
        public ListSQLReviewOriginSQLRequestOrderActionDetail OrderActionDetail { get; set; }
        public class ListSQLReviewOriginSQLRequestOrderActionDetail : TeaModel {
            /// <summary>
            /// <para>The check result. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>new</b>: waiting for analysis</description></item>
            /// <item><description><b>unknown</b>: parsing exception</description></item>
            /// <item><description><b>check_not_pass</b>: check failed</description></item>
            /// <item><description><b>check_pass</b>: check passed</description></item>
            /// <item><description><b>force_pass</b>: manually approved</description></item>
            /// <item><description><b>force_not_pass</b>: manually rejected</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>check_not_pass</para>
            /// </summary>
            [NameInMap("CheckStatusResult")]
            [Validation(Required=false)]
            public string CheckStatusResult { get; set; }

            /// <summary>
            /// <para>The ID of the reviewed file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>85****</para>
            /// </summary>
            [NameInMap("FileId")]
            [Validation(Required=false)]
            public long? FileId { get; set; }

            /// <summary>
            /// <para>The pagination parameters.</para>
            /// </summary>
            [NameInMap("Page")]
            [Validation(Required=false)]
            public ListSQLReviewOriginSQLRequestOrderActionDetailPage Page { get; set; }
            public class ListSQLReviewOriginSQLRequestOrderActionDetailPage : TeaModel {
                /// <summary>
                /// <para>The number of the page to return.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("PageNumber")]
                [Validation(Required=false)]
                public int? PageNumber { get; set; }

                /// <summary>
                /// <para>The number of entries to return on each page.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("PageSize")]
                [Validation(Required=false)]
                public int? PageSize { get; set; }

            }

            /// <summary>
            /// <para>The SQL review optimization suggestions. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>MUST_IMPROVE</b>: must be improved</description></item>
            /// <item><description><b>POTENTIAL_ISSUE</b>: potential issue</description></item>
            /// <item><description><b>SUGGEST_IMPROVE</b>: suggested improvement</description></item>
            /// <item><description><b>USE_DMS_TOOLKIT</b>: use lock-free structure change</description></item>
            /// <item><description><b>USE_DMS_DML_UNLOCK</b>: use lock-free data change</description></item>
            /// <item><description><b>TABLE_INDEX_SUGGEST</b>: index recommendation</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>MUST_IMPROVE</para>
            /// </summary>
            [NameInMap("SQLReviewResult")]
            [Validation(Required=false)]
            public string SQLReviewResult { get; set; }

        }

        /// <summary>
        /// <para>The ID of the SQL review ticket. You can call the <a href="https://help.aliyun.com/document_detail/257777.html">CreateSQLReviewOrder</a> operation to obtain this parameter.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>903****</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public long? OrderId { get; set; }

        /// <summary>
        /// <para>The tenant ID. You can call the <a href="https://help.aliyun.com/document_detail/198073.html">GetUserActiveTenant</a> or <a href="https://help.aliyun.com/document_detail/198074.html">ListUserTenants</a> operation to obtain this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>233***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
