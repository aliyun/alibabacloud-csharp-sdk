// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.IaCService20210806.Models
{
    public class ListParameterSetRelationRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the other resource. For ModuleVersion, the ID is concatenated in the format of <moduleId>-<versionId>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mod-edf123fr-v3</para>
        /// </summary>
        [NameInMap("resourceId")]
        [Validation(Required=false)]
        public string ResourceId { get; set; }

        /// <summary>
        /// <para>The type of the other resource. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Module</description></item>
        /// <item><description>ModuleVersion</description></item>
        /// <item><description>Task</description></item>
        /// <item><description>SceneTestingTask</description></item>
        /// <item><description>Stack</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Module</para>
        /// </summary>
        [NameInMap("resourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

    }

}
