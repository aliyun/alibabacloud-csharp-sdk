// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class ModifyAIDBClusterModelRequest : TeaModel {
        /// <summary>
        /// <para>The name of the OSS bucket for unregistered models. This parameter must be submitted together with the bucket path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>model-bucket</para>
        /// </summary>
        [NameInMap("CustomOssBucketName")]
        [Validation(Required=false)]
        public string CustomOssBucketName { get; set; }

        /// <summary>
        /// <para>The path in the OSS bucket for unregistered models. This parameter must be submitted together with the bucket name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>models/qwen</para>
        /// </summary>
        [NameInMap("CustomOssBucketPath")]
        [Validation(Required=false)]
        public string CustomOssBucketPath { get; set; }

        /// <summary>
        /// <para>The PolarDB AI 3.0 logical instance ID. Usage notes: This operation is supported only for clusters with RayCluster-pod-based workers. MaaS clusters in the Bailian resource pool do not support this operation. Call the DescribeAIDBClusterAttribute operation to verify cluster compatibility.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pm-2ze4x2mwo81knj08a</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The complete startup command, which replaces the current command.</para>
        /// 
        /// <b>Example:</b>
        /// <para>serve --model qwen</para>
        /// </summary>
        [NameInMap("DirectCommand")]
        [Validation(Required=false)]
        public string DirectCommand { get; set; }

        /// <summary>
        /// <para>The new display name. If you do not specify this parameter, the existing display name is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-flagship-chat</para>
        /// </summary>
        [NameInMap("DisplayModelName")]
        [Validation(Required=false)]
        public string DisplayModelName { get; set; }

        /// <summary>
        /// <para>Specifies whether to only preview the changes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The environment variables to set incrementally. An empty string indicates that the value is set to null.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;MODE&quot;:&quot;fast&quot;}</para>
        /// </summary>
        [NameInMap("EnvironmentVariables")]
        [Validation(Required=false)]
        public Dictionary<string, string> EnvironmentVariables { get; set; }

        /// <summary>
        /// <para>The registration version token required for model-level changes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OVERRIDE</para>
        /// </summary>
        [NameInMap("ExpectedRegistrationVersion")]
        [Validation(Required=false)]
        public string ExpectedRegistrationVersion { get; set; }

        /// <summary>
        /// <para>The target model name. Select a value from the ModelName parameter returned by the DescribeAvailableModels operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Qwen3-32B</para>
        /// </summary>
        [NameInMap("ModelName")]
        [Validation(Required=false)]
        public string ModelName { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The password or temporary token for the custom image registry. The value is not returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>temporary-token</para>
        /// </summary>
        [NameInMap("RegistryPassword")]
        [Validation(Required=false)]
        public string RegistryPassword { get; set; }

        /// <summary>
        /// <para>The username for the custom image registry. This parameter must be submitted together with the password.</para>
        /// 
        /// <b>Example:</b>
        /// <para>reader</para>
        /// </summary>
        [NameInMap("RegistryUsername")]
        [Validation(Required=false)]
        public string RegistryUsername { get; set; }

        /// <summary>
        /// <para>The names of the environment variables to explicitly remove.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;OLD_MODE&quot;]</para>
        /// </summary>
        [NameInMap("RemoveEnvironmentVariables")]
        [Validation(Required=false)]
        public List<string> RemoveEnvironmentVariables { get; set; }

        /// <summary>
        /// <para>Clears the instance overrides and reverts to the model configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ResetInstanceOverride")]
        [Validation(Required=false)]
        public bool? ResetInstanceOverride { get; set; }

        /// <summary>
        /// <para>The worker restart mode. Valid values: inPlace and recreate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>inPlace</para>
        /// </summary>
        [NameInMap("RestartMode")]
        [Validation(Required=false)]
        public string RestartMode { get; set; }

        /// <summary>
        /// <para>The configuration scope. Valid values: model and instance. Default value: instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instance</para>
        /// </summary>
        [NameInMap("Scope")]
        [Validation(Required=false)]
        public string Scope { get; set; }

        /// <summary>
        /// <para>The full reference of the custom source image. This parameter is available only for dedicated deployments.</para>
        /// 
        /// <b>Example:</b>
        /// <para>registry.example.com/team/model:v2</para>
        /// </summary>
        [NameInMap("UserImage")]
        [Validation(Required=false)]
        public string UserImage { get; set; }

        /// <summary>
        /// <para>The maximum number of workers restarted per batch in a single MSD. Valid values: 1 to 30. This parameter takes effect only when RestartMode is set to inPlace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8</para>
        /// </summary>
        [NameInMap("WorkerBatchSize")]
        [Validation(Required=false)]
        public long? WorkerBatchSize { get; set; }

    }

}
