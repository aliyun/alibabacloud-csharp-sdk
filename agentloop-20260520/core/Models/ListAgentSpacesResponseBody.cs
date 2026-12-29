// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ListAgentSpacesResponseBody : TeaModel {
        /// <summary>
        /// <para>The AgentSpace information.</para>
        /// </summary>
        [NameInMap("agentSpaces")]
        [Validation(Required=false)]
        public List<ListAgentSpacesResponseBodyAgentSpaces> AgentSpaces { get; set; }
        public class ListAgentSpacesResponseBodyAgentSpaces : TeaModel {
            /// <summary>
            /// <para>The name of the AgentSpace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-agent-space</para>
            /// </summary>
            [NameInMap("agentSpace")]
            [Validation(Required=false)]
            public string AgentSpace { get; set; }

            /// <summary>
            /// <para>The CMS workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-cms-workspace</para>
            /// </summary>
            [NameInMap("cmsWorkspace")]
            [Validation(Required=false)]
            public string CmsWorkspace { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mm:ssZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-08-23T04:06:06Z</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The MSE namespace.</para>
            /// </summary>
            [NameInMap("mseNamespace")]
            [Validation(Required=false)]
            public ListAgentSpacesResponseBodyAgentSpacesMseNamespace MseNamespace { get; set; }
            public class ListAgentSpacesResponseBodyAgentSpacesMseNamespace : TeaModel {
                /// <summary>
                /// <para>The binding method of the MSE namespace. AutoCreated indicates that the namespace is automatically created by AgentLoop. UserSelected indicates that an existing namespace is selected and bound during the creation of the AgentSpace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AutoCreated</para>
                /// </summary>
                [NameInMap("bindType")]
                [Validation(Required=false)]
                public string BindType { get; set; }

                /// <summary>
                /// <para>The ID of the MSE namespace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>phoenixcloud-raw-logs</para>
                /// </summary>
                [NameInMap("namespaceId")]
                [Validation(Required=false)]
                public string NamespaceId { get; set; }

                /// <summary>
                /// <para>The name of the MSE namespace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>terraform-alicloud-modules</para>
                /// </summary>
                [NameInMap("namespaceName")]
                [Validation(Required=false)]
                public string NamespaceName { get; set; }

            }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The resource group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-aek65sd6g6cmnhi</para>
            /// </summary>
            [NameInMap("resourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The name of the Simple Log Service project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default-cms-1152309027070167-cn-beijing</para>
            /// </summary>
            [NameInMap("slsProject")]
            [Validation(Required=false)]
            public string SlsProject { get; set; }

            /// <summary>
            /// <para>Returns only the tags of AgentSpaces that are active in the current region and match the local instance. The value is an empty array if it is confirmed that no tags exist. This field is omitted for entries in other regions, inactive entries, or entries that do not match the local instance. The omission of this field does not indicate the absence of tags.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;key&quot;:&quot;env&quot;,&quot;value&quot;:&quot;test&quot;}]</para>
            /// </summary>
            [NameInMap("tags")]
            [Validation(Required=false)]
            public List<ListAgentSpacesResponseBodyAgentSpacesTags> Tags { get; set; }
            public class ListAgentSpacesResponseBodyAgentSpacesTags : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>env</para>
                /// </summary>
                [NameInMap("key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value, which can be an empty string.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The update time.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mm:ssZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-02-11T08:40:23Z</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of returned results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. This parameter is empty if there is no next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b5754ef15c784abc8696d82790d2985c</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4E4AC775-2358-5B52-B6FB-171459D7B14B</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>13</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
