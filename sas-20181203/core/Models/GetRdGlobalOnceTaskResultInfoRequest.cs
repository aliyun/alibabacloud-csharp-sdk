// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetRdGlobalOnceTaskResultInfoRequest : TeaModel {
        /// <summary>
        /// <para>The task name. This is the task name passed when the global task is initiated and is used to match the most recent root task record. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>RefreshAssets</b>: Synchronize assets.</description></item>
        /// <item><description><b>CreateOrUpdateAssetGroup</b>: Create or update an asset group.</description></item>
        /// <item><description><b>DeleteGroup</b>: Delete a group.</description></item>
        /// <item><description><b>ModifyAssetImportant</b>: Modify asset importance.</description></item>
        /// <item><description><b>ModifyTagWithUuid</b>: Modify asset tags.</description></item>
        /// <item><description><b>DeleteTagWithUuid</b>: Delete asset tags.</description></item>
        /// <item><description><b>ModifyPushAllTask</b>: Deliver a plug-in task.
        /// Other names are passed through as one-time task names.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RefreshAssets</para>
        /// </summary>
        [NameInMap("TaskName")]
        [Validation(Required=false)]
        public string TaskName { get; set; }

        /// <summary>
        /// <para>The task type. Only <b>RESOURCE_DIRECTORY_JOB</b> (global task for a resource directory) is supported. Other values return an invalid parameter error.</para>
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
