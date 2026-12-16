// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GenerateRdGlobalOnceTaskRequest : TeaModel {
        /// <summary>
        /// <para>The task parameters. This parameter is required. Specify a JSON string that is passed through as the context. The keys vary based on the TaskName parameter. If TaskName is set to <b>RefreshAssets</b>, the key is AssetType, which specifies the asset type. Valid values of AssetType: ecs, cloud_product, container_image, and cloud_k8s. Default value: ecs. If TaskName is set to <b>CreateOrUpdateAssetGroup</b>, the keys are GroupName and Uuids. If TaskName is set to <b>DeleteGroup</b>, the key is GroupName. If TaskName is set to <b>ModifyAssetImportant</b>, the keys are UuidList and ImportantCode. If TaskName is set to <b>ModifyTagWithUuid</b>, the keys are TagList, TagId, Target, UuidList, and MachineTypes. If TaskName is set to <b>DeleteTagWithUuid</b>, the keys are TagName and UuidList. If TaskName is set to <b>ModifyPushAllTask</b>, the keys are Tasks and Uuids. If TaskName is set to other values, the keys are taskType, taskName, source, and param. If taskType is empty, the parameter is discarded. The semantics of each key are the same as those of the parameters with the same names in public API operations.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;AssetType&quot;:&quot;ecs&quot;}</para>
        /// </summary>
        [NameInMap("Param")]
        [Validation(Required=false)]
        public string Param { get; set; }

        /// <summary>
        /// <para>The node name. This parameter is required. The node is dispatched to member accounts and executed based on this name. Valid values: <b>RefreshAssets</b> (asset synchronization), <b>CreateOrUpdateAssetGroup</b> (creates or updates an asset group), <b>DeleteGroup</b> (deletes a group), <b>ModifyAssetImportant</b> (modifies the importance level of an asset), <b>ModifyTagWithUuid</b> (modifies an asset label), <b>DeleteTagWithUuid</b> (deletes an asset label), and <b>ModifyPushAllTask</b> (dispatches a plugin node). If you specify other values, the pass-through branch is used. In this case, the Param parameter must be a JSON string that contains taskType, taskName, source, and param. The request is then forwarded as a one-time node to the member accounts.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RefreshAssets</para>
        /// </summary>
        [NameInMap("TaskName")]
        [Validation(Required=false)]
        public string TaskName { get; set; }

        /// <summary>
        /// <para>The task type. This parameter is required. Only <b>RESOURCE_DIRECTORY_JOB</b> is supported, which specifies a global task for a resource directory. If you specify other values, the IllegalParam error is returned.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RESOURCE_DIRECTORY_JOB</para>
        /// </summary>
        [NameInMap("TaskType")]
        [Validation(Required=false)]
        public string TaskType { get; set; }

    }

}
