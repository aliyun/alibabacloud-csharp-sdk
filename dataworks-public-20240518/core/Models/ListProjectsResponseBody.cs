// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListProjectsResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PagingInfo")]
        [Validation(Required=false)]
        public ListProjectsResponseBodyPagingInfo PagingInfo { get; set; }
        public class ListProjectsResponseBodyPagingInfo : TeaModel {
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
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The list of workspaces.</para>
            /// </summary>
            [NameInMap("Projects")]
            [Validation(Required=false)]
            public List<ListProjectsResponseBodyPagingInfoProjects> Projects { get; set; }
            public class ListProjectsResponseBodyPagingInfoProjects : TeaModel {
                /// <summary>
                /// <para>The ID of the Alibaba Cloud resource group to which the workspace belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rg-acfmzbn7pti3zfa</para>
                /// </summary>
                [NameInMap("AliyunResourceGroupId")]
                [Validation(Required=false)]
                public string AliyunResourceGroupId { get; set; }

                /// <summary>
                /// <para>The tags.</para>
                /// </summary>
                [NameInMap("AliyunResourceTags")]
                [Validation(Required=false)]
                public List<ListProjectsResponseBodyPagingInfoProjectsAliyunResourceTags> AliyunResourceTags { get; set; }
                public class ListProjectsResponseBodyPagingInfoProjectsAliyunResourceTags : TeaModel {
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
                /// <para>The workspace description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Financial analysis group project data development</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>Indicates whether the development environment is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: The development environment is enabled. The workspace supports the isolation of the development and production environments.</description></item>
                /// <item><description>false: The development environment is disabled. Only the production environment is used.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("DevEnvironmentEnabled")]
                [Validation(Required=false)]
                public bool? DevEnvironmentEnabled { get; set; }

                /// <summary>
                /// <para>Indicates whether the development role is disabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>false: The development role is enabled.</description></item>
                /// <item><description>true: The development role is disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("DevRoleDisabled")]
                [Validation(Required=false)]
                public bool? DevRoleDisabled { get; set; }

                /// <summary>
                /// <para>The display name of the workspace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sora financial analysis</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The workspace ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123456</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The workspace name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sora_finance</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The user ID of the workspace owner, which is the Alibaba Cloud account ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123532153125</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>Indicates whether PAI node scheduling is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: PAI node scheduling is enabled. You can create machine learning (PAI) nodes in the DataWorks workspace and run them on a recurring schedule based on the node configurations.</description></item>
                /// <item><description>false: PAI node scheduling is disabled.</description></item>
                /// </list>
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
                /// 
                /// <b>Example:</b>
                /// <para>Available</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The total number of entries that meet the conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The request ID. You can use the ID to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6D24AD9A-652F-59E2-AC1F-05029300F8A4</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
