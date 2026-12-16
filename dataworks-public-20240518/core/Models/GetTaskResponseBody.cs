// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID, which is used to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22C97E95-F023-56B5-8852-B1A77A17XXXX</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The detailed information about the task.</para>
        /// </summary>
        [NameInMap("Task")]
        [Validation(Required=false)]
        public GetTaskResponseBodyTask Task { get; set; }
        public class GetTaskResponseBodyTask : TeaModel {
            /// <summary>
            /// <para>The baseline ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234</para>
            /// </summary>
            [NameInMap("BaselineId")]
            [Validation(Required=false)]
            public long? BaselineId { get; set; }

            /// <summary>
            /// <para>The creation time of the scheduled task. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1710239005403</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The account ID of the user who created the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("CreateUser")]
            [Validation(Required=false)]
            public string CreateUser { get; set; }

            /// <summary>
            /// <para>The associated data source information.</para>
            /// </summary>
            [NameInMap("DataSource")]
            [Validation(Required=false)]
            public GetTaskResponseBodyTaskDataSource DataSource { get; set; }
            public class GetTaskResponseBodyTaskDataSource : TeaModel {
                /// <summary>
                /// <para>The name of the data source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mysql_test</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The dependency information.</para>
            /// </summary>
            [NameInMap("Dependencies")]
            [Validation(Required=false)]
            public List<GetTaskResponseBodyTaskDependencies> Dependencies { get; set; }
            public class GetTaskResponseBodyTaskDependencies : TeaModel {
                /// <summary>
                /// <para>The dependency type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>CrossCycleDependsOnChildren: Cross-cycle dependency on first-level child nodes.</description></item>
                /// <item><description>CrossCycleDependsOnSelf: Cross-cycle dependency on the node itself.</description></item>
                /// <item><description>CrossCycleDependsOnOtherNode: Cross-cycle dependency on other nodes.</description></item>
                /// <item><description>Normal: Same-cycle dependency.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Normal</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The output identifier of the upstream task. This field is returned when the dependency type is <c>Normal</c> and the input content is specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pre.odps_sql_demo_0</para>
                /// </summary>
                [NameInMap("UpstreamOutput")]
                [Validation(Required=false)]
                public string UpstreamOutput { get; set; }

                /// <summary>
                /// <para>The ID of the upstream task. This field is returned when the dependency type is <c>CrossCycleDependsOnOtherNode</c> or <c>Normal</c> and the input content is not specified. This field is not returned in other cases.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234</para>
                /// </summary>
                [NameInMap("UpstreamTaskId")]
                [Validation(Required=false)]
                public string UpstreamTaskId { get; set; }

            }

            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The project environment. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Prod: production</description></item>
            /// <item><description>Dev: development</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Prod</para>
            /// </summary>
            [NameInMap("EnvType")]
            [Validation(Required=false)]
            public string EnvType { get; set; }

            /// <summary>
            /// <para>The unique identifier of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The input information.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>false</c>
            /// </summary>
            [NameInMap("Inputs")]
            [Validation(Required=false)]
            public GetTaskResponseBodyTaskInputs Inputs { get; set; }
            public class GetTaskResponseBodyTaskInputs : TeaModel {
                /// <summary>
                /// <para>The list of variable definitions.</para>
                /// </summary>
                [NameInMap("Variables")]
                [Validation(Required=false)]
                public List<GetTaskResponseBodyTaskInputsVariables> Variables { get; set; }
                public class GetTaskResponseBodyTaskInputsVariables : TeaModel {
                    /// <summary>
                    /// <para>The name of the variable.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>key1</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>Constant: Constant.</description></item>
                    /// <item><description>PassThrough: Parameter node output.</description></item>
                    /// <item><description>System: Variable.</description></item>
                    /// <item><description>NodeOutput: Script output.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Constant</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                    /// <summary>
                    /// <para>The value of the variable.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Value1</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

            }

            /// <summary>
            /// <para>The instance generation mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>T+1: Generated on the next day.</description></item>
            /// <item><description>Immediately: Generated immediately.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>T+1</para>
            /// </summary>
            [NameInMap("InstanceMode")]
            [Validation(Required=false)]
            public string InstanceMode { get; set; }

            /// <summary>
            /// <para>The last update time of the scheduled task. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1710239005403</para>
            /// </summary>
            [NameInMap("ModifyTime")]
            [Validation(Required=false)]
            public long? ModifyTime { get; set; }

            /// <summary>
            /// <para>The account ID of the user who updated the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("ModifyUser")]
            [Validation(Required=false)]
            public string ModifyUser { get; set; }

            /// <summary>
            /// <para>The name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SQL node</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The output information.</para>
            /// </summary>
            [NameInMap("Outputs")]
            [Validation(Required=false)]
            public GetTaskResponseBodyTaskOutputs Outputs { get; set; }
            public class GetTaskResponseBodyTaskOutputs : TeaModel {
                /// <summary>
                /// <para>The list of task output definitions.</para>
                /// </summary>
                [NameInMap("TaskOutputs")]
                [Validation(Required=false)]
                public List<GetTaskResponseBodyTaskOutputsTaskOutputs> TaskOutputs { get; set; }
                public class GetTaskResponseBodyTaskOutputsTaskOutputs : TeaModel {
                    /// <summary>
                    /// <para>The output identifier.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>pre.odps_sql_demo_0</para>
                    /// </summary>
                    [NameInMap("Output")]
                    [Validation(Required=false)]
                    public string Output { get; set; }

                }

                /// <summary>
                /// <para>The list of variable definitions.</para>
                /// </summary>
                [NameInMap("Variables")]
                [Validation(Required=false)]
                public List<GetTaskResponseBodyTaskOutputsVariables> Variables { get; set; }
                public class GetTaskResponseBodyTaskOutputsVariables : TeaModel {
                    /// <summary>
                    /// <para>The name of the variable.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>key1</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>Constant: Constant.</description></item>
                    /// <item><description>PassThrough: Parameter node output.</description></item>
                    /// <item><description>System: Variable.</description></item>
                    /// <item><description>NodeOutput: Script output.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Constant</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                    /// <summary>
                    /// <para>The value of the variable.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>value1</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

            }

            /// <summary>
            /// <para>The account ID of the task owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("Owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The task priority. Valid values: 1 to 8. A larger value indicates a higher priority. Default value: 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Priority")]
            [Validation(Required=false)]
            public int? Priority { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The project environment. <b>[Deprecated]</b> Use EnvType instead. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Prod: production</description></item>
            /// <item><description>Dev: development</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Prod</para>
            /// </summary>
            [NameInMap("ProjectEnv")]
            [Validation(Required=false)]
            [Obsolete]
            public string ProjectEnv { get; set; }

            /// <summary>
            /// <para>The ID of the DataWorks workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public long? ProjectId { get; set; }

            /// <summary>
            /// <para>The retry time interval, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("RerunInterval")]
            [Validation(Required=false)]
            public int? RerunInterval { get; set; }

            /// <summary>
            /// <para>The configuration that specifies whether the task can be rerun. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>AllDenied: The task cannot be rerun regardless of whether it succeeds or fails.</description></item>
            /// <item><description>FailureAllowed: The task can be rerun only when it fails.</description></item>
            /// <item><description>AllAllowed: The task can be rerun regardless of whether it succeeds or fails.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AllAllowed</para>
            /// </summary>
            [NameInMap("RerunMode")]
            [Validation(Required=false)]
            public string RerunMode { get; set; }

            /// <summary>
            /// <para>The number of retries. This parameter takes effect only when the task is configured to allow reruns.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("RerunTimes")]
            [Validation(Required=false)]
            public int? RerunTimes { get; set; }

            /// <summary>
            /// <para>The runtime environment configuration, such as resource group information.</para>
            /// </summary>
            [NameInMap("RuntimeResource")]
            [Validation(Required=false)]
            public GetTaskResponseBodyTaskRuntimeResource RuntimeResource { get; set; }
            public class GetTaskResponseBodyTaskRuntimeResource : TeaModel {
                /// <summary>
                /// <para>The compute unit (CU) consumption configured for task execution.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.25</para>
                /// </summary>
                [NameInMap("Cu")]
                [Validation(Required=false)]
                public string Cu { get; set; }

                /// <summary>
                /// <para>The ID of the image configured for task execution.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-xxxxxx</para>
                /// </summary>
                [NameInMap("Image")]
                [Validation(Required=false)]
                public string Image { get; set; }

                /// <summary>
                /// <para>The identifier of the scheduling resource group configured for task execution.</para>
                /// 
                /// <b>Example:</b>
                /// <para>S_res_group_524258031846018_1684XXXXXXXXX</para>
                /// </summary>
                [NameInMap("ResourceGroupId")]
                [Validation(Required=false)]
                public string ResourceGroupId { get; set; }

            }

            /// <summary>
            /// <para>The script information.</para>
            /// </summary>
            [NameInMap("Script")]
            [Validation(Required=false)]
            public GetTaskResponseBodyTaskScript Script { get; set; }
            public class GetTaskResponseBodyTaskScript : TeaModel {
                /// <summary>
                /// <para>The script content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>echo &quot;helloWorld&quot;</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The list of script parameters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>para1=$bizdate</para>
                /// </summary>
                [NameInMap("Parameters")]
                [Validation(Required=false)]
                public string Parameters { get; set; }

            }

            /// <summary>
            /// <para>The nested configuration for complex tasks, such as loop nodes.</para>
            /// </summary>
            [NameInMap("SubTasks")]
            [Validation(Required=false)]
            public GetTaskResponseBodyTaskSubTasks SubTasks { get; set; }
            public class GetTaskResponseBodyTaskSubTasks : TeaModel {
                /// <summary>
                /// <para>The list of subtasks.</para>
                /// </summary>
                [NameInMap("SubTasks")]
                [Validation(Required=false)]
                public List<GetTaskResponseBodyTaskSubTasksSubTasks> SubTasks { get; set; }
                public class GetTaskResponseBodyTaskSubTasksSubTasks : TeaModel {
                    /// <summary>
                    /// <para>The baseline ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>12345</para>
                    /// </summary>
                    [NameInMap("BaselineId")]
                    [Validation(Required=false)]
                    public long? BaselineId { get; set; }

                    /// <summary>
                    /// <para>The creation time. The value is a 13-digit number, such as <c>1710239005403</c>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1710239005403</para>
                    /// </summary>
                    [NameInMap("CreateTime")]
                    [Validation(Required=false)]
                    public long? CreateTime { get; set; }

                    /// <summary>
                    /// <para>The account ID of the user who created the task.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1000</para>
                    /// </summary>
                    [NameInMap("CreateUser")]
                    [Validation(Required=false)]
                    public string CreateUser { get; set; }

                    /// <summary>
                    /// <para>The associated data source information.</para>
                    /// </summary>
                    [NameInMap("DataSource")]
                    [Validation(Required=false)]
                    public GetTaskResponseBodyTaskSubTasksSubTasksDataSource DataSource { get; set; }
                    public class GetTaskResponseBodyTaskSubTasksSubTasksDataSource : TeaModel {
                        /// <summary>
                        /// <para>The name of the data source.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>mysql_test</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                    }

                    /// <summary>
                    /// <para>The description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>test</para>
                    /// </summary>
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The project environment. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>Prod: production</description></item>
                    /// <item><description>Dev: development</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Prod</para>
                    /// </summary>
                    [NameInMap("EnvType")]
                    [Validation(Required=false)]
                    public string EnvType { get; set; }

                    /// <summary>
                    /// <para>The unique identifier of the task.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1234</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public long? Id { get; set; }

                    /// <summary>
                    /// <para>The update time. The value is a 13-digit number, such as <c>1710239005403</c>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1710239005403</para>
                    /// </summary>
                    [NameInMap("ModifyTime")]
                    [Validation(Required=false)]
                    public long? ModifyTime { get; set; }

                    /// <summary>
                    /// <para>The account ID of the user who updated the task.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1000</para>
                    /// </summary>
                    [NameInMap("ModifyUser")]
                    [Validation(Required=false)]
                    public string ModifyUser { get; set; }

                    /// <summary>
                    /// <para>The name of the task.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SQL node</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The account ID of the task owner.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1000</para>
                    /// </summary>
                    [NameInMap("Owner")]
                    [Validation(Required=false)]
                    public string Owner { get; set; }

                    /// <summary>
                    /// <para>The task priority. Valid values: 1 to 8. A larger value indicates a higher priority. Default value: 1.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Priority")]
                    [Validation(Required=false)]
                    public int? Priority { get; set; }

                    /// <term><b>Obsolete</b></term>
                    /// 
                    /// <summary>
                    /// <para>The project environment. <b>[Deprecated]</b> Use EnvType instead. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>Prod: production</description></item>
                    /// <item><description>Dev: development</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Prod</para>
                    /// </summary>
                    [NameInMap("ProjectEnv")]
                    [Validation(Required=false)]
                    [Obsolete]
                    public string ProjectEnv { get; set; }

                    /// <summary>
                    /// <para>The ID of the DataWorks workspace.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("ProjectId")]
                    [Validation(Required=false)]
                    public long? ProjectId { get; set; }

                    /// <summary>
                    /// <para>The retry time interval in seconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>180</para>
                    /// </summary>
                    [NameInMap("RerunInterval")]
                    [Validation(Required=false)]
                    public int? RerunInterval { get; set; }

                    /// <summary>
                    /// <para>The configuration that specifies whether the task can be rerun. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>AllDenied: The task cannot be rerun regardless of whether it succeeds or fails.</description></item>
                    /// <item><description>FailureAllowed: The task can be rerun only when it fails.</description></item>
                    /// <item><description>AllAllowed: The task can be rerun regardless of whether it succeeds or fails.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>AllAllowed</para>
                    /// </summary>
                    [NameInMap("RerunMode")]
                    [Validation(Required=false)]
                    public string RerunMode { get; set; }

                    /// <summary>
                    /// <para>The number of retries. This parameter takes effect only when the task is configured to allow reruns.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("RerunTimes")]
                    [Validation(Required=false)]
                    public int? RerunTimes { get; set; }

                    /// <summary>
                    /// <para>The runtime environment configuration, such as resource group information.</para>
                    /// </summary>
                    [NameInMap("RuntimeResource")]
                    [Validation(Required=false)]
                    public GetTaskResponseBodyTaskSubTasksSubTasksRuntimeResource RuntimeResource { get; set; }
                    public class GetTaskResponseBodyTaskSubTasksSubTasksRuntimeResource : TeaModel {
                        /// <summary>
                        /// <para>The compute unit (CU) consumption configured for task execution.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0.25</para>
                        /// </summary>
                        [NameInMap("Cu")]
                        [Validation(Required=false)]
                        public string Cu { get; set; }

                        /// <summary>
                        /// <para>The ID of the image configured for task execution.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>i-xxxxxx</para>
                        /// </summary>
                        [NameInMap("Image")]
                        [Validation(Required=false)]
                        public string Image { get; set; }

                        /// <summary>
                        /// <para>The identifier of the scheduling resource group configured for task execution.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>S_res_group_524258031846018_1684XXXXXXXXX</para>
                        /// </summary>
                        [NameInMap("ResourceGroupId")]
                        [Validation(Required=false)]
                        public string ResourceGroupId { get; set; }

                    }

                    /// <summary>
                    /// <para>The task execution timeout period, in seconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3600</para>
                    /// </summary>
                    [NameInMap("Timeout")]
                    [Validation(Required=false)]
                    public int? Timeout { get; set; }

                    /// <summary>
                    /// <para>The task trigger method.</para>
                    /// </summary>
                    [NameInMap("Trigger")]
                    [Validation(Required=false)]
                    public GetTaskResponseBodyTaskSubTasksSubTasksTrigger Trigger { get; set; }
                    public class GetTaskResponseBodyTaskSubTasksSubTasksTrigger : TeaModel {
                        /// <summary>
                        /// <para>The cron expression. This parameter takes effect only when Type is set to Scheduler.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>00 00 00 * * ?</para>
                        /// </summary>
                        [NameInMap("Cron")]
                        [Validation(Required=false)]
                        public string Cron { get; set; }

                        /// <summary>
                        /// <para>The expiration time of the cycle trigger. This parameter takes effect only when Type is set to Scheduler.</para>
                        /// <para>The format is <c>yyyy-MM-dd HH:mm:ss</c>, such as <c>9999-01-01 00:00:00</c>. The example does not include a time zone identifier.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>9999-01-01 00:00:00</para>
                        /// </summary>
                        [NameInMap("EndTime")]
                        [Validation(Required=false)]
                        public string EndTime { get; set; }

                        /// <summary>
                        /// <para>The running mode when triggered. This parameter takes effect only when Type is set to Scheduler. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>Pause: Paused.</description></item>
                        /// <item><description>Skip: Dry run.</description></item>
                        /// <item><description>Normal: Normal execution.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Normal</para>
                        /// </summary>
                        [NameInMap("Recurrence")]
                        [Validation(Required=false)]
                        public string Recurrence { get; set; }

                        /// <summary>
                        /// <para>The time when periodic triggering starts. This parameter applies only when <c>Type</c> is set to <c>Scheduler</c>.</para>
                        /// <para>The format is <c>yyyy-MM-dd HH:mm:ss</c>, such as <c>1970-01-01 00:00:00</c>. This example does not include a time zone identifier.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1970-01-01 00:00:00</para>
                        /// </summary>
                        [NameInMap("StartTime")]
                        [Validation(Required=false)]
                        public string StartTime { get; set; }

                        /// <summary>
                        /// <para>The trigger type. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>Scheduler: Triggered by a scheduling cycle.</description></item>
                        /// <item><description>Manual: Triggered manually.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Scheduler</para>
                        /// </summary>
                        [NameInMap("Type")]
                        [Validation(Required=false)]
                        public string Type { get; set; }

                    }

                    /// <summary>
                    /// <para>The task type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ODPS_SQL</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                    /// <summary>
                    /// <para>The ID of the workflow to which the task belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1234</para>
                    /// </summary>
                    [NameInMap("WorkflowId")]
                    [Validation(Required=false)]
                    public long? WorkflowId { get; set; }

                }

                /// <summary>
                /// <para>The subtask type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>DoWhile: do-while node</description></item>
                /// <item><description>Combined: combined node</description></item>
                /// <item><description>ForEach: for-each node</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Combined</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The list of node tags.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<GetTaskResponseBodyTaskTags> Tags { get; set; }
            public class GetTaskResponseBodyTaskTags : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>key1</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>value1</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The task execution timeout period, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3600</para>
            /// </summary>
            [NameInMap("Timeout")]
            [Validation(Required=false)]
            public int? Timeout { get; set; }

            /// <summary>
            /// <para>The task trigger method.</para>
            /// </summary>
            [NameInMap("Trigger")]
            [Validation(Required=false)]
            public GetTaskResponseBodyTaskTrigger Trigger { get; set; }
            public class GetTaskResponseBodyTaskTrigger : TeaModel {
                /// <summary>
                /// <para>The cron expression. This parameter takes effect only when Type is set to Scheduler.</para>
                /// 
                /// <b>Example:</b>
                /// <para>00 00 00 * * ?</para>
                /// </summary>
                [NameInMap("Cron")]
                [Validation(Required=false)]
                public string Cron { get; set; }

                /// <summary>
                /// <para>The expiration time of the cycle trigger. This parameter takes effect only when Type is set to Scheduler.</para>
                /// <para>The format is <c>yyyy-MM-dd HH:mm:ss</c>, such as <c>9999-01-01 00:00:00</c>. The example does not include a time zone identifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>9999-01-01 00:00:00</para>
                /// </summary>
                [NameInMap("EndTime")]
                [Validation(Required=false)]
                public string EndTime { get; set; }

                /// <summary>
                /// <para>The running mode when triggered. This parameter takes effect only when Type is set to Scheduler. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Pause: Paused.</description></item>
                /// <item><description>Skip: Dry run.</description></item>
                /// <item><description>Normal: Normal execution.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Normal</para>
                /// </summary>
                [NameInMap("Recurrence")]
                [Validation(Required=false)]
                public string Recurrence { get; set; }

                /// <summary>
                /// <para>The time when periodic triggering starts. This parameter applies only when <c>Type</c> is set to <c>Scheduler</c>.</para>
                /// <para>The format is <c>yyyy-MM-dd HH:mm:ss</c>, such as <c>1970-01-01 00:00:00</c>. This example does not include a time zone identifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1970-01-01 00:00:00</para>
                /// </summary>
                [NameInMap("StartTime")]
                [Validation(Required=false)]
                public string StartTime { get; set; }

                /// <summary>
                /// <para>The trigger type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Scheduler: Triggered by a scheduling cycle.</description></item>
                /// <item><description>Manual: Triggered manually.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Scheduler</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The task type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ODPS_SQL</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The workflow ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234</para>
            /// </summary>
            [NameInMap("WorkflowId")]
            [Validation(Required=false)]
            public long? WorkflowId { get; set; }

        }

    }

}
