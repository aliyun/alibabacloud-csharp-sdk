// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class OptimizationProject : TeaModel {
        /// <summary>
        /// <para>The name of the associated AgentSpace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wx-coding</para>
        /// </summary>
        [NameInMap("agentSpaceName")]
        [Validation(Required=false)]
        public string AgentSpaceName { get; set; }

        /// <summary>
        /// <para>The project configuration, including the trajectoryFilter object.</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public Dictionary<string, object> Config { get; set; }

        /// <summary>
        /// <para>The creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-30T07:00:00Z</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The optimization project description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Improve issue identification and answer accuracy</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The optimization project display name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DingTalk Q&amp;A optimization</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The optimization project ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>optproj_8829da60c21d48189a2c058fd61d83db</para>
        /// </summary>
        [NameInMap("projectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        /// <summary>
        /// <para>The optimization project name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dingtalk-qa</para>
        /// </summary>
        [NameInMap("projectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The region where the project is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The directly associated resources.</para>
        /// </summary>
        [NameInMap("resources")]
        [Validation(Required=false)]
        public List<OptimizationProjectResource> Resources { get; set; }

        /// <summary>
        /// <para>Projects that can be queried are in the Active state.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Active</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The execution mode, filter scope, and automated summary.</para>
        /// </summary>
        [NameInMap("summary")]
        [Validation(Required=false)]
        public Dictionary<string, object> Summary { get; set; }

        /// <summary>
        /// <para>The update time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-30T08:00:00Z</para>
        /// </summary>
        [NameInMap("updateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

    }

}
