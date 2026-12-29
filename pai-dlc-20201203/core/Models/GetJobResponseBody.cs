// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class GetJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The visibility of the job. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PUBLIC: Visible to all users in the workspace.</description></item>
        /// <item><description>PRIVATE (default): Visible only to you and administrators in the workspace.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PRIVATE</para>
        /// </summary>
        [NameInMap("Accessibility")]
        [Validation(Required=false)]
        public string Accessibility { get; set; }

        /// <summary>
        /// <para>The cluster ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a*****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The code source.</para>
        /// </summary>
        [NameInMap("CodeSource")]
        [Validation(Required=false)]
        public GetJobResponseBodyCodeSource CodeSource { get; set; }
        public class GetJobResponseBodyCodeSource : TeaModel {
            /// <summary>
            /// <para>The code branch.</para>
            /// 
            /// <b>Example:</b>
            /// <para>master</para>
            /// </summary>
            [NameInMap("Branch")]
            [Validation(Required=false)]
            public string Branch { get; set; }

            /// <summary>
            /// <para>The ID of the code source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>code******</para>
            /// </summary>
            [NameInMap("CodeSourceId")]
            [Validation(Required=false)]
            public string CodeSourceId { get; set; }

            /// <summary>
            /// <para>The commit ID of the code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>44da109b59f8596152987eaa8f3b2487xxxxxx</para>
            /// </summary>
            [NameInMap("Commit")]
            [Validation(Required=false)]
            public string Commit { get; set; }

            /// <summary>
            /// <para>The local mount path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/mnt/data</para>
            /// </summary>
            [NameInMap("MountPath")]
            [Validation(Required=false)]
            public string MountPath { get; set; }

        }

        /// <summary>
        /// <para>The access credential configuration.</para>
        /// </summary>
        [NameInMap("CredentialConfig")]
        [Validation(Required=false)]
        public CredentialConfig CredentialConfig { get; set; }

        /// <summary>
        /// <para>The list of custom environment variables.</para>
        /// </summary>
        [NameInMap("CustomEnvs")]
        [Validation(Required=false)]
        public List<GetJobResponseBodyCustomEnvs> CustomEnvs { get; set; }
        public class GetJobResponseBodyCustomEnvs : TeaModel {
            /// <summary>
            /// <para>The name of the environment variable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PUB</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The value of the environment variable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>keep</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

            /// <summary>
            /// <para>The visibility of the environment variable. Valid values: public and private.</para>
            /// 
            /// <b>Example:</b>
            /// <para>public</para>
            /// </summary>
            [NameInMap("Visible")]
            [Validation(Required=false)]
            public string Visible { get; set; }

        }

        /// <summary>
        /// <para>The list of data sources.</para>
        /// </summary>
        [NameInMap("DataSources")]
        [Validation(Required=false)]
        public List<GetJobResponseBodyDataSources> DataSources { get; set; }
        public class GetJobResponseBodyDataSources : TeaModel {
            /// <summary>
            /// <para>The ID of the data source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>d*******</para>
            /// </summary>
            [NameInMap("DataSourceId")]
            [Validation(Required=false)]
            public string DataSourceId { get; set; }

            /// <summary>
            /// <para>The local mount path. This parameter is optional. Default value: empty (indicating that the mount path in the data source is used).</para>
            /// 
            /// <b>Example:</b>
            /// <para>/mnt/data/</para>
            /// </summary>
            [NameInMap("MountPath")]
            [Validation(Required=false)]
            public string MountPath { get; set; }

            /// <summary>
            /// <para>The path of the data source.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://bucket.oss-cn-hangzhou-internal.aliyuncs.com/path/</para>
            /// </summary>
            [NameInMap("Uri")]
            [Validation(Required=false)]
            public string Uri { get; set; }

        }

        /// <summary>
        /// <para>The description of the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is a training job</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The job name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tf-mnist-test</para>
        /// </summary>
        [NameInMap("DisplayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The job runtime, in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3602</para>
        /// </summary>
        [NameInMap("Duration")]
        [Validation(Required=false)]
        public long? Duration { get; set; }

        /// <summary>
        /// <para>The elastic job parameters.</para>
        /// </summary>
        [NameInMap("ElasticSpec")]
        [Validation(Required=false)]
        public JobElasticSpec ElasticSpec { get; set; }

        /// <summary>
        /// <para>Indicates whether the debugger job is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnabledDebugger")]
        [Validation(Required=false)]
        public bool? EnabledDebugger { get; set; }

        /// <summary>
        /// <para>The environment variable configurations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ENABLE_DEBUG_MODE&quot;:&quot;true&quot;}</para>
        /// </summary>
        [NameInMap("Envs")]
        [Validation(Required=false)]
        public Dictionary<string, string> Envs { get; set; }

        /// <summary>
        /// <para>Indicates whether the GPU profiling collector was successfully injected into at least one training pod in the job. A value of true indicates that a successful injection record exists. A value of false indicates that no successful injection record exists. This field is not returned if the injection history cannot be queried. This field does not reflect the current collection status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("GPUProfilingInjected")]
        [Validation(Required=false)]
        public bool? GPUProfilingInjected { get; set; }

        /// <summary>
        /// <para>The time when the job was created (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-01-12T14:35:01Z</para>
        /// </summary>
        [NameInMap("GmtCreateTime")]
        [Validation(Required=false)]
        public string GmtCreateTime { get; set; }

        /// <summary>
        /// <para>The time when the job failed (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-01-12T15:36:08Z</para>
        /// </summary>
        [NameInMap("GmtFailedTime")]
        [Validation(Required=false)]
        public string GmtFailedTime { get; set; }

        /// <summary>
        /// <para>The end time of the job in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-01-12T15:36:08Z</para>
        /// </summary>
        [NameInMap("GmtFinishTime")]
        [Validation(Required=false)]
        public string GmtFinishTime { get; set; }

        /// <summary>
        /// <para>The time when the job started running (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-01-12T14:36:21Z</para>
        /// </summary>
        [NameInMap("GmtRunningTime")]
        [Validation(Required=false)]
        public string GmtRunningTime { get; set; }

        /// <summary>
        /// <para>The time when the job was stopped (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-01-12T15:36:08Z</para>
        /// </summary>
        [NameInMap("GmtStoppedTime")]
        [Validation(Required=false)]
        public string GmtStoppedTime { get; set; }

        /// <summary>
        /// <para>The time when the job was submitted to the cluster (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-01-12T14:36:01Z</para>
        /// </summary>
        [NameInMap("GmtSubmittedTime")]
        [Validation(Required=false)]
        public string GmtSubmittedTime { get; set; }

        /// <summary>
        /// <para>The time when the job completed successfully (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-01-12T15:36:08Z</para>
        /// </summary>
        [NameInMap("GmtSuccessedTime")]
        [Validation(Required=false)]
        public string GmtSuccessedTime { get; set; }

        /// <summary>
        /// <para>The job ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dlc*******</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The job replica statuses.</para>
        /// </summary>
        [NameInMap("JobReplicaStatuses")]
        [Validation(Required=false)]
        public List<JobReplicaStatus> JobReplicaStatuses { get; set; }

        /// <summary>
        /// <para>The node configurations in the job. For more information, see <b>JobSpecs</b> in the CreateJob API.</para>
        /// </summary>
        [NameInMap("JobSpecs")]
        [Validation(Required=false)]
        public List<JobSpec> JobSpecs { get; set; }

        /// <summary>
        /// <para>The job type. It is specified by the JobType parameter in the <a href="https://help.aliyun.com/document_detail/459672.html">CreateJob</a> API.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TFJob</para>
        /// </summary>
        [NameInMap("JobType")]
        [Validation(Required=false)]
        public string JobType { get; set; }

        /// <summary>
        /// <para>All nodes running the job.</para>
        /// </summary>
        [NameInMap("Pods")]
        [Validation(Required=false)]
        public List<GetJobResponseBodyPods> Pods { get; set; }
        public class GetJobResponseBodyPods : TeaModel {
            /// <summary>
            /// <para>The runtime of the pod.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Duration")]
            [Validation(Required=false)]
            public double? Duration { get; set; }

            /// <summary>
            /// <para>The time when the pod was created (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-01-12T14:36:01Z</para>
            /// </summary>
            [NameInMap("GmtCreateTime")]
            [Validation(Required=false)]
            public string GmtCreateTime { get; set; }

            /// <summary>
            /// <para>The time when the node completed (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-01-12T15:36:05Z</para>
            /// </summary>
            [NameInMap("GmtFinishTime")]
            [Validation(Required=false)]
            public string GmtFinishTime { get; set; }

            /// <summary>
            /// <para>The time when the node was started (UTC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-01-12T14:36:01Z</para>
            /// </summary>
            [NameInMap("GmtStartTime")]
            [Validation(Required=false)]
            public string GmtStartTime { get; set; }

            /// <summary>
            /// <para>The historical pods.</para>
            /// </summary>
            [NameInMap("HistoryPods")]
            [Validation(Required=false)]
            public List<GetJobResponseBodyPodsHistoryPods> HistoryPods { get; set; }
            public class GetJobResponseBodyPodsHistoryPods : TeaModel {
                /// <summary>
                /// <para>The runtime of the pod.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Duration")]
                [Validation(Required=false)]
                public double? Duration { get; set; }

                /// <summary>
                /// <para>The time when the pod was created (UTC).</para>
                /// 
                /// <b>Example:</b>
                /// <para>2021-01-12T14:36:01Z</para>
                /// </summary>
                [NameInMap("GmtCreateTime")]
                [Validation(Required=false)]
                public string GmtCreateTime { get; set; }

                /// <summary>
                /// <para>The time when the pod completed (UTC).</para>
                /// 
                /// <b>Example:</b>
                /// <para>2021-01-12T14:36:01Z</para>
                /// </summary>
                [NameInMap("GmtFinishTime")]
                [Validation(Required=false)]
                public string GmtFinishTime { get; set; }

                /// <summary>
                /// <para>The time when the pod was started (UTC).</para>
                /// 
                /// <b>Example:</b>
                /// <para>2021-01-12T14:36:01Z</para>
                /// </summary>
                [NameInMap("GmtStartTime")]
                [Validation(Required=false)]
                public string GmtStartTime { get; set; }

                /// <summary>
                /// <para>The Pod IP address.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10.0.1.3</para>
                /// </summary>
                [NameInMap("Ip")]
                [Validation(Required=false)]
                public string Ip { get; set; }

                /// <summary>
                /// <para>The name of the node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-a</para>
                /// </summary>
                [NameInMap("NodeName")]
                [Validation(Required=false)]
                public string NodeName { get; set; }

                /// <summary>
                /// <para>The Pod ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Worker</para>
                /// </summary>
                [NameInMap("PodId")]
                [Validation(Required=false)]
                public string PodId { get; set; }

                /// <summary>
                /// <para>The IP addresses of the pod.</para>
                /// </summary>
                [NameInMap("PodIps")]
                [Validation(Required=false)]
                public List<PodNetworkInterface> PodIps { get; set; }

                /// <summary>
                /// <para>The Pod UID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fe846462-af2c-4521-bd6f-96787a57591d</para>
                /// </summary>
                [NameInMap("PodUid")]
                [Validation(Required=false)]
                public string PodUid { get; set; }

                /// <summary>
                /// <para>The resource usage type of the pod.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Normal</para>
                /// </summary>
                [NameInMap("ResourceType")]
                [Validation(Required=false)]
                public string ResourceType { get; set; }

                /// <summary>
                /// <para>The pod status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Failed</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The pod substatus, such as the preemption status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Normal</description></item>
                /// <item><description>Evicted</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Normal</para>
                /// </summary>
                [NameInMap("SubStatus")]
                [Validation(Required=false)]
                public string SubStatus { get; set; }

                /// <summary>
                /// <para>The pod type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Worker</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para>The list of supported profiling types, separated by commas, such as sysom. An empty string indicates that profiling is not supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sysom</para>
                /// </summary>
                [NameInMap("supportedProfilingTypes")]
                [Validation(Required=false)]
                [Obsolete]
                public string SupportedProfilingTypes { get; set; }

            }

            /// <summary>
            /// <para>The network IP address of the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.0.1.2</para>
            /// </summary>
            [NameInMap("Ip")]
            [Validation(Required=false)]
            public string Ip { get; set; }

            /// <summary>
            /// <para>The name of the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-a</para>
            /// </summary>
            [NameInMap("NodeName")]
            [Validation(Required=false)]
            public string NodeName { get; set; }

            /// <summary>
            /// <para>The node ID. You can use this ID to call the GetPodLogs and GetPodEvents operations to obtain detailed logs and events of the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Worker</para>
            /// </summary>
            [NameInMap("PodId")]
            [Validation(Required=false)]
            public string PodId { get; set; }

            /// <summary>
            /// <para>The IP addresses of the pod.</para>
            /// </summary>
            [NameInMap("PodIps")]
            [Validation(Required=false)]
            public List<PodNetworkInterface> PodIps { get; set; }

            /// <summary>
            /// <para>The Pod UID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>fe846462-af2c-4521-bd6f-96787a57591d</para>
            /// </summary>
            [NameInMap("PodUid")]
            [Validation(Required=false)]
            public string PodUid { get; set; }

            /// <summary>
            /// <para>The resource usage type of the pod.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Normal</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

            /// <summary>
            /// <para>The node status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Pending</description></item>
            /// <item><description>Running</description></item>
            /// <item><description>Succeeded</description></item>
            /// <item><description>Failed</description></item>
            /// <item><description>Unknown</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The pod substatus, such as the preemption status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Normal</description></item>
            /// <item><description>Evicted</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Normal</para>
            /// </summary>
            [NameInMap("SubStatus")]
            [Validation(Required=false)]
            public string SubStatus { get; set; }

            /// <summary>
            /// <para>The node type, which corresponds to a JobSpec in the JobSpecs parameter of the CreateJob operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Worker</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The list of supported profiling types, separated by commas, such as sysom. An empty string indicates that profiling is not supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sysom</para>
            /// </summary>
            [NameInMap("supportedProfilingTypes")]
            [Validation(Required=false)]
            [Obsolete]
            public string SupportedProfilingTypes { get; set; }

        }

        /// <summary>
        /// <para>The priority of the job. Valid values: 1 to 9.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Priority")]
        [Validation(Required=false)]
        public int? Priority { get; set; }

        /// <summary>
        /// <para>The GPU profiling collection configuration submitted when the job was created.</para>
        /// </summary>
        [NameInMap("ProfileSpec")]
        [Validation(Required=false)]
        public GetJobResponseBodyProfileSpec ProfileSpec { get; set; }
        public class GetJobResponseBodyProfileSpec : TeaModel {
            /// <summary>
            /// <para>If this parameter is not specified, cpu-stack and gpu-kernel are used. When you specify a module, you must provide the Name parameter. When you specify a parameter item, you must provide both the Key and Value parameters.</para>
            /// </summary>
            [NameInMap("Modules")]
            [Validation(Required=false)]
            public List<GetJobResponseBodyProfileSpecModules> Modules { get; set; }
            public class GetJobResponseBodyProfileSpecModules : TeaModel {
                /// <summary>
                /// <para>The name of the collection module. Valid values: gpucuda-metric, cpu-stack, and gpu-kernel. GpuKernel is an alias for gpu-kernel.</para>
                /// 
                /// <b>Example:</b>
                /// <para>gpu-kernel</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The gpu-kernel module supports parameter configuration.</para>
                /// </summary>
                [NameInMap("Params")]
                [Validation(Required=false)]
                public List<GetJobResponseBodyProfileSpecModulesParams> Params { get; set; }
                public class GetJobResponseBodyProfileSpecModulesParams : TeaModel {
                    /// <summary>
                    /// <para>The name of the module parameter. The name must be unique within the same module.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>backend</para>
                    /// </summary>
                    [NameInMap("Key")]
                    [Validation(Required=false)]
                    public string Key { get; set; }

                    /// <summary>
                    /// <para>The value of the module parameter corresponding to the key. The value constraints of the collection configuration are verified by DLC Service.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>NonCupti</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

            }

            /// <summary>
            /// <para>The capture window for continuous profiling, in seconds. Valid values: 5 to 300. If this parameter is not specified, the default value 30 is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("WindowSeconds")]
            [Validation(Required=false)]
            public int? WindowSeconds { get; set; }

        }

        /// <summary>
        /// <para>The reason code, which categorizes the sub-status under the current status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>JobStoppedByUser</para>
        /// </summary>
        [NameInMap("ReasonCode")]
        [Validation(Required=false)]
        public string ReasonCode { get; set; }

        /// <summary>
        /// <para>The detailed description of the status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Job is stopped by user.</para>
        /// </summary>
        [NameInMap("ReasonMessage")]
        [Validation(Required=false)]
        public string ReasonMessage { get; set; }

        /// <summary>
        /// <para>The amount of CPU resources requested by the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("RequestCPU")]
        [Validation(Required=false)]
        public int? RequestCPU { get; set; }

        /// <summary>
        /// <para>The amount of GPU resources requested by the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("RequestGPU")]
        [Validation(Required=false)]
        public double? RequestGPU { get; set; }

        /// <summary>
        /// <para>The request ID, which is used for troubleshooting and diagnostics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-xxxxxxxx</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The amount of memory resources requested by the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("RequestMemory")]
        [Validation(Required=false)]
        public double? RequestMemory { get; set; }

        /// <summary>
        /// <para>The ID of the resource group where the job runs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>r******</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public string ResourceId { get; set; }

        /// <summary>
        /// <para>The resource level used when the job runs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>L0</para>
        /// </summary>
        [NameInMap("ResourceLevel")]
        [Validation(Required=false)]
        public string ResourceLevel { get; set; }

        /// <summary>
        /// <para>The resource type. Valid values: ECS, Lingjun, and ACS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ECS</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The job restart records.</para>
        /// </summary>
        [NameInMap("RestartRecord")]
        [Validation(Required=false)]
        public List<GetJobResponseBodyRestartRecord> RestartRecord { get; set; }
        public class GetJobResponseBodyRestartRecord : TeaModel {
            /// <summary>
            /// <para>The fault message list.</para>
            /// </summary>
            [NameInMap("DetailErrorInfoList")]
            [Validation(Required=false)]
            public List<GetJobResponseBodyRestartRecordDetailErrorInfoList> DetailErrorInfoList { get; set; }
            public class GetJobResponseBodyRestartRecordDetailErrorInfoList : TeaModel {
                /// <summary>
                /// <para>The job blacklist.</para>
                /// </summary>
                [NameInMap("AddJobLevelBlacklist")]
                [Validation(Required=false)]
                public bool? AddJobLevelBlacklist { get; set; }

                /// <summary>
                /// <para>The node blacklist.</para>
                /// </summary>
                [NameInMap("AddNodeToBlacklist")]
                [Validation(Required=false)]
                public bool? AddNodeToBlacklist { get; set; }

                /// <summary>
                /// <para>The detailed error message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The training process exited with a non-zero status.</para>
                /// </summary>
                [NameInMap("DetailErrorMsg")]
                [Validation(Required=false)]
                public string DetailErrorMsg { get; set; }

                /// <summary>
                /// <para>The error code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>499</para>
                /// </summary>
                [NameInMap("ErrorCode")]
                [Validation(Required=false)]
                public string ErrorCode { get; set; }

                /// <summary>
                /// <para>The fault message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Training process exited unexpectedly.</para>
                /// </summary>
                [NameInMap("ErrorMsg")]
                [Validation(Required=false)]
                public string ErrorMsg { get; set; }

                /// <summary>
                /// <para>The error source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AIMaster</para>
                /// </summary>
                [NameInMap("ErrorSource")]
                [Validation(Required=false)]
                public string ErrorSource { get; set; }

                /// <summary>
                /// <para>The node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-a</para>
                /// </summary>
                [NameInMap("Node")]
                [Validation(Required=false)]
                public string Node { get; set; }

                /// <summary>
                /// <para>The instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dlc-example-master-0</para>
                /// </summary>
                [NameInMap("Pod")]
                [Validation(Required=false)]
                public string Pod { get; set; }

                /// <summary>
                /// <para>Indicates whether a restart is triggered.</para>
                /// </summary>
                [NameInMap("TriggerRestart")]
                [Validation(Required=false)]
                public bool? TriggerRestart { get; set; }

            }

            /// <summary>
            /// <para>The number of job restarts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("JobRestartCount")]
            [Validation(Required=false)]
            public long? JobRestartCount { get; set; }

            /// <summary>
            /// <para>The phase in which the event occurred.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("OccurPhase")]
            [Validation(Required=false)]
            public string OccurPhase { get; set; }

            /// <summary>
            /// <para>The time when the event occurred.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("OccurTime")]
            [Validation(Required=false)]
            public string OccurTime { get; set; }

            /// <summary>
            /// <para>The reason.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Training process exited unexpectedly.</para>
            /// </summary>
            [NameInMap("Reason")]
            [Validation(Required=false)]
            public string Reason { get; set; }

            /// <summary>
            /// <para>The restart duration in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("RestartDurationInSec")]
            [Validation(Required=false)]
            public long? RestartDurationInSec { get; set; }

            /// <summary>
            /// <para>The reason for the restart failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Timed out waiting for the replacement pod.</para>
            /// </summary>
            [NameInMap("RestartFailReason")]
            [Validation(Required=false)]
            public string RestartFailReason { get; set; }

            /// <summary>
            /// <para>The restart level, such as pod-level restart or job-level restart.</para>
            /// 
            /// <b>Example:</b>
            /// <para>JobLevel</para>
            /// </summary>
            [NameInMap("RestartLevelType")]
            [Validation(Required=false)]
            public string RestartLevelType { get; set; }

            /// <summary>
            /// <para>The list of instance names that are individually rebuilt by pod in the same recovery batch.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;dlc1234567890abc-rollout-0&quot;]</para>
            /// </summary>
            [NameInMap("RestartPods")]
            [Validation(Required=false)]
            public List<string> RestartPods { get; set; }

            /// <summary>
            /// <para>The list of role names that are rebuilt as a whole group by role in the current recovery batch.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;trainer&quot;]</para>
            /// </summary>
            [NameInMap("RestartRoles")]
            [Validation(Required=false)]
            public List<string> RestartRoles { get; set; }

            /// <summary>
            /// <para>The restart status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Succeeded</para>
            /// </summary>
            [NameInMap("RestartStatus")]
            [Validation(Required=false)]
            public string RestartStatus { get; set; }

            /// <summary>
            /// <para>TriggerID</para>
            /// 
            /// <b>Example:</b>
            /// <para>trigger-example-001</para>
            /// </summary>
            [NameInMap("TriggerID")]
            [Validation(Required=false)]
            public string TriggerID { get; set; }

        }

        /// <summary>
        /// <para>The number of retries used and the maximum number of retries for the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0/10</para>
        /// </summary>
        [NameInMap("RestartTimes")]
        [Validation(Required=false)]
        public string RestartTimes { get; set; }

        /// <summary>
        /// <para>The system environment variables grouped by job role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Worker&quot;:{&quot;OMP_NUM_THREADS&quot;:&quot;4&quot;}}</para>
        /// </summary>
        [NameInMap("RoleSystemEnvs")]
        [Validation(Required=false)]
        public Dictionary<string, Dictionary<string, object>> RoleSystemEnvs { get; set; }

        /// <summary>
        /// <para>The cumulative running and scaling duration of the job based on its status history, in seconds. Decimals are supported. Queuing and environment preparation time are not included. A value of 0 indicates that the cumulative duration is zero. A value of -1 indicates that the duration cannot be calculated or the calculation is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473.5</para>
        /// </summary>
        [NameInMap("RunningDuration")]
        [Validation(Required=false)]
        public double? RunningDuration { get; set; }

        /// <summary>
        /// <para>The scheduling strategy configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Auto</para>
        /// </summary>
        [NameInMap("SchedulingStrategy")]
        [Validation(Required=false)]
        public string SchedulingStrategy { get; set; }

        /// <summary>
        /// <para>The additional parameter settings for the job.</para>
        /// </summary>
        [NameInMap("Settings")]
        [Validation(Required=false)]
        public JobSettings Settings { get; set; }

        /// <summary>
        /// <para>The running status of the job. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Creating</description></item>
        /// <item><description>Queuing</description></item>
        /// <item><description>Bidding (currently only applicable to Lingjun spot jobs)</description></item>
        /// <item><description>EnvPreparing</description></item>
        /// <item><description>SanityChecking</description></item>
        /// <item><description>Running</description></item>
        /// <item><description>Restarting</description></item>
        /// <item><description>Stopping</description></item>
        /// <item><description>SucceededReserving</description></item>
        /// <item><description>FailedReserving</description></item>
        /// <item><description>Succeeded</description></item>
        /// <item><description>Failed</description></item>
        /// <item><description>Stopped</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Stopped</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The status history.</para>
        /// </summary>
        [NameInMap("StatusHistory")]
        [Validation(Required=false)]
        public List<StatusTransitionItem> StatusHistory { get; set; }

        /// <summary>
        /// <para>The substatus of the job, such as the preemption retry status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Restarting</para>
        /// </summary>
        [NameInMap("SubStatus")]
        [Validation(Required=false)]
        public string SubStatus { get; set; }

        /// <summary>
        /// <para>The job success policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AllWorkers</para>
        /// </summary>
        [NameInMap("SuccessPolicy")]
        [Validation(Required=false)]
        public string SuccessPolicy { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GAR***W134</para>
        /// </summary>
        [NameInMap("TenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

        /// <summary>
        /// <para>The folder where the third-party library file (requirements.txt) is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/root/code/</para>
        /// </summary>
        [NameInMap("ThirdpartyLibDir")]
        [Validation(Required=false)]
        public string ThirdpartyLibDir { get; set; }

        /// <summary>
        /// <para>The list of third-party Python libraries to be installed.</para>
        /// </summary>
        [NameInMap("ThirdpartyLibs")]
        [Validation(Required=false)]
        public List<string> ThirdpartyLibs { get; set; }

        /// <summary>
        /// <para>The UpdateJob asynchronous operation record.</para>
        /// </summary>
        [NameInMap("UpdateJobContext")]
        [Validation(Required=false)]
        public UpdateJobContext UpdateJobContext { get; set; }

        /// <summary>
        /// <para>The startup command for each node.</para>
        /// 
        /// <b>Example:</b>
        /// <para>python /root/code/mnist.py</para>
        /// </summary>
        [NameInMap("UserCommand")]
        [Validation(Required=false)]
        public string UserCommand { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud UID of the user who submitted the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12*********</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>The user VPC.</para>
        /// </summary>
        [NameInMap("UserVpc")]
        [Validation(Required=false)]
        public GetJobResponseBodyUserVpc UserVpc { get; set; }
        public class GetJobResponseBodyUserVpc : TeaModel {
            /// <summary>
            /// <para>The default route. This parameter is valid only for general-purpose compute resources. Valid values:</para>
            /// <para>eth0: Uses the default network interface controller (NIC) to access external networks through the public gateway.
            /// eth1: Uses the user elastic network interfaces (ENIs) to access external networks through the private gateway.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eth0</para>
            /// </summary>
            [NameInMap("DefaultRoute")]
            [Validation(Required=false)]
            public string DefaultRoute { get; set; }

            /// <summary>
            /// <para>The extended CIDR block. Example: 192.168.0.1/24.</para>
            /// </summary>
            [NameInMap("ExtendedCidrs")]
            [Validation(Required=false)]
            public List<string> ExtendedCidrs { get; set; }

            /// <summary>
            /// <para>The ID of the user security group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sg-abcdef****</para>
            /// </summary>
            [NameInMap("SecurityGroupId")]
            [Validation(Required=false)]
            public string SecurityGroupId { get; set; }

            /// <summary>
            /// <para>The ID of the user vSwitch.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vs-abcdef****</para>
            /// </summary>
            [NameInMap("SwitchId")]
            [Validation(Required=false)]
            public string SwitchId { get; set; }

            /// <summary>
            /// <para>The ID of the user VPC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-abcdef****</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

        }

        /// <summary>
        /// <para>The ID of the workspace to which the job belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>268</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

        /// <summary>
        /// <para>The name of the workspace to which the job belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dlc-workspace</para>
        /// </summary>
        [NameInMap("WorkspaceName")]
        [Validation(Required=false)]
        public string WorkspaceName { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The list of supported profiling types, separated by commas, such as sysom. An empty string indicates that profiling is not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sysom</para>
        /// </summary>
        [NameInMap("supportedProfilingTypes")]
        [Validation(Required=false)]
        [Obsolete]
        public string SupportedProfilingTypes { get; set; }

    }

}
