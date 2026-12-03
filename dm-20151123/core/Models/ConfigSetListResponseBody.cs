// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class ConfigSetListResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of configuration sets.</para>
        /// </summary>
        [NameInMap("ConfigSets")]
        [Validation(Required=false)]
        public List<ConfigSetListResponseBodyConfigSets> ConfigSets { get; set; }
        public class ConfigSetListResponseBodyConfigSets : TeaModel {
            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This is a sample configuration set</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The list of associated sender addresses.</para>
            /// </summary>
            [NameInMap("FromAddresses")]
            [Validation(Required=false)]
            public List<string> FromAddresses { get; set; }

            /// <summary>
            /// <para>The ID of the configuration set.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a3xxxfee-f95e-459c-a15e-fd5xxxxxx1ba</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The IP pool.</para>
            /// </summary>
            [NameInMap("IpPool")]
            [Validation(Required=false)]
            public ConfigSetListResponseBodyConfigSetsIpPool IpPool { get; set; }
            public class ConfigSetListResponseBodyConfigSetsIpPool : TeaModel {
                /// <summary>
                /// <para>The ID of the associated IP pool.</para>
                /// 
                /// <b>Example:</b>
                /// <para>55xxxcff-ff22-4c00-854b-8997xxxxxx3a</para>
                /// </summary>
                [NameInMap("IpPoolId")]
                [Validation(Required=false)]
                public string IpPoolId { get; set; }

                /// <summary>
                /// <para>The name of the associated IP pool.</para>
                /// 
                /// <b>Example:</b>
                /// <para>demo-ip-pool</para>
                /// </summary>
                [NameInMap("IpPoolName")]
                [Validation(Required=false)]
                public string IpPoolName { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether to fall back to the public channel when an issue occurs with the associated dedicated IP pool.</para>
            /// <list type="bullet">
            /// <item><description>true (fallback): During each delivery, the system excludes dedicated IPs that are throttled or blocklisted by the destination mailbox provider and prioritizes other available IPs in the pool. If all IPs in the pool are throttled or blocklisted by the provider, the system automatically switches to the public channel to ensure delivery success. The system automatically resumes using dedicated IPs after the throttling or blocklisting is lifted.</description></item>
            /// <item><description>false (no fallback): The system uses only the associated dedicated IP pool. If IPs in the pool are throttled or blocklisted, the system continues to use them, which may cause delivery failures or delays but ensures that the sender IP is always your dedicated IP.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsPublicChannelBackoff")]
            [Validation(Required=false)]
            public bool? IsPublicChannelBackoff { get; set; }

            /// <summary>
            /// <para>The name of the configuration set.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-config</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The address validation feature options.</para>
            /// </summary>
            [NameInMap("ValidationOption")]
            [Validation(Required=false)]
            public ConfigSetListResponseBodyConfigSetsValidationOption ValidationOption { get; set; }
            public class ConfigSetListResponseBodyConfigSetsValidationOption : TeaModel {
                /// <summary>
                /// <para>Specifies whether the address validation feature is enabled.</para>
                /// <list type="bullet">
                /// <item><description>true: Enabled. This corresponds to the BASIC_ONLY mode of the ValidateEmail operation.</description></item>
                /// <item><description>false: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The list of primary recipient address validation statuses to block. Before sending, the system pre-validates the recipient address. Emails whose primary validation status matches a status in this list are rejected.</para>
                /// </summary>
                [NameInMap("ForbiddenStatusList")]
                [Validation(Required=false)]
                public List<string> ForbiddenStatusList { get; set; }

                /// <summary>
                /// <para>The list of secondary recipient address validation statuses to block. This provides finer-grained blocking control than primary statuses and takes effect as a union with ForbiddenStatusList. An email is blocked if its status matches any status in either list.</para>
                /// </summary>
                [NameInMap("ForbiddenSubStatusList")]
                [Validation(Required=false)]
                public List<string> ForbiddenSubStatusList { get; set; }

            }

        }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>Indicates whether a next page exists.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("HasMore")]
        [Validation(Required=false)]
        public bool? HasMore { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FE96C-7299-5447-AAEA-AC5629849EEF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries that meet the request conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("TotalCounts")]
        [Validation(Required=false)]
        public int? TotalCounts { get; set; }

    }

}
