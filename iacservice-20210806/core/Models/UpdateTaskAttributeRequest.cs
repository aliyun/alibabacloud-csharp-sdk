// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.IaCService20210806.Models
{
    public class UpdateTaskAttributeRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to automatically execute the task. Default value: false.</para>
        /// <list type="bullet">
        /// <item><description>true: Automatically executes the task (terraform apply) after the preview (terraform plan) is completed, without requiring manual confirmation.</description></item>
        /// <item><description>false: Requires manual confirmation to start the execution (terraform apply) after the preview (terraform plan) is completed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("autoApply")]
        [Validation(Required=false)]
        public bool? AutoApply { get; set; }

        /// <summary>
        /// <para>Specifies whether to automatically destroy resources after creation. Default value: false.</para>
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
        /// <para>The idempotency token. Format: [0-9a-zA-Z-]{1,64}. A UUID is recommended.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a65451293e64979ba7a4b573950217fe</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>this is description</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The task execution engine. If this parameter is omitted, the original value is retained. The engine cannot be switched after the task is created.</para>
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
        public UpdateTaskAttributeRequestGroupInfo GroupInfo { get; set; }
        public class UpdateTaskAttributeRequestGroupInfo : TeaModel {
            /// <summary>
            /// <para>The group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>g-433aead7560571e66e31274ffd3</para>
            /// </summary>
            [NameInMap("groupId")]
            [Validation(Required=false)]
            public string GroupId { get; set; }

            /// <summary>
            /// <para>The project ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>p-433aead75605713865c386cb9d</para>
            /// </summary>
            [NameInMap("projectId")]
            [Validation(Required=false)]
            public string ProjectId { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to use a state file. Default value: false. This parameter applies when the template is sourced from resource export. Only one task can use the state file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("initModuleState")]
        [Validation(Required=false)]
        public bool? InitModuleState { get; set; }

        /// <summary>
        /// <para>The template version.</para>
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
        /// <item><description>The name can contain uppercase and lowercase letters, digits, Chinese characters, hyphens (-), underscores (_), and periods (.). It cannot start or end with a hyphen, underscore, or period.</description></item>
        /// <item><description>The name must be unique among the tasks within the current account.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>TaskName</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The list of resource protection policies.</para>
        /// </summary>
        [NameInMap("protectionStrategy")]
        [Validation(Required=false)]
        public List<string> ProtectionStrategy { get; set; }

        /// <summary>
        /// <para>The Resource Access Management (RAM) role. The system assumes this role to execute the template when a new job is triggered. This parameter is required when the job trigger method is not manual.</para>
        /// 
        /// <b>Example:</b>
        /// <para>role</para>
        /// </summary>
        [NameInMap("ramRole")]
        [Validation(Required=false)]
        public string RamRole { get; set; }

        /// <summary>
        /// <para>Specifies whether to skip enumeration value validation. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("skipPropertyValidation")]
        [Validation(Required=false)]
        public bool? SkipPropertyValidation { get; set; }

        /// <summary>
        /// <para>Specifies whether to skip region validation. A value of true indicates that region validation is skipped. A value of false indicates that region validation is not skipped.</para>
        /// </summary>
        [NameInMap("skipRegionValidation")]
        [Validation(Required=false)]
        public bool? SkipRegionValidation { get; set; }

        /// <summary>
        /// <para>The list of tags for the task.</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public List<UpdateTaskAttributeRequestTags> Tags { get; set; }
        public class UpdateTaskAttributeRequestTags : TeaModel {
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
        /// <para>The Terraform provider version. You can call the <b>ListTerraformProviderVersions</b> operation to query the list of supported versions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.248.0</para>
        /// </summary>
        [NameInMap("terraformProviderVersion")]
        [Validation(Required=false)]
        public string TerraformProviderVersion { get; set; }

        /// <summary>
        /// <para>The Terraform version. You can call the <b>ListAvailableTerraformVersions</b> operation to query the list of supported versions. Default value: 1.5.7.</para>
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
        /// <item><description>ParameterSetUpdated: Triggered when the parameter content of the parameter set or the association of the parameter set changes.</description></item>
        /// <item><description>Auto: Automatically triggered when a property of the node itself changes, such as creating a node, executing a version, or changing the job trigger policy to Auto.</description></item>
        /// </list>
        /// <para>The <b>ramRole</b> parameter is required when the trigger method is not manual.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Manual</para>
        /// </summary>
        [NameInMap("triggerStrategy")]
        [Validation(Required=false)]
        public string TriggerStrategy { get; set; }

    }

}
