// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpsertCollectionPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The centralized shipping configuration.</para>
        /// </summary>
        [NameInMap("centralizeConfig")]
        [Validation(Required=false)]
        public UpsertCollectionPolicyRequestCentralizeConfig CentralizeConfig { get; set; }
        public class UpsertCollectionPolicyRequestCentralizeConfig : TeaModel {
            /// <summary>
            /// <para>The destination Logstore for centralized shipping. The region of the Logstore must be the same as the value of destRegion, and the Logstore must belong to the destProject project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>your-sls-logstore-in-beijing</para>
            /// </summary>
            [NameInMap("destLogstore")]
            [Validation(Required=false)]
            public string DestLogstore { get; set; }

            /// <summary>
            /// <para>The destination project for centralized shipping. The region of the project must be the same as the value of destRegion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>your-sls-project-in-beijing</para>
            /// </summary>
            [NameInMap("destProject")]
            [Validation(Required=false)]
            public string DestProject { get; set; }

            /// <summary>
            /// <para>The destination region for centralized shipping.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("destRegion")]
            [Validation(Required=false)]
            public string DestRegion { get; set; }

            /// <summary>
            /// <para>The data retention period in days for the destination Logstore of centralized shipping. This parameter takes effect only when the destination Logstore does not exist and is created for the first time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("destTTL")]
            [Validation(Required=false)]
            public int? DestTTL { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to enable centralized shipping. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("centralizeEnabled")]
        [Validation(Required=false)]
        public bool? CentralizeEnabled { get; set; }

        /// <summary>
        /// <para>The log type code.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>access_log</para>
        /// </summary>
        [NameInMap("dataCode")]
        [Validation(Required=false)]
        public string DataCode { get; set; }

        /// <summary>
        /// <para>The data configuration. This parameter can be configured only when the log type is a global log type. For example, when productCode is sls, this parameter specifies the region to which global logs are collected during the initial configuration.</para>
        /// </summary>
        [NameInMap("dataConfig")]
        [Validation(Required=false)]
        public UpsertCollectionPolicyRequestDataConfig DataConfig { get; set; }
        public class UpsertCollectionPolicyRequestDataConfig : TeaModel {
            /// <summary>
            /// <para>The region to which global logs are collected. This parameter can be configured only when the log type is a global log type. For example, when productCode is sls, this parameter specifies the region to which global logs are collected during the initial configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("dataRegion")]
            [Validation(Required=false)]
            public string DataRegion { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether to enable the feature.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The collection rule configuration.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("policyConfig")]
        [Validation(Required=false)]
        public UpsertCollectionPolicyRequestPolicyConfig PolicyConfig { get; set; }
        public class UpsertCollectionPolicyRequestPolicyConfig : TeaModel {
            /// <summary>
            /// <para>The collection of instance IDs. This parameter takes effect only when resourceMode is set to instanceMode. Only instances whose IDs are in this collection are collected.</para>
            /// </summary>
            [NameInMap("instanceIds")]
            [Validation(Required=false)]
            public List<string> InstanceIds { get; set; }

            /// <summary>
            /// <para>The collection of regions to which the instances belong. This parameter takes effect only when resourceMode is set to attributeMode and supports wildcards. If this parameter is an empty array, no region-based filtering is applied, and all instances meet this filtering condition. Otherwise, only instances in the specified regions are collected. This parameter and resourceTags work together. An instance is collected only when it meets both conditions.</para>
            /// </summary>
            [NameInMap("regions")]
            [Validation(Required=false)]
            public List<string> Regions { get; set; }

            /// <summary>
            /// <para>The resource collection mode. If this parameter is set to all, all instances under the account are collected to the default Logstore. If this parameter is set to attributeMode, filtering is performed based on the region property and resource tags of the instances. If this parameter is set to instanceMode, filtering is performed based on the instance IDs.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>all</para>
            /// </summary>
            [NameInMap("resourceMode")]
            [Validation(Required=false)]
            public string ResourceMode { get; set; }

            /// <summary>
            /// <para>The resource tags. This parameter takes effect only when resourceMode is set to attributeMode. If this parameter is empty, no tag-based filtering is applied, and all instances meet this filtering condition. Otherwise, only instances that match all the specified resource tags are collected. This parameter and regions work together. An instance is collected only when it meets both conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;tag1&quot;:&quot;value1&quot;,&quot;tag2&quot;:&quot;value2&quot;}</para>
            /// </summary>
            [NameInMap("resourceTags")]
            [Validation(Required=false)]
            public Dictionary<string, object> ResourceTags { get; set; }

        }

        /// <summary>
        /// <para>The policy name. The name must meet the following rules:</para>
        /// <list type="bullet">
        /// <item><description>The name can contain only lowercase letters, digits, hyphens (-), and underscores (_).</description></item>
        /// <item><description>The name must start with a letter.</description></item>
        /// <item><description>The name must be 3 to 63 characters in length.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>your_log_policy</para>
        /// </summary>
        [NameInMap("policyName")]
        [Validation(Required=false)]
        public string PolicyName { get; set; }

        /// <summary>
        /// <para>The product code.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss</para>
        /// </summary>
        [NameInMap("productCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <para>The resource directory configuration. The account must have Resource Directory enabled and act as the management account or a delegated administrator.</para>
        /// </summary>
        [NameInMap("resourceDirectory")]
        [Validation(Required=false)]
        public UpsertCollectionPolicyRequestResourceDirectory ResourceDirectory { get; set; }
        public class UpsertCollectionPolicyRequestResourceDirectory : TeaModel {
            /// <summary>
            /// <para>The account group type in the resource directory. Supports the all mode and the custom mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>all,custom</para>
            /// </summary>
            [NameInMap("accountGroupType")]
            [Validation(Required=false)]
            public string AccountGroupType { get; set; }

            /// <summary>
            /// <para>The list of member accounts when the resource directory is configured in custom mode.</para>
            /// </summary>
            [NameInMap("members")]
            [Validation(Required=false)]
            public List<string> Members { get; set; }

        }

    }

}
