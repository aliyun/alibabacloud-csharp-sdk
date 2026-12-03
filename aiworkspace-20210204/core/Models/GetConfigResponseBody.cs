// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIWorkSpace20210204.Models
{
    public class GetConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The categorization of the configuration item. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CommonResourceConfig: general resource configuration</description></item>
        /// <item><description>DLCAutoRecycle: automatic DLC revoke</description></item>
        /// <item><description>DLCPriorityConfig: DLC priority settings</description></item>
        /// <item><description>DSWPriorityConfig: DSW priority settings</description></item>
        /// <item><description>QuotaMaximumDuration: maximum runtime of DLC nodes for a quota</description></item>
        /// <item><description>CommonTagConfig: label settings</description></item>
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
        /// <item><description>predefinedTags: preset labels for the workspace, which must be added to created resources</description></item>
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
        [NameInMap("ConfigValue")]
        [Validation(Required=false)]
        public string ConfigValue { get; set; }

        /// <summary>
        /// <para>The UTC time when the configuration item was created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-07-17T06:53:04.000Z</para>
        /// </summary>
        [NameInMap("GmtCreateTime")]
        [Validation(Required=false)]
        public string GmtCreateTime { get; set; }

        /// <summary>
        /// <para>The UTC time when the configuration item was modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-07-17T06:55:04.000Z</para>
        /// </summary>
        [NameInMap("GmtModifiedTime")]
        [Validation(Required=false)]
        public string GmtModifiedTime { get; set; }

        /// <summary>
        /// <para>The list of labels for the configuration item.</para>
        /// </summary>
        [NameInMap("Labels")]
        [Validation(Required=false)]
        public List<GetConfigResponseBodyLabels> Labels { get; set; }
        public class GetConfigResponseBodyLabels : TeaModel {
            /// <summary>
            /// <para>The key of the label.</para>
            /// 
            /// <b>Example:</b>
            /// <para>key1</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The value of the label.</para>
            /// 
            /// <b>Example:</b>
            /// <para>value1</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A******C83E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The workspace ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234******2</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
