// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class GetAgentResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the digital worker, represented as a decimal string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("agentId")]
        [Validation(Required=false)]
        public string AgentId { get; set; }

        /// <summary>
        /// <para>The authorization mode for using the worker. SPECIFIED_USERS indicates specified users, and ALL_USERS indicates all users.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SPECIFIED_USERS</para>
        /// </summary>
        [NameInMap("authMode")]
        [Validation(Required=false)]
        public string AuthMode { get; set; }

        /// <summary>
        /// <para>The avatar URL of the digital worker. This field is an empty string if no custom avatar is set.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com/agent-avatar.png">https://example.com/agent-avatar.png</a></para>
        /// </summary>
        [NameInMap("avatarUrl")]
        [Validation(Required=false)]
        public string AvatarUrl { get; set; }

        /// <summary>
        /// <para>The list of configured business analysis references.</para>
        /// </summary>
        [NameInMap("businessAnalysis")]
        [Validation(Required=false)]
        public List<string> BusinessAnalysis { get; set; }

        /// <summary>
        /// <para>The list of configured business logic references.</para>
        /// </summary>
        [NameInMap("businessLogics")]
        [Validation(Required=false)]
        public List<string> BusinessLogics { get; set; }

        /// <summary>
        /// <para>The business execution status code. The value is 200 if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of codes of associated application connections. If the name bindings of historical workers with the same name cannot be distinguished, this list does not return valid binding values.</para>
        /// </summary>
        [NameInMap("connectionCodes")]
        [Validation(Required=false)]
        public List<string> ConnectionCodes { get; set; }

        /// <summary>
        /// <para>The ID of the valid position department to which the worker belongs, represented as a decimal string. This field is empty if the worker does not belong to a valid department.</para>
        /// 
        /// <b>Example:</b>
        /// <para>101</para>
        /// </summary>
        [NameInMap("departmentId")]
        [Validation(Required=false)]
        public string DepartmentId { get; set; }

        /// <summary>
        /// <para>The business description of the digital worker.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Compile weekly sales reports</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name of the digital worker.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sales Assistant</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The creation time of the digital worker, in RFC 3339 format in the UTC time zone, ending with Z.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-24T04:30:00Z</para>
        /// </summary>
        [NameInMap("gmtCreate")]
        [Validation(Required=false)]
        public string GmtCreate { get; set; }

        /// <summary>
        /// <para>The time when the digital worker was last modified, in RFC 3339 format in the UTC time zone, ending with Z.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-11-24T04:40:00Z</para>
        /// </summary>
        [NameInMap("gmtModified")]
        [Validation(Required=false)]
        public string GmtModified { get; set; }

        /// <summary>
        /// <para>The technical name of the graph bound to the worker. This field is empty if no graph is bound.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales_graph</para>
        /// </summary>
        [NameInMap("graphName")]
        [Validation(Required=false)]
        public string GraphName { get; set; }

        /// <summary>
        /// <para>Indicates whether the digital worker is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("isActive")]
        [Validation(Required=false)]
        public bool? IsActive { get; set; }

        /// <summary>
        /// <para>The responsibility or job description of the digital worker.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Follow up on sales opportunities</para>
        /// </summary>
        [NameInMap("jobDescription")]
        [Validation(Required=false)]
        public string JobDescription { get; set; }

        /// <summary>
        /// <para>The list of root directory IDs of the enterprise knowledge base explicitly bound to the worker.</para>
        /// </summary>
        [NameInMap("linkedDirectories")]
        [Validation(Required=false)]
        public List<string> LinkedDirectories { get; set; }

        /// <summary>
        /// <para>The business result description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The technical name of the digital worker.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales_assistant</para>
        /// </summary>
        [NameInMap("operatingObjectName")]
        [Validation(Required=false)]
        public string OperatingObjectName { get; set; }

        /// <summary>
        /// <para>The technical name of the configured primary object type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>customer</para>
        /// </summary>
        [NameInMap("primaryObjectType")]
        [Validation(Required=false)]
        public string PrimaryObjectType { get; set; }

        /// <summary>
        /// <para>The list of codes of skills recommended for display. If the name bindings of historical workers with the same name cannot be distinguished, this list does not return valid binding values.</para>
        /// </summary>
        [NameInMap("recommendedSkills")]
        [Validation(Required=false)]
        public List<string> RecommendedSkills { get; set; }

        /// <summary>
        /// <para>The list of technical names of associated object types.</para>
        /// </summary>
        [NameInMap("relationObjectTypes")]
        [Validation(Required=false)]
        public List<string> RelationObjectTypes { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01900000-0000-7000-8000-000000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of codes of associated skills. If the name bindings of historical workers with the same name cannot be distinguished, this list does not return valid binding values.</para>
        /// </summary>
        [NameInMap("skills")]
        [Validation(Required=false)]
        public List<string> Skills { get; set; }

    }

}
