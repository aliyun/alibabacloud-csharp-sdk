// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ListDataPermissionCustomerIdentitiesResponseBody : TeaModel {
        /// <summary>
        /// <para>The array of member identity mappings and the number of authorized tables.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;PrincipalType&quot;:&quot;User&quot;,&quot;PrincipalId&quot;:&quot;ada-1000000000000001&quot;,&quot;DisplayName&quot;:&quot;张三&quot;,&quot;EmployeeId&quot;:&quot;084102&quot;,&quot;Email&quot;:&quot;<a href="mailto:zhangsan@example.com">zhangsan@example.com</a>&quot;,&quot;DepartmentNames&quot;:[&quot;华东销售部&quot;],&quot;EngineUser&quot;:&quot;ada_u_01j8example001&quot;,&quot;UserSourceId&quot;:&quot;dpus_01j8example001&quot;,&quot;CustomerUserId&quot;:&quot;emp_001&quot;,&quot;UserSourceBindings&quot;:[{&quot;UserSourceId&quot;:&quot;dpus_01j8example001&quot;,&quot;UserSourceName&quot;:&quot;零售 ERP 账号体系&quot;,&quot;CustomerUserId&quot;:&quot;emp_001&quot;,&quot;Revision&quot;:3}],&quot;AuthorizedTableCount&quot;:5,&quot;Revision&quot;:3}]</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<ListDataPermissionCustomerIdentitiesResponseBodyItems> Items { get; set; }
        public class ListDataPermissionCustomerIdentitiesResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The number of controlled tables that the member has been authorized to access in the current database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("AuthorizedTableCount")]
            [Validation(Required=false)]
            public int? AuthorizedTableCount { get; set; }

            /// <summary>
            /// <para>The business system user ID bound to the member under the currently selected business identity system. An empty string is returned if it is not bound.</para>
            /// 
            /// <b>Example:</b>
            /// <para>emp_001</para>
            /// </summary>
            [NameInMap("CustomerUserId")]
            [Validation(Required=false)]
            public string CustomerUserId { get; set; }

            /// <summary>
            /// <para>The list of names of the departments to which the member belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;华东销售部&quot;,&quot;零售运营组&quot;]</para>
            /// </summary>
            [NameInMap("DepartmentNames")]
            [Validation(Required=false)]
            public List<string> DepartmentNames { get; set; }

            /// <summary>
            /// <para>The display name of the member.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Zhang San</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The corporate email associated with the member. An empty string is returned if it is not configured.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:zhangsan@example.com">zhangsan@example.com</a></para>
            /// </summary>
            [NameInMap("Email")]
            [Validation(Required=false)]
            public string Email { get; set; }

            /// <summary>
            /// <para>The corporate employee ID associated with the member. An empty string is returned if it is not configured.</para>
            /// 
            /// <b>Example:</b>
            /// <para>084102</para>
            /// </summary>
            [NameInMap("EmployeeId")]
            [Validation(Required=false)]
            public string EmployeeId { get; set; }

            /// <summary>
            /// <para>The name of the execution account corresponding to the member in the current database. An empty string is returned if it is not configured.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ada_u_01j8example001</para>
            /// </summary>
            [NameInMap("EngineUser")]
            [Validation(Required=false)]
            public string EngineUser { get; set; }

            /// <summary>
            /// <para>The stable principal_id of the member in ADA.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ada-1000000000000001</para>
            /// </summary>
            [NameInMap("PrincipalId")]
            [Validation(Required=false)]
            public string PrincipalId { get; set; }

            /// <summary>
            /// <para>The principal type of the member. Valid values: User and RamRole.</para>
            /// 
            /// <b>Example:</b>
            /// <para>User</para>
            /// </summary>
            [NameInMap("PrincipalType")]
            [Validation(Required=false)]
            public string PrincipalType { get; set; }

            /// <summary>
            /// <para>The revision number of the mapping record of the member under the current business identity system. The value is 0 if it is not bound.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("Revision")]
            [Validation(Required=false)]
            public long? Revision { get; set; }

            /// <summary>
            /// <para>The list of binding details of the member under all business identity systems in the current database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;UserSourceId&quot;:&quot;dpus_01j8example001&quot;,&quot;UserSourceName&quot;:&quot;零售 ERP 账号体系&quot;,&quot;CustomerUserId&quot;:&quot;emp_001&quot;,&quot;Revision&quot;:3}]</para>
            /// </summary>
            [NameInMap("UserSourceBindings")]
            [Validation(Required=false)]
            public List<ListDataPermissionCustomerIdentitiesResponseBodyItemsUserSourceBindings> UserSourceBindings { get; set; }
            public class ListDataPermissionCustomerIdentitiesResponseBodyItemsUserSourceBindings : TeaModel {
                /// <summary>
                /// <para>The business system user ID bound to the member under this business identity system.</para>
                /// 
                /// <b>Example:</b>
                /// <para>emp_001</para>
                /// </summary>
                [NameInMap("CustomerUserId")]
                [Validation(Required=false)]
                public string CustomerUserId { get; set; }

                /// <summary>
                /// <para>The incrementing revision number of this identity mapping record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("Revision")]
                [Validation(Required=false)]
                public long? Revision { get; set; }

                /// <summary>
                /// <para>The unique identifier of the business identity system.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dpus_01j8example001</para>
                /// </summary>
                [NameInMap("UserSourceId")]
                [Validation(Required=false)]
                public string UserSourceId { get; set; }

                /// <summary>
                /// <para>The display name of the business identity system.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Retail ERP Account System</para>
                /// </summary>
                [NameInMap("UserSourceName")]
                [Validation(Required=false)]
                public string UserSourceName { get; set; }

            }

            /// <summary>
            /// <para>The ID of the business identity system corresponding to the current query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dpus_01j8example001</para>
            /// </summary>
            [NameInMap("UserSourceId")]
            [Validation(Required=false)]
            public string UserSourceId { get; set; }

        }

        /// <summary>
        /// <para>The actual number of entries per paging used for this paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The opaque token used to query the next page. An empty string indicates the last page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjIwfQ</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, used to correlate client requests with server logs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Includes TotalCount, MappedCount, and UnmappedCount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;TotalCount&quot;:120,&quot;MappedCount&quot;:98,&quot;UnmappedCount&quot;:22}</para>
        /// </summary>
        [NameInMap("Summary")]
        [Validation(Required=false)]
        public ListDataPermissionCustomerIdentitiesResponseBodySummary Summary { get; set; }
        public class ListDataPermissionCustomerIdentitiesResponseBodySummary : TeaModel {
            /// <summary>
            /// <para>The number of members bound to a business system user ID under the current filter scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>98</para>
            /// </summary>
            [NameInMap("MappedCount")]
            [Validation(Required=false)]
            public int? MappedCount { get; set; }

            /// <summary>
            /// <para>The total number of members under the current filter scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>120</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

            /// <summary>
            /// <para>The number of members not bound to a business system user ID under the current filter scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>22</para>
            /// </summary>
            [NameInMap("UnmappedCount")]
            [Validation(Required=false)]
            public int? UnmappedCount { get; set; }

        }

    }

}
