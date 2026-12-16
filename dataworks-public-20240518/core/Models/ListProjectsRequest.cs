// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListProjectsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the Alibaba Cloud resource group to which the workspace belongs. You can log on to the <a href="https://resourcemanager.console.aliyun.com/resource-groups">Resource Management console</a> and go to the Resource Groups page to obtain the ID. You can use this parameter to query the details of workspaces that belong to the specified resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmzbn****</para>
        /// </summary>
        [NameInMap("AliyunResourceGroupId")]
        [Validation(Required=false)]
        public string AliyunResourceGroupId { get; set; }

        /// <summary>
        /// <para>The list of tags. You can use this parameter to query the details of workspaces that have any of the specified tag key-value pairs.</para>
        /// </summary>
        [NameInMap("AliyunResourceTags")]
        [Validation(Required=false)]
        public List<ListProjectsRequestAliyunResourceTags> AliyunResourceTags { get; set; }
        public class ListProjectsRequestAliyunResourceTags : TeaModel {
            /// <summary>
            /// <para>The tag key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>batch</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>blue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to query only standard mode workspaces. If you set this parameter to <c>true</c>, only workspaces with an independent development environment enabled are returned. If you set this parameter to <c>false</c> or leave it empty, workspaces in both modes are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DevEnvironmentEnabled")]
        [Validation(Required=false)]
        public bool? DevEnvironmentEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether the development role is disabled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>false: The development role is enabled. This is the default value.</description></item>
        /// <item><description>true: The development role is disabled.</description></item>
        /// </list>
        /// <para>You can use this parameter to query the details of workspaces based on whether the development role is enabled or disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DevRoleDisabled")]
        [Validation(Required=false)]
        public bool? DevRoleDisabled { get; set; }

        /// <summary>
        /// <para>The IDs of the DataWorks workspaces. You can use this parameter to query the details of specific workspaces by their IDs.</para>
        /// </summary>
        [NameInMap("Ids")]
        [Validation(Required=false)]
        public List<long?> Ids { get; set; }

        /// <summary>
        /// <para>The names of the DataWorks workspaces. You can use this parameter to query the details of specific workspaces by their names.</para>
        /// </summary>
        [NameInMap("Names")]
        [Validation(Required=false)]
        public List<string> Names { get; set; }

        /// <summary>
        /// <para>The page number of the requested data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Specifies whether to query only workspaces with PAI node scheduling enabled. If you set this parameter to <c>true</c>, only workspaces with this feature enabled are returned. If you set this parameter to <c>false</c> or leave it empty, a conditional query is performed based on other conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("PaiTaskEnabled")]
        [Validation(Required=false)]
        public bool? PaiTaskEnabled { get; set; }

        /// <summary>
        /// <para>The workspace status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Available: The workspace runs normally.</description></item>
        /// <item><description>Initializing: The workspace is being initialized.</description></item>
        /// <item><description>InitFailed: The workspace fails to be initialized.</description></item>
        /// <item><description>Forbidden: The workspace is manually disabled.</description></item>
        /// <item><description>Deleting: The workspace is being deleted.</description></item>
        /// <item><description>DeleteFailed: The workspace fails to be deleted.</description></item>
        /// <item><description>Frozen: The workspace is frozen due to an overdue payment.</description></item>
        /// <item><description>Updating: The workspace is being updated.</description></item>
        /// <item><description>UpdateFailed: The workspace fails to be updated.</description></item>
        /// </list>
        /// <para>You can use this parameter to query the details of workspaces that are in the specified status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Available</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
