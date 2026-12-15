// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class RunCommandShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must make sure that the value is unique among different requests. The <b>ClientToken</b> value can contain only ASCII characters and cannot exceed 64 characters in length. For more information, see <a href="https://help.aliyun.com/document_detail/25693.html">How to ensure idempotence</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-426655440000</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The command content. The command content can be plaintext or Base64-encoded. Take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description><para>The size of the Base64-encoded command content cannot exceed 24 KB. You can use the KeepCommand parameter to specify whether to retain the command.</para>
        /// </description></item>
        /// <item><description><para>If the command content is Base64-encoded, you must set ContentEncoding to Base64.</para>
        /// </description></item>
        /// <item><description><para>If you set EnableParameter to true, the custom parameter feature is enabled in the command content:</para>
        /// <list type="bullet">
        /// <item><description>Use {{}} to enclose custom parameters. Spaces and line breaks before and after the parameter names within {{}} are ignored.</description></item>
        /// <item><description>You can specify up to 20 custom parameters.</description></item>
        /// <item><description>Custom parameter names can contain letters, digits, hyphens (-), and underscores (_). The acs:: prefix is not supported for non-built-in environment parameters, and other characters are not supported. Parameter names are not case-sensitive.</description></item>
        /// <item><description>A single custom parameter name cannot exceed 64 bytes in length.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>You can specify built-in environment parameters as custom parameters. You do not need to manually assign values to the parameters when you run the command. Cloud Assistant automatically replaces the parameters with the corresponding values in the environment. The following built-in environment parameters are supported:</para>
        /// <list type="bullet">
        /// <item><description>{{ACS::RegionId}}: the region ID.</description></item>
        /// <item><description>{{ACS::AccountId}}: the UID of the Alibaba Cloud account.</description></item>
        /// <item><description>{{ACS::InstanceId}}: the instance ID. If the command is delivered to multiple instances and you want to specify {{ACS::InstanceId}} as a built-in environment parameter, make sure that the Cloud Assistant Agent is of the following versions or later:<list type="bullet">
        /// <item><description>Linux: 2.2.3.309</description></item>
        /// <item><description>Windows: 2.1.3.309</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>{{ACS::InstanceName}}: the instance name. If the command is delivered to multiple instances and you want to specify {{ACS::InstanceName}} as a built-in environment parameter, make sure that the Cloud Assistant Agent is of the following versions or later:<list type="bullet">
        /// <item><description>Linux: 2.2.3.344</description></item>
        /// <item><description>Windows: 2.1.3.344</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>{{ACS::InvokeId}}: the invocation ID. If you want to specify {{ACS::InvokeId}} as a built-in environment parameter, make sure that the Cloud Assistant Agent is of the following versions or later:<list type="bullet">
        /// <item><description>Linux: 2.2.3.309</description></item>
        /// <item><description>Windows: 2.1.3.309</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>{{ACS::CommandId}}: the command ID. If you call this operation to run a command and want to specify {{ACS::CommandId}} as a built-in environment parameter, make sure that the Cloud Assistant Agent is of the following versions or later: <list type="bullet">
        /// <item><description>Linux: 2.2.3.309</description></item>
        /// <item><description>Windows: 2.1.3.309</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ZWNobyAxMjM=</para>
        /// </summary>
        [NameInMap("CommandContent")]
        [Validation(Required=false)]
        public string CommandContent { get; set; }

        /// <summary>
        /// <para>The container ID. Only 64-bit hexadecimal strings are supported. The <c>docker://</c>, <c>containerd://</c>, or <c>cri-o://</c> prefix is allowed to explicitly specify the container runtime.</para>
        /// <para>Precautions:</para>
        /// <list type="bullet">
        /// <item><description>If you specify this parameter, Cloud Assistant runs the script in the specified container on the instance.</description></item>
        /// <item><description>If you specify this parameter, the script can only be run on Linux instances where the Cloud Assistant Agent is version 2.2.3.344 or later.</description></item>
        /// <item><description>If you specify this parameter, the specified Username and WorkingDir parameters do not take effect. The command can only be run by the default user of the container in the default working directory of the container. For more information, see <a href="https://help.aliyun.com/document_detail/456641.html">Use Cloud Assistant to run commands in containers</a>.<remarks>
        /// <para>Only Shell scripts can be run in Linux containers. You cannot use a command like <c>#!/usr/bin/python</c> at the beginning of the script to specify the interpreter for the script content. For more information, see <a href="https://help.aliyun.com/document_detail/456641.html">Use Cloud Assistant to run commands in containers</a>.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ab141ddfbacfe02d9dbc25966ed971536124527097398d419a6746873fea****</para>
        /// </summary>
        [NameInMap("ContainerId")]
        [Validation(Required=false)]
        public string ContainerId { get; set; }

        /// <summary>
        /// <para>The container name.</para>
        /// <para>Precautions:</para>
        /// <list type="bullet">
        /// <item><description>If you specify this parameter, Cloud Assistant runs the script in the specified container on the instance.</description></item>
        /// <item><description>If you specify this parameter, the script can only be run on Linux instances where the Cloud Assistant Agent is version 2.2.3.344 or later.</description></item>
        /// <item><description>If you specify this parameter, the specified Username and WorkingDir parameters do not take effect. The command can only be run by the default user of the container in the default working directory of the container. For more information, see <a href="https://help.aliyun.com/document_detail/456641.html">Use Cloud Assistant to run commands in containers</a>.<remarks>
        /// <para>Only Shell scripts can be run in Linux containers. You cannot use a command like <c>#!/usr/bin/python</c> at the beginning of the script to specify the interpreter for the script content. For more information, see <a href="https://help.aliyun.com/document_detail/456641.html">Use Cloud Assistant to run commands in containers</a>.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>test-container</para>
        /// </summary>
        [NameInMap("ContainerName")]
        [Validation(Required=false)]
        public string ContainerName { get; set; }

        /// <summary>
        /// <para>The encoding mode of the command content specified by CommandContent. Valid values (case-insensitive):</para>
        /// <list type="bullet">
        /// <item><description>PlainText: no encoding. The command content is transmitted in plaintext.</description></item>
        /// <item><description>Base64: Base64 encoding.</description></item>
        /// </list>
        /// <para>Default value: PlainText. If you enter an invalid value, it is processed as PlainText.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Base64</para>
        /// </summary>
        [NameInMap("ContentEncoding")]
        [Validation(Required=false)]
        public string ContentEncoding { get; set; }

        /// <summary>
        /// <para>The command description. It supports all character sets and can be up to 512 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testDescription</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether the command contains custom parameters.</para>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableParameter")]
        [Validation(Required=false)]
        public bool? EnableParameter { get; set; }

        /// <summary>
        /// <para>The execution time of the scheduled command. Three scheduled execution modes are supported: execution at fixed intervals based on rate expressions, one-time execution at a specified time, and clock-based scheduled execution based on cron expressions.</para>
        /// <list type="bullet">
        /// <item><description><para>Execution at fixed intervals: runs the command at the specified interval based on a rate expression. The interval can be specified in seconds (s), minutes (m), hours (h), or days (d). This mode is suitable for scenarios where tasks are run at fixed intervals. The format is <c>rate(&lt;interval value&gt;&lt;interval unit&gt;)</c>. For example, to run the command every 5 minutes, use <c>rate(5m)</c>. The following limits apply to execution at fixed intervals:</para>
        /// <list type="bullet">
        /// <item><description>The specified interval must be greater than or equal to 60 seconds and less than or equal to 7 days, and must be greater than the timeout period of the scheduled task.</description></item>
        /// <item><description>The execution interval is based only on the fixed frequency and is independent of the actual time required to run the task. For example, if the command is scheduled to run every 5 minutes and the task takes 2 minutes to complete, the next round starts 3 minutes after the task is completed.</description></item>
        /// <item><description>The task is not run immediately upon creation. For example, if the command is scheduled to run every 5 minutes, it is not run immediately when the task is created. Instead, it starts to run 5 minutes after the task is created.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>One-time execution at a specified time: runs the command once at the specified time zone and time point. The format is <c>at(yyyy-MM-dd HH:mm:ss &lt;time zone&gt;)</c>. If you do not specify a time zone, the UTC time zone is used by default. The time zone supports the following three formats:</para>
        /// <list type="bullet">
        /// <item><description>Full name of the time zone: such as <c>Asia/Shanghai</c> and <c>America/Los_Angeles</c>.</description></item>
        /// <item><description>Time zone offset from Greenwich Mean Time (GMT): such as <c>GMT+8:00</c> and <c>GMT-7:00</c>. When you use the GMT format, leading zeros are not supported for the hour.</description></item>
        /// <item><description>Time zone abbreviation: only UTC is supported.</description></item>
        /// </list>
        /// <para>For example, to run the command once at 13:15:30 on June 6, 2022 in the Asia/Shanghai time zone, use <c>at(2022-06-06 13:15:30 Asia/Shanghai)</c>. To run the command once at 13:15:30 on June 6, 2022 in the GMT-7:00 time zone, use <c>at(2022-06-06 13:15:30 GMT-7:00)</c>.</para>
        /// </description></item>
        /// <item><description><para>Clock-based scheduled execution based on cron expressions: runs the command based on a cron expression. The format is <c>&lt;seconds&gt; &lt;minutes&gt; &lt;hours&gt; &lt;day of month&gt; &lt;month&gt; &lt;day of week&gt; &lt;year (optional)&gt; &lt;time zone&gt;</c>, which is <c>&lt;cron expression&gt; &lt;time zone&gt;</c>. The scheduled task execution time is calculated and executed based on the cron expression in the specified time zone. If you do not specify a time zone, the system time zone of the instance where the scheduled task is run is used by default. For more information about cron expressions, see <a href="https://help.aliyun.com/document_detail/64769.html">Cron expressions</a>. The time zone supports the following three formats:</para>
        /// <list type="bullet">
        /// <item><description>Full name of the time zone: such as <c>Asia/Shanghai</c> and <c>America/Los_Angeles</c>.</description></item>
        /// <item><description>Time zone offset from GMT: such as <c>GMT+8:00</c> and <c>GMT-7:00</c>. When you use the GMT format, leading zeros are not supported for the hour.</description></item>
        /// <item><description>Time zone abbreviation: only UTC is supported.
        /// For example, to run the command once at 10:15 every day in 2022 in the Asia/Shanghai time zone, use <c>0 15 10 ? * * 2022 Asia/Shanghai</c>. To run the command every half hour from 10:00 to 11:30 every day in 2022 in the GMT+8:00 time zone, use <c>0 0/30 10-11 * * ? 2022 GMT+8:00</c>. To run the command every 5 minutes from 14:00 to 14:55 every day in October every two years starting from 2022 in the UTC time zone, use <c>0 0/5 14 * 10 ? 2022/2 UTC</c>.</description></item>
        /// </list>
        /// <remarks>
        /// <para>The minimum specified time interval must be greater than or equal to the timeout period of the scheduled task and no less than 10 seconds.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </summary>
        [NameInMap("Frequency")]
        [Validation(Required=false)]
        public string Frequency { get; set; }

        /// <summary>
        /// <para>The array of ECS instance IDs. Array length: 1 to 100.</para>
        /// <para>If you specify multiple instances and one of the instances does not meet the execution conditions, you must reselect the instances.</para>
        /// <para>You can also apply for a quota increase in Quota Center. The quota name is the maximum number of instances that support command execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;i-bp185dy2o3o6neg****&quot;]</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public List<string> InstanceId { get; set; }

        /// <summary>
        /// <para>Specifies whether to retain the command after it is run. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: retains the command. You can call the InvokeCommand operation to run the command again. This consumes the quota of Cloud Assistant commands.</description></item>
        /// <item><description>false: does not retain the command. The command is automatically deleted after it is run and does not consume the quota of Cloud Assistant commands.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("KeepCommand")]
        [Validation(Required=false)]
        public bool? KeepCommand { get; set; }

        /// <summary>
        /// <para>The bootstrap program for script execution. It cannot exceed 1 KB in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>python3 -u {{ACS::ScriptFileName|Ext(&quot;.py&quot;)}}</para>
        /// </summary>
        [NameInMap("Launcher")]
        [Validation(Required=false)]
        public string Launcher { get; set; }

        /// <summary>
        /// <para>The command name. It supports all character sets and can be up to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testName</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The Object Storage Service (OSS) delivery configuration for the command execution output.</para>
        /// <list type="bullet">
        /// <item><description>Format: <c>oss://${BucketName}/${Prefix}</c>. <c>${BucketName}</c> is the name of the OSS bucket to which the output is delivered, and <c>${Prefix}</c> is the directory prefix to which the output is delivered.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>oss://testBucket/testPrefix</para>
        /// </summary>
        [NameInMap("OssOutputDelivery")]
        [Validation(Required=false)]
        public string OssOutputDelivery { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The key-value pairs of the custom parameters that are passed in when the command is run. This parameter is required when the command contains custom parameters. For example, if the command content is <c>echo {{name}}</c>, you can pass in the key-value pair <c>{&quot;name&quot;:&quot;Jack&quot;}</c> by using the Parameters parameter. The custom parameter automatically replaces the variable value <c>name</c> to generate a new command, and <c>echo Jack</c> is actually run.</para>
        /// <para>You can specify 0 to 10 custom parameters. Take note of the following items:</para>
        /// <list type="bullet">
        /// <item><description>The key cannot be an empty string and can be up to 64 characters in length.</description></item>
        /// <item><description>The value can be an empty string.</description></item>
        /// <item><description>After the custom parameters and the original command content are Base64-encoded, the size of the Base64-encoded command content cannot exceed 24 KB. You can use the KeepCommand parameter to specify whether to retain the command.</description></item>
        /// <item><description>The specified set of custom parameter names must be a subset of the parameter set defined when the command is created. For parameters that are not passed in, you can use empty strings.</description></item>
        /// </list>
        /// <para>Default value: empty. An empty value indicates that this parameter is not specified and the custom parameter feature is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;name&quot;:&quot;Jack&quot;, &quot;accessKey&quot;:&quot;LTAI*************&quot;}</para>
        /// </summary>
        [NameInMap("Parameters")]
        [Validation(Required=false)]
        public string ParametersShrink { get; set; }

        /// <summary>
        /// <para>The region ID. You can call the <a href="https://help.aliyun.com/document_detail/25609.html">DescribeRegions</a> operation to query the most recent region list.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The execution mode of the command. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Once: runs the command immediately.</description></item>
        /// <item><description>Period: runs the command on a schedule. When this parameter is set to Period, you must also specify the Frequency parameter.</description></item>
        /// <item><description>NextRebootOnly: automatically runs the command the next time the instance starts.</description></item>
        /// <item><description>EveryReboot: automatically runs the command every time the instance starts.</description></item>
        /// <item><description>DryRun: only prechecks the request. The command execution does not take effect. The check items include request parameters, instance execution environment, and Cloud Assistant Agent running status.</description></item>
        /// </list>
        /// <para>Default value:</para>
        /// <list type="bullet">
        /// <item><description>If you do not specify the Frequency parameter, the default value is Once.</description></item>
        /// <item><description>If you specify the Frequency parameter, the value is processed as Period regardless of whether this parameter is set.</description></item>
        /// </list>
        /// <para>Precautions:</para>
        /// <list type="bullet">
        /// <item><description>You can call the <a href="https://help.aliyun.com/document_detail/64838.html">StopInvocation</a> operation to stop a pending or scheduled command.</description></item>
        /// <item><description>When this parameter is set to Period or EveryReboot, you can call the <a href="https://help.aliyun.com/document_detail/64845.html">DescribeInvocationResults</a> operation and set IncludeHistory to true to view the historical records of the scheduled command execution.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Once</para>
        /// </summary>
        [NameInMap("RepeatMode")]
        [Validation(Required=false)]
        public string RepeatMode { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the command execution belongs. When you specify this parameter:</para>
        /// <list type="bullet">
        /// <item><description><para>If the ECS instance specified by InstanceId belongs to a non-default resource group, the ECS instance must belong to this resource group.</para>
        /// </description></item>
        /// <item><description><para>You can specify this parameter to filter the corresponding command execution results by calling the <a href="https://help.aliyun.com/document_detail/64840.html">DescribeInvocations</a> or <a href="https://help.aliyun.com/document_detail/64845.html">DescribeInvocationResults</a> operation.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>rg-bp67acfmxazb4p****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The array of tags used to filter instances. Array length: 0 to 20. You can run commands in batches on instances that have the same tags without specifying InstanceId.</para>
        /// </summary>
        [NameInMap("ResourceTag")]
        [Validation(Required=false)]
        public List<RunCommandShrinkRequestResourceTag> ResourceTag { get; set; }
        public class RunCommandShrinkRequestResourceTag : TeaModel {
            /// <summary>
            /// <para>The tag key used to filter instances.</para>
            /// <para>Precautions:</para>
            /// <list type="bullet">
            /// <item><description><para>This parameter conflicts with the InstanceId parameter and cannot be specified at the same time.</para>
            /// </description></item>
            /// <item><description><para>It cannot be an empty string once specified.</para>
            /// </description></item>
            /// <item><description><para>The number of instances under the tag cannot exceed the limit of InstanceId.N. If the number of instances exceeds the limit, we recommend that you control the number of instances by adding batch tags, such as <c>batch: b1</c>.</para>
            /// </description></item>
            /// <item><description><para>It can be up to 64 characters in length and cannot start with <c>aliyun</c> or <c>acs:</c>. It cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>TestKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value used to filter instances.</para>
            /// <para>Precautions:</para>
            /// <list type="bullet">
            /// <item><description>The value can be an empty string.</description></item>
            /// <item><description>It can be up to 128 characters in length and cannot contain <c>http://</c> or <c>https://</c>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>TestValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The array of tags. Array length: 0 to 20.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<RunCommandShrinkRequestTag> Tag { get; set; }
        public class RunCommandShrinkRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key of the command to execute. It cannot be an empty string once specified.</para>
            /// <para>If you use a single tag to filter resources, the resource count under the tag cannot exceed 1,000. If you use multiple tags to filter resources, the resource count of resources that are attached to all the specified tags cannot exceed 1,000. If the resource count exceeds 1,000, you must call the <a href="https://help.aliyun.com/document_detail/110425.html">ListTagResources</a> operation to query the resources.</para>
            /// <para>It can be up to 64 characters in length and cannot start with <c>aliyun</c> or <c>acs:</c>. It cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value of the command execution. The value can be an empty string.</para>
            /// <para>It can be up to 128 characters in length and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The mode used when the task is stopped, either manually or interrupted by an execution timeout. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Process: stops the current script process.</description></item>
        /// <item><description>ProcessTree: stops the current process tree, which is the collection of the script process and all its child processes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ProcessTree</para>
        /// </summary>
        [NameInMap("TerminationMode")]
        [Validation(Required=false)]
        public string TerminationMode { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated and does not take effect even if it is specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Timed")]
        [Validation(Required=false)]
        public bool? Timed { get; set; }

        /// <summary>
        /// <para>The timeout period for command execution. Unit: seconds.</para>
        /// <para>A timeout occurs when the command cannot be run due to process issues, missing modules, or a missing Cloud Assistant Agent. After a timeout, the command process is forcibly terminated.</para>
        /// <para>Default value: 60.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("Timeout")]
        [Validation(Required=false)]
        public long? Timeout { get; set; }

        /// <summary>
        /// <para>The command type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>RunBatScript: Bat commands for Windows instances.</description></item>
        /// <item><description>RunPowerShellScript: PowerShell commands for Windows instances.</description></item>
        /// <item><description>RunShellScript: Shell commands for Linux instances.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RunShellScript</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The username that is used to run the command on the ECS instance. It can be up to 255 characters in length.</para>
        /// <list type="bullet">
        /// <item><description>For Linux instances, the command is run by the root user by default.</description></item>
        /// <item><description>For Windows instances, the command is run by the System user by default.</description></item>
        /// </list>
        /// <para>You can also specify another existing user on the instance to run the command. Running Cloud Assistant commands as a regular user is more secure. For more information, see <a href="https://help.aliyun.com/document_detail/203771.html">Configure a regular user to run Cloud Assistant commands</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Username")]
        [Validation(Required=false)]
        public string Username { get; set; }

        /// <summary>
        /// <para>The name of the password for the user that executes the command on the Windows instance. It can be up to 255 characters in length.</para>
        /// <para>If you want to execute the command as a non-default user (not System) on a Windows instance, you must specify both Username and this parameter. To reduce the risk of password leakage, the plaintext password must be hosted in the parameter repository of system operations management. Here, you only need to pass in the name of the password. For more information, see <a href="https://help.aliyun.com/document_detail/186828.html">Encryption parameters</a> and <a href="https://help.aliyun.com/document_detail/203771.html">Settings for regular users to execute Cloud Assistant commands</a>.</para>
        /// <remarks>
        /// <para>You do not need to specify this parameter when you use the root user of a Linux instance or the System user of a Windows instance to execute the command.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>axtSecretPassword</para>
        /// </summary>
        [NameInMap("WindowsPasswordName")]
        [Validation(Required=false)]
        public string WindowsPasswordName { get; set; }

        /// <summary>
        /// <para>The running directory of the command on the ECS instance. It can be up to 200 characters in length.</para>
        /// <para>Default value:</para>
        /// <list type="bullet">
        /// <item><description>For Linux instances, the default directory is the home directory of the root user, which is <c>/root</c>.</description></item>
        /// <item><description>For Windows instances, the default directory is the directory where the Cloud Assistant Agent process resides, such as <c>C:\Windows\System32</c>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>/home/user</para>
        /// </summary>
        [NameInMap("WorkingDir")]
        [Validation(Required=false)]
        public string WorkingDir { get; set; }

    }

}
