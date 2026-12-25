// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetDigitalEmployeeResponseBody : TeaModel {
        [NameInMap("attributes")]
        [Validation(Required=false)]
        public Dictionary<string, string> Attributes { get; set; }

        /// <summary>
        /// <para>数字员工渠道类型。</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("channel")]
        [Validation(Required=false)]
        public string Channel { get; set; }

        /// <summary>
        /// <para>The creation time.</para>
        /// <para>Use the UTC time format: yyyy-MM-ddTHH:mm:ssZ</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-03-11T08:21:58Z</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The default rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("defaultRule")]
        [Validation(Required=false)]
        public string DefaultRule { get; set; }

        /// <summary>
        /// <para>The description of the digital employee.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name of the digital employee.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The type of the digital employee.</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("employeeType")]
        [Validation(Required=false)]
        public string EmployeeType { get; set; }

        /// <summary>
        /// <para>The list of knowledge bases.</para>
        /// </summary>
        [NameInMap("knowledges")]
        [Validation(Required=false)]
        public GetDigitalEmployeeResponseBodyKnowledges Knowledges { get; set; }
        public class GetDigitalEmployeeResponseBodyKnowledges : TeaModel {
            /// <summary>
            /// <para>The list of Model Studio knowledge bases.</para>
            /// </summary>
            [NameInMap("bailian")]
            [Validation(Required=false)]
            public List<GetDigitalEmployeeResponseBodyKnowledgesBailian> Bailian { get; set; }
            public class GetDigitalEmployeeResponseBodyKnowledgesBailian : TeaModel {
                /// <summary>
                /// <para>The attributes of the knowledge base.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("attributes")]
                [Validation(Required=false)]
                public string Attributes { get; set; }

                /// <summary>
                /// <para>The Model Studio index ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>index-xxxx</para>
                /// </summary>
                [NameInMap("indexId")]
                [Validation(Required=false)]
                public string IndexId { get; set; }

                /// <summary>
                /// <para>The region of the Model Studio knowledge base.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-beijing</para>
                /// </summary>
                [NameInMap("region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>The Model Studio workspace ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>llm-xxxxx</para>
                /// </summary>
                [NameInMap("workspaceId")]
                [Validation(Required=false)]
                public string WorkspaceId { get; set; }

            }

            /// <summary>
            /// <para>The list of SOP knowledge bases.</para>
            /// </summary>
            [NameInMap("sop")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Sop { get; set; }

        }

        /// <summary>
        /// <para>The name of the digital employee.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0B9377D9-C56B-5C2E-A8A4-************</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The resource group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-ae******ey</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The ARN of the role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::12345678912:role/testrole</para>
        /// </summary>
        [NameInMap("roleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <para>数字员工沙箱网络 ACL 策略配置。</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;allowFqdns&quot;:[&quot;api.example.com&quot;],&quot;allowCidrs&quot;:[&quot;1.2.3.0/24&quot;,&quot;8.8.8.8&quot;],&quot;enableAcl&quot;:false}</para>
        /// </summary>
        [NameInMap("sandboxNetworkPolicy")]
        [Validation(Required=false)]
        public GetDigitalEmployeeResponseBodySandboxNetworkPolicy SandboxNetworkPolicy { get; set; }
        public class GetDigitalEmployeeResponseBodySandboxNetworkPolicy : TeaModel {
            /// <summary>
            /// <para>允许访问的 CIDR 或 IP 列表，最多 50 个。</para>
            /// </summary>
            [NameInMap("allowCidrs")]
            [Validation(Required=false)]
            public List<string> AllowCidrs { get; set; }

            /// <summary>
            /// <para>允许访问的 FQDN 列表，最多 50 个。</para>
            /// </summary>
            [NameInMap("allowFqdns")]
            [Validation(Required=false)]
            public List<string> AllowFqdns { get; set; }

            /// <summary>
            /// <para>是否启用沙箱网络 ACL。</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("enableAcl")]
            [Validation(Required=false)]
            public bool? EnableAcl { get; set; }

        }

        /// <summary>
        /// <para>数字员工状态：0 表示正常，1 表示禁用。</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

        /// <summary>
        /// <para>The tags.</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public List<Tag> Tags { get; set; }

        /// <summary>
        /// <para>数字员工工具调用安全策略配置。</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;aliyun&quot;:{&quot;enable&quot;:true,&quot;denyPolicy&quot;:[&quot;ecs:RunCommand&quot;,&quot;ecs:Delete*&quot;],&quot;autoPassPolicy&quot;:[&quot;log:Get*&quot;,&quot;log:List*&quot;],&quot;statements&quot;:[{&quot;decision&quot;:&quot;user_ack&quot;,&quot;product&quot;:&quot;Sls&quot;,&quot;apiVersion&quot;:&quot;2020-12-30&quot;,&quot;actions&quot;:[&quot;log:GetProject&quot;,&quot;log:CreateDashboard&quot;]}]}}</para>
        /// </summary>
        [NameInMap("toolPolicy")]
        [Validation(Required=false)]
        public GetDigitalEmployeeResponseBodyToolPolicy ToolPolicy { get; set; }
        public class GetDigitalEmployeeResponseBodyToolPolicy : TeaModel {
            /// <summary>
            /// <para>Aliyun MCP 工具调用安全策略配置。</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;enable&quot;:true,&quot;denyPolicy&quot;:[&quot;ecs:RunCommand&quot;,&quot;ecs:Delete*&quot;],&quot;autoPassPolicy&quot;:[&quot;log:Get*&quot;,&quot;log:List*&quot;],&quot;statements&quot;:[{&quot;decision&quot;:&quot;user_ack&quot;,&quot;product&quot;:&quot;Sls&quot;,&quot;apiVersion&quot;:&quot;2020-12-30&quot;,&quot;actions&quot;:[&quot;log:GetProject&quot;,&quot;log:CreateDashboard&quot;]}]}</para>
            /// </summary>
            [NameInMap("aliyun")]
            [Validation(Required=false)]
            public GetDigitalEmployeeResponseBodyToolPolicyAliyun Aliyun { get; set; }
            public class GetDigitalEmployeeResponseBodyToolPolicyAliyun : TeaModel {
                /// <summary>
                /// <para>自动放行策略。条目为 RAM Action 字符串，格式为 product:ApiName、product:Prefix* 或 product:<em>。命中则自动放行，不走人工确认。为空或不配置时内置只读（Get</em>、List*、Describe*）自动放行；未命中一律走人工确认（HIL）。</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;log:Get*&quot;,&quot;log:List*&quot;]</para>
                /// </summary>
                [NameInMap("autoPassPolicy")]
                [Validation(Required=false)]
                public List<string> AutoPassPolicy { get; set; }

                /// <summary>
                /// <para>显式拒绝策略，优先级最高。条目为 RAM Action 字符串，格式为 product:ApiName、product:Prefix* 或 product:*。为空或不配置时不主动拒绝任何操作。STAROps 命中直接拒绝；Pop 侧再做二次兜底。</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;ecs:RunCommand&quot;,&quot;ecs:Delete*&quot;]</para>
                /// </summary>
                [NameInMap("denyPolicy")]
                [Validation(Required=false)]
                public List<string> DenyPolicy { get; set; }

                /// <summary>
                /// <para>是否启用 Aliyun MCP 工具策略。缺省为启用，仅显式设置为 false 时关闭。</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enable")]
                [Validation(Required=false)]
                public bool? Enable { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para>已废弃，请改用 denyPolicy 与 autoPassPolicy。过渡期仍会回读。 原说明：Aliyun OpenAPI 工具策略语句列表。</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;decision&quot;:&quot;user_ack&quot;,&quot;product&quot;:&quot;Sls&quot;,&quot;apiVersion&quot;:&quot;2020-12-30&quot;,&quot;actions&quot;:[&quot;log:GetProject&quot;,&quot;log:CreateDashboard&quot;]}]</para>
                /// </summary>
                [NameInMap("statements")]
                [Validation(Required=false)]
                [Obsolete]
                public List<GetDigitalEmployeeResponseBodyToolPolicyAliyunStatements> Statements { get; set; }
                public class GetDigitalEmployeeResponseBodyToolPolicyAliyunStatements : TeaModel {
                    /// <summary>
                    /// <para>Aliyun OpenAPI Action 列表，格式为 product:ApiName、product:Prefix* 或 product:*。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[&quot;log:GetProject&quot;,&quot;log:CreateDashboard&quot;]</para>
                    /// </summary>
                    [NameInMap("actions")]
                    [Validation(Required=false)]
                    public List<string> Actions { get; set; }

                    /// <term><b>Obsolete</b></term>
                    /// 
                    /// <summary>
                    /// <para>本条语句对应的 Aliyun OpenAPI API 版本。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2020-12-30</para>
                    /// </summary>
                    [NameInMap("apiVersion")]
                    [Validation(Required=false)]
                    [Obsolete]
                    public string ApiVersion { get; set; }

                    /// <summary>
                    /// <para>命中该 API 后的执行策略。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>user_ack</para>
                    /// </summary>
                    [NameInMap("decision")]
                    [Validation(Required=false)]
                    public string Decision { get; set; }

                    /// <summary>
                    /// <para>本条语句对应的 Aliyun OpenAPI 产品名。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Sls</para>
                    /// </summary>
                    [NameInMap("product")]
                    [Validation(Required=false)]
                    public string Product { get; set; }

                }

            }

            /// <summary>
            /// <para>数字员工全局工具自动放行策略配置。</para>
            /// </summary>
            [NameInMap("global")]
            [Validation(Required=false)]
            public GetDigitalEmployeeResponseBodyToolPolicyGlobal Global { get; set; }
            public class GetDigitalEmployeeResponseBodyToolPolicyGlobal : TeaModel {
                /// <summary>
                /// <para>自动放行规则列表。每项对应 SessionApprovalOptions 的一个选择：version 必填，fullCommand 与 commandPrefix 必须且只能选择一个；commandPrefix 仅包含一个选中的命令前缀。</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;version&quot;:&quot;v1.0.0&quot;,&quot;fullCommand&quot;:&quot;starops tool list&quot;},{&quot;version&quot;:&quot;v1.0.0&quot;,&quot;commandPrefix&quot;:[&quot;starops sls&quot;]}]</para>
                /// </summary>
                [NameInMap("autoPassPolicy")]
                [Validation(Required=false)]
                public List<AutoPassPolicy> AutoPassPolicy { get; set; }

            }

            /// <summary>
            /// <para>完整的 Hook 配置列表，按数组顺序加载和执行；每个 Hook 配置一个处理器和一个事件，仅启用且匹配 scope、event 和工具名称时执行。同名 Hook 独立执行。空数组表示不加载数字员工 Hook。</para>
            /// </summary>
            [NameInMap("hooks")]
            [Validation(Required=false)]
            public List<Hook> Hooks { get; set; }

        }

        /// <summary>
        /// <para>The update time.</para>
        /// <para>Use the UTC time format: yyyy-MM-ddTHH:mm:ssZ</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-02-18T02:25:06Z</para>
        /// </summary>
        [NameInMap("updateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

    }

}
