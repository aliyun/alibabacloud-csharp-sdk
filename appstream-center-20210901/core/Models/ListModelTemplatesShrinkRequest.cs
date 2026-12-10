// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class ListModelTemplatesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The agent platform.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ENTERPRISE_AGENTIC_COMPUTER</para>
        /// </summary>
        [NameInMap("AgentPlatform")]
        [Validation(Required=false)]
        public string AgentPlatform { get; set; }

        /// <summary>
        /// <para>The list of agent platforms. This parameter supports Common. If both AgentPlatform and this list are specified, AgentPlatform takes precedence and this list is ignored. If no platform filter is specified, ENTERPRISE is used by default, and you must explicitly include COMMON to query Common model groups. If you also filter by provider, set the value to Common.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;ENTERPRISE&quot;]</para>
        /// </summary>
        [NameInMap("AgentPlatformList")]
        [Validation(Required=false)]
        public List<string> AgentPlatformList { get; set; }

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
        /// <para>The list of agent providers. This parameter supports Common. If both AgentProvider and this list are specified, AgentProvider takes precedence and this list is ignored. You must explicitly include COMMON in the platform filter when querying Common model groups.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;OpenClaw&quot;]</para>
        /// </summary>
        [NameInMap("AgentProviderList")]
        [Validation(Required=false)]
        public List<string> AgentProviderList { get; set; }

        /// <summary>
        /// <para>The business type.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("BizType")]
        [Validation(Required=false)]
        public int? BizType { get; set; }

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
        /// <para>Specifies whether to include the system default group when querying User in the Enterprise and Commercial Edition COMMON or Common authorization list. Default value: false. Matched default groups are ranked after all tenant-created groups.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeSystemDefaultGroup")]
        [Validation(Required=false)]
        public bool? IncludeSystemDefaultGroup { get; set; }

        /// <summary>
        /// <para>The display language for the names and descriptions of system default groups. This parameter is also used for name-based searches. Valid values: zh-CN, en-US, ja-JP, and zh-TW. If this parameter is not specified or an unsupported value is provided, Simplified Chinese is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en-US</para>
        /// </summary>
        [NameInMap("Language")]
        [Validation(Required=false)]
        public string Language { get; set; }

        /// <summary>
        /// <para>The list of template group IDs to filter.</para>
        /// </summary>
        [NameInMap("ModelTemplateIdList")]
        [Validation(Required=false)]
        public string ModelTemplateIdListShrink { get; set; }

        /// <summary>
        /// <para>The name of the model group. Fuzzy match is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>coding-openai</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Specifying 0 or 1 returns the same result.</para>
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
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The authorization scope filter. Valid values: ALL_USER, USER_MIXED, and RESOURCE_MIXED in strict uppercase. Case variants and unknown values return an InvalidParameter error. If this parameter is not specified, no filtering is applied. Unlike the create and update operations, RESOURCE_MIXED is allowed in filter scenarios to filter non-Common model groups.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ALL_USER</para>
        /// </summary>
        [NameInMap("RefScope")]
        [Validation(Required=false)]
        public string RefScope { get; set; }

        /// <summary>
        /// <para>The template source filter. Valid values: User for tenant-created templates (default if not specified) and System for system-preset templates.</para>
        /// 
        /// <b>Example:</b>
        /// <para>User</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

    }

}
