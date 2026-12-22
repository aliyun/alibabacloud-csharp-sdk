// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ParseLogicalTableDependencyResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. If the request fails, use this code together with Message to troubleshoot parameter, permission, or business validation errors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The parsing result and optional root node of the current working version. This data is not written to the scheduling configuration.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ParseLogicalTableDependencyResponseBodyData Data { get; set; }
        public class ParseLogicalTableDependencyResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The root node object of the current project. This parameter can be empty. If you need to add a root node, place this object in an array and pass it to Command.Schedule.UpstreamNodes. Do not pass a single object directly.</para>
            /// </summary>
            [NameInMap("RootNode")]
            [Validation(Required=false)]
            public ParseLogicalTableDependencyResponseBodyDataRootNode RootNode { get; set; }
            public class ParseLogicalTableDependencyResponseBodyDataRootNode : TeaModel {
                /// <summary>
                /// <para>Fixed to false. To add a root dependency, place the entire RootNode into the upstream array.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("AddManually")]
                [Validation(Required=false)]
                public bool? AddManually { get; set; }

                /// <summary>
                /// <para>Fixed to false. The root node is added by the caller as needed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("AutoParse")]
                [Validation(Required=false)]
                public bool? AutoParse { get; set; }

                /// <summary>
                /// <para>The business type of the root node. The root node is provided by the scheduling system. Retain the returned business type. You do not need to select it.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SCRIPT</para>
                /// </summary>
                [NameInMap("BizType")]
                [Validation(Required=false)]
                public string BizType { get; set; }

                /// <summary>
                /// <para>The dependent fields of the root node. You do not need to specify source fields for the root node. Retain the returned value.</para>
                /// </summary>
                [NameInMap("DependFields")]
                [Validation(Required=false)]
                public List<string> DependFields { get; set; }

                /// <summary>
                /// <para>The dependency period of the root node. The root node depends on the current period. Use the returned object directly.</para>
                /// </summary>
                [NameInMap("DependencyPeriod")]
                [Validation(Required=false)]
                public ParseLogicalTableDependencyResponseBodyDataRootNodeDependencyPeriod DependencyPeriod { get; set; }
                public class ParseLogicalTableDependencyResponseBodyDataRootNodeDependencyPeriod : TeaModel {
                    /// <summary>
                    /// <para>The dependency period type of the root node. The value is fixed to CURRENT_PERIOD.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CURRENT_PERIOD</para>
                    /// </summary>
                    [NameInMap("DependencyPeriodType")]
                    [Validation(Required=false)]
                    public string DependencyPeriodType { get; set; }

                    /// <summary>
                    /// <para>The period offset of the root node. The root node does not use an offset. You do not need to specify this parameter.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("PeriodOffset")]
                    [Validation(Required=false)]
                    public int? PeriodOffset { get; set; }

                }

                /// <summary>
                /// <para>The dependency strategy of the root node. The value is fixed to LAST, which indicates the last instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>LAST</para>
                /// </summary>
                [NameInMap("DependencyStrategy")]
                [Validation(Required=false)]
                public string DependencyStrategy { get; set; }

                /// <summary>
                /// <para>The edge dependency strategy of the root node. The value is fixed to ALL_SUCCESS.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ALL_SUCCESS</para>
                /// </summary>
                [NameInMap("EdgeDependencyStrategy")]
                [Validation(Required=false)]
                public string EdgeDependencyStrategy { get; set; }

                /// <summary>
                /// <para>The affected fields of the root node. When adding a root node, this parameter applies to all non-partition fields of the current table by default.</para>
                /// </summary>
                [NameInMap("EffectFields")]
                [Validation(Required=false)]
                public List<string> EffectFields { get; set; }

                /// <summary>
                /// <para>The ID of the root node available for the current project. Retain the original value when adding a root node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>n_8189818084404887553</para>
                /// </summary>
                [NameInMap("NodeId")]
                [Validation(Required=false)]
                public string NodeId { get; set; }

                /// <summary>
                /// <para>The display name of the root node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>virtual_root_node_8189818084404887552</para>
                /// </summary>
                [NameInMap("NodeName")]
                [Validation(Required=false)]
                public string NodeName { get; set; }

                /// <summary>
                /// <para>The scheduling output name of the root node. Retain the original value when adding a root node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>virtual_root_node_8189818084404887552</para>
                /// </summary>
                [NameInMap("NodeOutputName")]
                [Validation(Required=false)]
                public string NodeOutputName { get; set; }

                /// <summary>
                /// <para>The output table name of the root node. The root node does not correspond to a source table. This parameter is empty.</para>
                /// 
                /// <b>Example:</b>
                /// <para>t_test</para>
                /// </summary>
                [NameInMap("NodeOutputTableName")]
                [Validation(Required=false)]
                public string NodeOutputTableName { get; set; }

                /// <summary>
                /// <para>The scheduling node type identifier of the root node. Retain the returned value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DATA_PROCESS</para>
                /// </summary>
                [NameInMap("NodeType")]
                [Validation(Required=false)]
                public string NodeType { get; set; }

                /// <summary>
                /// <para>Fixed to false. The root node is not the table itself.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("SelfDepend")]
                [Validation(Required=false)]
                public bool? SelfDepend { get; set; }

                /// <summary>
                /// <para>True when a root node is returned. The RootNode is empty when no available root node exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Valid")]
                [Validation(Required=false)]
                public bool? Valid { get; set; }

            }

            /// <summary>
            /// <para>The array of upstream dependencies obtained from parsing. The root node is not automatically added. After confirmation, pass the entire array to Command.Schedule.UpstreamNodes. Passing an empty array directly clears existing dependencies.</para>
            /// </summary>
            [NameInMap("UpstreamNodes")]
            [Validation(Required=false)]
            public List<ParseLogicalTableDependencyResponseBodyDataUpstreamNodes> UpstreamNodes { get; set; }
            public class ParseLogicalTableDependencyResponseBodyDataUpstreamNodes : TeaModel {
                /// <summary>
                /// <para>Indicates whether you need to manually add the output task. If this parameter is set to true and NodeId is missing, retain the source table name and verify the upstream node. This parameter can be omitted when manually associating a node by a known NodeId.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("AddManually")]
                [Validation(Required=false)]
                public bool? AddManually { get; set; }

                /// <summary>
                /// <para>Indicates whether the dependency is obtained from automatic parsing. Retain the original value when reusing the result. This parameter can be omitted when manually specifying NodeId, and the default value is false. If NodeId is not specified, the default value is true.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("AutoParse")]
                [Validation(Required=false)]
                public bool? AutoParse { get; set; }

                /// <summary>
                /// <para>The business type of the node. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>SCRIPT: script node.</description></item>
                /// <item><description>LOGICAL_TABLE: logical table node.
                /// This parameter can be omitted when you manually specify NodeId. If you specify this parameter, the value must match the actual type of the node.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>LOGICAL_TABLE</para>
                /// </summary>
                [NameInMap("BizType")]
                [Validation(Required=false)]
                public string BizType { get; set; }

                /// <summary>
                /// <para>The array of upstream field names that the current node depends on. This parameter can be an empty array if the dependency is only on the table. When you specify this parameter, the field names cannot be blank.</para>
                /// </summary>
                [NameInMap("DependFields")]
                [Validation(Required=false)]
                public List<string> DependFields { get; set; }

                /// <summary>
                /// <para>The scheduling period of the upstream instance that the current node depends on. If this parameter is omitted, the value is populated based on the scheduling configuration. If you specify this parameter, you must specify DependencyPeriodType. A manual self-dependency cannot point to the current period.</para>
                /// </summary>
                [NameInMap("DependencyPeriod")]
                [Validation(Required=false)]
                public ParseLogicalTableDependencyResponseBodyDataUpstreamNodesDependencyPeriod DependencyPeriod { get; set; }
                public class ParseLogicalTableDependencyResponseBodyDataUpstreamNodesDependencyPeriod : TeaModel {
                    /// <summary>
                    /// <para>The time range of the dependency. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>CURRENT_PERIOD: current day.</description></item>
                    /// <item><description>LAST_PERIOD: previous day.</description></item>
                    /// <item><description>LAST_N_PERIOD: previous N days.</description></item>
                    /// <item><description>LAST_24_HOUR: 24 hours before the scheduled run.
                    /// Save the configuration based on the returned value.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CURRENT_PERIOD</para>
                    /// </summary>
                    [NameInMap("DependencyPeriodType")]
                    [Validation(Required=false)]
                    public string DependencyPeriodType { get; set; }

                    /// <summary>
                    /// <para>The number of days to offset backward. This parameter is only used when DependencyPeriodType is set to LAST_N_PERIOD.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("PeriodOffset")]
                    [Validation(Required=false)]
                    public int? PeriodOffset { get; set; }

                }

                /// <summary>
                /// <para>The instance selection strategy for automatic parsing. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>ALL: all instances.</description></item>
                /// <item><description>FIRST: first instance.</description></item>
                /// <item><description>LAST: last instance.</description></item>
                /// <item><description>NEAR: nearest instance that is not earlier than the downstream instance.</description></item>
                /// <item><description>NEAR_LAST: nearest instance that is not later than the downstream instance.
                /// Retain the returned value when saving.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>LAST</para>
                /// </summary>
                [NameInMap("DependencyStrategy")]
                [Validation(Required=false)]
                public string DependencyStrategy { get; set; }

                /// <summary>
                /// <para>The edge dependency strategy. By default, ALL_SUCCESS is returned when automatic parsing matches a node. This parameter can be empty if no scheduling configuration is parsed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ALL_SUCCESS</para>
                /// </summary>
                [NameInMap("EdgeDependencyStrategy")]
                [Validation(Required=false)]
                public string EdgeDependencyStrategy { get; set; }

                /// <summary>
                /// <para>The array of current table field names affected by this dependency. If this parameter is omitted when manually adding a dependency, all non-partition fields of the current table are affected. The array elements cannot be blank strings.</para>
                /// </summary>
                [NameInMap("EffectFields")]
                [Validation(Required=false)]
                public List<string> EffectFields { get; set; }

                /// <summary>
                /// <para>The string ID of the scheduling node. Specify this parameter when manually adding an upstream node. You can use the parsing result or RootNode.NodeId. This parameter can be empty if the output node cannot be parsed. In this case, you must set AddManually to true and specify a non-empty NodeOutputTableName.</para>
                /// 
                /// <b>Example:</b>
                /// <para>n_8643256061233201154</para>
                /// </summary>
                [NameInMap("NodeId")]
                [Validation(Required=false)]
                public string NodeId { get; set; }

                /// <summary>
                /// <para>The name of the scheduling node, which is used for display and dependency troubleshooting. This parameter can be omitted for manual entry. Do not use the node name instead of NodeId.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fct_c21c3ac0af</para>
                /// </summary>
                [NameInMap("NodeName")]
                [Validation(Required=false)]
                public string NodeName { get; set; }

                /// <summary>
                /// <para>The scheduling output name of the node. Retain this value when reusing the parsing result. This parameter can be omitted when manually associating a node by NodeId.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ld_odps_vvp.fct_c21c3ac0af</para>
                /// </summary>
                [NameInMap("NodeOutputName")]
                [Validation(Required=false)]
                public string NodeOutputName { get; set; }

                /// <summary>
                /// <para>The name of the table generated by the node. For a logical table node, this parameter must specify a single table in the format of Database name.Table name. Do not concatenate multiple tables with commas. This parameter is required if the node ID is not parsed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ld_odps_vvp.fct_c21c3ac0af</para>
                /// </summary>
                [NameInMap("NodeOutputTableName")]
                [Validation(Required=false)]
                public string NodeOutputTableName { get; set; }

                /// <summary>
                /// <para>The node type identifier provided by the scheduling system, which varies based on the specific task type. When manually associating a node, you only need to pass NodeId. You do not need to specify the type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BBOX_LOGIC_TABLE_NODE</para>
                /// </summary>
                [NameInMap("NodeType")]
                [Validation(Required=false)]
                public string NodeType { get; set; }

                /// <summary>
                /// <para>Indicates whether the node depends on the current table itself. If you manually set this parameter to true, NodeId must be the output node of the current table, and CURRENT_PERIOD cannot be used. This parameter can be omitted for common external dependencies.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("SelfDepend")]
                [Validation(Required=false)]
                public bool? SelfDepend { get; set; }

                /// <summary>
                /// <para>Indicates whether the dependency is valid. If this parameter is omitted during saving, the default value is true. If the parsing result is false, check the node first. You cannot fix a missing upstream dependency by only modifying this flag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Valid")]
                [Validation(Required=false)]
                public bool? Valid { get; set; }

            }

        }

        /// <summary>
        /// <para>The HTTP status code of the current request. The business success depends on Success and the specific operation result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The description of the request result. If the request fails, use this message together with Code and RequestId to locate the issue.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The trace ID of the current request. Provide this value when troubleshooting API errors. Do not use it as a model ID or an asynchronous query credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the current request is successful. If the value is false, check Code and Message. If the value is true, read Data.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
