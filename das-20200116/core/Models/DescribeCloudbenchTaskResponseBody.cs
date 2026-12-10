// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class DescribeCloudbenchTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of detailed information, including the total number of entries and error codes.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeCloudbenchTaskResponseBodyData Data { get; set; }
        public class DescribeCloudbenchTaskResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the archiving task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>&quot;202105211430070112231480820340758****</para>
            /// </summary>
            [NameInMap("ArchiveJobId")]
            [Validation(Required=false)]
            public string ArchiveJobId { get; set; }

            /// <summary>
            /// <para>The name of the archived Object Storage Service (OSS) table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>custins15546355_161604665****</para>
            /// </summary>
            [NameInMap("ArchiveOssTableName")]
            [Validation(Required=false)]
            public string ArchiveOssTableName { get; set; }

            /// <summary>
            /// <para>The SQL archiving state. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Not started.</description></item>
            /// <item><description><b>1</b>: Completed.</description></item>
            /// <item><description><b>2</b>: Error.</description></item>
            /// <item><description><b>3</b>: Running.</description></item>
            /// <item><description><b>4</b>: No download required.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ArchiveState")]
            [Validation(Required=false)]
            public int? ArchiveState { get; set; }

            /// <summary>
            /// <para>The ID of the backup set. You can obtain the ID by calling the <a href="https://help.aliyun.com/document_detail/26273.html">DescribeBackups</a> operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>229132</para>
            /// </summary>
            [NameInMap("BackupId")]
            [Validation(Required=false)]
            public string BackupId { get; set; }

            /// <summary>
            /// <para>The backup type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>TIMESTAMP</b>: By backup time.</description></item>
            /// <item><description><b>BACKUPID</b>: By backup set ID.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>TIMESTAMP</para>
            /// </summary>
            [NameInMap("BackupType")]
            [Validation(Required=false)]
            public string BackupType { get; set; }

            /// <summary>
            /// <para>The substep of the stress testing task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>NEW</b>: Task initialization.</description></item>
            /// <item><description><b>WAIT_BUY_ECS</b>: Purchase an ECS instance.</description></item>
            /// <item><description><b>WAIT_START_ECS</b>: Start the ECS instance.</description></item>
            /// <item><description><b>WAIT_INSTALL_JDK</b>: Install JDK.</description></item>
            /// <item><description><b>WAIT_INSTALL_DBGATEWAY</b>: Install DBGateway.</description></item>
            /// <item><description><b>ADD_SECURITY_IPS_STEP</b>: Configure the security group whitelist.</description></item>
            /// <item><description><b>ARCHIVE</b>: Archive full SQL statements.</description></item>
            /// <item><description><b>DOWNLOAD</b>: Download the full SQL file.</description></item>
            /// <item><description><b>PROCEED</b>: Preprocess the full SQL file.</description></item>
            /// <item><description><b>PRE_LOAD</b>: Preload the full SQL file.</description></item>
            /// <item><description><b>VALIDATE</b>: Feature verification.</description></item>
            /// <item><description><b>PRESSURE</b>: Performance stress testing.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PROCEED</para>
            /// </summary>
            [NameInMap("BenchStep")]
            [Validation(Required=false)]
            public string BenchStep { get; set; }

            /// <summary>
            /// <para>The state of the stress testing substep. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>NEW</b>: Task initialization.</description></item>
            /// <item><description><b>RUNNING</b>: Running.</description></item>
            /// <item><description><b>FAILED</b>: Failed.</description></item>
            /// <item><description><b>FINISHED</b>: Completed.</description></item>
            /// <item><description><b>Terminated</b>: Terminated.</description></item>
            /// <item><description><b>Deleted</b>: Deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>FINISHED</para>
            /// </summary>
            [NameInMap("BenchStepStatus")]
            [Validation(Required=false)]
            public string BenchStepStatus { get; set; }

            /// <summary>
            /// <para>The ID of the database gateway for the stress testing machine.</para>
            /// 
            /// <b>Example:</b>
            /// <para>58598b2af48a0193dfc16fc6964ef****</para>
            /// </summary>
            [NameInMap("ClientGatewayId")]
            [Validation(Required=false)]
            public string ClientGatewayId { get; set; }

            /// <summary>
            /// <para>The type of the stress testing machine. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ECS</b>: You must prepare your own <a href="https://help.aliyun.com/document_detail/64905.html">database gateway</a>.</description></item>
            /// <item><description><b>DAS_ECS</b>: The ECS instance automatically purchased and deployed by DAS.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ECS</para>
            /// </summary>
            [NameInMap("ClientType")]
            [Validation(Required=false)]
            public string ClientType { get; set; }

            /// <summary>
            /// <para>The description of the stress testing task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-das-bench-0501</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The unique identity of the target instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hdm_d887b5ccf99fa0dc9a1e5aaac368****</para>
            /// </summary>
            [NameInMap("DstInstanceUuid")]
            [Validation(Required=false)]
            public string DstInstanceUuid { get; set; }

            /// <summary>
            /// <para>A reserved parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>None</para>
            /// </summary>
            [NameInMap("DstIp")]
            [Validation(Required=false)]
            public string DstIp { get; set; }

            /// <summary>
            /// <para>The port of the target instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3306</para>
            /// </summary>
            [NameInMap("DstPort")]
            [Validation(Required=false)]
            public int? DstPort { get; set; }

            /// <summary>
            /// <para>The type of the destination instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Instance</b> (default): Target instance ID.</description></item>
            /// <item><description><b>ConnectionString</b>: The endpoint of target instance.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Instance</para>
            /// </summary>
            [NameInMap("DstType")]
            [Validation(Required=false)]
            public string DstType { get; set; }

            /// <summary>
            /// <para>The specifications of the DTS task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>medium</para>
            /// </summary>
            [NameInMap("DtsJobClass")]
            [Validation(Required=false)]
            public string DtsJobClass { get; set; }

            /// <summary>
            /// <para>The ID of the DTS migration task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i03e3zty16i****</para>
            /// </summary>
            [NameInMap("DtsJobId")]
            [Validation(Required=false)]
            public string DtsJobId { get; set; }

            /// <summary>
            /// <para>The name of the Data Transmission Service (DTS) task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Migration between RDS instances</para>
            /// </summary>
            [NameInMap("DtsJobName")]
            [Validation(Required=false)]
            public string DtsJobName { get; set; }

            /// <summary>
            /// <para>The state of the DTS task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: No DTS migration task.</description></item>
            /// <item><description><b>1</b>: In progress.</description></item>
            /// <item><description><b>2</b>: Completed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("DtsJobState")]
            [Validation(Required=false)]
            public int? DtsJobState { get; set; }

            /// <summary>
            /// <para>The state of the DTS task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>NOT_STARTED</b>: Not started.</description></item>
            /// <item><description><b>PRE_CHECKING</b>: Prechecking.</description></item>
            /// <item><description><b>PRE_CHECK_FAILED</b>: Precheck failed.</description></item>
            /// <item><description><b>CHECKING</b>: Checking.</description></item>
            /// <item><description><b>MIGRATING</b>: Migrating.</description></item>
            /// <item><description><b>CATCHED</b>: Caught up.</description></item>
            /// <item><description><b>SUSPENDING</b>: Suspending.</description></item>
            /// <item><description><b>MIGRATION_FAILED</b>: Migration failed.</description></item>
            /// <item><description><b>FINISHED</b>: Completed.</description></item>
            /// <item><description><b>INITIALIZING</b>: Initializing synchronization.</description></item>
            /// <item><description><b>INITIALIZE_FAILED</b>: Synchronization initialization failed.</description></item>
            /// <item><description><b>SYNCHRONIZING</b>: Synchronizing.</description></item>
            /// <item><description><b>MODIFYING</b>: Modifying synchronization objects.</description></item>
            /// <item><description><b>SWITCHING</b>: Switching.</description></item>
            /// <item><description><b>FAILED</b>: Failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PRE_CHECKING</para>
            /// </summary>
            [NameInMap("DtsJobStatus")]
            [Validation(Required=false)]
            public string DtsJobStatus { get; set; }

            /// <summary>
            /// <para>The ECS instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-bp1ecr5go2go1****</para>
            /// </summary>
            [NameInMap("EcsInstanceId")]
            [Validation(Required=false)]
            public string EcsInstanceId { get; set; }

            /// <summary>
            /// <para>The state of the stress testing task after it ends. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>WAIT_TARGET</b>: Prepare the target instance for stress testing.</description></item>
            /// <item><description><b>WAIT_DBGATEWAY</b>: Prepare the stress testing deployment.</description></item>
            /// <item><description><b>WAIT_SQL</b>: Prepare full SQL statements.</description></item>
            /// <item><description><b>WAIT_LOGIC</b>: Prepare to start traffic replay.</description></item>
            /// </list>
            /// <remarks>
            /// <para>After the stress testing task reaches the state specified in EndState, the task directly reaches the completed state.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>WAIT_LOGIC</para>
            /// </summary>
            [NameInMap("EndState")]
            [Validation(Required=false)]
            public string EndState { get; set; }

            /// <summary>
            /// <para>The error code returned by the internal stress testing task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10910</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The error message returned when the task fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DTS-070211: Connect Source DB failed. cause by [com.mysql.jdbc.exceptions.jdbc4.MySQLNonTransientConnectionException:Could not create connection to database server. Attempted reconnect 3 times. Giving up.][com.mysql.jdbc.exceptions.jdbc4.CommunicationsException:Communications link failure\n\nThe last packet sent successfully to the server was 0 milliseconds ago. The driver has not received any packets from the server.][java.net.ConnectException:Connection timed out (Connection timed out)] About more information in [<a href="https://yq.aliyun.com/articles/499178%5D">https://yq.aliyun.com/articles/499178]</a>.</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The additional information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Null</para>
            /// </summary>
            [NameInMap("External")]
            [Validation(Required=false)]
            public string External { get; set; }

            /// <summary>
            /// <para>The stress testing multiplier. The replay multiplier must be a positive integer. Valid values: <b>0</b> to <b>30</b>. Default value: <b>1</b>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Rate")]
            [Validation(Required=false)]
            public long? Rate { get; set; }

            /// <summary>
            /// <para>The duration of the stress testing task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>864000</para>
            /// </summary>
            [NameInMap("RequestDuration")]
            [Validation(Required=false)]
            public long? RequestDuration { get; set; }

            /// <summary>
            /// <para>The time taken to generate the stress test, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>86400000</para>
            /// </summary>
            [NameInMap("SmartPressureTime")]
            [Validation(Required=false)]
            public int? SmartPressureTime { get; set; }

            /// <summary>
            /// <para>The source of the task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>DAS</b></description></item>
            /// <item><description><b>OPEN_API</b></description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>DAS</para>
            /// </summary>
            [NameInMap("Source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The reuse information of full SQL statements.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;sqlUuid&quot;:&quot;task_a37d2f07-45cb-<b><b>-a2a6-c66c62</b></b>&quot;,&quot;metaUuid&quot;:&quot;task_211e2561-5c0c-486b-864c-56b511****&quot;,&quot;sqlFile&quot;:&quot;cl-1620057600000-1800626.sc&quot;,&quot;metaFile&quot;:&quot;cl-1620057600000-180****.meta&quot;}</para>
            /// </summary>
            [NameInMap("SqlCompleteReuse")]
            [Validation(Required=false)]
            public string SqlCompleteReuse { get; set; }

            /// <summary>
            /// <para>The database type of the source instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RDS</para>
            /// </summary>
            [NameInMap("SrcInstanceArea")]
            [Validation(Required=false)]
            public string SrcInstanceArea { get; set; }

            /// <summary>
            /// <para>The UUID of the source instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a364e414-e68b-4e5c-9166-65b3a153****</para>
            /// </summary>
            [NameInMap("SrcInstanceUuid")]
            [Validation(Required=false)]
            public string SrcInstanceUuid { get; set; }

            /// <summary>
            /// <para>A reserved parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>None</para>
            /// </summary>
            [NameInMap("SrcPublicIp")]
            [Validation(Required=false)]
            public string SrcPublicIp { get; set; }

            /// <summary>
            /// <para>The current state of the stress testing task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>WAIT_TARGET</b>: Prepare the target instance for stress testing.</description></item>
            /// <item><description><b>WAIT_DBGATEWAY</b>: Prepare the stress testing deployment.</description></item>
            /// <item><description><b>WAIT_SQL</b>: Prepare full SQL statements.</description></item>
            /// <item><description><b>WAIT_LOGIC</b>: Prepare to start traffic replay.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>WAIT_TARGET</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The running state of the stress testing task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>SUCCESS</b>: Successful.</description></item>
            /// <item><description><b>IGNORED</b>: Ignored.</description></item>
            /// <item><description><b>RUNNING</b>: Running.</description></item>
            /// <item><description><b>EXCEPTION</b>: Exception.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The names of the tables involved in the stress test.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;TABLE_NAME&quot;:&quot;customer1&quot;,&quot;TABLE_SCHEMA&quot;:&quot;tpcc&quot;}]</para>
            /// </summary>
            [NameInMap("TableSchema")]
            [Validation(Required=false)]
            public string TableSchema { get; set; }

            /// <summary>
            /// <para>The task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>e5cec704-0518-430f-8263-76f4dcds****</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The type of the stress testing task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>pressure test</b> (default): Intelligent stress testing. Traffic captured from the target instance is replayed on the destination instance at the maximum speed supported by the destination instance specifications.</description></item>
            /// <item><description><b>smart pressure test</b>: Generated stress testing. Traffic captured from the target instance within a short period is analyzed and learned to generate traffic that has basically the same business model and traffic distribution as the original traffic for continuous stress testing. This reduces the time required to collect data from the target instance and lowers storage costs and performance overhead.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>pressure test</para>
            /// </summary>
            [NameInMap("TaskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

            /// <summary>
            /// <para>The consumption topic of Kafka.</para>
            /// 
            /// <b>Example:</b>
            /// <para>das</para>
            /// </summary>
            [NameInMap("Topic")]
            [Validation(Required=false)]
            public string Topic { get; set; }

            /// <summary>
            /// <para>The Alibaba Cloud account ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>109141182625****</para>
            /// </summary>
            [NameInMap("UserId")]
            [Validation(Required=false)]
            public string UserId { get; set; }

            /// <summary>
            /// <para>The version of the stress testing task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>V2.0</b></description></item>
            /// <item><description><b>V3.0</b></description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>V3.0</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public string Version { get; set; }

            /// <summary>
            /// <para>The temporary directory generated for stress testing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/tmp/bench/</para>
            /// </summary>
            [NameInMap("WorkDir")]
            [Validation(Required=false)]
            public string WorkDir { get; set; }

        }

        /// <summary>
        /// <para>The message returned for the request.</para>
        /// <remarks>
        /// <para>If the request is successful, <b>Successful</b> is returned. If the request fails, an error message such as an error code is returned.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B6D17591-B48B-4D31-9CD6-9B9796B2****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request was successful.</description></item>
        /// <item><description><b>false</b>: The request failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public string Success { get; set; }

    }

}
