// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class GetAgentSpaceResponseBody : TeaModel {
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
        /// <para>The binding type of the CloudMonitor 2.0 workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AutoCreated</para>
        /// </summary>
        [NameInMap("cmsWorkspaceBindType")]
        [Validation(Required=false)]
        public string CmsWorkspaceBindType { get; set; }

        /// <summary>
        /// <para>The creation time.</para>
        /// <para>Use the UTC time format: yyyy-MM-ddTHH:mm:ssZ</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-05-05T12:39:36Z</para>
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
        public GetAgentSpaceResponseBodyMseNamespace MseNamespace { get; set; }
        public class GetAgentSpaceResponseBodyMseNamespace : TeaModel {
            /// <summary>
            /// <para>The attach type of the MSE namespace. AutoCreated indicates automatic creation by AgentLoop. UserSelected indicates that an existing namespace is selected and attached when the AgentSpace is created.</para>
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
            /// <para>emr-dataware</para>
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
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D0173835-9E0F-508F-8BFA-9F556E59C302</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmzmhzoaad5oq</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The name of the Simple Log Service project.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-1837787111545040-cn-beijing</para>
        /// </summary>
        [NameInMap("slsProject")]
        [Validation(Required=false)]
        public string SlsProject { get; set; }

        /// <summary>
        /// <para>The complete standard tags of the active AgentSpace in the current region. An empty array is returned if it is confirmed that no tags exist. This field is omitted if the AgentSpace is not active or the tags cannot be determined. The omission of this field does not indicate that no tags exist.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;key&quot;:&quot;env&quot;,&quot;value&quot;:&quot;test&quot;}]</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public List<GetAgentSpaceResponseBodyTags> Tags { get; set; }
        public class GetAgentSpaceResponseBodyTags : TeaModel {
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
        /// <para>2025-10-20T02:28:14Z</para>
        /// </summary>
        [NameInMap("updateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

    }

}
