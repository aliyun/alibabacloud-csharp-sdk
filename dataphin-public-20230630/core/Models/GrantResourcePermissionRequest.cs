// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class GrantResourcePermissionRequest : TeaModel {
        /// <summary>
        /// <para>The grant request.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("GrantCommand")]
        [Validation(Required=false)]
        public GrantResourcePermissionRequestGrantCommand GrantCommand { get; set; }
        public class GrantResourcePermissionRequestGrantCommand : TeaModel {
            /// <summary>
            /// <para>Specifies the account type for the entire UserIdList. Valid values: PERSONAL for individual accounts, USER_GROUP for user groups, and PRODUCE for production accounts. If omitted, the server identifies individual and production accounts one by one. When granting permissions to a user group, you must explicitly pass USER_GROUP. For full-scope authorization, you can omit this field or pass PRODUCE, and the server will still verify the actual account type for each ID. Example: <c>&quot;PRODUCE&quot;</c> corresponds to a production account, <c>&quot;USER_GROUP&quot;</c> corresponds to a user group, and <c>&quot;PERSONAL&quot;</c> corresponds to an individual account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PRODUCE</para>
            /// </summary>
            [NameInMap("AccountType")]
            [Validation(Required=false)]
            public string AccountType { get; set; }

            /// <summary>
            /// <para>If omitted, permissions are granted based on the specific resources listed in ResourceList. For single-engine tenants, you can pass projectAllTable to grant permissions on all tables in the selected environment of the project, or pass bizUnitAllLogicTable to grant permissions on all logical tables in the selected environment of the data block. Both full-scope authorizations require that every ID in UserIdList corresponds to a real production account. If any account does not meet this requirement, the entire batch is rejected. Example: <c>&quot;projectAllTable&quot;</c> grants full-scope permissions for the project, <c>&quot;bizUnitAllLogicTable&quot;</c> grants full-scope permissions for the block, and this field can be omitted when authorizing only a single table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>projectAllTable</para>
            /// </summary>
            [NameInMap("AuthScope")]
            [Validation(Required=false)]
            public string AuthScope { get; set; }

            /// <summary>
            /// <para>The expiration timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1717343597000</para>
            /// </summary>
            [NameInMap("EffectiveEnd")]
            [Validation(Required=false)]
            public string EffectiveEnd { get; set; }

            /// <summary>
            /// <para>The operation type.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("OperateList")]
            [Validation(Required=false)]
            public List<string> OperateList { get; set; }

            /// <summary>
            /// <para>The reason for authorization.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Required for business data analytics</para>
            /// </summary>
            [NameInMap("Reason")]
            [Validation(Required=false)]
            public string Reason { get; set; }

            /// <summary>
            /// <para>The request-level default environment for full-scope authorization of a project or block. Valid values: DEV for the development environment and PROD for the production environment. Each resource item prioritizes its own ResourceEnv. If omitted at the item level, this field is used. If omitted in both places, PROD is used. Example: <c>&quot;DEV&quot;</c> authorizes resources without item-specific environments to the development environment, and <c>&quot;PROD&quot;</c> authorizes them to the production environment.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PROD</para>
            /// </summary>
            [NameInMap("ResourceEnv")]
            [Validation(Required=false)]
            public string ResourceEnv { get; set; }

            /// <summary>
            /// <para>The resources.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("ResourceList")]
            [Validation(Required=false)]
            public List<GrantResourcePermissionRequestGrantCommandResourceList> ResourceList { get; set; }
            public class GrantResourcePermissionRequestGrantCommandResourceList : TeaModel {
                /// <summary>
                /// <para>The authorization environment for the current project or data block. Valid values: DEV and PROD. This field takes precedence over GrantCommand.ResourceEnv. For example, if DEV is specified at the request level and PROD is specified for a specific resource item, the item is authorized in the PROD environment. To grant both DEV and PROD permissions for the same project or block, include two identical ResourceIds in ResourceList and specify DEV and PROD for each. Example: <c>{&quot;ResourceId&quot;:&quot;20001&quot;,&quot;ResourceEnv&quot;:&quot;PROD&quot;}</c> authorizes the item in the PROD environment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DEV</para>
                /// </summary>
                [NameInMap("ResourceEnv")]
                [Validation(Required=false)]
                public string ResourceEnv { get; set; }

                /// <summary>
                /// <para>The resource ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hadoop.300000806.data_distill.behavior_gameinfor_01</para>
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

            /// <summary>
            /// <para>The users pending authorization.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("UserIdList")]
            [Validation(Required=false)]
            public List<string> UserIdList { get; set; }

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
        /// <para>The operator ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

    }

}
