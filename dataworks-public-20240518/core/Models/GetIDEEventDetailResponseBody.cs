// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetIDEEventDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The data snapshot when the extension point event is triggered.</para>
        /// <para>The valid fields in the data snapshot vary based on the message event type. For more information, refer to the field descriptions of each message event.</para>
        /// </summary>
        [NameInMap("EventDetail")]
        [Validation(Required=false)]
        public GetIDEEventDetailResponseBodyEventDetail EventDetail { get; set; }
        public class GetIDEEventDetailResponseBodyEventDetail : TeaModel {
            /// <summary>
            /// <para>The snapshot when a file is committed and deployed.</para>
            /// <para>This field is valid only when the Message type is IDE_FILE_SUBMIT_BEFORE or IDE_FILE_DEPLOY_BEFORE.</para>
            /// </summary>
            [NameInMap("CommittedFile")]
            [Validation(Required=false)]
            public GetIDEEventDetailResponseBodyEventDetailCommittedFile CommittedFile { get; set; }
            public class GetIDEEventDetailResponseBodyEventDetailCommittedFile : TeaModel {
                /// <summary>
                /// <para>The change type of the current file version. Valid values: CREATE, UPDATE, and DELETE.</para>
                /// 
                /// <b>Example:</b>
                /// <para>UPDATE</para>
                /// </summary>
                [NameInMap("ChangeType")]
                [Validation(Required=false)]
                public string ChangeType { get; set; }

                /// <summary>
                /// <para>The description of the current file version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Second version submission</para>
                /// </summary>
                [NameInMap("Comment")]
                [Validation(Required=false)]
                public string Comment { get; set; }

                /// <summary>
                /// <para>The ID of the Alibaba Cloud user who generated the current file version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7384234****</para>
                /// </summary>
                [NameInMap("Committor")]
                [Validation(Required=false)]
                public string Committor { get; set; }

                /// <summary>
                /// <para>The file code that generates the current file version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SHOW TABLES;</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The ID of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234123</para>
                /// </summary>
                [NameInMap("FileId")]
                [Validation(Required=false)]
                public long? FileId { get; set; }

                /// <summary>
                /// <para>The name of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hello_dataworks.sql</para>
                /// </summary>
                [NameInMap("FileName")]
                [Validation(Required=false)]
                public string FileName { get; set; }

                /// <summary>
                /// <para>The additional properties of the file.</para>
                /// </summary>
                [NameInMap("FilePropertyContent")]
                [Validation(Required=false)]
                public GetIDEEventDetailResponseBodyEventDetailCommittedFileFilePropertyContent FilePropertyContent { get; set; }
                public class GetIDEEventDetailResponseBodyEventDetailCommittedFileFilePropertyContent : TeaModel {
                    /// <summary>
                    /// <para>The ID of the workflow to which the file belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>74328</para>
                    /// </summary>
                    [NameInMap("BusinessId")]
                    [Validation(Required=false)]
                    public long? BusinessId { get; set; }

                    /// <summary>
                    /// <para>The latest version of the current file.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("CurrentVersion")]
                    [Validation(Required=false)]
                    public long? CurrentVersion { get; set; }

                    /// <summary>
                    /// <para>The unique identifier of the data source associated with the file.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>odps_source</para>
                    /// </summary>
                    [NameInMap("DataSourceName")]
                    [Validation(Required=false)]
                    public string DataSourceName { get; set; }

                    /// <summary>
                    /// <para>The ID of the folder to which the file belongs. You can call the <a href="https://help.aliyun.com/document_detail/173952.html">GetFolder</a> operation to query the file details by folder ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>aldurie78l2falure</para>
                    /// </summary>
                    [NameInMap("FolderId")]
                    [Validation(Required=false)]
                    public string FolderId { get; set; }

                    /// <summary>
                    /// <para>The owner of the file.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7384234****</para>
                    /// </summary>
                    [NameInMap("Owner")]
                    [Validation(Required=false)]
                    public string Owner { get; set; }

                    /// <summary>
                    /// <para>The node ID of the loop node or traversal node to which the file belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1234122</para>
                    /// </summary>
                    [NameInMap("ParentFileId")]
                    [Validation(Required=false)]
                    public long? ParentFileId { get; set; }

                }

                /// <summary>
                /// <para>The file type. The code varies based on the file type. For more information, see <a href="https://help.aliyun.com/document_detail/600169.html">DataWorks node collection</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("FileType")]
                [Validation(Required=false)]
                public long? FileType { get; set; }

                /// <summary>
                /// <para>The scheduling property configurations of the file.</para>
                /// </summary>
                [NameInMap("NodeConfiguration")]
                [Validation(Required=false)]
                public GetIDEEventDetailResponseBodyEventDetailCommittedFileNodeConfiguration NodeConfiguration { get; set; }
                public class GetIDEEventDetailResponseBodyEventDetailCommittedFileNodeConfiguration : TeaModel {
                    /// <summary>
                    /// <para>The interval for automatic reruns, in milliseconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>120000</para>
                    /// </summary>
                    [NameInMap("AutoRerunIntervalMillis")]
                    [Validation(Required=false)]
                    public long? AutoRerunIntervalMillis { get; set; }

                    /// <summary>
                    /// <para>The number of automatic reruns.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("AutoRerunTimes")]
                    [Validation(Required=false)]
                    public long? AutoRerunTimes { get; set; }

                    /// <summary>
                    /// <para>The cron expression for scheduling.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>00 05 00 * * ?</para>
                    /// </summary>
                    [NameInMap("CronExpress")]
                    [Validation(Required=false)]
                    public string CronExpress { get; set; }

                    /// <summary>
                    /// <para>The type of the scheduling cycle. Valid values: NOT_DAY (minute and hour) and DAY (day, week, and month).</para>
                    /// <para>This parameter corresponds to the &quot;Scheduling configuration &gt; Time attributes &gt; Scheduling cycle&quot; setting for data development tasks in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DAY</para>
                    /// </summary>
                    [NameInMap("CycleType")]
                    [Validation(Required=false)]
                    public string CycleType { get; set; }

                    /// <summary>
                    /// <para>The IDs of the nodes on which the current file depends. This parameter is used for the Settings of the specific node IDs on which the current file depends when the DependentType parameter settings are set to USER_DEFINE. Separate multiple node IDs with commas (,).</para>
                    /// <para>This parameter corresponds to the Settings in &quot;Scheduling Settings &gt; Scheduling dependencies &gt; Cross-epoch dependencies (formerly Previous epoch)&quot; for data development tasks in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a> when &quot;Other nodes&quot; is selected for the dependent item.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>5,10,15,20</para>
                    /// </summary>
                    [NameInMap("DependentNodeIdList")]
                    [Validation(Required=false)]
                    public string DependentNodeIdList { get; set; }

                    /// <summary>
                    /// <para>The method used to depend on the previous cycle. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>SELF: The dependent item is the current node.</description></item>
                    /// <item><description>CHILD: The dependent item is the first-level child node.</description></item>
                    /// <item><description>USER_DEFINE: The dependent item is another node.</description></item>
                    /// <item><description>NONE: No dependent item is selected, which means the node does not depend on the previous cycle.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>USER_DEFINE</para>
                    /// </summary>
                    [NameInMap("DependentType")]
                    [Validation(Required=false)]
                    public string DependentType { get; set; }

                    /// <summary>
                    /// <para>The output information of the upstream files on which the file depends.</para>
                    /// </summary>
                    [NameInMap("InputList")]
                    [Validation(Required=false)]
                    public List<GetIDEEventDetailResponseBodyEventDetailCommittedFileNodeConfigurationInputList> InputList { get; set; }
                    public class GetIDEEventDetailResponseBodyEventDetailCommittedFileNodeConfigurationInputList : TeaModel {
                        /// <summary>
                        /// <para>The output name of the upstream file on which the file depends.</para>
                        /// <para>This parameter corresponds to the &quot;Upstream node output name&quot; under &quot;Scheduling configuration &gt; Scheduling dependencies &gt; Dependent upstream nodes&quot; for data development tasks in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>dw_project_root</para>
                        /// </summary>
                        [NameInMap("Input")]
                        [Validation(Required=false)]
                        public string Input { get; set; }

                        /// <summary>
                        /// <para>The method used to configure file dependencies. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>MANUAL: Manual configuration</description></item>
                        /// <item><description>AUTO: Automatic parsing</description></item>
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
                    /// <para>The output information of the file.</para>
                    /// </summary>
                    [NameInMap("OutputList")]
                    [Validation(Required=false)]
                    public List<GetIDEEventDetailResponseBodyEventDetailCommittedFileNodeConfigurationOutputList> OutputList { get; set; }
                    public class GetIDEEventDetailResponseBodyEventDetailCommittedFileNodeConfigurationOutputList : TeaModel {
                        /// <summary>
                        /// <para>The output name of the file.</para>
                        /// <para>This parameter corresponds to the &quot;Output name&quot; under &quot;Scheduling configuration &gt; Scheduling dependencies &gt; Output name of the current node&quot; for data development tasks in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>dw_project.002_out</para>
                        /// </summary>
                        [NameInMap("Output")]
                        [Validation(Required=false)]
                        public string Output { get; set; }

                        /// <summary>
                        /// <para>The output table name of the file.</para>
                        /// <para>This parameter corresponds to the &quot;Output table name&quot; under &quot;Scheduling configuration &gt; Scheduling dependencies &gt; Output name of the current node&quot; for data development tasks in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>ods_user_info_d</para>
                        /// </summary>
                        [NameInMap("RefTableName")]
                        [Validation(Required=false)]
                        public string RefTableName { get; set; }

                    }

                    /// <summary>
                    /// <para>The scheduling parameters.</para>
                    /// <para>This parameter corresponds to the &quot;Scheduling configuration &gt; Parameters&quot; setting for data development tasks in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>. For more information, see <a href="https://help.aliyun.com/document_detail/137548.html">Scheduling parameters</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>a=x b=y</para>
                    /// </summary>
                    [NameInMap("ParaValue")]
                    [Validation(Required=false)]
                    public string ParaValue { get; set; }

                    /// <summary>
                    /// <para>The rerun mode. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>ALL_ALLOWED: The node can be rerun after a successful or failed run.</description></item>
                    /// <item><description>FAILURE_ALLOWED: The node cannot be rerun after a successful run, but can be rerun after a failed run.</description></item>
                    /// <item><description>ALL_DENIED: The node cannot be rerun regardless of whether the previous run was successful or failed.</description></item>
                    /// </list>
                    /// <para>This parameter corresponds to the &quot;Scheduling configuration &gt; Time attributes &gt; Rerun mode&quot; setting for data development tasks in the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ALL_ALLOWED</para>
                    /// </summary>
                    [NameInMap("RerunMode")]
                    [Validation(Required=false)]
                    public string RerunMode { get; set; }

                    /// <summary>
                    /// <para>The resource group used when the task is executed after the file is deployed as a task. You can call the <a href="https://help.aliyun.com/document_detail/173913.html">ListResourceGroups</a> operation to obtain the list of available resource groups in the workspace.</para>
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
                    /// <item><description>NORMAL: Normal scheduled task</description></item>
                    /// <item><description>MANUAL: Manual task, which is not scheduled on a daily basis and corresponds to a node under a manual workflow</description></item>
                    /// <item><description>PAUSE: Paused task</description></item>
                    /// <item><description>SKIP: Dry run task, which is scheduled on a daily basis but is directly set to successful when the scheduling is started</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>NORMAL</para>
                    /// </summary>
                    [NameInMap("SchedulerType")]
                    [Validation(Required=false)]
                    public string SchedulerType { get; set; }

                }

                /// <summary>
                /// <para>The ID of the scheduling node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>421429</para>
                /// </summary>
                [NameInMap("NodeId")]
                [Validation(Required=false)]
                public long? NodeId { get; set; }

                /// <summary>
                /// <para>The functional module to which the file belongs. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>NORMAL: Data development</description></item>
                /// <item><description>MANUAL: Manual task</description></item>
                /// <item><description>MANUAL_BIZ: Manual workflow</description></item>
                /// <item><description>SKIP: Dry run scheduling in data development</description></item>
                /// <item><description>ADHOCQUERY: Ad hoc query</description></item>
                /// <item><description>COMPONENT: Component management</description></item>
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
            /// <para>The snapshot information when a file is deleted. This field is valid when the Message type is IDE_FILE_DELETE_BEFORE.</para>
            /// </summary>
            [NameInMap("DeletedFile")]
            [Validation(Required=false)]
            public GetIDEEventDetailResponseBodyEventDetailDeletedFile DeletedFile { get; set; }
            public class GetIDEEventDetailResponseBodyEventDetailDeletedFile : TeaModel {
                /// <summary>
                /// <para>The ID of the workflow to which the file belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>74328</para>
                /// </summary>
                [NameInMap("BusinessId")]
                [Validation(Required=false)]
                public long? BusinessId { get; set; }

                /// <summary>
                /// <para>The file code that generates the current file version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SHOW TABLES;</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The latest version of the current file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("CurrentVersion")]
                [Validation(Required=false)]
                public long? CurrentVersion { get; set; }

                /// <summary>
                /// <para>The unique identifier of the data source associated with the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps_source</para>
                /// </summary>
                [NameInMap("DataSourceName")]
                [Validation(Required=false)]
                public string DataSourceName { get; set; }

                /// <summary>
                /// <para>The ID of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234123</para>
                /// </summary>
                [NameInMap("FileId")]
                [Validation(Required=false)]
                public long? FileId { get; set; }

                /// <summary>
                /// <para>The name of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hello_dataworks.sql</para>
                /// </summary>
                [NameInMap("FileName")]
                [Validation(Required=false)]
                public string FileName { get; set; }

                /// <summary>
                /// <para>The file type. The code varies based on the file type. For more information, see <a href="https://help.aliyun.com/document_detail/600169.html">DataWorks node collection</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("FileType")]
                [Validation(Required=false)]
                public long? FileType { get; set; }

                /// <summary>
                /// <para>The ID of the folder to which the file belongs. You can call the <a href="https://help.aliyun.com/document_detail/173952.html">GetFolder</a> operation to query the file details by folder ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>aldurie78l2falure</para>
                /// </summary>
                [NameInMap("FolderId")]
                [Validation(Required=false)]
                public string FolderId { get; set; }

                /// <summary>
                /// <para>The ID of the scheduling node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>421429</para>
                /// </summary>
                [NameInMap("NodeId")]
                [Validation(Required=false)]
                public long? NodeId { get; set; }

                /// <summary>
                /// <para>The owner of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7384234****</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The node ID of the loop node or traversal node to which the file belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234122</para>
                /// </summary>
                [NameInMap("ParentFileId")]
                [Validation(Required=false)]
                public long? ParentFileId { get; set; }

                /// <summary>
                /// <para>The functional module to which the file belongs. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>NORMAL: Data development</description></item>
                /// <item><description>MANUAL: Manual task</description></item>
                /// <item><description>MANUAL_BIZ: Manual workflow</description></item>
                /// <item><description>SKIP: Dry run scheduling in data development</description></item>
                /// <item><description>ADHOCQUERY: Ad hoc query</description></item>
                /// <item><description>COMPONENT: Component management</description></item>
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
            /// <para>The snapshot when the file code is executed. This field is valid when the Message type is IDE_FILE_EXECUTE_BEFORE.</para>
            /// </summary>
            [NameInMap("FileExecutionCommand")]
            [Validation(Required=false)]
            public GetIDEEventDetailResponseBodyEventDetailFileExecutionCommand FileExecutionCommand { get; set; }
            public class GetIDEEventDetailResponseBodyEventDetailFileExecutionCommand : TeaModel {
                /// <summary>
                /// <para>The file code that generates the current file version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SHOW TABLES;</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The unique identifier of the data source associated with the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps_source</para>
                /// </summary>
                [NameInMap("DataSourceName")]
                [Validation(Required=false)]
                public string DataSourceName { get; set; }

                /// <summary>
                /// <para>The ID of the file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234123</para>
                /// </summary>
                [NameInMap("FileId")]
                [Validation(Required=false)]
                public long? FileId { get; set; }

                /// <summary>
                /// <para>The file type. The code varies based on the file type. For more information, see <a href="https://help.aliyun.com/document_detail/600169.html">DataWorks node collection</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("FileType")]
                [Validation(Required=false)]
                public long? FileType { get; set; }

            }

            /// <summary>
            /// <para>The snapshot when a table is committed and deployed. This field is valid when the Message type is IDE_TABLE_SUBMIT_BEFORE or IDE_TABLE_DEPLOY_BEFORE.</para>
            /// </summary>
            [NameInMap("TableModel")]
            [Validation(Required=false)]
            public GetIDEEventDetailResponseBodyEventDetailTableModel TableModel { get; set; }
            public class GetIDEEventDetailResponseBodyEventDetailTableModel : TeaModel {
                /// <summary>
                /// <para>The field information.</para>
                /// </summary>
                [NameInMap("Columns")]
                [Validation(Required=false)]
                public List<GetIDEEventDetailResponseBodyEventDetailTableModelColumns> Columns { get; set; }
                public class GetIDEEventDetailResponseBodyEventDetailTableModelColumns : TeaModel {
                    /// <summary>
                    /// <para>The name of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ID</para>
                    /// </summary>
                    [NameInMap("ColumnName")]
                    [Validation(Required=false)]
                    public string ColumnName { get; set; }

                    /// <summary>
                    /// <para>The type of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>BIGINT</para>
                    /// </summary>
                    [NameInMap("ColumnType")]
                    [Validation(Required=false)]
                    public string ColumnType { get; set; }

                    /// <summary>
                    /// <para>The comment of the field.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ID</para>
                    /// </summary>
                    [NameInMap("Comment")]
                    [Validation(Required=false)]
                    public string Comment { get; set; }

                    /// <summary>
                    /// <para>Specifies whether the field is a partition field. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>true: The field is a partition field.</description></item>
                    /// <item><description>false: The field is not a partition field.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("IsPartitionColumn")]
                    [Validation(Required=false)]
                    public bool? IsPartitionColumn { get; set; }

                }

                /// <summary>
                /// <para>The comment of the table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>A new table</para>
                /// </summary>
                [NameInMap("Comment")]
                [Validation(Required=false)]
                public string Comment { get; set; }

                /// <summary>
                /// <para>The unique identifier of the data source to which the table belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps_source</para>
                /// </summary>
                [NameInMap("DataSourceName")]
                [Validation(Required=false)]
                public string DataSourceName { get; set; }

                /// <summary>
                /// <para>The environment to which the table belongs. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>DEV: Development environment</description></item>
                /// <item><description>PROD: Production environment</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>DEV</para>
                /// </summary>
                [NameInMap("Env")]
                [Validation(Required=false)]
                public string Env { get; set; }

                /// <summary>
                /// <para>The lifecycle of the table. Unit: days.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7</para>
                /// </summary>
                [NameInMap("LifeCycle")]
                [Validation(Required=false)]
                public long? LifeCycle { get; set; }

                /// <summary>
                /// <para>The location information of the external table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hdfs://path/to/object</para>
                /// </summary>
                [NameInMap("Location")]
                [Validation(Required=false)]
                public string Location { get; set; }

                /// <summary>
                /// <para>The name of the table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>tb_hello</para>
                /// </summary>
                [NameInMap("TableName")]
                [Validation(Required=false)]
                public string TableName { get; set; }

            }

        }

        /// <summary>
        /// <para>The unique identifier of the request. This ID is used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8abcb91f-d266-4073-b907-2ed670378ed1</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
