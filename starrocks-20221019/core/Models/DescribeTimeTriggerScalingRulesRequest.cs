// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Starrocks20221019.Models
{
    public class DescribeTimeTriggerScalingRulesRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the compute group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ng-d332aa8bca48****</para>
        /// </summary>
        [NameInMap("NodeGroupId")]
        [Validation(Required=false)]
        public string NodeGroupId { get; set; }

        /// <summary>
        /// <para>The ID of the cluster instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-1234567890abcdef</para>
        /// </summary>
        [NameInMap("instanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The JSON string of the TIME rule to preview. When previewing the rule, you must also specify the instanceId, NodeGroupId, and the schemaVersion that supports the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;schemaVersion&quot;:4,&quot;scalingRuleName&quot;:&quot;preview-example&quot;,&quot;nodeNumber&quot;:1,&quot;schedule&quot;:{&quot;frequency&quot;:&quot;ONCE&quot;,&quot;timeZone&quot;:&quot;Asia/Shanghai&quot;,&quot;start&quot;:{&quot;date&quot;:&quot;2026-12-03&quot;,&quot;time&quot;:&quot;17:00&quot;},&quot;duration&quot;:{&quot;value&quot;:10,&quot;unit&quot;:&quot;MINUTE&quot;}}}</para>
        /// </summary>
        [NameInMap("previewRule")]
        [Validation(Required=false)]
        public string PreviewRule { get; set; }

        /// <summary>
        /// <para>The protocol version of the scheduled scaling rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("schemaVersion")]
        [Validation(Required=false)]
        public int? SchemaVersion { get; set; }

    }

}
