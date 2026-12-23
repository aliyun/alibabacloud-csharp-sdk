// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms20250414.Models
{
    public class DescribeDataAgentUserPermissionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The computed data permissions of the user, including the default data access policy, table permissions, and row and column permissions.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeDataAgentUserPermissionsResponseBodyData Data { get; set; }
        public class DescribeDataAgentUserPermissionsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The default data access policy. Valid values: DENY and ALLOW. This policy is used only when the database has no explicit table permission records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DENY</para>
            /// </summary>
            [NameInMap("DataPermissionDefaultPolicy")]
            [Validation(Required=false)]
            public string DataPermissionDefaultPolicy { get; set; }

            /// <summary>
            /// <para>The list of row and column permissions organized by database and table. If a column matches both allow and deny rules, the deny rule takes precedence.</para>
            /// </summary>
            [NameInMap("RowColumnPermissions")]
            [Validation(Required=false)]
            public List<DescribeDataAgentUserPermissionsResponseBodyDataRowColumnPermissions> RowColumnPermissions { get; set; }
            public class DescribeDataAgentUserPermissionsResponseBodyDataRowColumnPermissions : TeaModel {
                /// <summary>
                /// <para>The list of column names that are allowed to be accessed in this row and column permission record. Wildcard <c>*</c> is supported. An empty value indicates that this list is not configured.</para>
                /// </summary>
                [NameInMap("AllowedColumns")]
                [Validation(Required=false)]
                public List<string> AllowedColumns { get; set; }

                /// <summary>
                /// <para>The database identifier for this row and column permission. Wildcard <c>*</c> is supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("DatabaseKey")]
                [Validation(Required=false)]
                public string DatabaseKey { get; set; }

                /// <summary>
                /// <para>The list of column names that are denied access in this row and column permission record. Wildcard <c>*</c> is supported. An empty value indicates that this list is not configured.</para>
                /// </summary>
                [NameInMap("DeniedColumns")]
                [Validation(Required=false)]
                public List<string> DeniedColumns { get; set; }

                /// <summary>
                /// <para>The row filter condition for this row and column permission. For example, <c>month=\&quot;b\&quot;</c> indicates filtering by the month field. An empty value indicates that no row filtering is performed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>month=&quot;b&quot;</para>
                /// </summary>
                [NameInMap("RowFilter")]
                [Validation(Required=false)]
                public string RowFilter { get; set; }

                /// <summary>
                /// <para>The table name for this row and column permission. Wildcard <c>*</c> is supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sales</para>
                /// </summary>
                [NameInMap("TableName")]
                [Validation(Required=false)]
                public string TableName { get; set; }

            }

            /// <summary>
            /// <para>The list of table permissions organized by database. If a table matches both allow and deny rules, the deny rule takes precedence.</para>
            /// </summary>
            [NameInMap("TablePermissions")]
            [Validation(Required=false)]
            public List<DescribeDataAgentUserPermissionsResponseBodyDataTablePermissions> TablePermissions { get; set; }
            public class DescribeDataAgentUserPermissionsResponseBodyDataTablePermissions : TeaModel {
                /// <summary>
                /// <para>The list of table names that are allowed to be accessed in this database permission record. Wildcard <c>*</c> is supported. An empty value indicates that this list is not configured.</para>
                /// </summary>
                [NameInMap("AllowedTables")]
                [Validation(Required=false)]
                public List<string> AllowedTables { get; set; }

                /// <summary>
                /// <para>The database identifier for this table permission. Wildcard <c>*</c> is supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("DatabaseKey")]
                [Validation(Required=false)]
                public string DatabaseKey { get; set; }

                /// <summary>
                /// <para>The list of table names that are denied access in this database permission record. Wildcard <c>*</c> is supported. An empty value indicates that this list is not configured.</para>
                /// </summary>
                [NameInMap("DeniedTables")]
                [Validation(Required=false)]
                public List<string> DeniedTables { get; set; }

            }

        }

        /// <summary>
        /// <para>The returned status code. A value of Success indicates success, and other values indicate errors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Specified parameter is not valid.</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E0D2-*****-A63B6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values: true and false.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
