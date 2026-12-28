// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class BatchSaveDataPermissionCustomerIdentitiesRequest : TeaModel {
        /// <summary>
        /// <para>The identity mapping list. This parameter is required and must be a JSON array containing 1 to 500 items. Each item includes principal_type, principal_id, and customer_user_id. An empty string for customer_user_id indicates that the binding is cleared.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;EmployeeId&quot;:&quot;084102&quot;,&quot;CustomerUserId&quot;:&quot;emp_001&quot;},{&quot;Email&quot;:&quot;<a href="mailto:lisi@example.com">lisi@example.com</a>&quot;,&quot;CustomerUserId&quot;:&quot;emp_002&quot;}]</para>
        /// </summary>
        [NameInMap("Bindings")]
        [Validation(Required=false)]
        public List<BatchSaveDataPermissionCustomerIdentitiesRequestBindings> Bindings { get; set; }
        public class BatchSaveDataPermissionCustomerIdentitiesRequestBindings : TeaModel {
            /// <summary>
            /// <para>The business system user ID. The user ID in the target business system. In MaxCompute or DLF scenarios, you can pass the execution RAM role name or ARN. If this parameter is omitted or an empty string is passed, the binding is cleared.</para>
            /// 
            /// <b>Example:</b>
            /// <para>emp_001</para>
            /// </summary>
            [NameInMap("CustomerUserId")]
            [Validation(Required=false)]
            public string CustomerUserId { get; set; }

            /// <summary>
            /// <para>The enterprise email address. Specify exactly one of this parameter, EmployeeId, or PrincipalId. Identifies the member by the unique enterprise email address associated within the tenant.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:zhangsan@example.com">zhangsan@example.com</a></para>
            /// </summary>
            [NameInMap("Email")]
            [Validation(Required=false)]
            public string Email { get; set; }

            /// <summary>
            /// <para>The enterprise employee ID. Specify exactly one of this parameter, Email, or PrincipalId. Identifies the member by the unique enterprise employee ID associated within the tenant.</para>
            /// 
            /// <b>Example:</b>
            /// <para>084102</para>
            /// </summary>
            [NameInMap("EmployeeId")]
            [Validation(Required=false)]
            public string EmployeeId { get; set; }

            /// <summary>
            /// <para>The principal ID. Specify exactly one of this parameter, EmployeeId, or Email. This parameter serves as the ultimate fallback identifier. It represents the stable principal_id of the member in ADA or the Alibaba Cloud RAM principal ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ada-1000000000000001</para>
            /// </summary>
            [NameInMap("PrincipalId")]
            [Validation(Required=false)]
            public string PrincipalId { get; set; }

            /// <summary>
            /// <para>The principal type. This parameter is optional. Default value: User. Valid values: User and RamRole. RamRole can only be used with PrincipalId.</para>
            /// 
            /// <b>Example:</b>
            /// <para>User</para>
            /// </summary>
            [NameInMap("PrincipalType")]
            [Validation(Required=false)]
            public string PrincipalType { get; set; }

        }

        /// <summary>
        /// <para>The connector ID. Specify either this parameter or IntegrationId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>conn_01j8example001</para>
        /// </summary>
        [NameInMap("ConnectorId")]
        [Validation(Required=false)]
        public string ConnectorId { get; set; }

        /// <summary>
        /// <para>The permission integration ID. Specify either this parameter or ConnectorId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpint_01j8example001</para>
        /// </summary>
        [NameInMap("IntegrationId")]
        [Validation(Required=false)]
        public string IntegrationId { get; set; }

        /// <summary>
        /// <para>The business identity system ID. This parameter is optional. If omitted, the default business identity system of the current database is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dpus_01j8example001</para>
        /// </summary>
        [NameInMap("UserSourceId")]
        [Validation(Required=false)]
        public string UserSourceId { get; set; }

    }

}
