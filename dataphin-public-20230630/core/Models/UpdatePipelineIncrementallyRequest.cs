// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class UpdatePipelineIncrementallyRequest : TeaModel {
        /// <summary>
        /// <para>The request context information.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Context")]
        [Validation(Required=false)]
        public UpdatePipelineIncrementallyRequestContext Context { get; set; }
        public class UpdatePipelineIncrementallyRequestContext : TeaModel {
            /// <summary>
            /// <para>The current operation environment. Valid values: DEV: the development environment. PROD: the production environment.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DEV</para>
            /// </summary>
            [NameInMap("Env")]
            [Validation(Required=false)]
            public string Env { get; set; }

            /// <summary>
            /// <para>The ID of the project to which the task to be operated belongs. Workflows are supported only in BASIC projects.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public long? ProjectId { get; set; }

        }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The ID of the user who performs the operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Specifies the existing task and the content to be updated. Provide at least one actual change. Configurations that are not passed retain their original values.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("UpdateCommand")]
        [Validation(Required=false)]
        public UpdatePipelineIncrementallyRequestUpdateCommand UpdateCommand { get; set; }
        public class UpdatePipelineIncrementallyRequestUpdateCommand : TeaModel {
            /// <summary>
            /// <para>The description of the current submission. Fill in this parameter when you submit the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Adjust the daily scheduling time to 04:00</para>
            /// </summary>
            [NameInMap("Comment")]
            [Validation(Required=false)]
            public string Comment { get; set; }

            /// <summary>
            /// <para>The current configuration mode of the task. Valid values: PIPELINE: graph mode. JSON: script mode. This parameter is used only for validation and cannot be used to switch modes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PIPELINE</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>Used to locate the task and modify basic information. You must and can only specify one of PipelineId, FileId, and NodeId. You can specify NodeName and Directory at the same time. The Java parameter model is com.alibaba.dataphin.pipeline.common.facade.openapi.model.OANodeIncrementallyInfo.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("NodeInfo")]
            [Validation(Required=false)]
            public UpdatePipelineIncrementallyRequestUpdateCommandNodeInfo NodeInfo { get; set; }
            public class UpdatePipelineIncrementallyRequestUpdateCommandNodeInfo : TeaModel {
                /// <summary>
                /// <para>The existing directory path to which the task is to be moved, such as /orders. If this parameter is not passed, the original directory is retained. You cannot pass an empty string. When you only move the task, specify a task identifier and Directory in NodeInfo. You can rename the task, modify the configuration, or submit the task at the same time. The system saves or submits the changes first, and then moves the task after the save or submission succeeds. If the move fails, the saved or submitted changes are not rolled back.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/orders</para>
                /// </summary>
                [NameInMap("Directory")]
                [Validation(Required=false)]
                public string Directory { get; set; }

                /// <summary>
                /// <para>The file ID corresponding to the task. This parameter is mutually exclusive with the other two task identifiers. Pass only one of the three.</para>
                /// 
                /// <b>Example:</b>
                /// <para>23456</para>
                /// </summary>
                [NameInMap("FileId")]
                [Validation(Required=false)]
                public long? FileId { get; set; }

                /// <summary>
                /// <para>The scheduling node ID corresponding to the task. This parameter is mutually exclusive with the other two task identifiers. Pass only one of the three.</para>
                /// 
                /// <b>Example:</b>
                /// <para>n_12345</para>
                /// </summary>
                [NameInMap("NodeId")]
                [Validation(Required=false)]
                public string NodeId { get; set; }

                /// <summary>
                /// <para>The new name of the task. Omit this parameter if you do not change the name. You cannot pass an empty string.</para>
                /// 
                /// <b>Example:</b>
                /// <para>orders_daily</para>
                /// </summary>
                [NameInMap("NodeName")]
                [Validation(Required=false)]
                public string NodeName { get; set; }

                /// <summary>
                /// <para>The pipeline ID of the task. This parameter is mutually exclusive with the other two task identifiers. Pass only one of the three.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345</para>
                /// </summary>
                [NameInMap("PipelineId")]
                [Validation(Required=false)]
                public long? PipelineId { get; set; }

            }

            /// <summary>
            /// <para>The complete configuration in graph mode. If this parameter is not passed or both steps and hops are empty, the original graph is retained. As long as steps or hops are provided, the entire graph is replaced. Provide all the steps and hops that you want to retain. The Java model is com.alibaba.dataphin.pipeline.common.facade.openapi.model.OAPipelineConfig.</para>
            /// </summary>
            [NameInMap("PipelineConfig")]
            [Validation(Required=false)]
            public UpdatePipelineIncrementallyRequestUpdateCommandPipelineConfig PipelineConfig { get; set; }
            public class UpdatePipelineIncrementallyRequestUpdateCommandPipelineConfig : TeaModel {
                /// <summary>
                /// <para>The complete list of directed hops. For the structure, refer to com.alibaba.dataphin.pipeline.common.facade.openapi.model.OAHopConfig. Pass an empty array if there are no hops. Each hop must reference two different steps in the current Steps. Hops in the same direction cannot be duplicated.</para>
                /// </summary>
                [NameInMap("Hops")]
                [Validation(Required=false)]
                public List<UpdatePipelineIncrementallyRequestUpdateCommandPipelineConfigHops> Hops { get; set; }
                public class UpdatePipelineIncrementallyRequestUpdateCommandPipelineConfigHops : TeaModel {
                    /// <summary>
                    /// <para>Used only for conditional distribution components. Enter true for the hop taken when the condition is met, and false for the hop taken when the condition is not met. This parameter can be omitted for workflows.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("SendTo")]
                    [Validation(Required=false)]
                    public bool? SendTo { get; set; }

                    /// <summary>
                    /// <para>The start point of the hop. Enter the StepName of the upstream step.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>read_orders</para>
                    /// </summary>
                    [NameInMap("Source")]
                    [Validation(Required=false)]
                    public string Source { get; set; }

                    /// <summary>
                    /// <para>The end point of the hop. Enter the StepName of the downstream step.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>write_orders</para>
                    /// </summary>
                    [NameInMap("Target")]
                    [Validation(Required=false)]
                    public string Target { get; set; }

                }

                /// <summary>
                /// <para>The complete list of steps, which must contain at least one step. Provide StepName, StepType, Key, and PluginConfig for each step. For Java, refer to com.alibaba.dataphin.pipeline.common.facade.openapi.model.OAStepConfig. Call the pluginConfig(OABasePluginConfig) method of its constructor to generate the last three items from the same configuration object.</para>
                /// </summary>
                [NameInMap("Steps")]
                [Validation(Required=false)]
                public List<UpdatePipelineIncrementallyRequestUpdateCommandPipelineConfigSteps> Steps { get; set; }
                public class UpdatePipelineIncrementallyRequestUpdateCommandPipelineConfigSteps : TeaModel {
                    /// <summary>
                    /// <para>The data distribution method when there are multiple downstream nodes. Valid values: true: distributes data in turn. false: sends all data to each downstream node. For example, if 100 data records are distributed to two downstream nodes, the former method sends 50 records to each node, and the latter method sends 100 records to each node. Default value: true. This parameter can be omitted for workflows.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("IsDistribute")]
                    [Validation(Required=false)]
                    public bool? IsDistribute { get; set; }

                    /// <summary>
                    /// <para>The plugin identifier of the component or operator, which is obtained from com.alibaba.dataphin.pipeline.common.facade.openapi.model.plugin.OABasePluginConfig#stepKey(). For example, for MySQL input, enter mysqlinput and set StepType to input. For traditional and simplified Chinese conversion, enter chinese_conversion and set StepType to text.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mysqlinput</para>
                    /// </summary>
                    [NameInMap("Key")]
                    [Validation(Required=false)]
                    public string Key { get; set; }

                    /// <summary>
                    /// <para>The complete configuration corresponding to Key, in the format of a JSON object string. For Java, refer to the specific subclass of com.alibaba.dataphin.pipeline.common.facade.openapi.model.plugin.OABasePluginConfig, and call toJsonString() after filling in the configuration. For MySQL input, use com.alibaba.dataphin.pipeline.common.facade.openapi.model.plugin.input.OAMysqlInputConfig, and fill in fields such as dsId, tables, and column based on the actual data source. For workflow operators, refer to the corresponding subclass of com.alibaba.dataphin.pipeline.common.facade.openapi.model.plugin.unstructured.BaseOAUnstructuredNeuronConfig.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;column&quot;:[{&quot;name&quot;:&quot;id&quot;,&quot;type&quot;:&quot;BIGINT&quot;}],&quot;dataSourceCategory&quot;:&quot;DATA_SOURCE&quot;,&quot;dsId&quot;:&quot;123&quot;,&quot;multiTable&quot;:false,&quot;prefix&quot;:&quot;orders&quot;,&quot;tables&quot;:[&quot;orders&quot;],&quot;timeZoneFrom&quot;:&quot;datasource&quot;}</para>
                    /// </summary>
                    [NameInMap("PluginConfig")]
                    [Validation(Required=false)]
                    public string PluginConfig { get; set; }

                    /// <summary>
                    /// <para>The name of the step. The name must be unique in the current task regardless of case. The Source and Target of hops both reference the name here.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>read_orders</para>
                    /// </summary>
                    [NameInMap("StepName")]
                    [Validation(Required=false)]
                    public string StepName { get; set; }

                    /// <summary>
                    /// <para>The type of the step, which is obtained from com.alibaba.dataphin.pipeline.common.facade.openapi.model.plugin.OABasePluginConfig#stepType(). Valid values: input: input. output: output. transform: transformation. process: flow control. For workflows, fill in the value based on the operator type. For example, text indicates text and image indicates image. For optional types, refer to com.alibaba.dataphin.pipeline.common.facade.openapi.model.OAStepConfig.OAStepType.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>input</para>
                    /// </summary>
                    [NameInMap("StepType")]
                    [Validation(Required=false)]
                    public string StepType { get; set; }

                }

            }

            /// <summary>
            /// <para>Applies only to integration pipelines in script mode. For workflows, use PipelineConfig. The complete JSON script string in script mode. It must contain the steps and order.hops arrays. After it is passed, it replaces the original script. You cannot pass a non-empty PipelineConfig at the same time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;steps&quot;:[{&quot;name&quot;:&quot;read_orders&quot;,&quot;category&quot;:&quot;reader&quot;,&quot;stepType&quot;:&quot;mysql&quot;,&quot;parameter&quot;:{&quot;table&quot;:&quot;orders&quot;,&quot;column&quot;:[&quot;id&quot;]}},{&quot;name&quot;:&quot;write_orders&quot;,&quot;category&quot;:&quot;writer&quot;,&quot;stepType&quot;:&quot;mysql&quot;,&quot;parameter&quot;:{&quot;table&quot;:&quot;orders_copy&quot;,&quot;column&quot;:[&quot;id&quot;]}}],&quot;order&quot;:{&quot;hops&quot;:[{&quot;from&quot;:&quot;read_orders&quot;,&quot;to&quot;:&quot;write_orders&quot;}]}}</para>
            /// </summary>
            [NameInMap("PipelineJson")]
            [Validation(Required=false)]
            public string PipelineJson { get; set; }

            /// <summary>
            /// <para>Used only to validate the task type. The value must be the same as that of the original task. If this parameter is not passed, the original type is used. Valid values: 0: offline integration. 14, 15, and 16: offline, real-time, and online workflows, respectively.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("PipelineType")]
            [Validation(Required=false)]
            public int? PipelineType { get; set; }

            /// <summary>
            /// <para>The JSON object string of the scheduling configuration. Internal key names use lower camel case. For Java, refer to com.alibaba.dataphin.pipeline.common.facade.openapi.model.OAScheduleConfig. Use incrementalBuilder() to set only the items to be changed, and then call build().toJsonString(). A regular builder() may bring in default values. Nested objects are merged by key, arrays are replaced as a whole, and null does not clear the original values. Omit this parameter if you do not need to modify the scheduling. An empty object or an object containing only null causes an error. Within the same cycle, you can modify only the cronExpression. When switching cycles, you must specify both scheduleIntervalType and the matching cronExpression. For field combinations, see the operation description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;cronExpression&quot;:&quot;0 0 4 * * ?&quot;}</para>
            /// </summary>
            [NameInMap("ScheduleConfig")]
            [Validation(Required=false)]
            public string ScheduleConfig { get; set; }

            /// <summary>
            /// <para>The JSON object string of the runtime settings. For Java, refer to com.alibaba.dataphin.pipeline.common.facade.openapi.model.OAPipelineSetting. speed.concurrent is the concurrency. requiredResource.cpus and requiredResource.memoryInMb are the number of CPU cores and the memory size in MB, respectively. errorLimit.record is the threshold for the number of error records. sqlTimeout and noFlowTimeout are the SQL timeout and no-flow timeout in minutes, respectively. timeZone is the runtime time zone. Objects are recursively merged by key, arrays are replaced as a whole, and null is ignored. Serialize only the keys to be modified. The complete model may bring in default values.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;speed&quot;:{&quot;concurrent&quot;:5}}</para>
            /// </summary>
            [NameInMap("Settings")]
            [Validation(Required=false)]
            public string Settings { get; set; }

            /// <summary>
            /// <para>Specifies whether to submit the task. If this parameter is omitted or set to false, configuration changes only save the draft, and pure directory changes only move the task. If this parameter is set to true, the system validates and submits the draft first, and then performs the directory move in the current request. For dual-environment projects, you must still publish the task separately.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Submit")]
            [Validation(Required=false)]
            public bool? Submit { get; set; }

        }

    }

}
