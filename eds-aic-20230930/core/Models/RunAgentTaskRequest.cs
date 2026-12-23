// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_aic20230930.Models
{
    public class RunAgentTaskRequest : TeaModel {
        /// <summary>
        /// <para>The region ID of the mobile node.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("BizRegionId")]
        [Validation(Required=false)]
        public string BizRegionId { get; set; }

        /// <summary>
        /// <para>The list of mobile node IDs. A single request supports up to 100 nodes.</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public List<string> InstanceIds { get; set; }

        /// <summary>
        /// <para>The maximum number of execution steps for the task to prevent infinite loops. Valid values: 50 to 1000. Default value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("MaxSteps")]
        [Validation(Required=false)]
        public int? MaxSteps { get; set; }

        /// <summary>
        /// <para>The runtime configuration that contains the runtime parameters for the current task, such as skills.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Skills&quot;:[&quot;sk-abc&quot;,&quot;sk-def&quot;]}</para>
        /// </summary>
        [NameInMap("RunConfig")]
        [Validation(Required=false)]
        public RunAgentTaskRequestRunConfig RunConfig { get; set; }
        public class RunAgentTaskRequestRunConfig : TeaModel {
            /// <summary>
            /// <para>The custom agent ID. This parameter specifies the agent that executes the current task. If you do not specify this parameter, the agent parsed from the session or task configuration is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>agt-0hbe4n5gm9uc*****</para>
            /// </summary>
            [NameInMap("AgentId")]
            [Validation(Required=false)]
            public string AgentId { get; set; }

            /// <summary>
            /// <para>The artifact destination. This parameter is optional. If this parameter is not specified, the existing semantics of SaveArtifacts are used, and artifacts are saved to the default instance directory of the bound workspace bucket. When Type is set to OSSFS_MOUNT, it is a canary release feature and is currently available only to user accounts. If a non-user account specifies this type, the request is synchronously rejected before the task is created, and the UnsupportedOssfsArtifactTarget error code is returned. CLOUD_PHONE_LOCAL is not subject to this restriction. Only version 2612W1 is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Type&quot;:&quot;OSSFS_MOUNT&quot;,&quot;Uri&quot;:&quot;/mnt/qwen/output/&quot;}</para>
            /// </summary>
            [NameInMap("Artifact")]
            [Validation(Required=false)]
            public RunAgentTaskRequestRunConfigArtifact Artifact { get; set; }
            public class RunAgentTaskRequestRunConfigArtifact : TeaModel {
                /// <summary>
                /// <para>The artifact destination type: OSS, CLOUD_PHONE_LOCAL, or OSSFS_MOUNT. If this parameter is omitted, only OSS is identified by the Uri prefix, and the device path must be explicitly declared. OSSFS_MOUNT is currently rolled out as a canary release feature based on the account whitelist. If a non-whitelisted account specifies this type, the request is synchronously rejected before the task is created, and the UnsupportedOssfsArtifactTarget error code is returned. CLOUD_PHONE_LOCAL is not subject to the whitelist restriction.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OSS</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The artifact target directory. When Type is set to OSS, the value is in the oss://bucket/prefix/ format and must be the same as the bound workspace storage. Custom artifact buckets are not supported in the current phase. When Type is set to a local or mounted path, the value is the absolute directory on the device.</para>
                /// 
                /// <b>Example:</b>
                /// <para>oss://bucket/tasks/task-1/</para>
                /// </summary>
                [NameInMap("Uri")]
                [Validation(Required=false)]
                public string Uri { get; set; }

            }

            /// <summary>
            /// <para>The list of task attachments. The SourceType of all attachments within the same task must be consistent, with a maximum of 5 attachments. By default, 15 file types are allowed: videos (mp4, mov, mkv, avi), images (jpg, jpeg, png), and plain text (txt, md, html, json, csv, xml, yaml, log), and the whitelist can be extended online. The size of a single file is validated by the frontend (videos and images ≤ 100 MB, plain text ≤ 500 MB). Authorization is borne by the address itself, and no AccessToken is required. Only version 2612W1 is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;SourceType&quot;:&quot;OSS&quot;,&quot;Uri&quot;:&quot;<a href="https://bucket.oss-cn-hangzhou.aliyuncs.com/uid/task-input/req/a.png?Expires=..&Signature=..%22,%22Name%22:%22a.png%22%7D%5D">https://bucket.oss-cn-hangzhou.aliyuncs.com/uid/task-input/req/a.png?Expires=..&amp;Signature=..&quot;,&quot;Name&quot;:&quot;a.png&quot;}]</a></para>
            /// </summary>
            [NameInMap("InputFiles")]
            [Validation(Required=false)]
            public List<RunAgentTaskRequestRunConfigInputFiles> InputFiles { get; set; }
            public class RunAgentTaskRequestRunConfigInputFiles : TeaModel {
                /// <summary>
                /// <para>The attachment source type: OSS, CLOUD_PHONE_LOCAL, or OSSFS_MOUNT. The attachment source does not verify the account whitelist. The path visibility of OSSFS_MOUNT is determined by the client-side runtime.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OSS</para>
                /// </summary>
                [NameInMap("SourceType")]
                [Validation(Required=false)]
                public string SourceType { get; set; }

                /// <summary>
                /// <para>The attachment address. When SourceType is set to OSS, this is an HTTPS presigned download URL that supports the GET method. When SourceType is set to CLOUD_PHONE_LOCAL or OSSFS_MOUNT, this is the absolute path on the device.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://bucket.oss-cn-hangzhou.aliyuncs.com/uid/task-input/req/a.png?Expires=..&Signature=">https://bucket.oss-cn-hangzhou.aliyuncs.com/uid/task-input/req/a.png?Expires=..&amp;Signature=</a>..</para>
                /// </summary>
                [NameInMap("Uri")]
                [Validation(Required=false)]
                public string Uri { get; set; }

            }

            /// <summary>
            /// <para>The model code. This parameter specifies the model used for the current task. If you do not specify this parameter, the model bound to the agent is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen3.7-plus</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public string ModelId { get; set; }

            /// <summary>
            /// <para>The list of skill IDs. You can specify up to 10 skill IDs. Only the first skill ID is passed through when the command is issued. All skill IDs are stored in the task_skill_relation table for reverse lookup.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;sk-abc&quot;,&quot;sk-def&quot;]</para>
            /// </summary>
            [NameInMap("Skills")]
            [Validation(Required=false)]
            public List<string> Skills { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to write the task artifacts to the user&quot;s OSS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("SaveArtifacts")]
        [Validation(Required=false)]
        public bool? SaveArtifacts { get; set; }

        /// <summary>
        /// <para>The scheduling plan ID. If specified, the execution record is associated with the corresponding scheduled task to facilitate aggregation by scheduling dimension.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sch-260625-pbj2****</para>
        /// </summary>
        [NameInMap("ScheduleId")]
        [Validation(Required=false)]
        public string ScheduleId { get; set; }

        /// <summary>
        /// <para>The target array. Each element is an object that contains InstanceId and SessionId.</para>
        /// </summary>
        [NameInMap("Targets")]
        [Validation(Required=false)]
        public List<RunAgentTaskRequestTargets> Targets { get; set; }
        public class RunAgentTaskRequestTargets : TeaModel {
            /// <summary>
            /// <para>The mobile node ID, such as acp-xxx.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acp-5hh4a31emkt6u****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The session ID. Tasks with the same session ID share the context, such as ses-260702-21b****.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ses-260702-21bh****。</para>
            /// </summary>
            [NameInMap("SessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

        }

        /// <summary>
        /// <para>The task configuration ID. This ID is used to trigger a task with the specified configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tsk-260625-49be****</para>
        /// </summary>
        [NameInMap("TaskConfigId")]
        [Validation(Required=false)]
        public string TaskConfigId { get; set; }

        /// <summary>
        /// <para>The task timeout period in seconds. Valid values: 300 to 3600. Default value: 3600.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3600</para>
        /// </summary>
        [NameInMap("TimeoutSeconds")]
        [Validation(Required=false)]
        public int? TimeoutSeconds { get; set; }

        /// <summary>
        /// <para>The user prompt in natural language. The agent performs operations based on this prompt.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Download DingTalk from the app store</para>
        /// </summary>
        [NameInMap("UserPrompt")]
        [Validation(Required=false)]
        public string UserPrompt { get; set; }

    }

}
