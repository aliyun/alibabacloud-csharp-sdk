// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.IaCService20210806.Models
{
    public class CreateTaskRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to automatically execute the task. Default value: false.</para>
        /// <list type="bullet">
        /// <item><description>true: Automatically executes the task (terraform apply) after the preview (terraform plan) is completed, without requiring manual confirmation.</description></item>
        /// <item><description>false: Requires manual confirmation to start the execution (terraform apply) after the preview (terraform plan) is completed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("autoApply")]
        [Validation(Required=false)]
        public bool? AutoApply { get; set; }

        /// <summary>
        /// <para>Specifies whether to delete the resources after creation. Default value: false.</para>
        /// <list type="bullet">
        /// <item><description>true: Automatically executes the destroy operation (terraform destroy) after the execution (terraform apply) is completed, without requiring manual confirmation.</description></item>
        /// <item><description>false: Performs no operation after the execution (terraform apply) is completed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("autoDestroy")]
        [Validation(Required=false)]
        public bool? AutoDestroy { get; set; }

        /// <summary>
        /// <para>The idempotency token. Format: [0-9a-zA-Z-]{1,64}. Use a UUID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a65451293e64979ba7a4b573950217fe</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The description of the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>this is description</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The task execution engine. Valid values: Terraform and OpenTofu. Default value: Terraform.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Terraform</para>
        /// </summary>
        [NameInMap("engineType")]
        [Validation(Required=false)]
        public string EngineType { get; set; }

        /// <summary>
        /// <para>The project group information.</para>
        /// </summary>
        [NameInMap("groupInfo")]
        [Validation(Required=false)]
        public CreateTaskRequestGroupInfo GroupInfo { get; set; }
        public class CreateTaskRequestGroupInfo : TeaModel {
            /// <summary>
            /// <para>The group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>g-5fd38c9b83a86432e2</para>
            /// </summary>
            [NameInMap("groupId")]
            [Validation(Required=false)]
            public string GroupId { get; set; }

            /// <summary>
            /// <para>The project ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>p-433aeade5d9167608</para>
            /// </summary>
            [NameInMap("projectId")]
            [Validation(Required=false)]
            public string ProjectId { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to use a state file. Default value: false. This parameter applies to templates sourced from resource exports. Only one task can use the state file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("initModuleState")]
        [Validation(Required=false)]
        public bool? InitModuleState { get; set; }

        /// <summary>
        /// <para>The template ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mod-144fff6b316f4eb737e</para>
        /// </summary>
        [NameInMap("moduleId")]
        [Validation(Required=false)]
        public string ModuleId { get; set; }

        /// <summary>
        /// <para>The template version.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v1</para>
        /// </summary>
        [NameInMap("moduleVersion")]
        [Validation(Required=false)]
        public string ModuleVersion { get; set; }

        /// <summary>
        /// <para>The task name. The name must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>The name must be 2 to 128 characters in length.</description></item>
        /// <item><description>The name can contain letters, digits, Chinese characters, hyphens (-), underscores (_), and periods (.). It cannot start or end with a hyphen, underscore, or period.</description></item>
        /// <item><description>The name must be unique among the task resources within the current account.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TaskName</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The associated parameter sets.</para>
        /// </summary>
        [NameInMap("parameterSetIds")]
        [Validation(Required=false)]
        public List<string> ParameterSetIds { get; set; }

        /// <summary>
        /// <para>The list of resource protection policies.</para>
        /// </summary>
        [NameInMap("protectionStrategy")]
        [Validation(Required=false)]
        public List<string> ProtectionStrategy { get; set; }

        /// <summary>
        /// <para>The RAM role. The system assumes this role to execute the template when a new job is triggered. This parameter is required when the job trigger method is not manual.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RoleName</para>
        /// </summary>
        [NameInMap("ramRole")]
        [Validation(Required=false)]
        public string RamRole { get; set; }

        /// <summary>
        /// <para>Specifies whether to skip enum value validation. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("skipPropertyValidation")]
        [Validation(Required=false)]
        public bool? SkipPropertyValidation { get; set; }

        /// <summary>
        /// <para>Specifies whether to skip region validation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Skips the validation.</description></item>
        /// <item><description>false: Does not skip the validation.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("skipRegionValidation")]
        [Validation(Required=false)]
        public bool? SkipRegionValidation { get; set; }

        /// <summary>
        /// <para>The list of tags for the task.</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public List<CreateTaskRequestTags> Tags { get; set; }
        public class CreateTaskRequestTags : TeaModel {
            /// <summary>
            /// <para>The tag key of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestKey</para>
            /// </summary>
            [NameInMap("tagKey")]
            [Validation(Required=false)]
            public string TagKey { get; set; }

            /// <summary>
            /// <para>The tag value of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestValue</para>
            /// </summary>
            [NameInMap("tagValue")]
            [Validation(Required=false)]
            public string TagValue { get; set; }

        }

        /// <summary>
        /// <para>The task backend configuration. After this parameter is configured, the runtime log information is saved to the specified Object Storage Service (OSS) bucket.</para>
        /// </summary>
        [NameInMap("taskBackend")]
        [Validation(Required=false)]
        public CreateTaskRequestTaskBackend TaskBackend { get; set; }
        public class CreateTaskRequestTaskBackend : TeaModel {
            /// <summary>
            /// <para>The endpoint information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ss-cn-beijing.aliyuncs.com</para>
            /// </summary>
            [NameInMap("bucketEndpoint")]
            [Validation(Required=false)]
            public string BucketEndpoint { get; set; }

            /// <summary>
            /// <para>The bucket name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>iac-runtime-test</para>
            /// </summary>
            [NameInMap("bucketName")]
            [Validation(Required=false)]
            public string BucketName { get; set; }

            /// <summary>
            /// <para>The object path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/log</para>
            /// </summary>
            [NameInMap("objectPath")]
            [Validation(Required=false)]
            public string ObjectPath { get; set; }

        }

        /// <summary>
        /// <para>The Terraform provider version. You can call the <b>ListTerraformProviderVersions</b> operation to query the supported versions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.248.0</para>
        /// </summary>
        [NameInMap("terraformProviderVersion")]
        [Validation(Required=false)]
        public string TerraformProviderVersion { get; set; }

        /// <summary>
        /// <para>The Terraform version. You can call the <b>ListAvailableTerraformVersions</b> operation to query the supported versions. Default value: 1.5.7.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.5.7</para>
        /// </summary>
        [NameInMap("terraformVersion")]
        [Validation(Required=false)]
        public string TerraformVersion { get; set; }

        /// <summary>
        /// <para>The job trigger method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Manual: Manual trigger. This is the default value.</description></item>
        /// <item><description>NewVersion: Triggered when a new version of the template is published.</description></item>
        /// <item><description>ParameterSetUpdated: Triggered when the parameter content of the parameter set or the association relationship of the parameter set changes.</description></item>
        /// <item><description>Auto: Automatically triggered when a property of the task itself changes, such as task creation, execution version, or job trigger policy (when changed from other values to Auto).</description></item>
        /// </list>
        /// <para>The <b>ramRole</b> parameter is required when the trigger method is not Manual.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Manual</para>
        /// </summary>
        [NameInMap("triggerStrategy")]
        [Validation(Required=false)]
        public string TriggerStrategy { get; set; }

    }

}
