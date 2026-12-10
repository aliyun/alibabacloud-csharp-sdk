// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class ListModelTemplatesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of returned data objects.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListModelTemplatesResponseBodyData> Data { get; set; }
        public class ListModelTemplatesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The Agent platform, such as ENTERPRISE or ENTERPRISE_JVS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ENTERPRISE_AGENTIC_COMPUTER</para>
            /// </summary>
            [NameInMap("AgentPlatform")]
            [Validation(Required=false)]
            public string AgentPlatform { get; set; }

            /// <summary>
            /// <para>The name of the agent provider.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OpenClaw</para>
            /// </summary>
            [NameInMap("AgentProvider")]
            [Validation(Required=false)]
            public string AgentProvider { get; set; }

            /// <summary>
            /// <para>The JSON object for the model group configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///     &quot;defaults&quot;: {
            ///         &quot;model&quot;: {
            ///             &quot;primary&quot;: &quot;bailian/qwen3.5-plus&quot;
            ///         }
            ///     }
            /// }</para>
            /// </summary>
            [NameInMap("Config")]
            [Validation(Required=false)]
            public string Config { get; set; }

            /// <summary>
            /// <para>The description of the template group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Test model group</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Specifies whether a model is configured in the group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("HasModel")]
            [Validation(Required=false)]
            public bool? HasModel { get; set; }

            /// <summary>
            /// <para>The number of models in the model group, including the number of referenced system provider models.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("ModelCount")]
            [Validation(Required=false)]
            public int? ModelCount { get; set; }

            /// <summary>
            /// <para>The ID of the model group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mt-xxxx</para>
            /// </summary>
            [NameInMap("ModelTemplateId")]
            [Validation(Required=false)]
            public string ModelTemplateId { get; set; }

            /// <summary>
            /// <para>The name of the template group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>model-template-001</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The authorization scope of the group. Valid values: ALL_USER: all users. USER_MIXED: a mix of user groups and users, which applies only to Common groups.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ALL_USER</para>
            /// </summary>
            [NameInMap("RefScope")]
            [Validation(Required=false)]
            public string RefScope { get; set; }

            /// <summary>
            /// <para>The source of the group. A value of User indicates a custom group, and a value of System indicates a system group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>System</para>
            /// </summary>
            [NameInMap("Source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The number of authorized users in the group. This parameter is returned only when ListModelTemplates is called and refScope is set to USER_MIXED. Otherwise, null is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("UserCount")]
            [Validation(Required=false)]
            public int? UserCount { get; set; }

            /// <summary>
            /// <para>The number of authorized user groups in the group. This parameter is returned only when ListModelTemplates is called and refScope is set to USER_MIXED. Otherwise, null is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("UserGroupCount")]
            [Validation(Required=false)]
            public int? UserGroupCount { get; set; }

        }

        /// <summary>
        /// <para>The current page number of the query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of query results per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1CBAFFAB-B697-4049-A9B1-67E1FC5F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
