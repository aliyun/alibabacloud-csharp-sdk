// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetFileResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the file.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetFileResponseBodyData Data { get; set; }
        public class GetFileResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The basic information about the file.</para>
            /// </summary>
            [NameInMap("File")]
            [Validation(Required=false)]
            public GetFileResponseBodyDataFile File { get; set; }
            public class GetFileResponseBodyDataFile : TeaModel {
                /// <summary>
                /// <para>The advanced settings of the node.</para>
                /// <para>This parameter corresponds to the Advanced Settings section in the right-side navigation bar of the editing page for an EMR data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                /// <remarks>
                /// <para>Advanced parameters are not supported for EMR Shell nodes.</para>
                /// </remarks>
                /// <para>For more information about the advanced metric description for different EMR nodes, see <a href="https://help.aliyun.com/document_detail/473077.html">Develop EMR nodes</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;priority&quot;:&quot;1&quot;,&quot;ENABLE_SPARKSQL_JDBC&quot;:false,&quot;FLOW_SKIP_SQL_ANALYZE&quot;:false,&quot;queue&quot;:&quot;default&quot;}</para>
                /// </summary>
                [NameInMap("AdvancedSettings")]
                [Validation(Required=false)]
                public string AdvancedSettings { get; set; }

                /// <summary>
                /// <para>Indicates whether the automatic parsing feature is enabled for the file. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: The system automatically parses the code in the file.</description></item>
                /// <item><description>false: The system does not automatically parse the code in the file.</description></item>
                /// </list>
                /// <para>This parameter corresponds to the Code Parsing setting when you select Same Cycle for Scheduling Dependencies in the Scheduling Configuration section of a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("AutoParsing")]
                [Validation(Required=false)]
                public bool? AutoParsing { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> The ID of the workflow to which the file belongs. Use the BusinessId parameter instead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000001</para>
                /// </summary>
                [NameInMap("BizId")]
                [Validation(Required=false)]
                [Obsolete]
                public long? BizId { get; set; }

                /// <summary>
                /// <para>The ID of the workflow to which the file belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000001</para>
                /// </summary>
                [NameInMap("BusinessId")]
                [Validation(Required=false)]
                public long? BusinessId { get; set; }

                /// <summary>
                /// <para>The current commit status of the file. A value of 0 indicates that the latest code is not committed. A value of 1 indicates that the latest code is committed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("CommitStatus")]
                [Validation(Required=false)]
                public int? CommitStatus { get; set; }

                /// <summary>
                /// <para>The name of the data source used when the node corresponding to the file is executed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps_source</para>
                /// </summary>
                [NameInMap("ConnectionName")]
                [Validation(Required=false)]
                public string ConnectionName { get; set; }

                /// <summary>
                /// <para>The code in the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SHOW TABLES;</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The timestamp when the file was created. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1593879116000</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The Alibaba Cloud user ID of the user who created the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>424732****</para>
                /// </summary>
                [NameInMap("CreateUser")]
                [Validation(Required=false)]
                public string CreateUser { get; set; }

                /// <summary>
                /// <para>The latest committed version number of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("CurrentVersion")]
                [Validation(Required=false)]
                public int? CurrentVersion { get; set; }

                /// <summary>
                /// <para>The deletion status of the file. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>NORMAL: Not deleted.</description></item>
                /// <item><description>RECYCLE_BIN: In the recycle bin.</description></item>
                /// <item><description>DELETED: Deleted.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>RECYCLE</para>
                /// </summary>
                [NameInMap("DeletedStatus")]
                [Validation(Required=false)]
                public string DeletedStatus { get; set; }

                /// <summary>
                /// <para>The description of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>My first DataWorks file</para>
                /// </summary>
                [NameInMap("FileDescription")]
                [Validation(Required=false)]
                public string FileDescription { get; set; }

                /// <summary>
                /// <para>The ID of the folder to which the file belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2735c2****</para>
                /// </summary>
                [NameInMap("FileFolderId")]
                [Validation(Required=false)]
                public string FileFolderId { get; set; }

                /// <summary>
                /// <para>The ID of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100000001</para>
                /// </summary>
                [NameInMap("FileId")]
                [Validation(Required=false)]
                public long? FileId { get; set; }

                /// <summary>
                /// <para>The name of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ods_user_info_d</para>
                /// </summary>
                [NameInMap("FileName")]
                [Validation(Required=false)]
                public string FileName { get; set; }

                /// <summary>
                /// <para>The code type of the file. Different file types use different code. For more information, see <a href="https://help.aliyun.com/document_detail/600169.html">DataWorks node types</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("FileType")]
                [Validation(Required=false)]
                public int? FileType { get; set; }

                /// <summary>
                /// <para>Indicates whether the resource file needs to be uploaded to MaxCompute.
                /// This parameter is required only when the file is a MaxCompute resource file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsMaxCompute")]
                [Validation(Required=false)]
                public bool? IsMaxCompute { get; set; }

                /// <summary>
                /// <para>The timestamp when the file was last edited. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1593879116000</para>
                /// </summary>
                [NameInMap("LastEditTime")]
                [Validation(Required=false)]
                public long? LastEditTime { get; set; }

                /// <summary>
                /// <para>The Alibaba Cloud user ID of the user who last edited the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>424732****</para>
                /// </summary>
                [NameInMap("LastEditUser")]
                [Validation(Required=false)]
                public string LastEditUser { get; set; }

                /// <summary>
                /// <para>The ID of the scheduling node generated in the scheduling system after the file is committed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300001</para>
                /// </summary>
                [NameInMap("NodeId")]
                [Validation(Required=false)]
                public long? NodeId { get; set; }

                /// <summary>
                /// <para>The Alibaba Cloud user ID of the file owner.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7775674356****</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The ID of the combo node file to which the current file belongs, if the current file is an internal file of a combo node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>-1</para>
                /// </summary>
                [NameInMap("ParentId")]
                [Validation(Required=false)]
                public long? ParentId { get; set; }

                /// <summary>
                /// <para>The functional module to which the file belongs. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>NORMAL: Data development.</description></item>
                /// <item><description>MANUAL: Manually triggered node.</description></item>
                /// <item><description>MANUAL_BIZ: Manually triggered workflow.</description></item>
                /// <item><description>SKIP: Dry-run scheduling in data development.</description></item>
                /// <item><description>ADHOCQUERY: Ad hoc query.</description></item>
                /// <item><description>COMPONENT: Component management.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>NORMAL</para>
                /// </summary>
                [NameInMap("UseType")]
                [Validation(Required=false)]
                public string UseType { get; set; }

            }

            /// <summary>
            /// <para>The scheduling configurations of the file.</para>
            /// </summary>
            [NameInMap("NodeConfiguration")]
            [Validation(Required=false)]
            public GetFileResponseBodyDataNodeConfiguration NodeConfiguration { get; set; }
            public class GetFileResponseBodyDataNodeConfiguration : TeaModel {
                /// <summary>
                /// <para>Indicates whether the scheduling configurations take effect immediately after the node is published.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("ApplyScheduleImmediately")]
                [Validation(Required=false)]
                public string ApplyScheduleImmediately { get; set; }

                /// <summary>
                /// <para>The interval between automatic reruns after an error occurs. Unit: milliseconds.</para>
                /// <para>This parameter corresponds to the Rerun Interval setting in the Auto Rerun upon Error section of the Scheduling Configuration tab for a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.
                /// The time unit for the Rerun Interval setting in the console is minutes. Convert the time unit when you call the operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120000</para>
                /// </summary>
                [NameInMap("AutoRerunIntervalMillis")]
                [Validation(Required=false)]
                public int? AutoRerunIntervalMillis { get; set; }

                /// <summary>
                /// <para>The number of automatic reruns after an error occurs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("AutoRerunTimes")]
                [Validation(Required=false)]
                public int? AutoRerunTimes { get; set; }

                /// <summary>
                /// <para>The cron expression for the timed scheduling of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>00 05 00 * * ?</para>
                /// </summary>
                [NameInMap("CronExpress")]
                [Validation(Required=false)]
                public string CronExpress { get; set; }

                /// <summary>
                /// <para>The type of the scheduling cycle. Valid values: NOT_DAY (minute and hour) and DAY (day, week, and month).</para>
                /// <para>This parameter corresponds to the Scheduling Cycle setting in the Schedule section of the Scheduling Configuration tab for a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DAY</para>
                /// </summary>
                [NameInMap("CycleType")]
                [Validation(Required=false)]
                public string CycleType { get; set; }

                /// <summary>
                /// <para>When the parameter settings for DependentType are USER_DEFINE, this parameter is used to specify the Settings for the node IDs on which the current file depends. Separate multiple node IDs with commas (,).</para>
                /// <para>This parameter corresponds to the configuration when you select the previous epoch for Scheduling Dependencies and then select Other Nodes for the dependent item of a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5,10,15,20</para>
                /// </summary>
                [NameInMap("DependentNodeIdList")]
                [Validation(Required=false)]
                public string DependentNodeIdList { get; set; }

                /// <summary>
                /// <para>The dependency on the previous cycle. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>SELF: The node depends on itself.</description></item>
                /// <item><description>CHILD: The node depends on its level-1 child nodes.</description></item>
                /// <item><description>USER_DEFINE: The node depends on other nodes.</description></item>
                /// <item><description>NONE: The node does not depend on the previous cycle.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>USER_DEFINE</para>
                /// </summary>
                [NameInMap("DependentType")]
                [Validation(Required=false)]
                public string DependentType { get; set; }

                /// <summary>
                /// <para>The timestamp when automatic scheduling stops. Unit: milliseconds.</para>
                /// <para>This parameter corresponds to the end time in the Effective Date setting in the Schedule section of the Scheduling Configuration tab for a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4155787800000</para>
                /// </summary>
                [NameInMap("EndEffectDate")]
                [Validation(Required=false)]
                public long? EndEffectDate { get; set; }

                /// <summary>
                /// <para>Indicates whether to skip the dry-run property of upstream nodes in the previous cycle.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IgnoreParentSkipRunningProperty")]
                [Validation(Required=false)]
                public string IgnoreParentSkipRunningProperty { get; set; }

                /// <summary>
                /// <para>The ID of the custom image.</para>
                /// 
                /// <b>Example:</b>
                /// <para>m-bp1h4b5a8ogkbll2f3tr</para>
                /// </summary>
                [NameInMap("ImageId")]
                [Validation(Required=false)]
                public string ImageId { get; set; }

                /// <summary>
                /// <para>The output information of the upstream files on which the file depends.</para>
                /// </summary>
                [NameInMap("InputList")]
                [Validation(Required=false)]
                public List<GetFileResponseBodyDataNodeConfigurationInputList> InputList { get; set; }
                public class GetFileResponseBodyDataNodeConfigurationInputList : TeaModel {
                    /// <summary>
                    /// <para>The output name of the upstream file on which the file depends.</para>
                    /// <para>This parameter corresponds to the Parent Node Output Name setting when you select Same Cycle for Scheduling Dependencies of a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>project.001_out</para>
                    /// </summary>
                    [NameInMap("Input")]
                    [Validation(Required=false)]
                    public string Input { get; set; }

                    /// <summary>
                    /// <para>The method used to configure the dependencies of the file. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>MANUAL: Manual configuration.</description></item>
                    /// <item><description>AUTO: Automatic parsing.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>MANUAL</para>
                    /// </summary>
                    [NameInMap("ParseType")]
                    [Validation(Required=false)]
                    public string ParseType { get; set; }

                }

                /// <summary>
                /// <para>The returned result.</para>
                /// </summary>
                [NameInMap("InputParameters")]
                [Validation(Required=false)]
                public List<GetFileResponseBodyDataNodeConfigurationInputParameters> InputParameters { get; set; }
                public class GetFileResponseBodyDataNodeConfigurationInputParameters : TeaModel {
                    /// <summary>
                    /// <para>The name of the input parameter in the node context. You can reference this parameter in the code by using the ${...} format.</para>
                    /// <para>This parameter corresponds to the Parameter Name setting in the Input Parameters of Current Node section of the Node Context tab for a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>input</para>
                    /// </summary>
                    [NameInMap("ParameterName")]
                    [Validation(Required=false)]
                    public string ParameterName { get; set; }

                    /// <summary>
                    /// <para>The value source of the input parameter in the node context.</para>
                    /// <para>This parameter corresponds to the Value Source setting in the Input Parameters of Current Node section of the Node Context tab for a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>project_001.parent_node:outputs</para>
                    /// </summary>
                    [NameInMap("ValueSource")]
                    [Validation(Required=false)]
                    public string ValueSource { get; set; }

                }

                /// <summary>
                /// <para>The output information of the file.</para>
                /// </summary>
                [NameInMap("OutputList")]
                [Validation(Required=false)]
                public List<GetFileResponseBodyDataNodeConfigurationOutputList> OutputList { get; set; }
                public class GetFileResponseBodyDataNodeConfigurationOutputList : TeaModel {
                    /// <summary>
                    /// <para>The output name of the file.</para>
                    /// <para>This parameter corresponds to the value in the Output Name of Current Node column when you select Same Cycle for Scheduling Dependencies of a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dw_project.002_out</para>
                    /// </summary>
                    [NameInMap("Output")]
                    [Validation(Required=false)]
                    public string Output { get; set; }

                    /// <summary>
                    /// <para>The output value of the file.</para>
                    /// <para>This parameter corresponds to the value in the Output Table of Current Node column when you select Same Cycle for Scheduling Dependencies of a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ods_user_info_d</para>
                    /// </summary>
                    [NameInMap("RefTableName")]
                    [Validation(Required=false)]
                    public string RefTableName { get; set; }

                }

                /// <summary>
                /// <para>The returned result.</para>
                /// </summary>
                [NameInMap("OutputParameters")]
                [Validation(Required=false)]
                public List<GetFileResponseBodyDataNodeConfigurationOutputParameters> OutputParameters { get; set; }
                public class GetFileResponseBodyDataNodeConfigurationOutputParameters : TeaModel {
                    /// <summary>
                    /// <para>The description of the output parameter in the node context.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>It&quot;s a context output parameter.</para>
                    /// </summary>
                    [NameInMap("Description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The name of the output parameter in the node context.</para>
                    /// <para>This parameter corresponds to the Parameter Name setting in the Output Parameters of Current Node section of the Node Context tab for a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>output</para>
                    /// </summary>
                    [NameInMap("ParameterName")]
                    [Validation(Required=false)]
                    public string ParameterName { get; set; }

                    /// <summary>
                    /// <para>The type of the expression for the output parameter in the node context. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>1: Constant.</description></item>
                    /// <item><description>2: Variable.</description></item>
                    /// <item><description>3: Pass-through variable of a parameter node.</description></item>
                    /// </list>
                    /// <para>This parameter corresponds to the Type setting in the Output Parameters of Current Node section of the Node Context tab for a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                    /// <summary>
                    /// <para>The expression of the output parameter in the node context.</para>
                    /// <para>This parameter corresponds to the Value setting in the Output Parameters of Current Node section of the Node Context tab for a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>${bizdate}</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                /// <summary>
                /// <para>The scheduling parameters.</para>
                /// <para>This parameter corresponds to the Parameters section of the Scheduling Configuration tab for a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>. For more information, see <a href="https://help.aliyun.com/document_detail/137548.html">Configure scheduling parameters</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>a=x b=y</para>
                /// </summary>
                [NameInMap("ParaValue")]
                [Validation(Required=false)]
                public string ParaValue { get; set; }

                /// <summary>
                /// <para>The rerun policy. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>ALL_ALLOWED: The node can be rerun after it succeeds or fails.</description></item>
                /// <item><description>FAILURE_ALLOWED: The node cannot be rerun after it succeeds, but can be rerun after it fails.</description></item>
                /// <item><description>ALL_DENIED: The node cannot be rerun regardless of whether it succeeds or fails.</description></item>
                /// </list>
                /// <para>This parameter corresponds to the Rerun parameter in the Schedule section of the Scheduling Configuration tab for a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ALL_ALLOWED</para>
                /// </summary>
                [NameInMap("RerunMode")]
                [Validation(Required=false)]
                public string RerunMode { get; set; }

                /// <summary>
                /// <para>The resource group used when the node is executed after the file is published as a node. You can call the <a href="https://help.aliyun.com/document_detail/173913.html">ListResourceGroups</a> operation to query the available resource groups in the workspace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>375827434852437</para>
                /// </summary>
                [NameInMap("ResourceGroupId")]
                [Validation(Required=false)]
                public long? ResourceGroupId { get; set; }

                /// <summary>
                /// <para>The scheduling type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>NORMAL: Regular scheduling node.</description></item>
                /// <item><description>MANUAL: Manually triggered node. It is not triggered by routine scheduling and corresponds to a node in a manually triggered workflow.</description></item>
                /// <item><description>PAUSE: Paused node.</description></item>
                /// <item><description>SKIP: Dry-run node. It is triggered by routine scheduling, but its status is directly set to successful when the scheduling is started.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>NORMAL</para>
                /// </summary>
                [NameInMap("SchedulerType")]
                [Validation(Required=false)]
                public string SchedulerType { get; set; }

                /// <summary>
                /// <para>The timestamp when automatic scheduling starts. Unit: milliseconds.</para>
                /// <para>This parameter corresponds to the start time in the Effective Date setting in the Schedule section of the Scheduling Configuration tab for a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>936923400000</para>
                /// </summary>
                [NameInMap("StartEffectDate")]
                [Validation(Required=false)]
                public long? StartEffectDate { get; set; }

                /// <summary>
                /// <para>Indicates whether the node starts immediately after it is published.</para>
                /// <para>This parameter corresponds to the Startup Method setting in the Schedule section of the Configuration tab for an EMR Spark Streaming or EMR Streaming SQL data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("StartImmediately")]
                [Validation(Required=false)]
                public bool? StartImmediately { get; set; }

                /// <summary>
                /// <para>Indicates whether scheduling is paused. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Scheduling is paused.</description></item>
                /// <item><description>false: Scheduling is not paused.</description></item>
                /// </list>
                /// <para>This parameter corresponds to the Pause Scheduling setting in the Schedule section of the Scheduling Configuration tab for a data development node in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Stop")]
                [Validation(Required=false)]
                public bool? Stop { get; set; }

                /// <summary>
                /// <para>The timeout definition in the scheduling configurations.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Timeout")]
                [Validation(Required=false)]
                public int? Timeout { get; set; }

            }

            /// <summary>
            /// <para>The resource download URL.</para>
            /// </summary>
            [NameInMap("ResourceDownloadLink")]
            [Validation(Required=false)]
            public GetFileResponseBodyDataResourceDownloadLink ResourceDownloadLink { get; set; }
            public class GetFileResponseBodyDataResourceDownloadLink : TeaModel {
                /// <summary>
                /// <para>The link to the resource download URL.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://xx">http://xx</a></para>
                /// </summary>
                [NameInMap("downloadLink")]
                [Validation(Required=false)]
                public string DownloadLink { get; set; }

            }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid.Tenant.ConnectionNotExists</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The connection does not exist.</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The request ID. You can use the ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0000-ABCD-EFG****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The call was successful.</description></item>
        /// <item><description>false: The call failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
