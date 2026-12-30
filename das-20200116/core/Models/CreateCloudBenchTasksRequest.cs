// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class CreateCloudBenchTasksRequest : TeaModel {
        /// <summary>
        /// <para>The total number of stress testing tasks to create. Valid values: <b>0</b> to <b>30</b>. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Amount")]
        [Validation(Required=false)]
        public string Amount { get; set; }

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
        /// <para>The time of the backup. Specify the time in the ISO 8601 standard in the yyyy-MM-ddTHH:mm:ssZ format. The time must be in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-04-23T13:22:14Z</para>
        /// </summary>
        [NameInMap("BackupTime")]
        [Validation(Required=false)]
        public string BackupTime { get; set; }

        /// <summary>
        /// <para>The type of the stress testing machine. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ECS</b>: You must prepare a <a href="https://help.aliyun.com/document_detail/64905.html">database gateway</a> by yourself.</description></item>
        /// <item><description><b>DAS_ECS</b>: An ECS instance automatically purchased and deployed by DAS.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ECS</para>
        /// </summary>
        [NameInMap("ClientType")]
        [Validation(Required=false)]
        public string ClientType { get; set; }

        /// <summary>
        /// <para>The description of the stress testing task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-das-bench-0501</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The endpoint of the target instance. Only ApsaraDB RDS for MySQL and PolarDB for MySQL instances are supported.</para>
        /// <remarks>
        /// <para>This parameter is valid only when <b>DstType</b> is set to <b>ConnectionString</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>rm-de21209****.mysql.rds.aliyuncs.com</para>
        /// </summary>
        [NameInMap("DstConnectionString")]
        [Validation(Required=false)]
        public string DstConnectionString { get; set; }

        /// <summary>
        /// <para>The ID of the target instance. Only ApsaraDB RDS for MySQL and PolarDB for MySQL instances are supported. You can invoke the <a href="https://help.aliyun.com/document_detail/202857.html">GetInstanceInspections</a> operation to obtain the instance ID.</para>
        /// <remarks>
        /// <para>This parameter is required when <b>DstType</b> is set to <b>Instance</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>rm-2ze1jdv45i7l6****</para>
        /// </summary>
        [NameInMap("DstInstanceId")]
        [Validation(Required=false)]
        public string DstInstanceId { get; set; }

        /// <summary>
        /// <para>The port of the target instance.</para>
        /// <remarks>
        /// <para>This parameter is valid only when <b>DstType</b> is set to <b>ConnectionString</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3306</para>
        /// </summary>
        [NameInMap("DstPort")]
        [Validation(Required=false)]
        public string DstPort { get; set; }

        /// <summary>
        /// <para>The privileged account of the target instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>root</para>
        /// </summary>
        [NameInMap("DstSuperAccount")]
        [Validation(Required=false)]
        public string DstSuperAccount { get; set; }

        /// <summary>
        /// <para>The password of the privileged account of the target instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test123</para>
        /// </summary>
        [NameInMap("DstSuperPassword")]
        [Validation(Required=false)]
        public string DstSuperPassword { get; set; }

        /// <summary>
        /// <para>The type of the target instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Instance</b> (default): The instance ID.</description></item>
        /// <item><description><b>ConnectionString</b>: The endpoint of the instance.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Instance</para>
        /// </summary>
        [NameInMap("DstType")]
        [Validation(Required=false)]
        public string DstType { get; set; }

        /// <summary>
        /// <para>The specifications of the DTS migration task. You can invoke the <a href="https://help.aliyun.com/document_detail/230669.html">DescribeCloudbenchTask</a> operation to obtain the specifications.</para>
        /// <remarks>
        /// <para>The stress testing task requires migrating the benchmark data from the source instance to the target instance first. This parameter is required when you create a DTS task.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>medium</para>
        /// </summary>
        [NameInMap("DtsJobClass")]
        [Validation(Required=false)]
        public string DtsJobClass { get; set; }

        /// <summary>
        /// <para>The ID of the DTS migration task. You can obtain the ID by calling the <a href="https://help.aliyun.com/document_detail/208399.html">ConfigureDtsJob</a> operation.</para>
        /// <remarks>
        /// <para>This parameter is required when a DTS task has been created in the DTS console.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>23127</para>
        /// </summary>
        [NameInMap("DtsJobId")]
        [Validation(Required=false)]
        public string DtsJobId { get; set; }

        /// <summary>
        /// <para>The state of the stress testing task after it ends. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>WAIT_TARGET</b>: Prepare the target instance for stress testing.</description></item>
        /// <item><description><b>WAIT_DBGATEWAY</b>: Prepare the stress testing deployment.</description></item>
        /// <item><description><b>WAIT_SQL</b>: Prepare full SQL statements.</description></item>
        /// <item><description><b>WAIT_LOGIC</b>: Prepare to start traffic replay.</description></item>
        /// </list>
        /// <remarks>
        /// <para>After the stress testing task reaches the state specified by EndState, the task directly enters the completed state.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>WAIT_TARGET</para>
        /// </summary>
        [NameInMap("EndState")]
        [Validation(Required=false)]
        public string EndState { get; set; }

        /// <summary>
        /// <para>The VPC ID of the database gateway.</para>
        /// <remarks>
        /// <para>This parameter is required when <b>ClientType</b> is set to <b>ECS</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-t4nsnwvpbc1h76ja4****</para>
        /// </summary>
        [NameInMap("GatewayVpcId")]
        [Validation(Required=false)]
        public string GatewayVpcId { get; set; }

        /// <summary>
        /// <para>The IP address or domain name of the database gateway.</para>
        /// <remarks>
        /// <para>This parameter is required when <b>ClientType</b> is set to <b>ECS</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>172.30.XX.XX</para>
        /// </summary>
        [NameInMap("GatewayVpcIp")]
        [Validation(Required=false)]
        public string GatewayVpcIp { get; set; }

        /// <summary>
        /// <para>The replay speed of the traffic from the source instance on the target instance. The replay speed must be a positive integer. Valid values: <b>1</b> to <b>30</b>. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Rate")]
        [Validation(Required=false)]
        public string Rate { get; set; }

        /// <summary>
        /// <para>The duration of the stress testing task, in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>86400000</para>
        /// </summary>
        [NameInMap("RequestDuration")]
        [Validation(Required=false)]
        public string RequestDuration { get; set; }

        /// <summary>
        /// <para>The end time of the stress testing task. The time is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1608888296001</para>
        /// </summary>
        [NameInMap("RequestEndTime")]
        [Validation(Required=false)]
        public string RequestEndTime { get; set; }

        /// <summary>
        /// <para>The start time of the stress testing task. The time is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1608888296000</para>
        /// </summary>
        [NameInMap("RequestStartTime")]
        [Validation(Required=false)]
        public string RequestStartTime { get; set; }

        /// <summary>
        /// <para>The duration of the generated stress testing, in milliseconds.</para>
        /// <remarks>
        /// <para>This parameter is required when <b>TaskType</b> is set to <b>smart pressure test</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>86400000</para>
        /// </summary>
        [NameInMap("SmartPressureTime")]
        [Validation(Required=false)]
        public string SmartPressureTime { get; set; }

        /// <summary>
        /// <para>Instance ID of the source instance. Only ApsaraDB RDS for MySQL and PolarDB for MySQL instances are supported. You can obtain instance ID by calling the <a href="https://help.aliyun.com/document_detail/202857.html">GetInstanceInspections</a> operation.</para>
        /// <remarks>
        /// <para>This parameter is required when <b>DstType</b> is set to <b>Instance</b>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-2ze1jdv45i7l6****</para>
        /// </summary>
        [NameInMap("SrcInstanceId")]
        [Validation(Required=false)]
        public string SrcInstanceId { get; set; }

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
        /// <para>The privileged account of the source instance. Valid value: <b>admin</b>.</para>
        /// <remarks>
        /// <para>This parameter is required when <b>DstType</b> is set to <b>Instance</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>admin</para>
        /// </summary>
        [NameInMap("SrcSuperAccount")]
        [Validation(Required=false)]
        public string SrcSuperAccount { get; set; }

        /// <summary>
        /// <para>The password of the privileged account of the source instance.</para>
        /// <remarks>
        /// <para>This parameter is required when <b>DstType</b> is set to <b>Instance</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>test123</para>
        /// </summary>
        [NameInMap("SrcSuperPassword")]
        [Validation(Required=false)]
        public string SrcSuperPassword { get; set; }

        /// <summary>
        /// <para>The type of the stress testing task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>pressure test</b> (default): Intelligent stress testing. Traffic captured from the target instance is replayed on the destination instance at the maximum speed supported by the destination instance specifications.</description></item>
        /// <item><description><b>smart pressure test</b>: Generated stress testing. Traffic captured from the target instance over a short period is analyzed and learned to generate traffic that maintains the same business model and traffic distribution as the original traffic for continuous stress testing. This reduces the time required to collect data from the target instance and lowers storage costs and performance overhead.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pressure test</para>
        /// </summary>
        [NameInMap("TaskType")]
        [Validation(Required=false)]
        public string TaskType { get; set; }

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

}
