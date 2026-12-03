// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIWorkSpace20210204.Models
{
    public class GetConfigRequest : TeaModel {
        /// <summary>
        /// <para>The categorization of the configuration item. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CommonResourceConfig: general resource configuration</description></item>
        /// <item><description>DLCAutoRecycle: automatic DLC revoke</description></item>
        /// <item><description>DLCPriorityConfig: DLC priority settings</description></item>
        /// <item><description>DSWPriorityConfig: DSW priority settings</description></item>
        /// <item><description>QuotaMaximumDuration: maximum runtime of DLC nodes for a quota</description></item>
        /// <item><description>CommonTagConfig: label settings
        /// This parameter is required. If you do not specify this parameter, the API returns error code 100100001 (system error).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CommonResourceConfig</para>
        /// </summary>
        [NameInMap("CategoryName")]
        [Validation(Required=false)]
        public string CategoryName { get; set; }

        /// <summary>
        /// <para>The key of the configuration item. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>tempStoragePath: temporary storage path, which can be used only when CategoryName is set to CommonResourceConfig</description></item>
        /// <item><description>isAutoRecycle: automatic revoke configuration, which can be used only when CategoryName is set to DLCAutoRecycle</description></item>
        /// <item><description>priorityConfig: priority configuration, which can be used only when CategoryName is set to DLCPriorityConfig or DSWPriorityConfig</description></item>
        /// <item><description>quotaMaximumDuration: maximum runtime of DLC nodes for a quota, which can be used only when CategoryName is set to QuotaMaximumDuration</description></item>
        /// <item><description>predefinedTags: preset labels for the workspace, which must be added to created resources
        /// This parameter is required. If you do not specify this parameter, the API returns error code 100100001 (system error).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>tempStoragePath</para>
        /// </summary>
        [NameInMap("ConfigKey")]
        [Validation(Required=false)]
        public string ConfigKey { get; set; }

        /// <summary>
        /// <para>The value of the configuration item.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://***</para>
        /// </summary>
        [NameInMap("Verbose")]
        [Validation(Required=false)]
        public string Verbose { get; set; }

    }

}
