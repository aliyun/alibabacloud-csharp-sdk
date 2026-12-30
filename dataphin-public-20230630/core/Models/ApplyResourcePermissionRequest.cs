// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ApplyResourcePermissionRequest : TeaModel {
        /// <summary>
        /// <para>The permission application request.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("ApplyCommand")]
        [Validation(Required=false)]
        public ApplyResourcePermissionRequestApplyCommand ApplyCommand { get; set; }
        public class ApplyResourcePermissionRequestApplyCommand : TeaModel {
            /// <summary>
            /// <para>The list of users to whom permissions are granted.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("GrantToUsers")]
            [Validation(Required=false)]
            public List<ApplyResourcePermissionRequestApplyCommandGrantToUsers> GrantToUsers { get; set; }
            public class ApplyResourcePermissionRequestApplyCommandGrantToUsers : TeaModel {
                /// <summary>
                /// <para>The account type.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PERSONAL</para>
                /// </summary>
                [NameInMap("AccountType")]
                [Validation(Required=false)]
                public string AccountType { get; set; }

                /// <summary>
                /// <para>The expiration date of the permission. Format: yyyy-MM-dd.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-31</para>
                /// </summary>
                [NameInMap("PeriodEnd")]
                [Validation(Required=false)]
                public string PeriodEnd { get; set; }

                /// <summary>
                /// <para>The permission validity period type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DAYS_30</para>
                /// </summary>
                [NameInMap("PeriodType")]
                [Validation(Required=false)]
                public string PeriodType { get; set; }

                /// <summary>
                /// <para>The project ID of the production account. Required when the account type is set to PRODUCE.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7298904510790528</para>
                /// </summary>
                [NameInMap("ProjectId")]
                [Validation(Required=false)]
                public string ProjectId { get; set; }

                /// <summary>
                /// <para>The user ID.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300001186</para>
                /// </summary>
                [NameInMap("UserId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

            }

            /// <summary>
            /// <para>The permission granularity. Required for table resources. Valid values: TABLE for table-level permissions, and COLUMN for column-level permissions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TABLE</para>
            /// </summary>
            [NameInMap("Granularity")]
            [Validation(Required=false)]
            public string Granularity { get; set; }

            /// <summary>
            /// <para>The list of operation types.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("OperateList")]
            [Validation(Required=false)]
            public List<string> OperateList { get; set; }

            /// <summary>
            /// <para>The reason for the application. Required. It cannot be empty or contain only whitespace characters.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Reason")]
            [Validation(Required=false)]
            public string Reason { get; set; }

            /// <summary>
            /// <para>The resource environment. Required for function resources. Valid values: DEV and PROD.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PROD</para>
            /// </summary>
            [NameInMap("ResourceEnv")]
            [Validation(Required=false)]
            public string ResourceEnv { get; set; }

            /// <summary>
            /// <para>The list of resources for which permissions are applied.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("ResourceList")]
            [Validation(Required=false)]
            public List<ApplyResourcePermissionRequestApplyCommandResourceList> ResourceList { get; set; }
            public class ApplyResourcePermissionRequestApplyCommandResourceList : TeaModel {
                /// <summary>
                /// <para>The selected child resources of the rule. Required only for row-level permission applications.</para>
                /// </summary>
                [NameInMap("Children")]
                [Validation(Required=false)]
                public List<ApplyResourcePermissionRequestApplyCommandResourceListChildren> Children { get; set; }
                public class ApplyResourcePermissionRequestApplyCommandResourceListChildren : TeaModel {
                    /// <summary>
                    /// <para>Required when submitting child resources of a rule.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>101</para>
                    /// </summary>
                    [NameInMap("ResourceId")]
                    [Validation(Required=false)]
                    public string ResourceId { get; set; }

                }

                /// <summary>
                /// <para>The list of column names specified for column-level permissions. Required when the granularity is set to COLUMN.</para>
                /// </summary>
                [NameInMap("ColumnList")]
                [Validation(Required=false)]
                public List<string> ColumnList { get; set; }

                /// <summary>
                /// <para>The resource ID. If you apply for row-level permissions, specify the row permission object ID. For tables, this is the table metadata GUID.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dp_ds_table_xxx</para>
                /// </summary>
                [NameInMap("ResourceId")]
                [Validation(Required=false)]
                public string ResourceId { get; set; }

            }

            /// <summary>
            /// <para>The resource type.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PHYSICAL_TABLE</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

        }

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

    }

}
