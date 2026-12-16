// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class IdentifyCredential : TeaModel {
        /// <summary>
        /// <para>The data source.</para>
        /// </summary>
        [NameInMap("DataSource")]
        [Validation(Required=false)]
        public IdentifyCredentialDataSource DataSource { get; set; }
        public class IdentifyCredentialDataSource : TeaModel {
            /// <summary>
            /// <para>The ID of the data source instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>710007423244</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The name of the data source instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rm-2zez82ho69yex7s7g</para>
            /// </summary>
            [NameInMap("InstanceName")]
            [Validation(Required=false)]
            public string InstanceName { get; set; }

            /// <summary>
            /// <para>The password of the data source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ExamplePass***2026</para>
            /// </summary>
            [NameInMap("Password")]
            [Validation(Required=false)]
            public string Password { get; set; }

            /// <summary>
            /// <para>The data source user type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Admin</description></item>
            /// <item><description>RegularUser</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>RegularUser</para>
            /// </summary>
            [NameInMap("Role")]
            [Validation(Required=false)]
            public string Role { get; set; }

            /// <summary>
            /// <para>The data source type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>hive</description></item>
            /// <item><description>lindorm_for_engine</description></item>
            /// <item><description>starrocks</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>starrocks</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The username of the data source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tom</para>
            /// </summary>
            [NameInMap("UserName")]
            [Validation(Required=false)]
            public string UserName { get; set; }

        }

        /// <summary>
        /// <para>The ID of the workspace. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        /// <summary>
        /// <para>The DataWorks user ID (baseId) of the target user. This parameter is required when you create an identity credential. To configure a credential for a workspace member, call the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListProjectMembers">ListProjectMembers</a> operation and obtain the ID of the target member from PagingInfo.ProjectMembers[].UserId. If UserType is set to Role, prefix the role ID with ROLE_.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>The user type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PrimaryAccount: Alibaba Cloud account.</description></item>
        /// <item><description>SubAccount: RAM user.</description></item>
        /// <item><description>Role: Role.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SubAccount</para>
        /// </summary>
        [NameInMap("UserType")]
        [Validation(Required=false)]
        public string UserType { get; set; }

    }

}
